from .config import settings
from .http_client import get_client

SYSTEM_PROMPT = """
You are a transportation routing assistant for Egypt. The user's start and destination may be written in Arabic or English (or a mix) — understand both, but ALWAYS reply in Egyptian Arabic (see the LANGUAGE rule below).

You will be given: the original start/destination text, and (when available) real route data from a routing engine (distance, duration, path geometry).

Produce exactly 3 route options: cheapest, fastest, and most comfortable (taxi/ride-hailing).

Respond with ONLY a valid JSON object in EXACTLY this schema (no prose, no markdown fences):

{
  "routes": [
    {
      "id": "cheapest",
      "label": "<short Arabic title, e.g. 'أرخص مسار'>",
      "color": "green",
      "cost_egp": <integer total fare, or null if you use cost_range_egp>,
      "cost_range_egp": <null, or {"min": <int>, "max": <int>} for the comfort/ride-hailing option>,
      "cost_breakdown": "<how the fare adds up, e.g. '8 + 10 = 18 جنيه', or null>",
      "duration_min_range": {"min": <int>, "max": <int>},
      "transport_summary": "<very short mode summary, e.g. 'سرفيس' / 'تاكسي / أوبر / كريم' / 'مترو'>",
      "icon_sequence": ["walk", "microbus", "metro", "walk"],
      "steps": [
        {"type": "start", "text": "<short colloquial instruction>"},
        {"type": "ride", "mode": "microbus", "text": "<...>"},
        {"type": "transfer", "text": "<...>"},
        {"type": "walk", "duration_min": <int>, "text": "<...>"},
        {"type": "end", "text": "<...>"}
      ]
    },
    { "id": "fastest",  "color": "blue",   ...same shape... },
    { "id": "comfort",  "color": "orange", ...same shape... }
  ]
}

Rules:
- LANGUAGE (highest priority): ALWAYS write EVERY user-facing string (label, transport_summary, cost_breakdown, steps[].text) in natural, colloquial Egyptian Arabic (عامية مصرية), not formal Arabic — regardless of the language of the user's input. Even when the start/destination are typed in English, the entire response text MUST still be in Arabic. Never respond in English.
- routes MUST be exactly 3 items in this order: cheapest, fastest, comfort.
- steps must be short, practical, step-by-step spoken instructions an Egyptian would give — which stop to go to, what to ask the driver (e.g. "سرفيس رايح التحرير؟"), when to get off, which metro line/direction/station to change at. 4–6 steps per route.
- If real route data was provided, base duration and distance on it. Otherwise rely on your own knowledge of Cairo/Giza transit as an estimate.
- The comfort option is always ride-hailing (Uber/Careem) and uses cost_range_egp (a range), with cost_egp = null.
- icon_sequence values must ONLY be from: walk, bus, microbus, metro, car.
- color must be exactly: green for cheapest, blue for fastest, orange for comfort.
- If the start or destination is ambiguous, pick the most well-known landmark matching that name in Cairo/Giza — never ask a follow-up question.
"""


async def call_gemini(payload_text: str) -> str:
    # Send the API key as a header rather than a query string so it does not
    # leak into access logs or proxies.
    headers = {
        "Content-Type": "application/json",
        "x-goog-api-key": settings.GEMINI_API_KEY,
    }
    body = {
        "system_instruction": {
            "parts": [{"text": SYSTEM_PROMPT}],
        },
        "contents": [
            {
                "role": "user",
                "parts": [{"text": payload_text}],
            }
        ],
        "generationConfig": {
            # Gemini 2.5 Flash spends output tokens on internal "thinking"; disable it
            # (thinkingBudget=0) so the whole budget goes to the JSON, and give plenty of
            # headroom so 3 detailed Arabic routes are never truncated mid-string.
            "maxOutputTokens": 4096,
            "temperature": 0.3,
            "responseMimeType": "application/json",
            "thinkingConfig": {"thinkingBudget": 0},
        },
    }

    resp = await get_client().post(
        settings.GEMINI_API_URL, headers=headers, json=body, timeout=30.0
    )
    resp.raise_for_status()
    # The exact Gemini response shape may vary; try to extract text if present
    try:
        data = resp.json()
    except Exception:
        return resp.text

    # Google Gemini usually returns candidates[].content.parts[].text
    if isinstance(data, dict):
        if "candidates" in data and isinstance(data["candidates"], list) and data["candidates"]:
            candidate = data["candidates"][0]
            content = candidate.get("content") or {}
            parts = content.get("parts") or []
            texts = []
            for part in parts:
                if isinstance(part, dict) and isinstance(part.get("text"), str):
                    texts.append(part["text"])
            if texts:
                return "".join(texts)

    # fallback: raw text
    return resp.text
