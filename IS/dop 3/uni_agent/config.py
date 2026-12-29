import os
from pathlib import Path

from dotenv import load_dotenv

ROOT = Path(__file__).resolve().parent.parent
load_dotenv(ROOT / ".env", override=False)


def required(name: str) -> str:
    value = os.getenv(name, "").strip()
    if not value:
        raise ValueError(f"Не задано {name}")
    return value


def values(name: str) -> set[str]:
    return {item.strip() for item in os.getenv(name, "").split(",") if item.strip()}


def check_send() -> None:
    if os.getenv("ALLOW_SEND", "false").lower() != "true":
        raise ValueError("Отправка отключена. Для разрешения задайте ALLOW_SEND=true")
