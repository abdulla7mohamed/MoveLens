import httpx
import pytest
from fastapi.testclient import TestClient

from app.main import app
from app.config import settings

AUTH = {"Authorization": f"Bearer {settings.CLIENT_API_KEY}"}

VALID_GEMINI_OUTPUT = '''{
  "routes": [
    {"id":"cheapest","label":"Cheapest","color":"green","cost_egp":18,"cost_range_egp":null,
     "duration_min_range":{"min":35,"max":40},"transport_summary":"microbus + metro",
     "icon_sequence":["walk","bus","metro","walk"],
     "steps":[{"type":"start","text":"Start"},{"type":"end","text":"Arrive"}]},
    {"id":"fastest","label":"Fastest","color":"blue","cost_egp":50,"cost_range_egp":null,
     "duration_min_range":{"min":20,"max":25},"transport_summary":"taxi",
     "icon_sequence":["walk","car"],
     "steps":[{"type":"start","text":"Start"},{"type":"end","text":"Arrive"}]},
    {"id":"comfort","label":"Comfort","color":"orange","cost_egp":null,
     "cost_range_egp":{"min":55,"max":60},"duration_min_range":{"min":30,"max":35},
     "transport_summary":"ride-hailing","icon_sequence":["walk","car"],
     "steps":[{"type":"start","text":"Start"},{"type":"end","text":"Arrive"}]}
  ]
}'''


@pytest.fixture
def client():
    with TestClient(app) as c:
        yield c


def test_health(client):
    resp = client.get("/health")
    assert resp.status_code == 200
    assert resp.json() == {"status": "ok"}


def test_suggest_requires_auth(client):
    resp = client.post("/api/v1/routes/suggest", json={"from": "A", "to": "B"})
    assert resp.status_code == 401


def test_suggest_rejects_wrong_key(client):
    resp = client.post(
        "/api/v1/routes/suggest",
        json={"from": "A", "to": "B"},
        headers={"Authorization": "Bearer totally-wrong-key"},
    )
    assert resp.status_code == 401


def test_suggest_validates_body(client):
    # missing "to" -> 422 from the request model
    resp = client.post("/api/v1/routes/suggest", json={"from": "A"}, headers=AUTH)
    assert resp.status_code == 422


def test_suggest_live_success(client, monkeypatch):
    async def fake_geocode(q):
        return {"lon": 31.2, "lat": 30.0, "raw": {}}

    async def fake_directions(a, b):
        return {"routes": [{"summary": {"distance": 8000, "duration": 1200}}]}

    async def fake_gemini(payload):
        return VALID_GEMINI_OUTPUT

    monkeypatch.setattr("app.main.geocode", fake_geocode)
    monkeypatch.setattr("app.main.get_directions", fake_directions)
    monkeypatch.setattr("app.main.call_gemini", fake_gemini)

    resp = client.post(
        "/api/v1/routes/suggest", json={"from": "Imbaba", "to": "Tahrir"}, headers=AUTH
    )
    assert resp.status_code == 200
    data = resp.json()
    assert data["from"] == "Imbaba"
    assert data["to"] == "Tahrir"
    assert data["data_source"] == "live"
    assert len(data["routes"]) == 3
    assert [r["id"] for r in data["routes"]] == ["cheapest", "fastest", "comfort"]


def test_suggest_falls_back_on_gemini_failure(client, monkeypatch):
    async def fake_geocode(q):
        return None  # no live routing -> estimated

    async def failing_gemini(payload):
        raise httpx.ConnectError("boom")

    monkeypatch.setattr("app.main.geocode", fake_geocode)
    monkeypatch.setattr("app.main.call_gemini", failing_gemini)

    resp = client.post(
        "/api/v1/routes/suggest", json={"from": "A", "to": "B"}, headers=AUTH
    )
    assert resp.status_code == 200
    data = resp.json()
    assert data["data_source"] == "estimated"
    assert len(data["routes"]) == 3


def test_suggest_falls_back_on_invalid_gemini_output(client, monkeypatch):
    async def fake_geocode(q):
        return None

    async def bad_gemini(payload):
        return "this is not json at all"

    monkeypatch.setattr("app.main.geocode", fake_geocode)
    monkeypatch.setattr("app.main.call_gemini", bad_gemini)

    resp = client.post(
        "/api/v1/routes/suggest", json={"from": "A", "to": "B"}, headers=AUTH
    )
    assert resp.status_code == 200
    assert len(resp.json()["routes"]) == 3
