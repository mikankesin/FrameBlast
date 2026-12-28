# 能力の眠る壁画の絵。Blender に付いている Python（numpy）で描く： python mural_paint.py <出力フォルダー> [名前]
# *_Faded = 色あせた壁画（不透明）、*_Color = 色の戻った顔料（透明つき）、*_Lines = 光る線、*_Normal = でこぼこ
import numpy as np, zlib, struct, sys, os, math
OUT=sys.argv[1]; ONLY=sys.argv[2:]; W,H=1536,1024
RED=(.56,.15,.06); DARK=(.12,.085,.07); YEL=(.80,.50,.13); WHITE=(.90,.84,.70); BLUE=(.10,.30,.42); BROWN=(.36,.19,.10)
def noise(cells,seed,w=W,h=H):
    r=np.random.default_rng(seed); cy=max(2,int(cells*h/w)); g=r.random((cy+2,cells+2)); y=np.linspace(0,cy,h,endpoint=False); x=np.linspace(0,cells,w,endpoint=False)
    yi,xi=y.astype(int),x.astype(int); ty,tx=y-yi,x-xi; ty=(ty*ty*(3-2*ty))[:,None]; tx=(tx*tx*(3-2*tx))[None]
    a=g[np.ix_(yi,xi)]; b=g[np.ix_(yi,xi+1)]; c=g[np.ix_(yi+1,xi)]; d=g[np.ix_(yi+1,xi+1)]; return (a*(1-tx)+b*tx)*(1-ty)+(c*(1-tx)+d*tx)*ty
def fbm(c,seed,n=5): return sum(noise(c*2**i,seed+i)*.5**i for i in range(n))/sum(.5**i for i in range(n))
def sstep(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
YY,XX=np.mgrid[0:H,0:W].astype(np.float32)
WX=XX+(noise(14,1)-.5)*16+(noise(60,2)-.5)*7; WY=YY+(noise(14,3)-.5)*16+(noise(60,4)-.5)*7   # 手で描いたゆがみ
BRUSH=noise(220,5)*.5+noise(420,6)*.5; PRESS=noise(24,7)
class Mural:
    def __init__(s,seed): s.rgb=np.zeros((H,W,3),np.float32); s.a=np.zeros((H,W),np.float32); s.line=np.zeros((H,W),np.float32); s.r=np.random.default_rng(seed)
    def put(s,m,col,line,box):
        y0,y1,x0,x1=box; dry=sstep(.12,.42,BRUSH[y0:y1,x0:x1]+PRESS[y0:y1,x0:x1]*.35); m=m*(.55+.45*dry); a=s.a[y0:y1,x0:x1]; c=s.rgb[y0:y1,x0:x1]
        tone=np.array(col)*(.82+.36*PRESS[y0:y1,x0:x1])[...,None]; na=m+a*(1-m); c[:]=np.where(na[...,None]>1e-4,(tone*m[...,None]+c*(a*(1-m))[...,None])/np.maximum(na,1e-4)[...,None],c); a[:]=na
        if line: l=s.line[y0:y1,x0:x1]; l[:]=np.maximum(l,m)
        else: l=s.line[y0:y1,x0:x1]; l[:]=l*(1-m)
    def box(s,P,pad): x0,y0=P.min(0)-pad-14; x1,y1=P.max(0)+pad+14; return max(0,int(y0)),min(H,int(y1)+1),max(0,int(x0)),min(W,int(x1)+1)
    def stroke(s,P,w,col,taper=0,line=True):
        P=np.array(P,float); b=s.box(P,w); y0,y1,x0,x1=b
        if y1<=y0 or x1<=x0: return
        X,Y=WX[y0:y1,x0:x1],WY[y0:y1,x0:x1]; m=np.zeros(X.shape); n=len(P)-1
        for i in range(n):
            a,q=P[i],P[i+1]; d=q-a; L=max(1e-6,d@d); t=np.clip(((X-a[0])*d[0]+(Y-a[1])*d[1])/L,0,1); dist=np.hypot(X-a[0]-t*d[0],Y-a[1]-t*d[1]); u=(i+t)/n; ww=w*(1-taper*np.abs(2*u-1)**2)*.5*(.8+.4*PRESS[y0:y1,x0:x1]); m=np.maximum(m,sstep(1.6,-1.6,dist-ww))
        s.put(m,col,line,b)
    def fill(s,P,col,line=False):
        P=np.array(P,float); b=s.box(P,3); y0,y1,x0,x1=b; X,Y=WX[y0:y1,x0:x1],WY[y0:y1,x0:x1]; ins=np.zeros(X.shape,bool); dist=np.full(X.shape,1e9)
        for i in range(len(P)):
            a,q=P[i],P[(i+1)%len(P)]; c=((a[1]>Y)!=(q[1]>Y)); 
            if a[1]!=q[1]: ins^=c&(X<(q[0]-a[0])*(Y-a[1])/(q[1]-a[1])+a[0])
            d=q-a; L=max(1e-6,d@d); t=np.clip(((X-a[0])*d[0]+(Y-a[1])*d[1])/L,0,1); dist=np.minimum(dist,np.hypot(X-a[0]-t*d[0],Y-a[1]-t*d[1]))
        s.put(sstep(-1.6,1.6,np.where(ins,dist,-dist)),col,line,b)
    def disc(s,c,r,col,line=False): s.fill([(c[0]+r*math.cos(a),c[1]+r*math.sin(a)) for a in np.linspace(0,2*math.pi,28,endpoint=False)],col,line)
    def ring(s,c,r,w,col,a0=0,a1=360,taper=0,ry=None): ry=ry or r; s.stroke([(c[0]+r*math.cos(math.radians(a)),c[1]+ry*math.sin(math.radians(a))) for a in np.linspace(a0,a1,max(5,int(abs(a1-a0)/9)))],w,col,taper)
    def spiral(s,c,r,turns,w,col,start=0,sg=1): s.stroke([(c[0]+r*t*math.cos(start+sg*t*turns*2*math.pi),c[1]+r*t*math.sin(start+sg*t*turns*2*math.pi)) for t in np.linspace(.06,1,int(26*turns))],w,col,.3)
def smooth(P,closed=True,k=7):
    P=np.array(P,float); n=len(P); o=[]
    for i in range(n if closed else n-1):
        g=(lambda j:P[j%n]) if closed else (lambda j:P[min(max(j,0),n-1)]); a,b,c,d=g(i-1),g(i),g(i+1),g(i+2)
        for t in np.linspace(0,1,k,endpoint=False): o.append(.5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t**3))
    if not closed: o.append(P[-1])
    return np.array(o)
def place(P,c,s=1,rot=0,flip=False):
    P=np.array(P,float)*s; 
    if flip: P[:,0]*=-1
    a=math.radians(rot); R=np.array([[math.cos(a),-math.sin(a)],[math.sin(a),math.cos(a)]]); return P@R.T+np.array(c)
# 牛に似た獣。左向き
BEAST=[(-172,-30),(-190,-8),(-182,14),(-150,20),(-128,34),(-112,60),(-120,98),(-134,142),(-116,146),(-96,100),(-78,72),(-20,78),(48,66),(66,104),(58,146),(78,148),(96,104),(104,64),(128,92),(138,140),(156,138),(148,84),(142,28),(146,-18),(118,-52),(64,-58),(4,-60),(-44,-84),(-92,-86),(-128,-62),(-150,-50)]
def beast(m,c,s=1,rot=0,flip=False,col=RED,dots=False,band=True):
    P=smooth(place(BEAST,c,s,rot,flip)); T=lambda q:place(q,c,s,rot,flip)
    if dots:
        L=np.r_[0,np.cumsum(np.hypot(*np.diff(np.r_[P,P[:1]],axis=0).T))]; Q=np.r_[P,P[:1]]
        for t in np.arange(0,L[-1],26): m.disc((np.interp(t,L,Q[:,0]),np.interp(t,L,Q[:,1])),6.2,WHITE,True)
        for q in([(-136,-62),(-160,-104),(-196,-112)],[(-120,-66),(-126,-112),(-156,-136)]):
            q=smooth(T(q),False)
            for p in q[::5]: m.disc(p,5.5,WHITE,True)
        return
    m.fill(P,col); 
    if band: m.fill(smooth(T([(-60,-20),(0,-6),(70,-8),(106,10),(96,44),(30,52),(-44,54),(-84,30)])),YEL); 
    for x in(-34,2,38,74): m.stroke(T([(x,-26),(x-6,6),(x+2,36)]),7*s,DARK,.5)
    m.stroke(np.r_[P,P[:1]],8*s,DARK); 
    for q in([(-136,-62),(-160,-104),(-196,-112)],[(-120,-66),(-126,-112),(-156,-136)]): m.stroke(smooth(T(q),False),11*s,DARK,.5)
    m.stroke(smooth(T([(146,-20),(178,-6),(184,40),(172,66)]),False),8*s,DARK,.4); m.disc(T([(-146,-22)])[0],7*s,WHITE); m.disc(T([(-146,-22)])[0],3.4*s,DARK)
def person(m,c,s=1,flip=False,pose='camera',col=DARK):
    T=lambda q:place(q,c,s,0,flip)
    m.fill(T([(-34,-60),(34,-60),(15,14),(-15,14)]),col); m.fill(T([(-18,8),(18,8),(34,56),(-34,56)]),RED); m.stroke(T([(-30,40),(0,46),(30,40)]),5*s,WHITE)
    for q in([(-12,52),(-18,96),(-14,140),(-34,142)],[(12,52),(24,94),(18,140),(-2,142)]): m.stroke(T(q),13*s,col,.2)
    m.stroke(T([(0,-60),(0,-78)]),12*s,col); m.disc(T([(0,-98)])[0],22*s,col); m.stroke(smooth(T([(4,-118),(26,-112),(34,-90),(30,-66)]),False),10*s,RED,.4); m.stroke(T([(-19,-104),(20,-106)]),5*s,YEL)
    if pose=='camera':
        m.stroke(T([(-28,-54),(-52,-62),(-62,-88)]),10*s,col); m.stroke(T([(28,-54),(6,-40),(-40,-76)]),10*s,col); B=T([(-94,-122),(-50,-122),(-50,-88),(-94,-88)]); m.fill(B,YEL); m.stroke(np.r_[B,B[:1]],6*s,DARK); q=T([(-76,-105)])[0]; m.disc(q,11*s,DARK); m.disc(q,5*s,WHITE,True)
    else:
        for sg in(-1,1): m.stroke(T([(sg*28,-54),(sg*56,-84),(sg*50,-128)]),10*s,col)
def bands(m,seed):
    for y in(74,H-74):
        m.stroke([(70,y-34),(W-70,y-34)],7,DARK); m.stroke([(70,y+34),(W-70,y+34)],7,DARK); n=26; w=(W-160)/n
        for i in range(n):
            x=80+w*i; up=1 if y<H/2 else -1; m.fill([(x+4,y+26*up),(x+w-4,y+26*up),(x+w/2,y-24*up)],RED if i%2 else YEL)
            if i%2==0: m.disc((x+w,y-14*up),5,WHITE)
def flame(m,c,s):
    m.fill(smooth(place([(0,-120),(26,-70),(20,-40),(52,-62),(66,0),(44,52),(0,70),(-46,52),(-66,2),(-44,-46),(-26,-22),(-22,-74)],c,s)),RED); m.fill(smooth(place([(4,-44),(24,-4),(30,24),(0,52),(-30,26),(-18,-2)],c,s)),YEL); m.stroke(smooth(place([(0,-120),(26,-70),(20,-40),(52,-62),(66,0),(44,52),(0,70),(-46,52),(-66,2),(-44,-46),(-26,-22),(-22,-74),(0,-120)],c,s),False),6*s,DARK)
def color_mixer(m):
    cx,cy=768,420; 
    for i in range(24): a=math.radians(i*15); r1=214 if i%2 else 246; m.stroke([(cx+150*math.cos(a),cy+150*math.sin(a)),(cx+r1*math.cos(a),cy+r1*math.sin(a))],11 if i%2 else 15,YEL if i%2 else RED,.5)
    m.disc((cx,cy),126,YEL); m.ring((cx,cy),130,10,DARK); th=[math.pi*2*i/40 for i in range(41)]
    z=[(cx+(26 if k%2 else -26)*(k not in(0,8)),cy-122+30.5*k) for k in range(9)]
    m.fill(z+[(cx+122*math.cos(a),cy+122*math.sin(a)) for a in np.linspace(math.pi/2,-math.pi/2,24)],BLUE); m.stroke(z,12,WHITE)
    for x,sg in((330,1),(420,-1),(250,-1)): flame(m,(x,400+(x==330)*-50),1.05 if x==330 else .74)
    for k in range(5):
        y=310+k*44; m.stroke(smooth([(1090+i*36,y+(-1)**i*13) for i in range(9)],False),15 if k%2 else 19,BLUE if k%2==0 else WHITE)
    for x in(500,1036):
        m.stroke([(x,250),(x+26*(1 if x<768 else -1),300),(x-8,306),(x+24*(1 if x<768 else -1),366)],13,YEL,.3)
    for x,f in((360,True),(560,True),(980,False),(1180,False)): person(m,(x,752),.92,f,'raise')
    m.spiral((768,770),66,2.6,12,RED); 
def hidden_lens(m):
    cx,cy=768,330; e=[(cx-300,cy),(cx-170,cy-104),(cx,cy-142),(cx+170,cy-104),(cx+300,cy),(cx+170,cy+92),(cx,cy+122),(cx-170,cy+92)]
    for i in range(21): a=math.radians(200+i*7); m.stroke([(cx+330*math.cos(a),cy+20+215*math.sin(a)),(cx+(400 if i%2 else 366)*math.cos(a),cy+20+(268 if i%2 else 246)*math.sin(a))],11,RED if i%2 else YEL,.4)
    P=smooth(e); m.fill(P,WHITE); m.stroke(np.r_[P,P[:1]],17,DARK); m.disc((cx,cy-8),98,BLUE); m.ring((cx,cy-8),98,9,DARK); m.ring((cx,cy-8),72,6,YEL); m.disc((cx,cy-8),46,DARK); m.disc((cx-16,cy-24),13,WHITE,True)
    m.stroke(smooth([(cx-300,cy),(cx-372,cy-4),(cx-420,cy+34),(cx-410,cy+66)],False),15,DARK,.4); m.stroke(smooth([(cx+300,cy),(cx+372,cy-4),(cx+420,cy+34),(cx+410,cy+66)],False),15,DARK,.4)
    person(m,(330,740),1.08,True)
    for y in(616,850): m.stroke([(440,632),(1290,y+(-34 if y<700 else 44))],7,YEL,.2)
    beast(m,(980,730),1.0,0,False,dots=True); beast(m,(1290,560),.32,0,False,BROWN,band=False) if False else None
    for i in range(9): m.disc((180+i*0,560+i*34),6,RED)
def motion_film(m):
    c=(330,420)
    m.disc(c,150,YEL); m.ring(c,154,20,DARK); m.ring(c,108,8,RED)
    for i in range(8): a=math.radians(i*45+10); m.stroke([(c[0]+26*math.cos(a),c[1]+26*math.sin(a)),(c[0]+146*math.cos(a),c[1]+146*math.sin(a))],13,DARK)
    m.disc(c,30,RED); m.disc(c,11,WHITE,True)
    for a in(200,320,80): m.ring(c,206,14,RED,a,a+78,.6); b=math.radians(a+80); q=(c[0]+206*math.cos(b),c[1]+206*math.sin(b)); t=np.array([-math.sin(b),math.cos(b)]); n=np.array([math.cos(b),math.sin(b)]); m.fill([q+t*34,q+n*24-t*8,q-n*24-t*8],RED)
    person(m,(700,730),1.05,False); 
    for k in range(4): m.stroke(smooth([(540+k*8,330+k*30),(700,262+k*30),(860,268+k*30),(990,330+k*26)],False),9 if k%2 else 13,WHITE if k%2 else BLUE,.7)
    beast(m,(1200,460),1.0,164,False); m.spiral((1200,220),58,2.4,11,DARK); m.spiral((1010,650),48,2.2,10,RED,1); m.spiral((1390,660),48,2.2,10,RED,2,-1)
    for x in range(980,1430,56): m.stroke([(x,790),(x+34,838)],10,BROWN,.3)
    m.stroke([(960,782),(1450,782)],11,DARK)
def stop_shutter(m):
    beast(m,(920,470),1.32); x0,x1,y0,y1=640,1218,248,704
    for sx,x in((1,x0),(-1,x1)):
        for sy,y in((1,y0),(-1,y1)): m.stroke([(x+sx*150,y),(x,y),(x,y+sy*130)],24,WHITE); m.stroke([(x+sx*150,y+sy*22),(x+sx*22,y+sy*22),(x+sx*22,y+sy*130)],8,RED)
    person(m,(400,726),1.12,True); m.stroke([(516,604),(626,560)],7,YEL); m.stroke([(516,616),(626,664)],7,YEL)
    for x,y,a in((1330,300,200),(1370,420,184),(1330,560,170)):
        r=math.radians(a); d=np.array([math.cos(r),math.sin(r)]); n=np.array([-d[1],d[0]]); p=np.array([x,y]); m.stroke([p-d*70,p+d*50],8,DARK); m.fill([p+d*82,p+d*46+n*16,p+d*46-n*16],RED); 
        for k in(0,16,32): m.stroke([p-d*(70-k),p-d*(88-k)+n*16],6,DARK); m.stroke([p-d*(70-k),p-d*(88-k)-n*16],6,DARK)
    c=(280,310); m.disc(c,66,YEL); m.ring(c,70,9,DARK)
    for i in range(12): a=math.radians(i*30); m.stroke([(c[0]+86*math.cos(a),c[1]+86*math.sin(a)),(c[0]+122*math.cos(a),c[1]+122*math.sin(a))],12,RED,.4)
    m.stroke([(c[0]-18,c[1]-28),(c[0]-18,c[1]+28)],13,DARK); m.stroke([(c[0]+18,c[1]-28),(c[0]+18,c[1]+28)],13,DARK)
    for i in range(5): person(m,(700+i*122,800),.36,i>2,'raise')
def png(path,A):
    A=np.clip(A*255+.5,0,255).astype(np.uint8); h,w,c=A.shape; raw=np.c_[np.zeros((h,1),np.uint8),A.reshape(h,-1)].tobytes()
    def ch(t,d): b=struct.pack('>I',len(d))+t+d; return b+struct.pack('>I',zlib.crc32(t+d)&0xffffffff)
    open(path,'wb').write(b'\x89PNG\r\n\x1a\n'+ch(b'IHDR',struct.pack('>IIBBBBB',w,h,8,{3:2,4:6}[c],0,0,0))+ch(b'IDAT',zlib.compress(raw,6))+ch(b'IEND',b''))
# しっくいの残り方・はがれ・ひび（4 枚とも同じ壁）
for i,(name,draw) in enumerate({'ColorMixer':color_mixer,'HiddenLens':hidden_lens,'MotionFilm':motion_film,'StopShutter':stop_shutter}.items()):
    if ONLY and name not in ONLY: continue
    edge=np.minimum(np.minimum(XX,W-1-XX),np.minimum(YY,H-1-YY)); rag=fbm(9,20+i); plaster=sstep(0,10,edge-18-rag*70+ (fbm(40,30)-.5)*30)
    flake=sstep(.665,.685,fbm(11,[43,48,52,57][i],6)); plaster*=1-flake
    crack=np.zeros((H,W),np.float32)
    for seed,cells in((50+i*3,4),(61+i*3,6)):
        f=fbm(cells,seed,6); gy,gx=np.gradient(f); crack=np.maximum(crack,sstep(2.0,.3,np.abs(f-.5)/np.maximum(np.hypot(gx,gy),1e-5))*sstep(.5,.66,noise(6,seed+90)))
    st=fbm(8,70,6); grain=fbm(180,80,2); stain=sstep(.42,.7,fbm(5,90))
    stone=(.30+.24*(st-.5)+.14*(grain-.5))[...,None]*np.array([1,.965,.90]); plast=(.60+.20*(st-.5)+.10*(grain-.5))[...,None]*np.array([1,.90,.74])*(1-.28*stain)[...,None]
    wall=stone*(1-plaster[...,None])+plast*plaster[...,None]; wall*=(1-.7*crack)[...,None]
    h=st*.5+grain*.10+plaster*.16-crack*.18; h=(h+np.roll(h,1,0)+np.roll(h,1,1)+np.roll(h,-1,0)+np.roll(h,-1,1))/5; gy,gx=np.gradient(h); K=16; n=np.dstack([-gx*K,gy*K,np.ones_like(h)]); n/=np.linalg.norm(n,axis=2,keepdims=True)
    png(f'{OUT}/{name}_Normal.png',n*.5+.5)
    wear=sstep(.30,.62,fbm(26,100,5)*.6+fbm(7,110)*.4+.06)   # 顔料の残り方
    m=Mural(i); bands(m,i); draw(m); a=m.a*plaster*(1-crack*.8); 
    g=m.rgb.mean(2,keepdims=True); dull=m.rgb*.25+g*.35+np.array([.30,.25,.19])*.55; k=(a*(.16+.42*wear))[...,None]; faded=wall*(1-k)+dull*k
    ca=np.clip(a*(.6+.4*wear),0,1)*.93; png(f'{OUT}/{name}_Faded.png',faded); png(f'{OUT}/{name}_Color.png',np.dstack([m.rgb*.96,ca])); L=m.line*a*(.45+.55*wear); png(f'{OUT}/{name}_Lines.png',np.dstack([L*1.0,L*.86,L*.6]))
    if '--preview' in os.environ.get('MURAL',''): full=faded*(1-ca[...,None])+m.rgb*ca[...,None]; png(f'{OUT}/p_{name}.png',np.vstack([faded,full])[::2,::2])
    print(name,round(float(a.mean()),3))
