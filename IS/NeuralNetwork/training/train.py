"""Offline training for the original 800-64-32-10 sigmoid classifiers.
Run prepare_mnist.py first. Set OPENBLAS_NUM_THREADS=1 for reproducibility.
The own model uses Adam. The second uses an independent RPROP- optimizer;
its weights are loaded into an Accord ActivationNetwork for inference.
"""
import argparse
import struct
from pathlib import Path
import numpy as np
from scipy.special import expit
from prepare_mnist import CACHE

SIZES = (800, 64, 32, 10)
ROOT = Path(__file__).resolve().parents[1]

def init(seed):
    rng = np.random.default_rng(seed)
    return [rng.uniform(-np.sqrt(6/(a+b)), np.sqrt(6/(a+b)),
                        (a+1, b)).astype(np.float32)
            for a, b in zip(SIZES, SIZES[1:])]

def forward(x, weights):
    a = [x]
    for w in weights:
        a.append(expit(a[-1] @ w[:-1] + w[-1]))
    return a

def gradients(x, y, weights):
    a = forward(x, weights)
    d = a[-1].copy()
    d[np.arange(len(y)), y] -= 1
    grads = [None] * len(weights)
    for k in range(len(weights)-1, -1, -1):
        grads[k] = np.concatenate((a[k].T @ d, d.sum(axis=0, keepdims=True)), axis=0)
        if k:
            d = (d @ weights[k][:-1].T) * a[k] * (1-a[k])
    return grads

def accuracy(x, y, weights):
    return float(np.mean(forward(x, weights)[-1].argmax(axis=1) == y))

def copy(weights):
    return [w.copy() for w in weights]

def adam(x, y, vx, vy, epochs):
    rng = np.random.default_rng(42)
    w = init(42)
    m, v = [np.zeros_like(p) for p in w], [np.zeros_like(p) for p in w]
    best, best_score, step = copy(w), -1, 0
    for epoch in range(epochs):
        order = rng.permutation(len(y))
        for start in range(0, len(y), 128):
            ids = order[start:start+128]
            g = gradients(x[ids], y[ids], w)
            step += 1
            for i in range(len(w)):
                g[i] /= len(ids)
                m[i] *= .9
                m[i] += .1*g[i]
                v[i] *= .999
                v[i] += .001*g[i]*g[i]
                w[i] -= .003 * (m[i]/(1-.9**step)) / (np.sqrt(v[i]/(1-.999**step))+1e-8)
        score = accuracy(vx, vy, w)
        if score > best_score:
            best, best_score = copy(w), score
        print(f"Adam {epoch+1:2d}: validation {score:.4f}, best {best_score:.4f}", flush=True)
    return best

def rprop(x, y, vx, vy, epochs):
    w = init(123)
    prev = [np.zeros_like(p) for p in w]
    rate = [np.full_like(p, .0125) for p in w]
    best, best_score = copy(w), -1
    for epoch in range(epochs):
        grad = [np.zeros_like(p) for p in w]
        for start in range(0, len(y), 2048):
            part = gradients(x[start:start+2048], y[start:start+2048], w)
            for i in range(len(w)):
                grad[i] += part[i]
        for i in range(len(w)):
            product = grad[i] * prev[i]
            rate[i] = np.clip(rate[i] * np.where(product > 0, 1.2,
                                      np.where(product < 0, .5, 1.0)), 1e-6, 1.0)
            grad[i][product < 0] = 0
            w[i] -= np.sign(grad[i]) * rate[i]
            prev[i] = grad[i]
        score = accuracy(vx, vy, w)
        if score > best_score:
            best, best_score = copy(w), score
        print(f"RPROP {epoch+1:2d}: validation {score:.4f}, best {best_score:.4f}", flush=True)
    return best

def save(path, models):
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("wb") as f:
        f.write(b"NND1")
        f.write(struct.pack("<I", len(SIZES)))
        f.write(struct.pack("<" + "I"*len(SIZES), *SIZES))
        # C# stores each neuron's input weights followed by its bias.
        for model in models:
            for w in model:
                f.write(np.asarray(w.T, dtype="<f8", order="C").tobytes())

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--adam", type=int, default=30)
    parser.add_argument("--rprop", type=int, default=300)
    args = parser.parse_args()
    train = np.load(CACHE / "train.npz")
    test = np.load(CACHE / "t10k.npz")
    x, y = train["x"], train["y"]
    ids = np.random.default_rng(2026).permutation(len(y))
    vx, vy = x[ids[:5000]], y[ids[:5000]]
    x, y = x[ids[5000:]], y[ids[5000:]]
    models = [adam(x, y, vx, vy, args.adam), rprop(x, y, vx, vy, args.rprop)]
    for name, model in zip(("Adam", "RPROP"), models):
        print(name, "test accuracy", accuracy(test["x"], test["y"], model), flush=True)
    save(ROOT / "NeuralNetwork1" / "Models" / "digits.nn", models)

if __name__ == "__main__":
    main()
