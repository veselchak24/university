"""Согласование неизменённых ответов, ручной оценки и сохранённого ноутбука."""
import copy
import ast
import hashlib
import json
import re
from pathlib import Path

from results_utils import METHODS, validate_results


def fingerprint(data):
    payload = json.dumps(data, ensure_ascii=False, sort_keys=True, separators=(",", ":"))
    return hashlib.sha256(payload.encode("utf-8")).hexdigest()


def apply_assessment(raw, assessment):
    if assessment["raw_sha256"] != fingerprint(raw):
        raise ValueError("Оценки относятся к другому запуску. Оцените новые ответы вручную.")
    expected = {q["question_id"] for q in raw["questions"]}
    if set(assessment["scores"]) != expected:
        raise ValueError("Набор оценённых вопросов не совпадает с экспериментом.")
    final = copy.deepcopy(raw)
    for q in final["questions"]:
        scores = assessment["scores"][q["question_id"]]
        if set(scores) != set(METHODS):
            raise ValueError("Нужны оценки всех трёх методов.")
        for method in METHODS:
            score = scores[method]
            if set(score) != {"correctness_score", "explanation"}:
                raise ValueError("Ручная оценка может содержать только балл и обоснование.")
            q["results"][method].update(score)
    return final


def audit(directory):
    directory = Path(directory)
    load = lambda name: json.loads((directory / name).read_text(encoding="utf-8"))
    raw, final = load("experiment_raw.json"), load("results.json")
    assessment = load("manual_assessment.json")
    variant = load("variant_V2.json")
    docs = load("rag_corpus.json")
    ids = set()
    for doc in docs:
        words = doc["text"].split()
        for start in range(0, len(words), 80):
            ids.add(f"{doc['doc_id']}_{start:06d}")
            if start + 100 >= len(words):
                break
    validate_results(final, variant, ids)
    if apply_assessment(raw, assessment) != final:
        raise ValueError("results.json отличается от ответов запуска или ручной оценки.")
    nb = load("lab4.ipynb")
    snapshots = []
    counts = []
    raw_by_id = {q["question_id"]: q for q in raw["questions"]}
    demo_question = None
    demos = 0
    embedded_assessment = None
    for cell in nb["cells"]:
        if cell["cell_type"] != "code":
            continue
        if cell.get("execution_count") is None:
            raise ValueError("Есть невыполненная ячейка.")
        counts.append(cell["execution_count"])
        source = "".join(cell["source"])
        if "# MANUAL_ASSESSMENT" in source:
            for node in ast.parse(source).body:
                if isinstance(node, ast.Assign) and any(isinstance(t, ast.Name) and t.id == "assessment" for t in node.targets):
                    embedded_assessment = ast.literal_eval(node.value)
        for output in cell.get("outputs", []):
            if output["output_type"] == "error":
                raise ValueError("В ноутбуке сохранена ошибка выполнения.")
            text = "".join(output.get("text", []))
            for block in re.split(r"(?=Q\d{3} · |(?:dense|hybrid): doc_)", text):
                match = re.match(r"(Q\d{3}) · ", block)
                if match:
                    demo_question = match.group(1)
                match = re.match(r"(dense|hybrid): ([^\n]+)\n(.*)", block, re.S)
                if match:
                    method, retrieved, answer = match.groups()
                    method = {"dense": "dense_e5", "hybrid": "hybrid_rrf"}[method]
                    expected = raw_by_id[demo_question]["results"][method]
                    if retrieved.split(", ") != expected["retrieved_chunk_ids"] or answer.strip() != expected["answer"].strip():
                        raise ValueError(f"Демонстрация {demo_question}/{method} отличается от JSON.")
                    demos += 1
            data = output.get("data", {}).get("application/json")
            if isinstance(data, dict) and "variant_id" in data and "questions" in data:
                snapshots.append(data)
    if counts != list(range(1, len(counts) + 1)):
        raise ValueError("Ячейки должны быть выполнены по порядку в одном ядре.")
    if snapshots != [raw, final]:
        raise ValueError("Полные JSON-выводы ноутбука расходятся с файлами.")
    if demos != 6:
        raise ValueError("Ожидались шесть полных демонстрационных ответов.")
    if embedded_assessment != assessment:
        raise ValueError("Оценки и анализ в исходной ячейке отличаются от файла ручной оценки.")
    manifest = load("run_manifest.json")
    for name, digest in manifest["input_sha256"].items():
        if hashlib.sha256((directory / name).read_bytes()).hexdigest() != digest:
            raise ValueError(f"Изменён входной файл: {name}")
    if manifest["raw_sha256"] != fingerprint(raw):
        raise ValueError("Манифест относится к другому запуску.")
    print("OK: 30 ответов, ID чанков, оценки и полные выводы ноутбука совпадают.")


if __name__ == "__main__":
    audit(Path(__file__).parent)
