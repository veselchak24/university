import asyncio

from .client import connect


async def main() -> None:
    async with connect() as session:
        tools = await session.list_tools()
        for tool in tools.tools:
            print(f"{tool.name}: {tool.description}")


if __name__ == "__main__":
    asyncio.run(main())
