"""Read the MNIST IDX files from the CVDF mirror."""
import gzip
import struct
import tempfile
import urllib.request
from pathlib import Path
import numpy as np

BASE = "https://storage.googleapis.com/cvdf-datasets/mnist/"
CACHE = Path(tempfile.gettempdir()) / "nn-mnist"
CACHE.mkdir(exist_ok=True, parents=True)

def download(name):
    path = CACHE / name
    if not path.exists():
        print("Downloading", name, flush=True)
        urllib.request.urlretrieve(BASE + name, path)
    return gzip.open(path, "rb")

def load_split(split):
    with download(split + "-images-idx3-ubyte.gz") as f:
        magic, count, h, w = struct.unpack(">IIII", f.read(16))
        assert magic == 2051
        images = np.frombuffer(f.read(), np.uint8).reshape(count, h, w)
    with download(split + "-labels-idx1-ubyte.gz") as f:
        magic, count = struct.unpack(">II", f.read(8))
        assert magic == 2049
        labels = np.frombuffer(f.read(), np.uint8)
        assert len(labels) == len(images) == count
    return images, labels
