# Rewrites spriteSheet rects of each Sprites/*.png.meta from rects.json.
import sys,json,os,re,random
sprites_dir,rects_path=sys.argv[1],sys.argv[2]
rects=json.load(open(rects_path,encoding='utf-8'))
rnd=random.Random(20261218)
def yq(s):
    out=''
    for ch in s:
        o=ord(ch)
        if ch=='"' or ch=='\\': out+='\\'+ch
        elif o<128: out+=ch
        elif o<256: out+='\\x%02X'%o
        else: out+='\\u%04X'%o
    return '"'+out+'"'
for fname,info in rects.items():
    p=os.path.join(sprites_dir,fname+'.meta')
    txt=open(p,encoding='utf-8').read()
    base=fname[:-4]
    ents=[]
    for i,fr in enumerate(info['frames']):
        iid=rnd.randint(-2**62,2**62)
        sid='%032x'%rnd.getrandbits(128)
        ents.append((base+'_%d'%i,iid,sid,fr))
    t2n='  internalIDToNameTable:\n'+''.join('  - first:\n      213: %d\n    second: %s\n'%(iid,yq(n)) for n,iid,_,_ in ents)
    txt=re.sub(r'(?m)^  internalIDToNameTable:.*?(?=  externalObjects:)',lambda m:t2n,txt,count=1,flags=re.S)
    sp='    sprites:\n'
    for n,iid,sid,fr in ents:
        sp+=('    - serializedVersion: 2\n      name: %s\n      rect:\n        serializedVersion: 2\n        x: %d\n        y: %d\n        width: %d\n        height: %d\n'
             '      alignment: 9\n      pivot: {x: %s, y: %s}\n      border: {x: 0, y: 0, z: 0, w: 0}\n      customData: \n      outline: []\n      physicsShape: []\n'
             '      tessellationDetail: -1\n      bones: []\n      spriteID: %s\n      internalID: %d\n      vertices: []\n      indices: \n      edges: []\n      weights: []\n')%(yq(n),fr['x'],fr['y'],fr['w'],fr['h'],fr['px'],fr['py'],sid,iid)
    txt=re.sub(r'(?m)^    sprites:\n.*?(?=^    outline: \[\]\n)',lambda m:sp,txt,count=1,flags=re.S)
    nft='    nameFileIdTable:\n'+''.join('      %s: %d\n'%(yq(n),iid) for n,iid,_,_ in ents)
    txt=re.sub(r'(?m)^    nameFileIdTable:\n(?:      .*\n)*',lambda m:nft,txt,count=1)
    txt=txt.replace('  spriteMode: 1\n','  spriteMode: 2\n')
    open(p,'w',encoding='utf-8',newline='\n').write(txt)
    print(fname,len(ents))
