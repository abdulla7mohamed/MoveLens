from .config import settings
from .http_client import get_client

SYSTEM_PROMPT = """
You are a transportation routing assistant for Egypt. The user's start and destination may be written in Arabic or English (or a mix) — detect the language automatically, no need to ask.

You will be given: the original start/destination text, and (when available) real route data from a routing engine (distance, duration, path geometry).

Produce exactly 3 route options: cheapest, fastest, and most comfortable (taxi/ride-hailing).

Rules:
- Respond with ONLY valid JSON matching the exact schema provided. No prose, no markdown fences, no explanation.
- All user-facing text in the output must be in the same language as the user's input (Arabic or English). Detect the input language automatically and reply in that language.
- If real route data was provided, base duration and distance on it. If not, clearly rely on your own knowledge and note this is an estimate.
- Base public transport routes (bus/microbus/metro) on realistic knowledge of Cairo/Giza transit; note these are cost estimates, not live fare data.
- The comfort option is always ride-hailing (Uber/Careem) with a price range, never a single number.
- icon_sequence values must only be from: walk, bus, microbus, metro, car.
- color must only be one of: green (cheapest), blue (fastest), orange (comfort).
- If the start or destination is ambiguous, pick the most well-known landmark matching that name in Cairo/Giza rather than asking a follow-up question.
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
            "maxOutputTokens": 1500,
            "temperature": 0.2,
            "responseMimeType": "application/json",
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
