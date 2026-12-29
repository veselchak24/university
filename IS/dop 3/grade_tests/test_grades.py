import io
import os
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from openpyxl import Workbook

from grade_bot import identity
from grade_bot.bot import handle, private
from grade_bot.pdf import group_pdf
from grade_bot.settings import student_address
from grade_bot.sheets import apply_grades
from grade_bot.store import database


def workbook(rows):
    book = Workbook()
    book.active.title = "Другой лист"
    sheet = book.create_sheet("Баллы")
    sheet.append(["Служебная строка"])
    sheet.append(["Студент", "Баллы за задание 1", "Итоговые баллы"])
    for row in rows:
        sheet.append(row)
    stream = io.BytesIO()
    book.save(stream)
    return stream.getvalue()


class GradesTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        env = patch.dict(os.environ, {"GRADES_DB": str(Path(self.tmp.name) / "db.sqlite")})
        env.start()
        self.addCleanup(env.stop)
        self.data = workbook([["Группа 1"], ["Иванов Иван", 5, 82], ["Петров Пётр", 3, 70]])
        with database() as db:
            self.assertEqual(apply_grades(db, self.data, "grades.xlsx"), 2)

    def test_domain(self):
        self.assertTrue(student_address("student@sfedu.ru"))
        for address in ("student@sfedu.ru.evil.org", "student@evil-sfedu.ru",
                        "student@sub.sfedu.ru", "student@gmail.com", "x@sfedu.ru@evil.org"):
            self.assertFalse(student_address(address))

    def test_claim_requires_approval_and_consent(self):
        with database() as db:
            key = db.execute("SELECT email FROM students WHERE name='Иванов Иван'").fetchone()[0]
            token = identity.issue(db, "123", key, "CONFIRM", "i@sfedu.ru")
            self.assertFalse(identity.confirm(db, "p@sfedu.ru", "CONFIRM " + token))
            self.assertTrue(identity.confirm(db, "i@sfedu.ru", "CONFIRM " + token))
            self.assertIsNone(db.execute("SELECT 1 FROM links").fetchone())
            identity.approve_claim(db, "123")
            token = identity.issue(db, "123", key, "CONSENT", "i@sfedu.ru")
            self.assertTrue(identity.confirm(db, "i@sfedu.ru", "CONSENT " + token))
            identity.revoke(db, "123")
            self.assertEqual(db.execute("SELECT consent FROM students WHERE email=?", (key,)).fetchone()[0], 0)
            update = {"message": {"chat": {"id": 123, "type": "private"}, "from": {"id": 123}, "text": "/scores"}}
            with patch("grade_bot.bot.message") as send:
                handle(db, update)
                send.assert_called_once_with("123", "Ваши баллы: 82")

    def test_import_and_pdf(self):
        with database() as db:
            self.assertTrue(group_pdf(db, "Группа 1").startswith(b"%PDF-"))
            with patch("grade_bot.pdf.canvas.Canvas") as canvas:
                group_pdf(db, "Группа 1")
                text = str(canvas.return_value.drawString.call_args_list)
                self.assertNotIn("Иванов", text)
                self.assertNotIn("82", text)
            db.execute("UPDATE students SET consent=1 WHERE name='Иванов Иван'")
            with patch("grade_bot.pdf.canvas.Canvas") as canvas:
                group_pdf(db, "Группа 1")
                text = str(canvas.return_value.drawString.call_args_list)
                self.assertIn("Иванов", text)
                self.assertNotIn("Петров", text)

    def test_refresh_and_duplicates(self):
        with database() as db:
            data = workbook([["Группа 1"], ["Иванов Иван", 1, 90]])
            self.assertEqual(apply_grades(db, data, "grades.xlsx"), 1)
            self.assertEqual(db.execute("SELECT active FROM students WHERE name='Петров Пётр'").fetchone()[0], 0)
            duplicate = workbook([["Группа 1"], ["Иванов Иван", 1, 90], ["Иванов Иван", 1, 91]])
            with self.assertRaises(ValueError):
                apply_grades(db, duplicate, "grades.xlsx")

    def test_verify_requires_sfedu_and_teacher_approval(self):
        with database() as db, patch("grade_bot.bot.message"), patch("grade_bot.bot.challenge_mail") as mail:
            private(db, "123", "/verify Иванов Иван")
            private(db, "123", "/email user@sfedu.ru.evil.org")
            mail.assert_not_called()
            private(db, "123", "/email user@sfedu.ru")
            recipient, token, kind, tg_id = mail.call_args.args
            self.assertEqual((recipient, kind, tg_id), ("user@sfedu.ru", "CONFIRM", "123"))
            self.assertTrue(identity.confirm(db, recipient, "CONFIRM " + token))
            self.assertIsNone(db.execute("SELECT 1 FROM links").fetchone())
            identity.approve_claim(db, "123")
            self.assertIsNotNone(db.execute("SELECT 1 FROM links WHERE tg_id='123'").fetchone())


if __name__ == "__main__":
    unittest.main()
