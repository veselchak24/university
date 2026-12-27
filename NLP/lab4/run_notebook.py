"""Один запуск ядра: генерация, пауза для ручной оценки, итоговый экспорт."""
import os
import time
from pathlib import Path

import nbformat
from nbclient import NotebookClient

directory = Path(__file__).resolve().parent
os.chdir(directory)
notebook = nbformat.read("lab4.ipynb", as_version=4)
for cell in notebook.cells:
    if cell.cell_type == "code":
        cell.outputs = []
        cell.execution_count = None
client = NotebookClient(notebook, timeout=3600, kernel_name="lab4", resources={"metadata": {"path": str(directory)}})
with client.setup_kernel():
    count = 0
    for i, cell in enumerate(notebook.cells):
        if cell.cell_type != "code":
            continue
        if "# MANUAL_ASSESSMENT" in cell.source:
            print("Генерация завершена. Ожидание manual_assessment.json для этого запуска.", flush=True)
            from experiment_audit import fingerprint
            import json
            raw = json.loads(Path("experiment_raw.json").read_text(encoding="utf-8"))
            while True:
                try:
                    assessment = json.loads(Path("manual_assessment.json").read_text(encoding="utf-8"))
                    if assessment["raw_sha256"] == fingerprint(raw):
                        break
                except (FileNotFoundError, KeyError, json.JSONDecodeError):
                    pass
                time.sleep(2)
            import pprint
            # В сдаваемом ноутбуке оценки явные, без зависимости от нового файла.
            start = cell.source.index("assessment = ")
            end = cell.source.index("\nexperiment_results = apply_assessment", start)
            cell.source = cell.source[:start] + "assessment = " + pprint.pformat(assessment, width=110, sort_dicts=False) + cell.source[end:]
        count += 1
        print(f"Ячейка {i}, выполнение {count}", flush=True)
        try:
            client.execute_cell(cell, i, execution_count=count)
        finally:
            nbformat.write(notebook, "lab4.ipynb")
from experiment_audit import audit
audit(directory)
