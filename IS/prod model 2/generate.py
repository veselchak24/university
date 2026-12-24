"""Regenerate knowledge.clp from the original TSV knowledge base."""
import csv
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent


def rows(name):
    with (ROOT / "data" / name).open(encoding="utf-8", newline="") as stream:
        yield from (row for row in csv.reader(stream, delimiter="\t")
                    if row and not row[0].startswith("#"))


def quoted(text):
    return json.dumps(text, ensure_ascii=False)


def main():
    facts = list(rows("facts.tsv"))
    rules = list(rows("rules.tsv"))
    ids = {row[0] for row in facts}
    assert len(ids) == len(facts)
    assert len({row[0] for row in rules}) == len(rules)
    output = ["; Generated from data/*.tsv. Edit the TSV files and run generate.py.",
              "(deffacts knowledge-catalog"]
    for ident, description, observation, cf in facts:
        output.append(f"  (fact-info (id {ident}) (text {quoted(description)}) "
                      f"(observation {observation.upper()}) (default-cf {float(cf)}))")
    output.append(")")
    for index, (ident, raw_premises, conclusion, cf, explanation) in enumerate(rules):
        premises = raw_premises.split(",")
        assert conclusion in ids and all(p in ids for p in premises)
        assert 0 <= float(cf) <= 1
        output.extend(["", f"; {ident}: {explanation}",
                       f"(defrule {ident}",
                       f"  (declare (salience {len(rules) - index}))"])
        for i, premise in enumerate(premises, 1):
            output.append(f"  (belief (id {premise}) (cf ?c{i}) (depth ?d{i}))")
        output.append(f"  (not (fired (id {ident})))")
        c = " ".join(f"?c{i}" for i in range(1, len(premises) + 1))
        d = " ".join(f"?d{i}" for i in range(1, len(premises) + 1))
        names = " ".join(premises)
        output.append(f"  => (derive {ident} {conclusion} {float(cf)} "
                      f"(min {c}) (max {d}) {names}))")
    (ROOT / "knowledge.clp").write_text("\n".join(output) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
