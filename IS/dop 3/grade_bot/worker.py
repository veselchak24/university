import argparse
import asyncio
import sys

from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client

from uni_agent.config import ROOT


async def run(once, interval):
    params = StdioServerParameters(command=sys.executable, args=["-m", "grade_bot.server"], cwd=str(ROOT))
    async with stdio_client(params) as (read, write):
        async with ClientSession(read, write) as session:
            await session.initialize()
            while True:
                result = await session.call_tool("process_grades", {})
                if result.isError:
                    print("Обработка не завершена. Проверьте конфигурацию локально.", flush=True)
                    if once:
                        raise SystemExit(1)
                else:
                    print("Цикл завершён.", flush=True)
                if once:
                    return
                await asyncio.sleep(interval)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--once", action="store_true")
    parser.add_argument("--interval", type=int, default=30)
    args = parser.parse_args()
    if args.interval < 10:
        parser.error("Интервал должен быть не меньше 10 секунд")
    asyncio.run(run(args.once, args.interval))


if __name__ == "__main__":
    main()
