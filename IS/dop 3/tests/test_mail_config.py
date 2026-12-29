import os
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from uni_agent.mail_config import mail_settings


class MailConfigTests(unittest.TestCase):
    def test_local_config(self):
        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "mail.toml"
            path.write_text('[mail]\nuser="test@example.org"\npassword="test-secret"\n'
                            'imap_host="imap.yandex.ru"\nimap_port=993\n'
                            'smtp_host="smtp.yandex.ru"\nsmtp_port=465\n', encoding="utf-8")
            with patch.dict(os.environ, {"MAIL_CONFIG_FILE": str(path)}):
                settings = mail_settings()
            self.assertEqual(settings.user, "test@example.org")
            self.assertEqual(settings.smtp_port, 465)
            self.assertNotIn("test-secret", repr(settings))
