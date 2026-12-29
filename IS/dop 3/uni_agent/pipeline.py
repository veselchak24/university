import argparse
import asyncio
import json
from pathlib import Path

from .client import call, connect
from .config import ROOT, check_send
from .report import render

SAMPLE = "Срочно: сборка завершилась ошибкой. Проверить журнал до 16:00."
STATE = ROOT / ".state" / "telegram.json"


def load_offset(path: Path) -> int:
    if not path.exists():
        return 0
    value = json.loads(path.read_text(encoding="utf-8"))["offset"]
    if type(value) is not int or value < 0:
        raise ValueError("Некорректный offset в файле состояния")
    return value


def save_offset(path: Path, offset: int) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    temporary = path.with_suffix(".tmp")
    temporary.write_text(json.dumps({"offset": offset}), encoding="utf-8")
    temporary.replace(path)


async def live(deliver: bool, use_clips: bool) -> None:
    if deliver:
        check_send()
    offset = load_offset(STATE)
    async with connect() as session:
        batch = await call(session, "telegram_get_updates", {"offset": offset})
        for message in batch["messages"]:
            report = render(message["text"], use_model=True, use_clips=use_clips)
            if deliver:
                await call(session, "telegram_send_message", {"chat_id": message["chat_id"], "text": report})
                save_offset(STATE, message["update_id"] + 1)
                print(f"Отчёт отправлен в чат {message['chat_id']}")
            else:
                print(report)
        if deliver:
            save_offset(STATE, batch["next_offset"])


def main() -> None:
    parser = argparse.ArgumentParser(description="Отчёты по сообщениям Telegram")
    sub = parser.add_subparsers(dest="mode", required=True)
    demo = sub.add_parser("demo", help="Показать эволюцию на учебном сообщении")
    demo.add_argument("--model", action="store_true", help="Использовать настоящую модель Ollama")
    demo.add_argument("--clips", action="store_true", help="Добавить этап CLIPS")
    run = sub.add_parser("live", help="Однократно обработать сообщения через MCP и Ollama")
    run.add_argument("--deliver", action="store_true", help="Отправить отчёты и сохранить offset")
    run.add_argument("--clips", action="store_true")
    args = parser.parse_args()
    if args.mode == "demo":
        print("V1, исходный отчёт\n" + render(SAMPLE, use_model=False))
        if args.model:
            print("\nV2, отчёт модели\n" + render(SAMPLE, use_model=True))
        else:
            print("\nV2 требует --model и настроенную Ollama.")
        if args.clips:
            print("\nV3, правила CLIPS" + (" и модель" if args.model else " без модели") + "\n" +
                  render(SAMPLE, use_model=args.model, use_clips=True))
    else:
        asyncio.run(live(args.deliver, args.clips))


if __name__ == "__main__":
    main()
