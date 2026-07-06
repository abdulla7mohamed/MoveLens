"""Shared httpx.AsyncClient with connection pooling.

A single client is created on app startup and reused for all outbound calls
(OpenRouteService + Gemini) so we get keep-alive and pooled connections
instead of building/tearing down a client on every request.
"""
import httpx

_client: httpx.AsyncClient | None = None


async def startup() -> None:
    global _client
    if _client is None:
        _client = httpx.AsyncClient(timeout=30.0)


async def shutdown() -> None:
    global _client
    if _client is not None:
        await _client.aclose()
        _client = None


def get_client() -> httpx.AsyncClient:
    if _client is None:
        raise RuntimeError("HTTP client not initialized; app startup did not run")
    return _client
