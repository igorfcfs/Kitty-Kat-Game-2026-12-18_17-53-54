import sys,json,glob,os
import numpy as np
from PIL import Image, ImageDraw
src=sys.argv[1]
ncols={'Sprite sheet de gatinha kawaii caminhando.png':4}
out={}
for f in sorted(glob.glob(os.path.join(src,'*.png'))):
    name=os.path.basename(f)
    im=Image.open(f); a=np.array(im)[:,:,3]; H,W=a.shape
    m=a>40
    nc=ncols.get(name,3); nr=2
    def cut(proj,n,L):
        cuts=[0]
        for k in range(1,n):
            b=round(k*L/n); lo,hi=b-90,b+90
            seg=proj[lo:hi]; mn=seg.min()
            idx=[lo+i for i,v in enumerate(seg) if v==mn]
            best=min(idx,key=lambda x:abs(x-b))
            # middle of the contiguous run of minimal columns containing best
            l=best
            while l-1 in idx: l-=1
            rr=best
            while rr+1 in idx: rr+=1
            cuts.append((l+rr)//2)
        cuts.append(L); return cuts
    cy=cut(m.sum(1),nr,H)
    frames=[]
    for r in range(nr):
        cx=cut(m[cy[r]:cy[r+1]].sum(0),nc,W)
        for c in range(nc):
            x0,x1,y0,y1=cx[c],cx[c+1],cy[r],cy[r+1]
            sub=m[y0:y1,x0:x1]
            cols=np.where(sub.sum(0)>=3)[0]; rows=np.where(sub.sum(1)>=3)[0]
            bx0=max(0,cols[0]-4)+x0; bx1=min(x1-x0,cols[-1]+5)+x0
            by0=max(0,rows[0]-4)+y0; by1=min(y1-y0,rows[-1]+5)+y0
            ys,xs=np.nonzero(sub); centx=xs.mean()+x0
            feet=rows[-1]+y0+1
            w=bx1-bx0;h=by1-by0
            px=(centx-bx0)/w; py=(by1-feet)/h
            frames.append(dict(x=int(bx0),y=int(H-by1),w=int(w),h=int(h),px=round(float(px),4),py=round(float(py),4),top=int(by0)))
    out[name]=dict(frames=frames)
    vis=Image.new('RGBA',(W,H),(60,160,60,255)); vis.alpha_composite(im); d=ImageDraw.Draw(vis)
    for fr in frames:
        d.rectangle([fr['x'],H-fr['y']-fr['h'],fr['x']+fr['w'],H-fr['y']],outline=(255,0,0,255),width=4)
        pxx=fr['x']+fr['px']*fr['w']; pyy=H-fr['y']-fr['py']*fr['h']
        d.ellipse([pxx-10,pyy-10,pxx+10,pyy+10],fill=(0,0,255,255))
    vis.convert('RGB').resize((768,512)).save('/tmp/v/s_'+name.replace(' ','_'))
    print(name,cy,[ (f['x'],f['w']) for f in frames])
json.dump(out,open(sys.argv[2],'w'),indent=1,ensure_ascii=False)
