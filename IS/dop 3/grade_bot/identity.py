import hashlib
import secrets
import time


def digest(token):
    return hashlib.sha256(token.encode()).hexdigest()


def issue(db, tg_id, email, kind, recipient=None):
    token = secrets.token_urlsafe(32)
    db.execute("DELETE FROM challenges WHERE tg_id=? AND kind=?", (tg_id, kind))
    db.execute("INSERT INTO challenges(hash,tg_id,email,kind,expires,recipient) VALUES (?,?,?,?,?,?)",
               (digest(token), tg_id, email, kind, int(time.time()) + 1800, recipient or email))
    return token


def confirm(db, sender, line):
    from .settings import student_address
    if not student_address(sender):
        return False
    parts = line.strip().split()
    if len(parts) != 2 or parts[0] not in {"CONFIRM", "CONSENT"}:
        return False
    kind = parts[0]
    row = db.execute("SELECT * FROM challenges WHERE hash=? AND COALESCE(recipient,email)=? AND kind=? AND expires>=?",
                     (digest(parts[1]), sender.lower(), kind, int(time.time()))).fetchone()
    if not row:
        return False
    if kind == "CONFIRM":
        approved = db.execute("SELECT address FROM addresses WHERE student_key=?", (row["email"],)).fetchone()
        if not approved:
            db.execute("INSERT OR REPLACE INTO claims VALUES (?,?,?,?)",
                       (row["tg_id"], row["email"], sender.lower(), int(time.time())))
            db.execute("DELETE FROM challenges WHERE hash=?", (row["hash"],))
            return True
        if approved[0] != sender.lower():
            return False
        existing = db.execute("SELECT tg_id FROM links WHERE email=?", (row["email"],)).fetchone()
        current = db.execute("SELECT email FROM links WHERE tg_id=?", (row["tg_id"],)).fetchone()
        if (existing and existing[0] != row["tg_id"]) or (current and current[0] != row["email"]):
            return False
        db.execute("INSERT OR REPLACE INTO links VALUES (?,?)", (row["tg_id"], row["email"]))
    else:
        link = db.execute("SELECT 1 FROM links WHERE tg_id=? AND email=?", (row["tg_id"], row["email"])).fetchone()
        if not link:
            return False
        db.execute("UPDATE students SET consent=1 WHERE email=?", (row["email"],))
    db.execute("DELETE FROM challenges WHERE hash=?", (row["hash"],))
    return True


def approve_claim(db, tg_id):
    row = db.execute("""SELECT c.* FROM claims c JOIN students s ON s.email=c.student_key
                         WHERE c.tg_id=? AND s.active=1""", (tg_id,)).fetchone()
    if not row:
        raise ValueError("Заявка не найдена")
    from .settings import student_address
    if not student_address(row["address"]):
        raise ValueError("Нужен адрес sfedu.ru")
    if (db.execute("SELECT 1 FROM addresses WHERE student_key=? OR address=?", (row["student_key"], row["address"])).fetchone()
            or db.execute("SELECT 1 FROM links WHERE tg_id=? OR email=?", (tg_id, row["student_key"])).fetchone()):
        raise ValueError("Привязка уже существует")
    db.execute("INSERT INTO addresses VALUES (?,?)", (row["student_key"], row["address"]))
    db.execute("INSERT INTO links VALUES (?,?)", (tg_id, row["student_key"]))
    db.execute("DELETE FROM claims WHERE student_key=? OR address=? OR tg_id=?",
               (row["student_key"], row["address"], tg_id))


def revoke(db, tg_id):
    db.execute("UPDATE students SET consent=0 WHERE email=(SELECT email FROM links WHERE tg_id=?)", (tg_id,))
    db.execute("DELETE FROM challenges WHERE tg_id=? AND kind='CONSENT'", (tg_id,))
