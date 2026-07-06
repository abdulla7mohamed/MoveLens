import logging
from typing import Optional, Dict, Any

import httpx

from .config import settings
from .http_client import get_client

logger = logging.getLogger("app.ors")

ORS_GEOCODE = "https://api.openrouteservice.org/geocode/search"
ORS_DIRECTIONS = "https://api.openrouteservice.org/v2/directions/driving-car/geojson"


async def geocode(query: str) -> Optional[Dict[str, Any]]:
    params = {"api_key": settings.OPENROUTESERVICE_API_KEY, "text": query, "size": 1}
    try:
        resp = await get_client().get(ORS_GEOCODE, params=params, timeout=10.0)
    except httpx.HTTPError:
        logger.warning("ORS geocode request failed", exc_info=True)
        return None
    if resp.status_code != 200:
        return None
    data = resp.json()
    features = data.get("features") or []
    if not features:
        return None
    feature = features[0]
    # geometry contains coordinates [lon, lat]
    geom = feature.get("geometry") or {}
    coords = geom.get("coordinates") if geom else None
    if not coords:
        return None
    return {"lon": coords[0], "lat": coords[1], "raw": feature}


async def get_directions(from_coord: Dict[str, float], to_coord: Dict[str, float]) -> Optional[Dict[str, Any]]:
    body = {
        "coordinates": [[from_coord["lon"], from_coord["lat"]], [to_coord["lon"], to_coord["lat"]]]
    }
    headers = {"Authorization": settings.OPENROUTESERVICE_API_KEY, "Content-Type": "application/json"}
    try:
        resp = await get_client().post(ORS_DIRECTIONS, headers=headers, json=body, timeout=20.0)
    except httpx.HTTPError:
        logger.warning("ORS directions request failed", exc_info=True)
        return None
    if resp.status_code != 200:
        return None
    return resp.json()
