import asyncio
import json
import logging
from contextlib import asynccontextmanager

import httpx
from fastapi import FastAPI, Request, Depends
from fastapi.responses import JSONResponse, HTMLResponse, RedirectResponse
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field
from slowapi import Limiter
from slowapi.util import get_remote_address
from slowapi.errors import RateLimitExceeded
from slowapi.middleware import SlowAPIMiddleware

from .config import settings
from .auth import require_api_key
from .ors import geocode, get_directions
from .llm import call_gemini
from .validation import validate_and_sanitize, ValidationError
from . import http_client

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger("uvicorn.error")


class RouteRequest(BaseModel):
    from_: str = Field(alias="from", min_length=1)
    to: str = Field(min_length=1)


@asynccontextmanager
async def lifespan(app: FastAPI):
    await http_client.startup()
    try:
        yield
    finally:
        await http_client.shutdown()


def _looks_arabic(text: str) -> bool:
    return any("\u0600" <= ch <= "\u06ff" or "\u0750" <= ch <= "\u077f" for ch in text)


def _fallback_response(frm: str, to: str, route_data: dict | None, data_source: str) -> dict:
    # The service always responds in Arabic, regardless of input language,
    # so the deterministic fallback is always Arabic too.
    language = "ar"

    live_summary = None
    if isinstance(route_data, dict):
        routes = route_data.get("routes") or []
        if routes:
            live_summary = (routes[0] or {}).get("summary") or {}

    distance_m = float((live_summary or {}).get("distance") or 12000)
    duration_s = float((live_summary or {}).get("duration") or 1800)
    base_min = max(5, round(duration_s / 60))
    distance_km = max(1.0, distance_m / 1000.0)

    if language == "ar":
        labels = {
            "cheapest": "أرخص مسار",
            "fastest": "أسرع مسار",
            "comfort": "أريح مسار",
        }
        summaries = {
            "cheapest": "ميكروباص + مترو",
            "fastest": "سيارة خاصة",
            "comfort": "تاكسي أو تطبيق نقل",
        }
        start_text = f"ابدأ من {frm}"
        end_text = f"وصلت إلى {to}"
        ride_text = "اركب وسيلة مناسبة حسب الحركة"
        transfer_text = "بدّل وسيلة النقل عند الحاجة"
        walk_text = "امشِ بضع دقائق"
        route_text = "استقل الطريق الأقرب"
    else:
        labels = {
            "cheapest": "Cheapest route",
            "fastest": "Fastest route",
            "comfort": "Comfort route",
        }
        summaries = {
            "cheapest": "microbus + metro",
            "fastest": "private car",
            "comfort": "taxi or ride-hailing",
        }
        start_text = f"Start from {frm}"
        end_text = f"Arrive at {to}"
        ride_text = "Take the appropriate vehicle based on traffic"
        transfer_text = "Transfer if needed"
        walk_text = "Walk for a few minutes"
        route_text = "Use the most direct route"

    def route_payload(route_id: str, color: str, cost_egp=None, cost_range=None, duration_offset: int = 0):
        duration = max(1, base_min + duration_offset)
        return {
            "id": route_id,
            "label": labels[route_id],
            "color": color,
            "cost_egp": cost_egp,
            "cost_range_egp": cost_range,
            "cost_breakdown": None,
            "duration_min_range": {"min": duration, "max": duration + 5},
            "transport_summary": summaries[route_id],
            "icon_sequence": ["walk", "car"] if route_id != "cheapest" else ["walk", "bus", "metro", "walk"],
            "steps": [
                {"type": "start", "text": start_text},
                {"type": "ride", "mode": "car" if route_id != "cheapest" else "microbus", "text": ride_text if route_id != "fastest" else route_text},
                {"type": "transfer", "text": transfer_text},
                {"type": "walk", "duration_min": 5, "text": walk_text},
                {"type": "end", "text": end_text},
            ],
        }

    return {
        "from": frm,
        "to": to,
        "data_source": data_source,
        "routes": [
            route_payload("cheapest", "green", cost_egp=max(10, round(distance_km * 1.5)), duration_offset=10),
            route_payload("fastest", "blue", cost_egp=max(25, round(distance_km * 3.0)), duration_offset=0),
            route_payload(
                "comfort",
                "orange",
                cost_egp=None,
                cost_range={"min": max(40, round(distance_km * 4.0)), "max": max(45, round(distance_km * 4.6))},
                duration_offset=-3,
            ),
        ],
    }

app = FastAPI(title="Routing AI Agent", lifespan=lifespan)


def _parse_allowed_origins(raw: str | None) -> list[str]:
    if not raw:
        return ["http://localhost:3000", "http://127.0.0.1:3000"]
    return [origin.strip() for origin in raw.split(",") if origin.strip()]

# CORS
app.add_middleware(
    CORSMiddleware,
    allow_origins=_parse_allowed_origins(settings.ALLOWED_ORIGINS),
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Rate limiter
limiter = Limiter(key_func=get_remote_address, default_limits=[settings.RATE_LIMIT])
app.state.limiter = limiter
app.add_middleware(SlowAPIMiddleware)


@app.exception_handler(RateLimitExceeded)
async def rate_limit_handler(request: Request, exc: RateLimitExceeded):
    return JSONResponse(status_code=429, content={"error": "rate limit exceeded"})


@app.get("/health")
async def health():
    return {"status": "ok"}


@app.get("/")
async def root():
        return RedirectResponse(url="/ui")


@app.get("/ui", response_class=HTMLResponse)
async def ui():
        return """
<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Route Agent Test UI</title>
    <style>
        :root { color-scheme: dark; --bg: #0f172a; --panel: #111827; --muted: #94a3b8; --accent: #38bdf8; --border: #1f2937; }
        body { margin: 0; font-family: Segoe UI, Arial, sans-serif; background: radial-gradient(circle at top, #1e293b, #020617 60%); color: #e5e7eb; }
        .wrap { max-width: 980px; margin: 0 auto; padding: 32px 20px 48px; }
        .card { background: rgba(17,24,39,.92); border: 1px solid var(--border); border-radius: 20px; padding: 24px; box-shadow: 0 20px 60px rgba(0,0,0,.35); }
        h1 { margin: 0 0 8px; font-size: 28px; }
        p { color: var(--muted); margin-top: 0; }
        .grid { display: grid; grid-template-columns: 1fr 1fr; gap: 14px; }
        label { display:block; font-size: 13px; color: #cbd5e1; margin-bottom: 6px; }
        input, textarea { width: 100%; box-sizing: border-box; background: #0b1120; color: #fff; border: 1px solid #334155; border-radius: 12px; padding: 12px 14px; font-size: 14px; }
        textarea { min-height: 320px; resize: vertical; }
        button { margin-top: 16px; background: linear-gradient(135deg, #38bdf8, #2563eb); color: white; border: 0; border-radius: 12px; padding: 12px 18px; font-weight: 700; cursor: pointer; }
        button:hover { filter: brightness(1.05); }
        pre { white-space: pre-wrap; word-break: break-word; background: #020617; border: 1px solid #334155; border-radius: 12px; padding: 16px; min-height: 320px; }
        .row { display:grid; grid-template-columns: 1fr 1fr; gap: 16px; margin-top: 18px; }
        .hint { font-size: 12px; color: #94a3b8; margin-top: 6px; }
        .topbar { display:flex; justify-content:space-between; align-items:center; gap:12px; margin-bottom: 20px; }
        .badge { font-size: 12px; color: #7dd3fc; border: 1px solid #155e75; padding: 6px 10px; border-radius: 999px; background: rgba(8,47,73,.35); }
        @media (max-width: 860px) { .grid, .row, .topbar { grid-template-columns: 1fr; display:block; } .card { padding: 18px; } }
    </style>
</head>
<body>
    <div class="wrap">
        <div class="card">
            <div class="topbar">
                <div>
                    <h1>Route Agent Test UI</h1>
                    <p>Use this page to test the backend without any separate frontend app.</p>
                </div>
                <div class="badge">API runs on http://127.0.0.1:8000</div>
            </div>

            <div class="grid">
                <div>
                    <label for="apiKey">Client API Key</label>
                    <input id="apiKey" type="password" placeholder="change-me-client-key" />
                    <div class="hint">Match the value in your <code>.env</code> file.</div>
                </div>
                <div>
                    <label for="lang">Sample Language</label>
                    <input id="lang" value="english" />
                    <div class="hint">Try: <code>english</code> or <code>arabic</code>.</div>
                </div>
            </div>

            <div class="grid" style="margin-top:14px;">
                <div>
                    <label for="fromText">From</label>
                    <input id="fromText" value="Imbaba, Giza" />
                </div>
                <div>
                    <label for="toText">To</label>
                    <input id="toText" value="Tahrir Square, Cairo" />
                </div>
            </div>

            <button id="sendBtn">Send request</button>

            <div class="row">
                <div>
                    <label>Request</label>
                    <pre id="requestBox">{}</pre>
                </div>
                <div>
                    <label>Response</label>
                    <pre id="responseBox">Click Send request</pre>
                </div>
            </div>
        </div>
    </div>

    <script>
        const apiKey = document.getElementById('apiKey');
        const lang = document.getElementById('lang');
        const fromText = document.getElementById('fromText');
        const toText = document.getElementById('toText');
        const requestBox = document.getElementById('requestBox');
        const responseBox = document.getElementById('responseBox');
        const sendBtn = document.getElementById('sendBtn');

        function sampleValues() {
            if ((lang.value || '').toLowerCase().includes('arab')) {
                fromText.value = 'إمبابة - الجيزة';
                toText.value = 'ميدان التحرير - القاهرة';
            } else {
                fromText.value = 'Imbaba, Giza';
                toText.value = 'Tahrir Square, Cairo';
            }
            renderRequest();
        }

        function renderRequest() {
            requestBox.textContent = JSON.stringify({ from: fromText.value, to: toText.value }, null, 2);
        }

        async function send() {
            renderRequest();
            responseBox.textContent = 'Loading...';
            try {
                const res = await fetch('/api/v1/routes/suggest', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': 'Bearer ' + apiKey.value.trim(),
                    },
                    body: JSON.stringify({ from: fromText.value, to: toText.value }),
                });
                const text = await res.text();
                let pretty = text;
                try { pretty = JSON.stringify(JSON.parse(text), null, 2); } catch (_) {}
                responseBox.textContent = `HTTP ${res.status}\n\n${pretty}`;
            } catch (error) {
                responseBox.textContent = String(error);
            }
        }

        lang.addEventListener('change', sampleValues);
        fromText.addEventListener('input', renderRequest);
        toText.addEventListener('input', renderRequest);
        sendBtn.addEventListener('click', send);
        renderRequest();
    </script>
</body>
</html>
"""


async def _try_gemini(json_payload: str) -> dict | None:
    """Call Gemini and validate its output, retrying once. Returns the validated
    dict, or None if the model/network fails or output stays invalid — the caller
    then serves the deterministic fallback."""
    for attempt in range(2):
        try:
            raw = await call_gemini(json_payload)
        except httpx.HTTPError:
            logger.warning("Gemini request failed (attempt %d)", attempt + 1, exc_info=True)
            continue
        try:
            return validate_and_sanitize(raw)
        except ValidationError:
            logger.warning("Gemini output invalid (attempt %d)", attempt + 1)
            continue
    return None


@app.post("/api/v1/routes/suggest")
@limiter.limit(settings.RATE_LIMIT)
async def suggest(request: Request, body: RouteRequest, _: bool = Depends(require_api_key)):
    frm = body.from_
    to = body.to

    # attempt live routing via OpenRouteService (geocode both endpoints concurrently)
    from_place, to_place = await asyncio.gather(geocode(frm), geocode(to))
    route_data = None
    data_source = "estimated"
    if from_place and to_place:
        dirs = await get_directions(from_place, to_place)
        if dirs:
            route_data = dirs
            data_source = "live"

    # prepare payload for Gemini
    payload = {"from": frm, "to": to, "route_data": route_data}
    json_payload = json.dumps(payload, ensure_ascii=False)

    validated = await _try_gemini(json_payload)
    if validated is None:
        logger.info("Serving deterministic fallback response")
        return JSONResponse(status_code=200, content=_fallback_response(frm, to, route_data, data_source))

    # attach top-level fields
    validated["from"] = frm
    validated["to"] = to
    validated["data_source"] = data_source

    return JSONResponse(status_code=200, content=validated)
