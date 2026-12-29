import os

from uni_agent.config import required


def student_address(email):
    if email.count("@") != 1 or any(c.isspace() for c in email):
        return False
    local, domain = email.rsplit("@", 1)
    # Только точный домен университета, без поддоменов и похожих окончаний.
    return bool(local and domain.lower() == "sfedu.ru" and all(c.isalnum() or c in ".-_+" for c in local))


def teacher():
    return required("GRADES_TEACHER_EMAIL").lower()


def bot_token():
    return required("GRADES_TELEGRAM_TOKEN")
