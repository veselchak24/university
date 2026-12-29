import os
import sqlite3
from contextlib import contextmanager
from pathlib import Path

from uni_agent.config import ROOT

SCHEMA = """
CREATE TABLE IF NOT EXISTS students(email TEXT PRIMARY KEY, name TEXT NOT NULL,
 group_name TEXT NOT NULL, points TEXT, consent INTEGER NOT NULL DEFAULT 0);
CREATE TABLE IF NOT EXISTS links(tg_id TEXT PRIMARY KEY, email TEXT UNIQUE NOT NULL REFERENCES students(email));
CREATE TABLE IF NOT EXISTS challenges(hash TEXT PRIMARY KEY, tg_id TEXT NOT NULL, email TEXT NOT NULL,
 kind TEXT NOT NULL, expires INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS groups(chat_id TEXT PRIMARY KEY, group_name TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS state(key TEXT PRIMARY KEY, value TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS imports(id INTEGER PRIMARY KEY, filename TEXT NOT NULL, data BLOB NOT NULL,
 status TEXT NOT NULL DEFAULT 'pending');
CREATE TABLE IF NOT EXISTS addresses(student_key TEXT PRIMARY KEY REFERENCES students(email), address TEXT UNIQUE NOT NULL);
CREATE TABLE IF NOT EXISTS claims(tg_id TEXT PRIMARY KEY, student_key TEXT NOT NULL REFERENCES students(email),
 address TEXT NOT NULL, verified_at INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS verify_requests(tg_id TEXT PRIMARY KEY, student_key TEXT NOT NULL REFERENCES students(email),
 expires INTEGER NOT NULL);
"""


@contextmanager
def database():
    path = Path(os.getenv("GRADES_DB", str(ROOT / ".grades" / "grades.sqlite3")))
    path.parent.mkdir(parents=True, exist_ok=True)
    db = sqlite3.connect(path, timeout=30)
    db.row_factory = sqlite3.Row
    db.execute("PRAGMA foreign_keys=ON")
    db.executescript(SCHEMA)
    # Миграция баз, созданных предыдущей версией.
    if "recipient" not in {r[1] for r in db.execute("PRAGMA table_info(challenges)")}:
        db.execute("ALTER TABLE challenges ADD COLUMN recipient TEXT")
    if "active" not in {r[1] for r in db.execute("PRAGMA table_info(students)")}:
        db.execute("ALTER TABLE students ADD COLUMN active INTEGER NOT NULL DEFAULT 1")
    db.execute("INSERT OR IGNORE INTO addresses SELECT email,email FROM students WHERE email LIKE '%@%'")
    db.commit()
    try:
        db.execute("BEGIN IMMEDIATE")
        yield db
        db.commit()
    except BaseException:
        db.rollback()
        raise
    finally:
        db.close()


def state(db, key, default=""):
    row = db.execute("SELECT value FROM state WHERE key=?", (key,)).fetchone()
    return row[0] if row else default


def put_state(db, key, value):
    db.execute("INSERT OR REPLACE INTO state VALUES (?,?)", (key, str(value)))
