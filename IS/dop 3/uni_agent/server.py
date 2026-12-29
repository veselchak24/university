from mcp.server.fastmcp import FastMCP

from . import mail, telegram

mcp = FastMCP("university-communications")


@mcp.tool()
def telegram_get_updates(offset: int = 0, limit: int = 20) -> dict:
    """Получить текстовые сообщения разрешённых чатов. offset подтверждает более старые обновления."""
    return telegram.updates(offset, limit)


@mcp.tool()
def telegram_send_message(chat_id: str, text: str) -> dict:
    """Отправить сообщение в разрешённый чат при включённом ALLOW_SEND."""
    return telegram.send(chat_id, text)


@mcp.tool()
def mail_read_inbox(limit: int = 5) -> list[dict]:
    """Прочитать последние письма INBOX через IMAP без изменения флага прочтения."""
    return mail.read_inbox(limit)


@mcp.tool()
def mail_send(to: str, subject: str, body: str) -> dict:
    """Отправить письмо через SMTP SSL разрешённому получателю при ALLOW_SEND."""
    return mail.send(to, subject, body)


if __name__ == "__main__":
    mcp.run(transport="stdio")
