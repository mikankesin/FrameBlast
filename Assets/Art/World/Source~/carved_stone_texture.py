# 彫った石のテクスチャ（色と法線）。上下左右がつながる
import zlib,struct,random,math,sys
N=512; random.seed(5); out=sys.argv[1]
def noise(cells,seed):
    r=random.Random(seed); g=[[r.random() for _ in range(cells)] for _ in range(cells)]; o=[0]*(N*N); s=cells/N
    xs=[]
    for i in range(N):
        f=i*s; k=int(f); t=f-k; xs.append((k%cells,(k+1)%cells,t*t*(3-2*t)))
    for y in range(N):
        a,b,v=xs[y]; ga,gb=g[a],g[b]; row=y*N
        for x in range(N):
            c,d,u=xs[x]; p=ga[c]+(ga[d]-ga[c])*u; q=gb[c]+(gb[d]-gb[c])*u; o[row+x]=p+(q-p)*v
    return o
L=[(4,.30),(9,.22),(20,.18),(48,.14),(110,.10),(256,.06)]; ns=[noise(c,i) for i,(c,_) in enumerate(L)]; stain=noise(6,77); st2=noise(23,78); pit=noise(170,79); pit2=noise(60,80)
H=[0]*(N*N); C=bytearray()
for y in range(N):
    C.append(0)
    for x in range(N):
        i=y*N+x; h=sum(n[i]*w for n,(_,w) in zip(ns,L)); p=max(0,(pit[i]*.6+pit2[i]*.4)-.70)*4; hh=h-.55*min(1,p); H[i]=hh
        s=max(0,min(1,(stain[i]*.65+st2[i]*.35-.42)*2.6)); v=.60+(h-.5)*.55-.20*min(1,p); 
        r,g,b=v*1.0,v*.965,v*.89; r=r*(1-.24*s); g=g*(1-.20*s); b=b*(1-.20*s)
        C+=bytes(max(0,min(255,int(255*q))) for q in(r,g,b))
def png(path,rows):
    def ch(t,d): c=struct.pack('>I',len(d))+t+d; return c+struct.pack('>I',zlib.crc32(t+d)&0xffffffff)
    open(path,'wb').write(b'\x89PNG\r\n\x1a\n'+ch(b'IHDR',struct.pack('>IIBBBBB',N,N,8,2,0,0,0))+ch(b'IDAT',zlib.compress(bytes(rows),9))+ch(b'IEND',b''))
png(out+'/CarvedStone_Color.png',C); K=5.5; M=bytearray()
for y in range(N):
    M.append(0)
    for x in range(N):
        dx=(H[y*N+(x+1)%N]-H[y*N+(x-1)%N])*K; dy=(H[((y-1)%N)*N+x]-H[((y+1)%N)*N+x])*K; l=1/math.sqrt(dx*dx+dy*dy+1); M+=bytes(int(127.5+127.5*q) for q in(-dx*l,-dy*l,l))
png(out+'/CarvedStone_Normal.png',M)
