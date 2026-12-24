"""Train two independent 1120-128-64-10 sigmoid networks."""
import argparse
import struct
from pathlib import Path
import numpy as np
from scipy.special import expit
from threadpoolctl import threadpool_limits
from prepare_v2 import OUT

ROOT = Path(__file__).resolve().parents[1]
SIZES = (1120,128,64,10)

def init(seed):
    r = np.random.default_rng(seed)
    return [r.uniform(-np.sqrt(6/(a+b)),np.sqrt(6/(a+b)),(a+1,b)).astype(np.float32)
            for a,b in zip(SIZES,SIZES[1:])]

def forward(x,w):
    a=[x]
    for layer in w: a.append(expit(a[-1] @ layer[:-1] + layer[-1]))
    return a

def gradients(x,y,w):
    a=forward(x,w)
    d=a[-1].copy()
    d[np.arange(len(y)),y]-=1
    g=[None]*len(w)
    for k in range(len(w)-1,-1,-1):
        g[k]=np.concatenate((a[k].T@d,d.sum(axis=0,keepdims=True)),axis=0)
        if k: d=(d@w[k][:-1].T)*a[k]*(1-a[k])
    return g

def score(x,y,w):
    return float(np.mean(forward(x,w)[-1].argmax(axis=1)==y))

def load(name):
    return (np.load(OUT/(name+"-x.npy"),mmap_mode="r"),
            np.load(OUT/(name+"-y.npy"),mmap_mode="r"))

def save(path,models):
    path.parent.mkdir(parents=True,exist_ok=True)
    with path.open("wb") as f:
        f.write(b"NND2");f.write(struct.pack("<I",len(SIZES)))
        f.write(struct.pack("<"+"I"*len(SIZES),*SIZES))
        for model in models:
            for w in model: f.write(np.asarray(w.T,dtype="<f8",order="C").tobytes())

def fit(kind,x,y,validation,epochs):
    w=init(42 if kind=="Adam" else 123)
    r=np.random.default_rng(42)
    m=[np.zeros_like(p) for p in w]; v=[np.zeros_like(p) for p in w]
    rates=[np.full_like(p,.0125) for p in w]
    best=[p.copy() for p in w]; best_score=-1; best_epoch=0; step=0
    for epoch in range(1,epochs+1):
        if kind=="Adam":
            order=r.permutation(len(y))
            with threadpool_limits(limits=1):
                for start in range(0,len(y),256):
                    ids=order[start:start+256]
                    g=gradients(x[ids],y[ids],w); step+=1
                    for i in range(len(w)):
                        g[i]/=len(ids)
                        m[i]*=.9;m[i]+=.1*g[i]
                        v[i]*=.999;v[i]+=.001*g[i]*g[i]
                        w[i]-=.0025*(m[i]/(1-.9**step))/(np.sqrt(v[i]/(1-.999**step))+1e-8)
        else:
            g=[np.zeros_like(p) for p in w]
            with threadpool_limits(limits=3):
                for start in range(0,len(y),4096):
                    part=gradients(x[start:start+4096],y[start:start+4096],w)
                    for i in range(len(w)):g[i]+=part[i]
            for i in range(len(w)):
                product=g[i]*m[i]
                rates[i]=np.clip(rates[i]*np.where(product>0,1.2,np.where(product<0,.5,1.0)),1e-6,1)
                g[i][product<0]=0
                w[i]-=np.sign(g[i])*rates[i]
                m[i]=g[i]
        with threadpool_limits(limits=1):
            values=[score(vx,vy,w) for vx,vy in validation]
        s=sum(values)/len(values)
        if s>best_score:
            best_score=s;best_epoch=epoch;best=[p.copy() for p in w]
        print(kind,epoch,"validation",*[round(v,5) for v in values],
              "best",round(best_score,5),"epoch",best_epoch,flush=True)
        if epoch-best_epoch >= (12 if kind=="Adam" else 40): break
    return best

def baseline(path):
    with open(path,"rb") as f:
        assert f.read(4)==b"NND1"
        n=struct.unpack("<I",f.read(4))[0]
        sizes=struct.unpack("<"+"I"*n,f.read(4*n))
        models=[]
        for _ in range(2):
            w=[]
            for a,b in zip(sizes,sizes[1:]):
                w.append(np.frombuffer(f.read((a+1)*b*8),dtype="<f8").reshape(b,a+1).T.astype(np.float32))
            models.append(w)
    return models

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("--adam",type=int,default=50)
    parser.add_argument("--rprop",type=int,default=240)
    parser.add_argument("--baseline")
    args=parser.parse_args()
    x,y=load("train")
    validation=[load("val"),load("val_stress")]
    models=[]
    for kind,epochs in [("Adam",args.adam),("RPROP",args.rprop)]:
        models.append(fit(kind,x,y,validation,epochs))
        save(OUT/(kind+".nn"),models[-1:])
    save(ROOT/"NeuralNetwork1/Models/digits.nn",models)
    old=baseline(args.baseline) if args.baseline else None
    with threadpool_limits(limits=1):
        for name in ["test","test_stress"]:
            tx,ty=load(name)
            print(name,"v2",*[score(tx,ty,w) for w in models],flush=True)
            if old: print(name,"v1",*[score(tx[:,:800],ty,w) for w in old],flush=True)

if __name__=="__main__":main()
