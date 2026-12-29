from mcp.server.fastmcp import FastMCP

from .bot import tick
from .store import database

mcp = FastMCP("private-grades")


@mcp.tool()
def process_grades() -> dict:
    """Обработать почту и обновления бота. Возвращает только счётчики без персональных данных."""
    try:
        with database() as db:
            return tick(db)
    except Exception:
        # Ошибки библиотек могут содержать адреса, токены и содержимое писем.
        raise RuntimeError("Обработка не завершена. Проверьте конфигурацию и доступность сервисов локально.") from None


if __name__ == "__main__":
    mcp.run(transport="stdio")
