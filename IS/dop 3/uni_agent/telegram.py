import os

import httpx

from .config import check_send, required, values


def _call(method: str, payload: dict) -> object:
    token = required("TELEGRAM_BOT_TOKEN")
    try:
        response = httpx.post(
            f"https://api.telegram.org/bot{token}/{method}", json=payload, timeout=20
        )
        data = response.json()
        if response.is_error or not data.get("ok"):
            raise ValueError("Telegram отклонил запрос; проверьте настройки и права бота")
        return data["result"]
    except (httpx.HTTPError, KeyError, TypeError) as exc:
        # URL содержит токен, поэтому не передаём текст сетевой ошибки клиенту.
        raise ValueError("Не удалось выполнить запрос к Telegram") from None


def updates(offset: int = 0, limit: int = 20) -> dict:
    if offset < 0 or not 1 <= limit <= 100:
        raise ValueError("offset должен быть >= 0, limit от 1 до 100")
    allowed = values("TELEGRAM_ALLOWED_CHAT_IDS")
    if not allowed:
        raise ValueError("Задайте TELEGRAM_ALLOWED_CHAT_IDS")
    raw = _call("getUpdates", {"offset": offset, "limit": limit, "timeout": 0,
                               "allowed_updates": ["message"]})
    messages = []
    next_offset = offset
    for update in raw:
        next_offset = max(next_offset, update["update_id"] + 1)
        message = update.get("message", {})
        chat_id = str(message.get("chat", {}).get("id", ""))
        if chat_id in allowed and isinstance(message.get("text"), str):
            messages.append({"update_id": update["update_id"], "chat_id": chat_id,
                             "text": message["text"]})
    return {"messages": messages, "next_offset": next_offset}


def send(chat_id: str, text: str) -> dict:
    check_send()
    if chat_id not in values("TELEGRAM_ALLOWED_CHAT_IDS"):
        raise ValueError("chat_id отсутствует в списке разрешённых")
    if not text.strip() or len(text) > 4096:
        raise ValueError("Текст должен содержать от 1 до 4096 символов")
    result = _call("sendMessage", {"chat_id": chat_id, "text": text})
    return {"message_id": result["message_id"]}
