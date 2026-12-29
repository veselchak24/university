import argparse
from pathlib import Path

from .identity import approve_claim
from .sheets import apply_grades
from .store import database


def main():
    parser = argparse.ArgumentParser(description="Локальное администрирование баллов")
    sub = parser.add_subparsers(dest="command", required=True)
    sub.add_parser("grades").add_argument("file")
    sub.add_parser("claims")
    sub.add_parser("approve-link").add_argument("tg_id")
    sub.add_parser("students")
    group = sub.add_parser("bind")
    group.add_argument("chat_id")
    group.add_argument("group")
    sub.add_parser("pending")
    sub.add_parser("approve").add_argument("id", type=int)
    export = sub.add_parser("export")
    export.add_argument("id", type=int)
    export.add_argument("file")
    sub.add_parser("reset-link").add_argument("email")
    sub.add_parser("remove-student").add_argument("email")
    sub.add_parser("reject").add_argument("id", type=int)
    args = parser.parse_args()
    with database() as db:
        if args.command == "grades":
            path = Path(args.file)
            print("Обновлено:", apply_grades(db, path.read_bytes(), path.name))
        elif args.command == "claims":
            for row in db.execute("""SELECT c.tg_id,s.name,s.group_name,c.address FROM claims c
                                     JOIN students s ON s.email=c.student_key WHERE s.active=1"""):
                print(*row, sep=" | ")
        elif args.command == "approve-link":
            approve_claim(db, args.tg_id)
            print("Привязка одобрена")
        elif args.command == "students":
            for row in db.execute("SELECT email,name,group_name FROM students WHERE active=1"):
                print(*row, sep=" | ")
        elif args.command == "bind":
            if not db.execute("SELECT 1 FROM students WHERE group_name=?", (args.group,)).fetchone():
                raise ValueError("Группа отсутствует в списке")
            db.execute("INSERT OR REPLACE INTO groups VALUES (?,?)", (args.chat_id, args.group))
        elif args.command == "pending":
            for row in db.execute("SELECT id,filename FROM imports WHERE status='pending'"):
                print(row[0], row[1])
        elif args.command in {"approve", "export"}:
            row = db.execute("SELECT * FROM imports WHERE id=? AND status='pending'", (args.id,)).fetchone()
            if not row:
                raise ValueError("Импорт не найден")
            if args.command == "export":
                with Path(args.file).open("xb") as file:
                    file.write(row["data"])
            else:
                print("Обновлено:", apply_grades(db, row["data"], row["filename"]))
                db.execute("UPDATE imports SET status='approved',data=X'' WHERE id=?", (args.id,))
        elif args.command == "reject":
            db.execute("UPDATE imports SET status='rejected',data=X'' WHERE id=? AND status='pending'", (args.id,))
        elif args.command in {"reset-link", "remove-student"}:
            value = args.email.lower()
            row = db.execute("SELECT student_key FROM addresses WHERE address=?", (value,)).fetchone()
            email = row[0] if row else value
            db.execute("UPDATE students SET consent=0 WHERE email=?", (email,))
            db.execute("DELETE FROM challenges WHERE email=?", (email,))
            db.execute("DELETE FROM claims WHERE student_key=?", (email,))
            db.execute("DELETE FROM verify_requests WHERE student_key=?", (email,))
            db.execute("DELETE FROM links WHERE email=?", (email,))
            db.execute("DELETE FROM addresses WHERE student_key=?", (email,))
            if args.command == "remove-student":
                db.execute("DELETE FROM students WHERE email=?", (email,))


if __name__ == "__main__":
    main()
