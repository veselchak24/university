import json
import sys
from contextlib import asynccontextmanager

from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client

from .config import ROOT


@asynccontextmanager
async def connect():
    # Тот же интерпретатор .venv, которым запущен клиент.
    params = StdioServerParameters(command=sys.executable, args=["-m", "uni_agent.server"],
                                   cwd=str(ROOT))
    async with stdio_client(params) as (read, write):
        async with ClientSession(read, write) as session:
            await session.initialize()
            yield session


async def call(session: ClientSession, name: str, arguments: dict) -> dict:
    result = await session.call_tool(name, arguments)
    if result.isError:
        raise RuntimeError(f"Ошибка MCP {name}: " + "; ".join(
            item.text for item in result.content if item.type == "text"))
    if result.structuredContent is not None:
        return result.structuredContent
    for item in result.content:
        if item.type == "text":
            return json.loads(item.text)
    raise RuntimeError(f"Пустой ответ MCP {name}")
