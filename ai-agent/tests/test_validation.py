import pytest
from app.validation import validate_and_sanitize, ValidationError


VALID_SAMPLE = '''{
  "routes": [
    {
      "id": "cheapest",
      "label": "أرخص مسار",
      "color": "green",
      "cost_egp": 18,
      "cost_range_egp": null,
      "duration_min_range": {"min": 35, "max": 40},
      "transport_summary": "ميكروباص + مترو",
      "icon_sequence": ["walk", "bus", "metro", "walk"],
      "steps": [{"type":"start","text":"ابدأ"},{"type":"end","text":"وصلت"}]
    },
    {
      "id": "fastest",
      "label": "أسرع مسار",
      "color": "blue",
      "cost_egp": 50,
      "cost_range_egp": null,
      "duration_min_range": {"min": 20, "max": 25},
      "transport_summary": "تاكسي",
      "icon_sequence": ["walk","car"],
      "steps": [{"type":"start","text":"ابدأ"},{"type":"end","text":"وصلت"}]
    },
    {
      "id": "comfort",
      "label": "أريح مسار",
      "color": "orange",
      "cost_egp": null,
      "cost_range_egp": {"min": 55, "max": 60},
      "duration_min_range": {"min": 30, "max": 35},
      "transport_summary": "ركوب خاص",
      "icon_sequence": ["walk","car"],
      "steps": [{"type":"start","text":"ابدأ"},{"type":"end","text":"وصلت"}]
    }
  ]
}'''


def test_validate_ok():
    out = validate_and_sanitize(VALID_SAMPLE)
    assert "routes" in out and len(out["routes"]) == 3


def test_validate_bad_json():
    with pytest.raises(ValidationError):
        validate_and_sanitize("not a json")


def test_validate_wrong_order():
    bad = VALID_SAMPLE.replace('"cheapest"', '"fastest-temp"', 1)
    with pytest.raises(ValidationError):
        validate_and_sanitize(bad)
