import email
import imaplib
import logging
import smtplib
import ssl
from email import policy
from email.message import EmailMessage
from email.utils import parseaddr
from pathlib import Path

import httpx

from uni_agent.mail_config import mail_settings
from . import identity
from .settings import bot_token, teacher
from .store import put_state, state

logging.getLogger("httpx").setLevel(logging.WARNING)
logging.getLogger("httpcore").setLevel(logging.WARNING)


def telegram(method, payload=None, files=None):
    try:
        response = httpx.post(f"https://api.telegram.org/bot{bot_token()}/{method}",
                              data=payload if files else None, json=payload if not files else None,
                              files=files, timeout=30)
        result = response.json()
        if response.is_error or not result.get("ok"):
            raise RuntimeError("Telegram отклонил запрос")
        return result["result"]
    except (httpx.HTTPError, ValueError, KeyError):
        raise RuntimeError("Ошибка соединения с Telegram") from None


def message(chat_id, text):
    telegram("sendMessage", {"chat_id": chat_id, "text": text})


def challenge_mail(to, token, kind, tg_id):
    settings = mail_settings()
    command = "CONFIRM" if kind == "CONFIRM" else "CONSENT"
    purpose = ("Подтвердите привязку вашего Telegram к списку студентов."
               if kind == "CONFIRM" else
               "Вы разрешаете публиковать ваши ФИО и баллы в зарегистрированных чатах вашей группы. "
               "Отозвать согласие можно командой /revoke в личном чате с ботом.")
    msg = EmailMessage()
    msg["From"], msg["To"], msg["Subject"] = settings.user, to, "Подтверждение бота баллов"
    msg.set_content(f"{purpose}\nTelegram ID запроса: {tg_id}. Сверьте его со своим ID командой /id в боте. "
                    "Если запрос чужой, не отвечайте.\nДля подтверждения ответьте на это письмо. Первой строкой укажите\n{command} {token}\n"
                    "Код действует 30 минут. Если вы не отправляли запрос, проигнорируйте письмо.")
    try:
        with smtplib.SMTP_SSL(settings.smtp_host, settings.smtp_port,
                              context=ssl.create_default_context(), timeout=20) as client:
            client.login(settings.user, settings.password)
            client.send_message(msg)
    except (OSError, smtplib.SMTPException):
        raise RuntimeError("Ошибка отправки письма") from None


def process_email(db, raw):
    msg = email.message_from_bytes(raw, policy=policy.default)
    sender = parseaddr(str(msg.get("From", "")))[1].lower()
    body = msg.get_body(preferencelist=("plain",)) if msg.is_multipart() else msg
    if body and body.get_content_type() == "text/plain":
        content = str(body.get_content())
        first = next((line.strip() for line in content.splitlines() if line.strip()), "")
        identity.confirm(db, sender, first)
    if sender != teacher():
        return
    for part in msg.iter_attachments():
        filename = Path(part.get_filename() or "").name
        if Path(filename).suffix.lower() not in {".xls", ".xlsx"}:
            continue
        data = part.get_payload(decode=True) or b""
        if 0 < len(data) <= 5_000_000:
            db.execute("INSERT INTO imports(filename,data) VALUES (?,?)", (filename, data))


def poll_mail(db):
    settings = mail_settings()
    try:
        with imaplib.IMAP4_SSL(settings.imap_host, settings.imap_port,
                               ssl_context=ssl.create_default_context(), timeout=20) as client:
            client.login(settings.user, settings.password)
            status, _ = client.select("INBOX", readonly=True)
            if status != "OK":
                raise RuntimeError("INBOX недоступен")
            validity = (client.response("UIDVALIDITY")[1][0] or b"").decode()
            last = int(state(db, "mail_uid", "0")) if state(db, "mail_validity") == validity else 0
            status, data = client.uid("search", None, "ALL")
            if status != "OK":
                raise RuntimeError("Ошибка поиска писем")
            for uid in sorted(int(x) for x in data[0].split() if int(x) > last):
                status, parts = client.uid("fetch", str(uid), "(BODY.PEEK[])")
                if status != "OK":
                    raise RuntimeError("Ошибка чтения письма")
                for part in parts:
                    if isinstance(part, tuple):
                        process_email(db, part[1])
                put_state(db, "mail_uid", uid)
            put_state(db, "mail_validity", validity)
    except (OSError, imaplib.IMAP4.error):
        raise RuntimeError("Ошибка подключения к почте") from None
