"""Generate repeatable synthetic camera frames from held-out MNIST test images.
These are simulations, not photographs from a physical camera.
"""
import argparse
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter
from prepare_mnist import load_split, CACHE

def frame(image, seed):
    r = np.random.default_rng(seed)
    ink = Image.fromarray(image).rotate(r.uniform(-12,12),
        resample=Image.Resampling.BILINEAR, expand=True, fillcolor=0)
    side = int(r.integers(175,235))
    ink = ink.resize((side,side), Image.Resampling.BILINEAR)
    canvas = Image.new("L",(480,360),245)
    x = (480-side)//2 + int(r.integers(-9,10))
    y = (360-side)//2 + int(r.integers(-9,10))
    canvas.paste(int(r.integers(15,70)),(x,y,x+side,y+side),ink)
    canvas = canvas.filter(ImageFilter.GaussianBlur(r.uniform(.3,1.3)))
    a = np.asarray(canvas,dtype=np.float32)
    yy,xx=np.indices(a.shape)
    light = r.uniform(-24,24)*(xx-240)/240 + r.uniform(-24,24)*(yy-180)/180
    if r.random()<.5:
        light -= r.uniform(8,28)/(1+np.exp(-(xx-r.uniform(150,330))/12))
    a = np.clip(a+light+r.normal(0,r.uniform(1,5),a.shape),0,255).astype(np.uint8)
    return Image.fromarray(a).convert("RGB")

if __name__=="__main__":
    p=argparse.ArgumentParser()
    p.add_argument("--out",type=Path,default=CACHE/"frames")
    p.add_argument("--count",type=int,default=1000)
    p.add_argument("--start",type=int,default=0)
    args=p.parse_args()
    args.out.mkdir(parents=True,exist_ok=True)
    images,labels=load_split("t10k")
    stop = min(args.start + args.count, len(labels))
    for i in range(args.start,stop):
        frame(images[i],7000000+i).save(args.out/f"{labels[i]}_{i:05d}.png")
    print("Saved",max(0,stop-args.start),"frames to",args.out)
