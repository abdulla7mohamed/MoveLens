# Deploying the Routing Agent to Railway

The agent is a FastAPI service. Once deployed, the .NET backend only needs two config
values (`RoutingAgentBaseUrl` + `RoutingAgentApiKey`) — nobody has to run the agent locally.

## 1. Create the Railway service
1. Go to https://railway.app → **New Project** → **Deploy from GitHub repo**.
2. Pick the **MoveLens** repo and the branch that contains this code (`ai-integrated`, or `main` after merge).
3. **Important — set the Root Directory to `ai-agent`.**
   Project → the service → **Settings → Root Directory** → `ai-agent`.
   The agent lives in a subfolder, so Railway must build from there. It will use the
   `Dockerfile` in this folder automatically.

## 2. Set environment variables
Service → **Variables** → add these (do NOT rely on the committed `.env` — it is excluded
from the image on purpose, and real env vars override it anyway):

| Variable | Value |
|---|---|
| `GEMINI_API_KEY` | your Google Gemini API key |
| `OPENROUTESERVICE_API_KEY` | your OpenRouteService key |
| `CLIENT_API_KEY` | **pick a real secret** (not `change-me-client-key`) — this is the bearer key the backend must send |
| `RATE_LIMIT` | optional, e.g. `60/minute` (default `30/minute`) |
| `ALLOWED_ORIGINS` | optional; only matters for browser callers, not the .NET backend |

> Do **not** set `PORT` — Railway provides it automatically and the Dockerfile already binds to it.

## 3. Deploy & get the URL
1. Railway builds and deploys automatically.
2. Service → **Settings → Networking → Generate Domain** to get a public URL, e.g.
   `https://your-agent.up.railway.app`.

## 4. Verify it's live
```bash
# health
curl https://your-agent.up.railway.app/health
# -> {"status":"ok"}

# real request (use the CLIENT_API_KEY you set on Railway)
curl -X POST "https://your-agent.up.railway.app/api/v1/routes/suggest" \
  -H "Authorization: Bearer YOUR_CLIENT_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"from":"Imbaba, Giza","to":"Tahrir Square, Cairo"}'
# -> 200 with 3 route cards
```

## 5. Point the backend at it
In `src/MoveLens.API/appsettings.json` (Production):
```json
"AiApiSettings": {
  "RoutingAgentBaseUrl": "https://your-agent.up.railway.app",
  "RoutingAgentApiKey": "the CLIENT_API_KEY you set on Railway"
}
```
That's the entire integration — `POST /api/ai/routes` will now hit the deployed agent.
