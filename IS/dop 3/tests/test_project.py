import os
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from uni_agent import mail, telegram
from uni_agent.pipeline import load_offset, save_offset
from uni_agent.report import clips_priority, model_summary, render


class CommunicationsTests(unittest.TestCase):
    def test_telegram_filters_and_offset(self):
        raw = [{"update_id": 10, "message": {"chat": {"id": 123}, "text": "Привет"}},
               {"update_id": 11, "message": {"chat": {"id": 456}, "text": "Чужое"}},
               {"update_id": 12, "message": {"chat": {"id": 123}}}]
        with patch.dict(os.environ, {"TELEGRAM_ALLOWED_CHAT_IDS": "123"}), patch.object(telegram, "_call", return_value=raw):
            result = telegram.updates()
        self.assertEqual(result["next_offset"], 13)
        self.assertEqual(len(result["messages"]), 1)

    def test_sending_requires_permission_and_recipient(self):
        with patch.dict(os.environ, {"ALLOW_SEND": "false"}):
            with self.assertRaises(ValueError):
                telegram.send("123", "test")
            with self.assertRaises(ValueError):
                mail.send("a@example.org", "test", "body")
        with patch.dict(os.environ, {"ALLOW_SEND": "true", "TELEGRAM_ALLOWED_CHAT_IDS": "123",
                                     "MAIL_ALLOWED_RECIPIENTS": "a@example.org"}):
            with self.assertRaises(ValueError):
                telegram.send("456", "test")
            with self.assertRaises(ValueError):
                mail.send("b@example.org", "test", "body")
            with self.assertRaises(ValueError):
                mail.send("a@example.org", "x\nBcc: other", "body")

    def test_report_and_state(self):
        self.assertIn("test", render("test", use_model=False))
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "state.json"
            self.assertEqual(load_offset(path), 0)
            save_offset(path, 42)
            self.assertEqual(load_offset(path), 42)

    def test_model_response(self):
        with patch.dict(os.environ, {"OLLAMA_MODEL": "test"}), patch("uni_agent.report.httpx.post") as post:
            post.return_value.json.return_value = {"message": {"content": "Готово"}}
            self.assertEqual(model_summary("текст"), "Готово")
            self.assertEqual(post.call_args.kwargs["json"]["model"], "test")

    def test_clips_rules(self):
        try:
            import clips  # noqa: F401
        except ImportError:
            self.skipTest("Установите requirements-clips.txt")
        self.assertEqual(clips_priority("Срочно проверить"), "high")
        self.assertEqual(clips_priority("Обычный отчёт"), "normal")


if __name__ == "__main__":
    unittest.main()
