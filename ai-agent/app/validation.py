import json
import re
from typing import Dict, Any, List
import logging

logger = logging.getLogger("app.validation")

ALLOWED_COLORS = {"green", "blue", "orange"}
ALLOWED_ICONS = {"walk", "bus", "microbus", "metro", "car"}


class ValidationError(Exception):
    pass


def sanitize_color(route_id: str, color: Any) -> str:
    if isinstance(color, str) and color in ALLOWED_COLORS:
        return color
    # safe defaults
    return {"cheapest": "green", "fastest": "blue", "comfort": "orange"}.get(route_id, "green")


def sanitize_icon_sequence(seq: List[Any]) -> List[str]:
    out: List[str] = []
    if not isinstance(seq, list):
        return ["walk"]
    for it in seq:
        if isinstance(it, str) and it in ALLOWED_ICONS:
            out.append(it)
    if not out:
        out = ["walk"]
    return out


def ensure_non_negative_number(v):
    if v is None:
        return v
    try:
        n = float(v)
    except Exception:
        raise ValidationError("numeric field invalid")
    if n < 0:
        raise ValidationError("numeric field negative")
    # if integer-like, return int
    if n.is_integer():
        return int(n)
    return n


def normalize_llm_text(raw_text: str) -> str:
    text = raw_text.strip()
    if text.startswith("```"):
        text = re.sub(r"^```(?:json)?\s*", "", text, flags=re.IGNORECASE)
        text = re.sub(r"\s*```$", "", text)

    first_curly = text.find("{")
    first_square = text.find("[")
    candidates = [idx for idx in [first_curly, first_square] if idx != -1]
    if candidates:
        start = min(candidates)
        end_curly = text.rfind("}")
        end_square = text.rfind("]")
        end = max(end_curly, end_square)
        if end > start:
            text = text[start : end + 1]
    return text.strip()


def _coerce_route_item(item: Dict[str, Any], route_id: str) -> Dict[str, Any]:
    label = item.get("label") or item.get("option_name") or route_id
    transport_summary = item.get("transport_summary") or item.get("summary") or label

    duration_value = item.get("duration_min_range")
    if isinstance(duration_value, dict) and "min" in duration_value and "max" in duration_value:
        duration_min_range = {"min": int(duration_value["min"]), "max": int(duration_value["max"])}
    elif item.get("duration_minutes") is not None:
        duration_minutes = int(float(item["duration_minutes"]))
        duration_min_range = {"min": duration_minutes, "max": duration_minutes}
    else:
        duration_min_range = {"min": 0, "max": 0}

    if item.get("cost_range_egp") is not None:
        cost_range = item.get("cost_range_egp")
        if isinstance(cost_range, dict) and "min" in cost_range and "max" in cost_range:
            cost_range_egp = {"min": ensure_non_negative_number(cost_range["min"]), "max": ensure_non_negative_number(cost_range["max"])}
        else:
            cost_range_egp = None
    else:
        cost_range_egp = None

    cost_egp = item.get("cost_egp")
    if cost_egp is None:
        cost_egp = item.get("price_egp")
    if cost_egp is not None:
        cost_egp = ensure_non_negative_number(cost_egp)

    steps = item.get("steps")
    if not isinstance(steps, list):
        steps = [
            {"type": "start", "text": label},
            {"type": "end", "text": label},
        ]

    route = {
        "id": route_id,
        "label": label,
        "color": item.get("color"),
        "cost_egp": cost_egp,
        "cost_range_egp": cost_range_egp,
        "cost_breakdown": item.get("cost_breakdown"),
        "duration_min_range": duration_min_range,
        "transport_summary": transport_summary,
        "icon_sequence": item.get("icon_sequence"),
        "steps": steps,
    }
    return route


def validate_and_sanitize(raw_text: str) -> Dict[str, Any]:
    """Parse LLM output JSON, validate structure, sanitize fields, and return dict.

    Raises ValidationError on unrecoverable issues.
    """
    logger.debug("Raw LLM output: %s", raw_text)
    try:
        data = json.loads(normalize_llm_text(raw_text))
    except Exception as e:
        logger.exception("Failed to parse LLM JSON")
        raise ValidationError("invalid_json") from e

    # A bare JSON array of routes is acceptable — wrap it before the dict check.
    if isinstance(data, list):
        if len(data) < 3:
            raise ValidationError("must_have_three_routes")
        data = {"routes": data[:3]}

    # top-level required fields: from, to, routes
    if not isinstance(data, dict):
        raise ValidationError("top_level_not_object")

    routes = data.get("routes")
    if not isinstance(routes, list) or len(routes) != 3:
        raise ValidationError("must_have_three_routes")

    expected_ids = ["cheapest", "fastest", "comfort"]
    sanitized_routes = []
    for idx, expected_id in enumerate(expected_ids):
        try:
            route = routes[idx]
        except Exception:
            raise ValidationError("missing_route")
        if not isinstance(route, dict):
            raise ValidationError("route_not_object")
        rid = route.get("id") or expected_id
        if rid != expected_id:
            raise ValidationError("route_ids_invalid_order")

        sanitized = _coerce_route_item(route, rid)
        sanitized["color"] = sanitize_color(rid, sanitized.get("color"))
        sanitized["icon_sequence"] = sanitize_icon_sequence(sanitized.get("icon_sequence"))

        if sanitized.get("cost_range_egp") is not None:
            cr = sanitized["cost_range_egp"]
            if not isinstance(cr, dict) or "min" not in cr or "max" not in cr:
                raise ValidationError("cost_range_invalid")
            cr["min"] = ensure_non_negative_number(cr["min"])
            cr["max"] = ensure_non_negative_number(cr["max"])

        if sanitized.get("cost_egp") is not None:
            sanitized["cost_egp"] = ensure_non_negative_number(sanitized["cost_egp"])

        d = sanitized.get("duration_min_range")
        if not isinstance(d, dict) or "min" not in d or "max" not in d:
            raise ValidationError("duration_range_invalid")
        d["min"] = int(d["min"])
        d["max"] = int(d["max"])

        steps = sanitized.get("steps")
        if not isinstance(steps, list):
            raise ValidationError("steps_invalid")
        for s in steps:
            if not isinstance(s, dict) or "text" not in s:
                raise ValidationError("step_missing_text")

        sanitized_routes.append(sanitized)

    data["routes"] = sanitized_routes
    return data
