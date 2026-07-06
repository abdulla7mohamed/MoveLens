# Routing Agent Integration Guide

This document is for both teams:
- Backend engineer on the .NET app who will call this service
- Frontend/mobile engineer who will render the route cards in the app

## What The Service Does

The service exposes one endpoint:

`POST /api/v1/routes/suggest`

It receives `from` and `to`, then returns exactly 3 route options:
- `cheapest`
- `fastest`
- `comfort`

All user-facing text fields (`label`, `steps[].text`, `transport_summary`) are returned in the same language as the user input: Arabic or English.

## Backend Integration (.NET)

### Base URL

Replace `{YOUR_HOST}` with the deployed backend host.

Examples:
- `https://api.yourcompany.com/api/v1/routes/suggest`
- `https://staging-api.yourcompany.com/api/v1/routes/suggest`
- `http://127.0.0.1:8000/api/v1/routes/suggest` for local testing

### Request

Method: `POST`

Headers:
- `Content-Type: application/json`
- `Authorization: Bearer <CLIENT_API_KEY>`

Body:

```json
{
  "from": "Imbaba, Giza",
  "to": "Tahrir Square, Cairo"
}
```

### C# Example

```csharp
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

var http = new HttpClient();
http.BaseAddress = new Uri("https://api.yourcompany.com/");
http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "YOUR_CLIENT_API_KEY");

var payload = new
{
    from = "Imbaba, Giza",
    to = "Tahrir Square, Cairo"
};

var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
var response = await http.PostAsync("api/v1/routes/suggest", content);
var body = await response.Content.ReadAsStringAsync();
```

### Backend Response Shape

The response always includes:

```json
{
  "from": "Imbaba, Giza",
  "to": "Tahrir Square, Cairo",
  "data_source": "live",
  "routes": [
    {
      "id": "cheapest",
      "label": "Cheapest route",
      "color": "green",
      "cost_egp": 18,
      "cost_range_egp": null,
      "cost_breakdown": "8 + 10 EGP",
      "duration_min_range": { "min": 35, "max": 40 },
      "transport_summary": "microbus + metro",
      "icon_sequence": ["walk", "bus", "metro", "walk"],
      "steps": [
        { "type": "start", "text": "Start from Imbaba, Giza" },
        { "type": "ride", "mode": "microbus", "text": "..." },
        { "type": "transfer", "text": "..." },
        { "type": "walk", "duration_min": 5, "text": "..." },
        { "type": "end", "text": "Arrive at Tahrir Square, Cairo" }
      ]
    }
  ]
}
```

### Backend Field Notes

- `data_source`: `live` means OpenRouteService was used. `estimated` means the service fell back to Gemini estimation.
- `routes`: always exactly 3 items, in this order: `cheapest`, `fastest`, `comfort`.
- `color`: UI hint only. Allowed values are `green`, `blue`, `orange`.
- `cost_egp`: single fare estimate for public transport or regular ride cost.
- `cost_range_egp`: used for the comfort/taxi route when fare is a range.
- `duration_min_range`: minimum and maximum estimated travel time in minutes.
- `transport_summary`: short summary of the route, in Arabic or English depending on input.
- `icon_sequence`: route icons to display in order. Allowed values: `walk`, `bus`, `microbus`, `metro`, `car`.
- `steps`: ordered human-readable instructions for the UI.

### Backend Error Handling

Important reliability guarantee: **as long as the request is authenticated and well-formed, the service always returns `200` with exactly 3 routes.** If live routing (OpenRouteService) or the AI formatter (Gemini) fails, the service automatically falls back to a deterministic estimated response instead of erroring. So the app never needs special handling for "routing failed" — it only needs to check `data_source` to know whether the numbers are live or estimated.

Status codes the client must handle:

| Status | When it happens | Body shape |
|--------|-----------------|------------|
| `200` | Success (live **or** estimated fallback) | Full route response (see above) |
| `401` | Missing bearer token, or wrong `CLIENT_API_KEY` | `{ "error": "Unauthorized" }` |
| `422` | `from` or `to` is missing or empty | FastAPI validation error (see below) |
| `429` | Rate limit exceeded | `{ "error": "rate limit exceeded" }` |
| `500` | Unexpected internal error (should be rare) | `{ "detail": "Internal Server Error" }` |

**Note on `422` (changed):** validation of the request body is now automatic. If `from` or `to` is missing or empty, you get a `422` with a structured `detail` array — this is standard FastAPI validation, not a custom message. Example:

```json
{
  "detail": [
    {
      "type": "missing",
      "loc": ["body", "to"],
      "msg": "Field required"
    }
  ]
}
```

Practically, the app should validate that both fields are non-empty **before** sending the request, so `422` should not occur in normal use. Show `401`, `429`, and `500` as generic "please try again" states.

### Backend Quick Curl

```bash
curl -X POST "https://api.yourcompany.com/api/v1/routes/suggest" \
  -H "Authorization: Bearer YOUR_CLIENT_API_KEY" \
  -H "Content-Type: application/json" \
  -d '{"from":"Imbaba, Giza","to":"Tahrir Square, Cairo"}'
```

## Frontend / Mobile Integration

The mobile app should not build any route logic itself. It should only:
- collect `from` and `to`
- send them to the API
- render the returned JSON

### What To Render In The App

- Show the top-level `from` and `to` as the search summary.
- Render `routes[0]`, `routes[1]`, `routes[2]` as 3 cards.
- Use `label` as the card title.
- Use `color` to style the card accent.
- Use `cost_egp` or `cost_range_egp` to show price.
- Use `duration_min_range` to show the estimated time.
- Use `transport_summary` as the short subtitle.
- Use `icon_sequence` for the line of icons.
- Use `steps` for the detailed route instructions sheet.

### Recommended UI Mapping

- `cheapest` card: green accent, lowest cost first
- `fastest` card: blue accent, fastest option first
- `comfort` card: orange accent, price range and ride-hailing styling

### Mobile Display Rules

- Do not translate the returned text.
- Display the strings exactly as returned.
- Treat Arabic and English the same in the UI; the backend will already choose the correct language.

### Frontend Example Flow

1. User enters `from` and `to`.
2. App sends request to `/api/v1/routes/suggest`.
3. App receives JSON.
4. App renders the 3 route cards.
5. Tapping a card opens the step list from `steps`.

### Frontend Pseudocode

```javascript
const response = await fetch('/api/v1/routes/suggest', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${clientApiKey}`
  },
  body: JSON.stringify({ from, to })
});

const data = await response.json();
renderRoutes(data.routes);
```

## Sample Request And Response

### Request

```json
{
  "from": "إمبابة - الجيزة",
  "to": "ميدان التحرير - القاهرة"
}
```

### Response

```json
{
  "from": "إمبابة - الجيزة",
  "to": "ميدان التحرير - القاهرة",
  "data_source": "live",
  "routes": [
    {
      "id": "cheapest",
      "label": "أرخص مسار",
      "color": "green",
      "cost_egp": 18,
      "cost_range_egp": null,
      "cost_breakdown": "8 + 10 جنيه",
      "duration_min_range": { "min": 35, "max": 40 },
      "transport_summary": "ميكروباص + مترو",
      "icon_sequence": ["walk", "bus", "metro", "walk"],
      "steps": [
        { "type": "start", "text": "ابدأ من إمبابة - الجيزة" },
        { "type": "ride", "mode": "microbus", "text": "اركب ميكروباص..." },
        { "type": "transfer", "text": "بدّل لمترو..." },
        { "type": "walk", "duration_min": 5, "text": "امشِ 5 دقائق" },
        { "type": "end", "text": "وصلت إلى ميدان التحرير - القاهرة" }
      ]
    }
  ]
}
```

## Practical Integration Checklist

Backend engineer:
- set the real base URL
- set the bearer token from `.env`
- validate `from`/`to` are non-empty before calling (avoids `422`)
- handle `401`, `422`, `429`, `500`
- rely on `200` always returning 3 routes; use `data_source` to tell live from estimated
- pass request JSON exactly as shown

Frontend engineer:
- render 3 fixed cards in the same order
- use `icon_sequence` and `color` directly
- show `cost_egp` or `cost_range_egp` based on the route type
- show `steps` in a bottom sheet or details view

## Important Notes

- Do not hardcode API keys in the app.
- Do not change field names.
- Do not add a second endpoint for Arabic or English.
- Do not try to infer route logic on the client.
