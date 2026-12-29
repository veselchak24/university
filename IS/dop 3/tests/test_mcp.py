import os
import unittest
from unittest.mock import patch

from uni_agent.client import call, connect


class ProtocolTests(unittest.IsolatedAsyncioTestCase):
    async def test_stdio_tools_and_rejected_send(self):
        with patch.dict(os.environ, {"ALLOW_SEND": "false"}):
            async with connect() as session:
                names = {tool.name for tool in (await session.list_tools()).tools}
                self.assertEqual(names, {"telegram_get_updates", "telegram_send_message",
                                         "mail_read_inbox", "mail_send"})
                with self.assertRaises(RuntimeError):
                    await call(session, "telegram_send_message", {"chat_id": "123", "text": "test"})


if __name__ == "__main__":
    unittest.main()
