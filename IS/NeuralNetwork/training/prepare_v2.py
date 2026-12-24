"""Generate v2 features with camera-like variations. No test images enter training."""
import os
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
import numpy as np
from scipy import ndimage
from prepare_mnist import load_split, CACHE

OUT = CACHE / "v2"
OUT.mkdir(exist_ok=True)

def enlarge(image):
    # Render MNIST at camera-like resolution before binarizing.
    return np.clip(ndimage.zoom(image.astype(np.float32), 6, order=3), 0, 255)

def augment(image, seed):
    r = np.random.default_rng(seed)
    angle = np.deg2rad(r.uniform(-15, 15))
    rot = np.array([[np.cos(angle), -np.sin(angle)], [np.sin(angle), np.cos(angle)]])
    warp = rot @ np.array([[r.uniform(.88,1.12), r.uniform(-.13,.13)],
                           [0, r.uniform(.88,1.12)]])
    inv = np.linalg.inv(warp)
    center = (np.array(image.shape)-1)/2
    shift = r.uniform(-6, 6, 2)
    a = ndimage.affine_transform(image, inv,
        offset=center-inv @ (center+shift), order=1, mode="constant", cval=0)
    if r.random() < .35:
        op = ndimage.maximum_filter if r.random() < .5 else ndimage.minimum_filter
        mix = r.uniform(.15, .55)
        a = (1-mix)*a + mix*op(a, size=5, mode="constant")
    a = ndimage.gaussian_filter(a, r.uniform(.8, 3.0))
    yy, xx = np.indices(a.shape)
    light = r.uniform(-9,9)*(xx-center[1])/center[1] + r.uniform(-9,9)*(yy-center[0])/center[0]
    a = a*r.uniform(.8,1.2) + light + r.normal(0, r.uniform(1,5), a.shape)
    return a > r.uniform(80, 120)

def features(source):
    ys, xs = np.nonzero(source)
    if not len(xs): return np.zeros(1120, dtype=np.float32)
    l, r, t, b = xs.min(), xs.max(), ys.min(), ys.max()
    w, h = r-l+1, b-t+1
    scale = 160.0 / max(w,h)
    tw, th = max(1,round(w*scale)), max(1,round(h*scale))
    xx = np.minimum(r, l + (np.arange(tw)/scale).astype(int))
    yy = np.minimum(b, t + (np.arange(th)/scale).astype(int))
    mask = np.zeros((200,200), dtype=np.int16)
    x0, y0 = (200-tw)//2, (200-th)//2
    mask[y0:y0+th,x0:x0+tw] = source[yy[:,None],xx[None,:]]
    f = np.empty(1120, dtype=np.float32)
    f[:200] = mask.sum(axis=1)/200
    f[200:400] = mask.sum(axis=0)/200
    f[400:600] = np.minimum(1, np.count_nonzero(mask[:,1:] != mask[:,:-1],axis=1)/20)
    f[600:800] = np.minimum(1, np.count_nonzero(mask[1:,:] != mask[:-1,:],axis=0)/20)
    f[800:864] = mask.reshape(8,25,8,25).sum(axis=(1,3)).reshape(64)/625
    coarse = mask.reshape(40,5,40,5).sum(axis=(1,3))
    gx = (coarse[:-2,2:] + 2*coarse[1:-1,2:] + coarse[2:,2:]
          - coarse[:-2,:-2] - 2*coarse[1:-1,:-2] - coarse[2:,:-2])
    gy = (coarse[2:,:-2] + 2*coarse[2:,1:-1] + coarse[2:,2:]
          - coarse[:-2,:-2] - 2*coarse[:-2,1:-1] - coarse[:-2,2:])
    ax, ay = np.abs(gx), np.abs(gy)
    mag = ax+ay
    bins = np.where(ax > 2*ay, 0, np.where(ay > 2*ax, 2, np.where(gx*gy > 0, 1, 3)))
    cells = ((np.arange(1,39)[:,None]//5)*8 + np.arange(1,39)[None,:]//5)*4
    hist = np.bincount((cells+bins).ravel(), weights=mag.ravel(), minlength=256).reshape(64,4)
    hist /= np.sqrt((hist*hist).sum(axis=1,keepdims=True)+1e-6)
    f[864:] = hist.ravel()
    return f

def chunk(args):
    images, ids, mode = args
    out = []
    for image, i in zip(images, ids):
        image = enlarge(image)
        if mode == "train":
            masks = [image > 95, augment(image, 100000+int(i)*2),
                     augment(image, 100001+int(i)*2)]
        elif mode == "stress":
            masks = [augment(image, 5000000+int(i))]
        else:
            masks = [image > 95]
        out.extend(features(mask) for mask in masks)
    return np.stack(out)

def build(images, labels, ids, mode, workers=6):
    mult = 3 if mode == "train" else 1
    x = np.empty((len(ids)*mult,1120), dtype=np.float32)
    y = np.repeat(labels[ids], mult)
    tasks = [(images[ids[s:s+250]], ids[s:s+250], mode) for s in range(0,len(ids),250)]
    offset = 0
    with ProcessPoolExecutor(max_workers=workers) as pool:
        for i, block in enumerate(pool.map(chunk, tasks, chunksize=1)):
            x[offset:offset+len(block)] = block
            offset += len(block)
            if (i+1)%40 == 0: print(mode, offset, flush=True)
    return x,y

if __name__ == "__main__":
    images, labels = load_split("train")
    ids = np.random.default_rng(2026).permutation(len(labels))
    for name, subset, mode in [("train",ids[5000:],"train"),
                               ("val",ids[:5000],"clean"),
                               ("val_stress",ids[:5000],"stress")]:
        x,y = build(images,labels,subset,mode)
        np.save(OUT/(name+"-x.npy"),x); np.save(OUT/(name+"-y.npy"),y)
        del x,y
    images, labels = load_split("t10k")
    for name,mode in [("test","clean"),("test_stress","stress")]:
        x,y = build(images,labels,np.arange(len(labels)),mode)
        np.save(OUT/(name+"-x.npy"),x); np.save(OUT/(name+"-y.npy"),y)
        del x,y
    print("Features ready",flush=True)
