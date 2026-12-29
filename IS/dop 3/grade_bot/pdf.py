import io
import os
import random
from pathlib import Path

from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas


def font_path():
    candidates = [os.getenv("GRADES_FONT", ""), "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
                  "C:/Windows/Fonts/arial.ttf"]
    for path in candidates:
        if path and Path(path).is_file():
            return path
    raise ValueError("Укажите GRADES_FONT с путём к шрифту с кириллицей")


def group_pdf(db, group):
    rows = list(db.execute("SELECT name,points,consent FROM students WHERE group_name=? AND active=1", (group,)))
    random.SystemRandom().shuffle(rows)
    pdfmetrics.registerFont(TTFont("GradesFont", font_path()))
    output = io.BytesIO()
    doc = canvas.Canvas(output, pagesize=(595, 842))
    y = 790
    doc.setFont("GradesFont", 14)
    doc.drawString(40, y, f"Баллы группы {group[:50]}")
    y -= 36
    doc.setFont("GradesFont", 11)
    for i, row in enumerate(rows, 1):
        if y < 45:
            doc.showPage()
            doc.setFont("GradesFont", 11)
            y = 790
        text = f"{row['name']} — {row['points'] or 'нет данных'}" if row["consent"] else f"Студент {i} — скрыто"
        doc.drawString(40, y, text[:85])
        y -= 21
    doc.save()
    return output.getvalue()
