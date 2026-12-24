"""Compare CLIPS with the forward algorithm from Program.cs (requires clipspy)."""
import csv
import itertools
import math
import random
from pathlib import Path

import clips

ROOT = Path(__file__).resolve().parent


def rows(name):
    with (ROOT / "data" / name).open(encoding="utf-8", newline="") as stream:
        return [r for r in csv.reader(stream, delimiter="\t")
                if r and not r[0].startswith("#")]


RULES = [(i, p.split(","), c, float(w)) for i, p, c, w, _ in rows("rules.tsv")]
OBSERVATIONS = [i for i, _, obs, _ in rows("facts.tsv") if obs == "true"]


def reference(evidence):
    confidence = dict(evidence)
    depths = {i: 0 for i in evidence}
    fired = set()
    trace = []
    changed = True
    while changed:
        changed = False
        for ident, premises, conclusion, weight in RULES:
            if ident in fired or any(p not in confidence for p in premises):
                continue
            fired.add(ident)
            support = min(confidence[p] for p in premises) * weight
            if support <= 0:
                continue
            old = confidence.get(conclusion, 0.0)
            confidence[conclusion] = min(1.0, old + support * (1.0 - old))
            depths.setdefault(conclusion, 1 + max(depths[p] for p in premises))
            trace.append(ident)
            changed = True
    return confidence, depths, trace


def check(env, evidence):
    env.reset()
    for ident, cf in evidence.items():
        assert str(env.call("observe", clips.Symbol(ident), cf)) == "TRUE"
    env.run()
    expected, depths, trace = reference(evidence)
    facts = list(env.facts())
    actual = {str(f["id"]): f["cf"] for f in facts if f.template.name == "belief"}
    actual_depths = {str(f["id"]): f["depth"] for f in facts if f.template.name == "belief"}
    actual_trace = [str(f["rule"]) for f in facts if f.template.name == "derivation"]
    assert actual.keys() == expected.keys(), (evidence, actual, expected)
    assert all(math.isclose(actual[i], expected[i], abs_tol=1e-12)
               for i in expected), (evidence, actual, expected)
    assert actual_depths == depths, (evidence, actual_depths, depths)
    assert actual_trace == trace, (evidence, actual_trace, trace)


def main():
    env = clips.Environment()
    env.load(str(ROOT / "engine.clp"))
    env.load(str(ROOT / "knowledge.clp"))
    count = 0
    for size in range(len(OBSERVATIONS) + 1):
        for subset in itertools.combinations(OBSERVATIONS, size):
            check(env, dict.fromkeys(subset, 1.0))
            count += 1
    rng = random.Random(42)
    for _ in range(250):
        evidence = {i: rng.choice([0.0, 0.2, 0.5, 0.8, 1.0])
                    for i in OBSERVATIONS if rng.random() < 0.7}
        check(env, evidence)
        count += 1
    print(f"OK: {count} scenarios, confidence, depths and rule firing order.")


if __name__ == "__main__":
    main()
