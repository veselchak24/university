import os
import time

from . import identity
from .pdf import group_pdf
from .settings import student_address
from .store import put_state, state
from .transport import challenge_mail, message, poll_mail, telegram


def normalize(text):
    return " ".join(text.casefold().replace("ё", "е").split())


def private(db, user, text):
    command, _, argument = text.strip().partition(" ")
    command = command.lower()
    link = db.execute("""SELECT s.* FROM students s JOIN links l ON s.email=l.email
                         WHERE l.tg_id=? AND s.active=1""", (user,)).fetchone()
    if command == "/id":
        message(user, f"Ваш Telegram ID: {user}. Сверьте его с письмом подтверждения.")
    elif command == "/verify":
        if link:
            message(user, "Аккаунт уже подтверждён.")
            return
        parts = [part.strip() for part in argument.split("|", 1)]
        group, name = (parts[0], parts[1]) if len(parts) == 2 else (None, parts[0])
        matches = [s for s in db.execute("SELECT email,name,group_name FROM students WHERE active=1")
                   if normalize(s["name"]) == normalize(name) and
                   (group is None or normalize(s["group_name"]) == normalize(group))]
        if len(matches) != 1:
            message(user, "Проверьте ФИО. При совпадении укажите /verify Группа 1 | ФИО.")
            return
        key = matches[0]["email"]
        if db.execute("SELECT 1 FROM links WHERE email=?", (key,)).fetchone():
            message(user, "Привязка недоступна. Обратитесь к преподавателю.")
            return
        db.execute("INSERT OR REPLACE INTO verify_requests VALUES (?,?,?)", (user, key, int(time.time()) + 1800))
        message(user, "Укажите университетскую почту командой /email имя@sfedu.ru.")
    elif command == "/email" and not link:
        recipient = argument.strip().lower()
        request = db.execute("SELECT student_key FROM verify_requests WHERE tg_id=? AND expires>=?",
                             (user, int(time.time()))).fetchone()
        if not request or not student_address(recipient):
            message(user, "Сначала /verify ФИО, затем /email имя@sfedu.ru. Нужен точный домен sfedu.ru.")
            return
        approved = db.execute("SELECT address FROM addresses WHERE student_key=?", (request[0],)).fetchone()
        if approved and approved[0] != recipient:
            message(user, "Адрес не совпадает с подтверждённым. Обратитесь к преподавателю.")
            return
        send_challenge(db, user, request[0], "CONFIRM", recipient)
    elif command == "/consent" and link:
        recipient = db.execute("SELECT address FROM addresses WHERE student_key=?", (link["email"],)).fetchone()[0]
        send_challenge(db, user, link["email"], "CONSENT", recipient)
    elif command == "/revoke" and link:
        identity.revoke(db, user)
        message(user, "Согласие отозвано. Ранее отправленные PDF могут оставаться в чате.")
    elif command == "/scores" and link:
        message(user, "Ваши баллы: " + (link["points"] or "пока отсутствуют"))
    else:
        message(user, "Для проверки: /verify ФИО, затем /email имя@sfedu.ru. После подтверждения: "
                      "/scores — свои баллы, /consent — согласие на публикацию, /revoke — отзыв.")


def send_challenge(db, user, student_key, kind, recipient):
    key = f"challenge:{recipient}"
    if int(time.time()) - int(state(db, key, "0")) < 60:
        message(user, "Повторите запрос через минуту.")
        return
    token = identity.issue(db, user, student_key, kind, recipient)
    challenge_mail(recipient, token, kind, user)
    put_state(db, key, int(time.time()))
    message(user, "Письмо отправлено. Ответьте по инструкции. Первую привязку проверит преподаватель. "
                  "После одобрения доступны /scores и /consent.")


def handle(db, update):
    msg = update.get("message", {})
    chat, sender = msg.get("chat", {}), msg.get("from", {})
    text = msg.get("text", "")
    if not isinstance(text, str) or not sender.get("id") or sender.get("is_bot"):
        return
    user, chat_id = str(sender["id"]), str(chat.get("id", ""))
    if chat.get("type") == "private" and user == chat_id:
        private(db, user, text)
    elif chat.get("type") in {"group", "supergroup"}:
        command = text.split(maxsplit=1)[0].lower() if text.strip() else ""
        username = os.getenv("GRADES_BOT_USERNAME", "").lstrip("@").lower()
        if command not in {"/all", f"/all@{username}" if username else "/all"}:
            return
        row = db.execute("SELECT group_name FROM groups WHERE chat_id=?", (chat_id,)).fetchone()
        if row:
            pdf = group_pdf(db, row[0])
            telegram("sendDocument", {"chat_id": chat_id}, {"document": ("grades.pdf", pdf, "application/pdf")})


def tick(db):
    poll_mail(db)
    offset = int(state(db, "telegram_offset", "0"))
    updates = telegram("getUpdates", {"offset": offset, "timeout": 0, "limit": 50,
                                       "allowed_updates": ["message"]})
    for update in updates:
        handle(db, update)
        put_state(db, "telegram_offset", update["update_id"] + 1)
    return {"processed": len(updates), "pending_imports": db.execute(
        "SELECT count(*) FROM imports WHERE status='pending'").fetchone()[0]}
