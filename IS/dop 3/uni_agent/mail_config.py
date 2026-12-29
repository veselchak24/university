import os
import tomllib
from dataclasses import dataclass
from pathlib import Path

from .config import ROOT


@dataclass(frozen=True, repr=False)
class MailSettings:
    user: str
    password: str
    imap_host: str
    imap_port: int
    smtp_host: str
    smtp_port: int


def mail_settings() -> MailSettings:
    path = Path(os.getenv("MAIL_CONFIG_FILE", str(ROOT / "mail.local.toml")))
    if not path.is_file():
        raise ValueError("Создайте локальный конфиг почты из mail.example.toml")
    try:
        with path.open("rb") as file:
            config = tomllib.load(file)["mail"]
        settings = MailSettings(user=config["user"], password=config["password"],
                                imap_host=config["imap_host"], imap_port=int(config["imap_port"]),
                                smtp_host=config["smtp_host"], smtp_port=int(config["smtp_port"]))
        if not settings.user or not settings.password:
            raise ValueError
        return settings
    except (KeyError, TypeError, ValueError, OSError):
        raise ValueError("Проверьте поля и пароль в локальном конфиге почты") from None
