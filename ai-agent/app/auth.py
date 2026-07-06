import secrets

from fastapi import Header, HTTPException, status

from .config import settings


async def require_api_key(authorization: str = Header(None)):
    if not authorization or not authorization.startswith("Bearer "):
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail={"error": "Unauthorized"})
    token = authorization.split(" ", 1)[1]
    # Constant-time comparison to avoid leaking the key via timing.
    if not secrets.compare_digest(token, settings.CLIENT_API_KEY):
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail={"error": "Unauthorized"})
    return True
