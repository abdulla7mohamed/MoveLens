# Routing AI Agent (FastAPI)

This service provides a single endpoint to suggest exactly 3 route options (cheapest, fastest, comfort) between a start and destination. It uses OpenRouteService for live routing and Google Gemini for multilingual instruction-to-JSON formatting.

Quick start (local):

1. Copy `.env.example` to `.env` and fill in the keys.

2. Install dependencies:

```bash
python -m pip install -r requirements.txt
```

3. Run the app:

```bash
uvicorn app.main:app --reload
```

4. Open the interactive docs at `http://127.0.0.1:8000/docs`.

Authentication: include `Authorization: Bearer <CLIENT_API_KEY>` header on requests.
