from pydantic_settings import BaseSettings, SettingsConfigDict
from typing import Optional


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_file=".env", extra="ignore")

    GEMINI_API_KEY: str
    GEMINI_API_URL: Optional[str] = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent"
    # No longer used (routing is model-only); kept optional for backward compatibility.
    OPENROUTESERVICE_API_KEY: Optional[str] = None
    CLIENT_API_KEY: str
    ALLOWED_ORIGINS: Optional[str] = "http://localhost:3000,http://127.0.0.1:3000"
    RATE_LIMIT: str = "30/minute"


settings = Settings()
