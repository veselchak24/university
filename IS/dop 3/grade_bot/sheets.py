import hashlib
import io
import math
import re
import zipfile
from pathlib import Path

from openpyxl import load_workbook
import xlrd


def normalized(value):
    return " ".join(str(value or "").casefold().replace("ё", "е").split())


def named_grades(rows):
    if len(rows) < 3:
        raise ValueError("На листе Баллы нужны заголовки во второй строке и данные")
    headers = [normalized(value) for value in rows[1]]
    if headers.count("студент") != 1 or headers.count("итоговые баллы") != 1:
        raise ValueError("Во второй строке нужны столбцы Студент и Итоговые баллы")
    n, p = headers.index("студент"), headers.index("итоговые баллы")
    group = None
    result = []
    seen = set()
    for row in rows[2:]:
        raw_name = str(row[n] or "").strip() if n < len(row) else ""
        name = normalized(raw_name)
        if not name:
            continue
        if re.fullmatch(r"группа\s+\S+", name):
            group = raw_name
            continue
        if not group:
            raise ValueError("Перед студентами должна быть строка Группа N")
        key = (normalized(group), name)
        if key in seen:
            raise ValueError("Повторное имя в группе, уточните ФИО в Excel")
        seen.add(key)
        value = row[p] if p < len(row) else None
        result.append((raw_name, group, numeric_points(value)))
    if not result:
        raise ValueError("На листе Баллы нет строк студентов")
    return result


def numeric_points(points):
    try:
        numeric = float(points)
    except (ValueError, TypeError):
        raise ValueError("Итоговые баллы должны быть числом") from None
    if not math.isfinite(numeric):
        raise ValueError("Некорректные баллы")
    return str(points).strip()[:40]


def parse_grades(data, filename):
    suffix = Path(filename).suffix.lower()
    if len(data) > 5_000_000:
        raise ValueError("Файл слишком большой")
    if suffix == ".xlsx":
        with zipfile.ZipFile(io.BytesIO(data)) as archive:
            if sum(item.file_size for item in archive.infolist()) > 40_000_000:
                raise ValueError("Распакованная таблица слишком большая")
        book = load_workbook(io.BytesIO(data), read_only=True, data_only=True)
        try:
            if "Баллы" not in book.sheetnames:
                raise ValueError("В книге отсутствует вкладка Баллы")
            sheet = book["Баллы"]
            if (sheet.max_row or 0) > 10000 or (sheet.max_column or 0) > 100:
                raise ValueError("Некорректный размер таблицы")
            rows = list(sheet.values)
        finally:
            book.close()
    elif suffix == ".xls":
        book = xlrd.open_workbook(file_contents=data)
        if "Баллы" not in book.sheet_names():
            raise ValueError("В книге отсутствует вкладка Баллы")
        sheet = book.sheet_by_name("Баллы")
        if sheet.nrows > 10000 or sheet.ncols > 100:
            raise ValueError("Некорректный размер таблицы")
        rows = [sheet.row_values(i) for i in range(sheet.nrows)]
    else:
        raise ValueError("Нужен XLS или XLSX")
    if not rows or len(rows) > 10000:
        raise ValueError("Некорректный размер таблицы")
    return named_grades(rows)


def apply_grades(db, data, filename):
    return sync_students(db, parse_grades(data, filename))


def sync_students(db, rows):
    students = list(db.execute("SELECT email,name,group_name FROM students"))
    groups = {normalized(group) for _, group, _ in rows}
    retained = set()
    updates = []
    for name, group, points in rows:
        target = normalized(name)
        matches = [s for s in students if normalized(s["group_name"]) == normalized(group)
                   and (normalized(s["name"]) == target or
                        (len(target.split()) == 2 and " ".join(normalized(s["name"]).split()[:2]) == target))]
        if len(matches) > 1:
            raise ValueError("Неоднозначное ФИО в группе")
        key = matches[0]["email"] if matches else "excel:" + hashlib.sha256(
            (normalized(group) + "\0" + target).encode()).hexdigest()
        if key in retained:
            raise ValueError("Несколько строк соответствуют одному студенту")
        retained.add(key)
        updates.append((key, matches[0]["name"] if matches else name, group, points))
    for student in students:
        key = student["email"]
        if normalized(student["group_name"]) in groups and key not in retained:
            db.execute("UPDATE students SET active=0,consent=0 WHERE email=?", (key,))
            for table, column in (("links", "email"), ("challenges", "email"), ("claims", "student_key"),
                                  ("verify_requests", "student_key"), ("addresses", "student_key")):
                db.execute(f"DELETE FROM {table} WHERE {column}=?", (key,))
    db.executemany("""INSERT INTO students(email,name,group_name,points,active) VALUES (?,?,?,?,1)
                    ON CONFLICT(email) DO UPDATE SET points=excluded.points,active=1""", updates)
    return len(updates)
