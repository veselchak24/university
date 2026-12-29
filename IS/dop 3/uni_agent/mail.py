import email
import imaplib
import smtplib
import ssl
from email import policy
from email.message import EmailMessage
from email.utils import parseaddr

from .config import check_send, values
from .mail_config import mail_settings


def read_inbox(limit: int = 5) -> list[dict]:
    if not 1 <= limit <= 20:
        raise ValueError("limit должен быть от 1 до 20")
    settings = mail_settings()
    try:
        with imaplib.IMAP4_SSL(settings.imap_host, settings.imap_port,
                               ssl_context=ssl.create_default_context(), timeout=20) as client:
            client.login(settings.user, settings.password)
            status, _ = client.select("INBOX", readonly=True)
            if status != "OK":
                raise ValueError("Не удалось открыть INBOX")
            status, data = client.uid("search", None, "ALL")
            if status != "OK":
                raise ValueError("Не удалось найти письма")
            result = []
            for uid in reversed(data[0].split()[-limit:]):
                status, parts = client.uid("fetch", uid, "(BODY.PEEK[])")
                if status != "OK":
                    continue
                for part in parts:
                    if isinstance(part, tuple):
                        msg = email.message_from_bytes(part[1], policy=policy.default)
                        body = msg.get_body(preferencelist=("plain",)) if msg.is_multipart() else msg
                        content = body.get_content() if body and body.get_content_type() == "text/plain" else ""
                        result.append({"uid": uid.decode(), "from": str(msg.get("From", "")),
                                       "subject": str(msg.get("Subject", "")), "body": str(content)[:4000]})
                        break
            return result
    except (OSError, imaplib.IMAP4.error):
        raise ValueError("Ошибка IMAP; проверьте настройки и доступ к почте") from None


def send(to: str, subject: str, body: str) -> dict:
    check_send()
    if "\n" in to + subject or "\r" in to + subject or parseaddr(to)[1] != to or "@" not in to:
        raise ValueError("Некорректный адрес или тема")
    if to.casefold() not in {v.casefold() for v in values("MAIL_ALLOWED_RECIPIENTS")}:
        raise ValueError("Получатель отсутствует в списке разрешённых")
    settings = mail_settings()
    message = EmailMessage()
    message["From"], message["To"], message["Subject"] = settings.user, to, subject
    message.set_content(body)
    try:
        with smtplib.SMTP_SSL(settings.smtp_host, settings.smtp_port,
                              context=ssl.create_default_context(), timeout=20) as client:
            client.login(settings.user, settings.password)
            client.send_message(message)
    except (OSError, smtplib.SMTPException):
        raise ValueError("Ошибка SMTP; проверьте настройки и доступ к почте") from None
    return {"sent": True}
