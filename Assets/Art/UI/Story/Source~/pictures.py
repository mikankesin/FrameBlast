"""紙芝居の絵（Picture01〜06）を描く。python pictures.py で p1〜p6.html を書き出し、ブラウザで 1920x1080 の画像にする"""
import math,random,sys
N='#1B2133';C='#ECE5D8';G='#D3BC8E'
def mix(a,b,t):
    p=lambda h:[int(h[i:i+2],16) for i in (1,3,5)]
    return '#%02X%02X%02X'%tuple(round(x+(y-x)*t) for x,y in zip(p(a),p(b)))
NL=mix(N,C,.14); NM=mix(N,C,.28); CD=mix(C,N,.14); CM=mix(C,N,.3); GP=mix(G,C,.45); GD=mix(G,N,.22)
W,H=1920,1080
def g(body,f='paper',t='',o=1): return f'<g filter="url(#{f})" transform="{t}" opacity="{o}">{body}</g>'
def grp(body,t='',o=1): return f'<g transform="{t}" opacity="{o}">{body}</g>'
def path(d,fill,extra=''): return f'<path d="{d}" fill="{fill}" {extra}/>'
def line(d,col,w,extra=''): return f'<path d="{d}" fill="none" stroke="{col}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round" {extra}/>'
def circ(x,y,r,fill,extra=''): return f'<circle cx="{x}" cy="{y}" r="{r}" fill="{fill}" {extra}/>'
def ell(x,y,a,b,fill,extra=''): return f'<ellipse cx="{x}" cy="{y}" rx="{a}" ry="{b}" fill="{fill}" {extra}/>'
def rect(x,y,w,h,fill,r=0,extra=''): return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{fill}" {extra}/>'
def limb(d,col,w,out,ow=7): return line(d,out,w+ow*2)+line(d,col,w)

# ---- カメラ（正面。中心が 0,0、幅 400） ----
def camera(body=N,trim=C,ring=G,glass=N,shine=C):
    s =path('M-92,-122 L-64,-176 L64,-176 L92,-122 Z',body)
    s+=rect(-178,-146,64,30,trim,8)+rect(112,-140,48,24,trim,6)
    s+=rect(-200,-124,400,250,body,26)
    s+=rect(-200,-72,400,150,trim,0)
    s+=rect(-44,-164,88,40,trim,6)+rect(-32,-156,64,24,glass,4)
    s+=circ(0,4,112,body)+circ(0,4,96,ring)+circ(0,4,74,body)+circ(0,4,54,ring)+circ(0,4,42,glass)
    s+=line('M-24,-10 A 30 30 0 0 1 2,-24',shine,8)
    s+=circ(150,-98,11,ring)
    return s

# ---- 人（こけしのような切り紙。足元が 0,0、背 300） ----
def person(body,head=C,hair=N,face='smile',ink=N,arms='',look=0,band=None,style=0,front=''):
    s=''
    s+=path('M-62,0 C-66,-90 -48,-170 -30,-192 L30,-192 C48,-170 66,-90 62,0 Q0,16 -62,0 Z',body)
    if band: s+=path('M-60,-62 Q0,-46 60,-62 L61,-40 Q0,-24 -61,-40 Z',band)
    s+=arms
    s+=circ(0,-238,50,head)
    if style==0: s+=path('M-54,-236 C-58,-316 58,-316 54,-236 C30,-262 -20,-268 -52,-236 Z',hair)
    if style==1: s+=path('M-54,-226 C-64,-318 64,-318 54,-226 L56,-196 C44,-204 42,-250 30,-262 C0,-258 -30,-262 -38,-250 C-44,-230 -44,-204 -56,-196 Z',hair)
    if style==2: s+=path('M-53,-240 C-54,-314 54,-314 53,-240 Q0,-268 -53,-240 Z',hair)+circ(0,-292,17,hair)
    if style==3: s+=ell(0,-262,74,12,hair)+path('M-42,-264 C-42,-312 42,-312 42,-264 Z',hair)
    if face=='smile':
        s+=line(f'M{-24+look},-234 q8,-10 16,0',ink,5)+line(f'M{8+look},-234 q8,-10 16,0',ink,5)+line(f'M{-14+look},-216 q14,15 28,0',ink,5)
    return s+front
def arm(d,col,out,w=24): return limb(d,col,w,out,0)

def couple(a,b,sk,ha,hb):
    """手をつなぐ 2 人（影絵。中心が 0,0）"""
    s=line('M-52,-40 Q-28,18 0,22 Q28,18 52,-40',a,15)
    s+=line('M-92,-40 Q-120,-6 -116,34',a,15)+line('M92,-40 Q120,-6 116,34',b,15)
    s+=grp(person(a,sk,ha,'none',style=0),'translate(-72,130) scale(.88)')
    s+=grp(person(b,sk,hb,'none',style=1),'translate(72,130) scale(.8)')
    s+=line('M-40,-12 Q-20,14 0,18 Q20,14 40,-8',sk,13)
    return s

def photo(w,h,inner,border=C,b=None,extra=''):
    b=b or w*.055
    cid='c%d'%random.randrange(10**9)
    return (f'<defs><clipPath id="{cid}"><rect x="{-w/2}" y="{-h/2}" width="{w}" height="{h}"/></clipPath></defs>'
      +rect(-w/2-b,-h/2-b,w+2*b,h+b*3.4,border,2)+f'<g clip-path="url(#{cid})">{inner}</g>{extra}')
def snap(k,w,h,sky,land,mark):
    """小さな写真の絵柄"""
    s=rect(-w/2,-h/2,w,h,sky)
    if k==0: s+=circ(w*.18,-h*.12,h*.17,mark)+path(f'M{-w/2},{h*.12} L{-w*.2},{-h*.18} L{w*.05},{h*.14} L{w*.25},{-h*.04} L{w/2},{h*.2} V{h/2} H{-w/2} Z',land)
    if k==1: s+=path(f'M{-w/2},{h*.24} Q0,{h*.06} {w/2},{h*.24} V{h/2} H{-w/2} Z',land)+grp(person(land,mark,land,'none'),f'translate(0,{h*.38}) scale({h/390})')
    if k==2: s+=path(f'M{-w*.28},{h/2} V{-h*.02} L0,{-h*.32} L{w*.28},{-h*.02} V{h/2} Z',land)+rect(-w*.07,h*.16,w*.14,h*.36,mark)
    if k==3: s+=rect(-w*.035,-h*.02,w*.07,h*.6,land)+circ(0,-h*.12,h*.24,land)+circ(-w*.14,h*.0,h*.15,land)+circ(w*.14,h*.0,h*.15,land)+rect(-w/2,h*.36,w,h*.2,mark)
    if k==4: s+=rect(-w/2,h*.3,w,h*.3,mark)+path(f'M{-w*.12},{h*.34} C{-w*.14},{h*.02} {w*.02},{-h*.06} {w*.05},{h*.06} C{w*.14},{h*.14} {w*.13},{h*.3} {w*.12},{h*.34} Z',land)+circ(-w*.05,-h*.1,h*.15,land)+path(f'M{-w*.05-h*.15},{-h*.1} l{h*.01},{-h*.22} l{h*.12},{h*.1} h{h*.06} l{h*.11},{-h*.1} l{h*.01},{h*.22} Z',land)+line(f'M{w*.1},{h*.3} q{w*.14},{0} {w*.12},{-h*.22}',land,h*.05)
    if k==5: s+=rect(-w/2,h*.22,w,h*.4,mark)+path(f'M{-w*.24},{h*.14} H{w*.24} L{w*.15},{h*.34} H{-w*.15} Z',land)+line(f'M0,{h*.14} V{-h*.38}',land,h*.035)+path(f'M{w*.03},{-h*.36} L{w*.2},{h*.06} H{w*.03} Z',land)+path(f'M{-w*.03},{-h*.26} L{-w*.14},{h*.06} H{-w*.03} Z',mark)
    return s

def cloud(pts,col): return ''.join(circ(x,y,r,col) for x,y,r in pts)
def sleeve(x,y,deg,w,col,trim,L=700):
    """そで。口が (x,y)、deg の向きへのびる"""
    return grp(rect(-w/2,0,w,L,col)+rect(-w/2-7,-6,w+14,38,trim,6),f'translate({x},{y}) rotate({deg})')
def swirl(x,y,r,col,w,turn=1.6,flip=1,rot=0):
    d=''; n=60
    for i in range(n+1):
        t=i/n; a=rot+t*turn*2*math.pi*flip; q=r*(1-.86*t)
        d+=('M' if i==0 else 'L')+f'{x+math.cos(a)*q:.1f},{y+math.sin(a)*q:.1f}'
    return line(d,col,w)
def house(x,y,w,h,wall,roof,win,chim=True):
    s=''
    if chim: s+=rect(x+w*.68,y-h-w*.36,w*.1,w*.3,roof)
    s+=rect(x,y-h,w,h+6,wall)+path(f'M{x-w*.1},{y-h} L{x+w/2},{y-h-w*.46} L{x+w*1.1},{y-h} Z',roof)
    for i in range(2): s+=rect(x+w*(.18+.4*i),y-h*.72,w*.2,h*.26,win,2)
    return s
def tower(x,y,wall,roof,face,ink,hands,trim):
    s=path(f'M{x-88},{y} L{x-72},{y-560} H{x+72} L{x+88},{y} Z',wall)
    s+=rect(x-94,y-590,188,34,trim)+rect(x-84,y-800,168,214,wall)+rect(x-100,y-822,200,28,trim)
    s+=path(f'M{x-104},{y-820} L{x},{y-980} L{x+104},{y-820} Z',roof)+line(f'M{x},{y-976} V{y-1010}',roof,8)
    s+=circ(x,y-694,82,ink)+circ(x,y-694,70,face)
    for i in range(12):
        a=i*math.pi/6; r0=52 if i%3 else 46
        s+=line(f'M{x+math.sin(a)*r0:.1f},{y-694-math.cos(a)*r0:.1f} L{x+math.sin(a)*60:.1f},{y-694-math.cos(a)*60:.1f}',ink,5 if i%3 else 8)
    h,m=hands
    s+=line(f'M{x},{y-694} l{math.sin(h)*30:.1f},{-math.cos(h)*30:.1f}',ink,11)+line(f'M{x},{y-694} l{math.sin(m)*48:.1f},{-math.cos(m)*48:.1f}',ink,7)+circ(x,y-694,8,ink)
    for k in range(3): s+=rect(x-14,y-470+k*140,28,52,ink,14)
    return s

def page(n,body,bg):
    seed=n*7
    return f'''<!DOCTYPE html><html><body style="margin:0;background:{bg};overflow:hidden"><svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}"><defs>
<filter id="paper" x="-45%" y="-45%" width="190%" height="190%" color-interpolation-filters="sRGB"><feTurbulence type="fractalNoise" baseFrequency="0.035" numOctaves="3" seed="{seed}" result="n"/><feDisplacementMap in="SourceGraphic" in2="n" scale="7" xChannelSelector="R" yChannelSelector="G" result="d"/><feDropShadow in="d" dx="5" dy="9" stdDeviation="7" flood-color="#0A0E1A" flood-opacity=".5"/></filter>
<filter id="flat" x="-45%" y="-45%" width="190%" height="190%" color-interpolation-filters="sRGB"><feTurbulence type="fractalNoise" baseFrequency="0.035" numOctaves="3" seed="{seed+1}" result="n"/><feDisplacementMap in="SourceGraphic" in2="n" scale="7" xChannelSelector="R" yChannelSelector="G"/></filter>
<filter id="grain" x="0" y="0" width="100%" height="100%" color-interpolation-filters="sRGB"><feTurbulence type="fractalNoise" baseFrequency="0.75" numOctaves="2" seed="{seed+2}"/><feColorMatrix values="0 0 0 0 .5  0 0 0 0 .5  0 0 0 0 .5  1.6 0 0 0 -.62"/></filter>
<filter id="wood" x="0" y="0" width="100%" height="100%" color-interpolation-filters="sRGB"><feTurbulence type="fractalNoise" baseFrequency="0.0035 0.16" numOctaves="4" seed="{seed+3}"/><feColorMatrix values="0 0 0 0 .1  0 0 0 0 .12  0 0 0 0 .2  0 2.6 0 0 -1.25"/></filter>
<radialGradient id="vig" cx="50%" cy="48%" r="75%"><stop offset=".6" stop-color="#0A0E1A" stop-opacity="0"/><stop offset="1" stop-color="#0A0E1A" stop-opacity=".38"/></radialGradient></defs>
<rect width="{W}" height="{H}" fill="{bg}"/><g transform="translate(-29,-16) scale(1.03)">{body}</g>
<rect width="{W}" height="{H}" filter="url(#wood)" opacity=".3"/><rect width="{W}" height="{H}" filter="url(#grain)" opacity=".2"/><rect width="{W}" height="{H}" fill="url(#vig)"/></svg></body></html>'''

def p1():
    random.seed(1); s=''
    rays=''.join(path(f'M960,470 L{960+1500*math.cos(a-.05):.0f},{470+1500*math.sin(a-.05):.0f} L{960+1500*math.cos(a+.05):.0f},{470+1500*math.sin(a+.05):.0f} Z',GD) for a in [i*math.pi/12+.06 for i in range(24)])
    s+=g(rays,'flat','',.55)
    back=[(960,300,330),(560,330,200),(1360,320,210),(380,250,130),(1560,240,140),(700,170,200),(1230,150,210),(960,560,230),(760,560,130),(1160,560,130)]
    s+=g(cloud(back,GD))
    mid=[(960,310,270),(640,320,160),(1290,310,165),(770,190,160),(1160,180,170),(960,590,150),(860,560,120),(1070,560,120),(500,270,90),(1430,260,95)]
    s+=g(cloud(mid,G)+swirl(500,300,74,GD,14,1.5,1,2)+swirl(1435,290,76,GD,14,1.5,-1,1)+swirl(660,410,66,GD,13,1.4,-1,0)+swirl(1270,405,64,GD,13,1.4,1,3)+swirl(960,640,52,GD,12,1.3,1,4))
    ph=photo(430,300,rect(-215,-150,430,300,GP)+circ(0,-40,120,G)+path('M-215,92 Q0,62 215,92 V160 H-215 Z',GD)+grp(couple(N,N,C,N,NM),'translate(0,14) scale(.93)'))
    s+=g(ph,'paper','translate(960,300) rotate(-4)')
    # 手（後ろの指 → カメラ → 親指）
    def hand():
        t=limb('M470,1080 L566,980',C,160,N)+sleeve(505,1040,43,200,NL,G)
        t+=path('M560,900 C600,850 720,850 800,900 L960,960 C930,1050 760,1060 620,1040 C540,1020 520,950 560,900 Z',C)
        for y,x in ((1002,940),(968,975),(934,985)): t+=limb(f'M640,{y-14} Q800,{y+26} {x},{y}',C,40,N,5)
        return t
    s+=g(hand())+g(hand(),'paper','translate(1920,0) scale(-1,1)')
    s+=g(camera(N,C,G,N,C),'paper','translate(960,800) scale(1.08)')
    def thumb(): return limb('M610,950 Q640,860 742,836',C,56,N,5)+line('M728,822 Q750,820 756,832',CM,5)
    s+=g(thumb())+g(thumb(),'paper','translate(1920,0) scale(-1,1)')
    root=path('M572,935 L640,925 L634,985 L580,990 Z',C,f'stroke="{C}" stroke-width="16" stroke-linejoin="round"')
    s+=g(root,'flat')+g(root,'flat','translate(1920,0) scale(-1,1)')
    st=''.join(path(f'M{x},{y-r} Q{x},{y} {x+r},{y} Q{x},{y} {x},{y+r} Q{x},{y} {x-r},{y} Q{x},{y} {x},{y-r} Z',G) for x,y,r in [(230,560,26),(330,720,16),(1690,540,24),(1600,700,17),(160,260,16),(1770,250,18),(1500,620,12),(420,600,12)])
    return page(1,s+g(st,'flat'),N)

def town(sky,sun,far,near,win,ground,twr,hands,face,ghost=False):
    s=''
    s+=g(circ(1240,330,250,sun))
    s+=g(path('M0,640 Q300,520 640,610 T1300,590 T1920,620 V1080 H0 Z',far))
    hs=house(60,820,210,190,near,twr,win)+house(330,800,170,150,near,twr,win,False)+house(1420,810,190,170,near,twr,win)+house(1680,830,230,210,near,twr,win)+house(560,790,150,120,near,twr,win,False)
    return s,hs
def p2():
    random.seed(2)
    s=''; rays=''.join(path(f'M960,330 L{960+1500*math.cos(a-.045):.0f},{330+1500*math.sin(a-.045):.0f} L{960+1500*math.cos(a+.045):.0f},{330+1500*math.sin(a+.045):.0f} Z',GP) for a in [i*math.pi/12 for i in range(24)])
    s+=g(rays,'flat','',.6)+g(circ(960,330,250,C))
    s+=g(path('M0,640 Q300,540 640,620 T1300,600 T1920,630 V1080 H0 Z',GD))
    s+=g(tower(0,0,N,NM,C,N,(math.radians(305),math.radians(60)),NL),'paper','translate(960,800) scale(.77)')
    s+=g(house(40,820,230,200,N,NM,G)+house(330,800,190,160,NL,N,G,False)+house(1400,805,200,170,NL,N,G,False)+house(1660,825,230,210,N,NM,G))
    s+=g(path('M0,800 Q500,760 960,784 T1920,800 V1080 H0 Z',C)+path('M0,1010 Q700,960 1920,1020 V1080 H0 Z',CD))
    flags=line('M150,470 Q560,640 960,430',N,4)+line('M960,430 Q1380,640 1790,470',N,4)
    for i in range(1,9):
        t=i/9
        for (x0,y0,x1,y1,x2,y2) in ((150,470,560,640,960,430),(960,430,1380,640,1790,470)):
            x=(1-t)**2*x0+2*t*(1-t)*x1+t*t*x2; y=(1-t)**2*y0+2*t*(1-t)*y1+t*t*y2
            flags+=path(f'M{x-17:.0f},{y:.0f} h34 l-17,38 Z',[C,N][i%2])
    s+=g(flags)
    cam=lambda: grp(camera(N,C,G,N,C),'scale(.2)')
    small=lambda k,sk=GP,la=N,mk=G: photo(92,64,snap(k,92,64,sk,la,mk),C,6)
    def P(x,y,sc,*a,fl=1,**k): return g(person(*a,**k),'paper',f'translate({x},{y}) scale({sc*fl},{sc})')
    # 左：撮る人と、撮られる 2 人
    s+=P(250,985,1.12,N,C,NM,'smile',look=8,band=G,style=3,front=arm('M44,-150 Q86,-150 88,-190',NM,N)+arm('M-34,-140 Q30,-110 78,-176',NM,N)+grp(cam(),'translate(92,-212)'))
    s+=P(520,940,1.0,G,C,N,'smile',look=-6,band=C,style=1,arms=arm('M-36,-150 Q-86,-190 -80,-246',GD,N))
    s+=P(650,950,.94,NL,C,N,'smile',look=-6,band=G,style=0,arms=arm('M36,-150 Q84,-196 78,-250',NM,N)+arm('M-36,-150 Q-74,-120 -92,-150',NM,N))
    # 真ん中：写真を見せ合う 3 人
    s+=P(960,1010,1.2,G,C,NM,'smile',look=0,band=N,style=2,front=arm('M-36,-150 Q-60,-90 -30,-86',GD,N)+arm('M36,-150 Q60,-90 30,-86',GD,N)+grp(small(1),'translate(0,-100) scale(1.1)'))
    s+=P(1130,980,1.0,N,C,NM,'smile',look=-12,band=G,style=1,arms=arm('M-36,-150 Q-80,-120 -104,-128',NM,N))
    # 右：子どもと、カメラを向ける人
    s+=P(1330,960,.72,G,C,N,'smile',look=6,style=0,front=arm('M34,-150 Q80,-190 74,-236',GD,N)+grp(small(0),'translate(92,-296) rotate(10) scale(1.2)'))
    s+=P(1475,965,1.06,NL,C,N,'smile',look=-8,band=G,style=1,arms=arm('M-36,-150 Q-80,-150 -96,-118',NM,N)+arm('M36,-150 Q66,-110 40,-80',NM,N))
    s+=P(1700,985,1.08,N,C,NM,'smile',look=-8,band=C,style=3,front=arm('M-44,-150 Q-86,-150 -88,-190',NM,N)+arm('M34,-140 Q-30,-110 -78,-176',NM,N)+grp(cam(),'translate(-92,-212)'))
    return page(2,s,G)

def p3():
    random.seed(5); s=''
    rays=''.join(path(f'M960,600 L{960+1500*math.cos(a-w):.0f},{600+1500*math.sin(a-w):.0f} L{960+1500*math.cos(a+w):.0f},{600+1500*math.sin(a+w):.0f} Z',NL) for a,w in [(i*math.pi/16+.04,.03+.03*(i%3)) for i in range(32)])
    s+=g(rays,'flat')
    items=[]
    for ring,(r,n,sz) in enumerate([(930,17,1.25),(690,14,1.12),(480,11,.98),(330,8,.8)]):
        for i in range(n):
            a=2*math.pi*(i+random.uniform(-.22,.22))/n+ring*.5
            x=960+r*math.cos(a)*1.12; y=560+r*math.sin(a)*.8
            if y>830 and 480<x<1440: continue
            items.append((x,y,sz*random.uniform(.9,1.12),math.degrees(a)+90+random.uniform(-32,32)))
    for i,(x,y,sz,ro) in enumerate(items):
        gold=i%5==1
        sk,la,mk=(G,N,C) if gold else [(CD,N,C),(NM,N,C),(CM,N,C)][i%3]
        ro=((ro+90)%180-90)*.5
        s+=g(photo(200,140,snap(random.randrange(6),200,140,sk,la,mk),C,11),'paper',f'translate({x:.0f},{y:.0f}) rotate({ro:.0f}) scale({sz:.2f})')
    def slv(): return limb('M420,1000 L560,860',C,190,N,6)+path('M520,960 C470,860 500,700 600,640 L780,640 V960 Z',C)+sleeve(455,985,43,236,NM,CD)
    s+=g(slv())+g(slv(),'paper','translate(1920,0) scale(-1,1)')
    s+=g(camera(N,C,GD,N,C),'paper','translate(960,760) scale(1.62)')
    def fingers(right):
        t=''
        for k,(y,x) in enumerate(((690,756),(762,776),(834,770),(902,744))): 
            t+=limb(f'M596,{y+8} Q680,{y-10} {x},{y}',C,58,N,6)+line(f'M{x+4},{y-16} Q{x+20},{y-4} {x+10},{y+10}',CM,5)
        t+= limb('M610,650 Q640,520 742,512',C,58,N,6) if right else limb('M604,640 Q640,560 700,560',C,56,N,6)
        return t
    s+=g(fingers(True))+g(fingers(False),'paper','translate(1920,0) scale(-1,1)')
    root=path('M568,665 L630,652 L618,690 L618,920 L576,925 Z',C,f'stroke="{C}" stroke-width="16" stroke-linejoin="round"')
    s+=g(root,'flat')+g(root,'flat','translate(1920,0) scale(-1,1)')
    # シャッターを押し続ける印
    return page(3,s,N)

def p4():
    random.seed(11); s=''
    s+=g(path('M0,800 H1920 V1080 H0 Z',NL))
    s+=g(ell(960,960,860,120,'#121726'),'flat','',.7)
    # 山：下から順に積む。底の 1 枚だけ淡い金
    s+=g(photo(300,205,rect(-150,-103,300,206,GP)+circ(0,-20,70,G)+grp(couple(N,N,C,N,NM),'translate(0,8) scale(.62)'),GP,16),'paper','translate(330,905) rotate(-11)')
    rows=[(985,13,820,40),(925,12,700,34),(860,10,560,34),(790,8,420,30),(720,6,290,28),(655,4,170,24),(600,2,70,14)]
    first=True
    for y,n,hw,j in rows:
        xs=[-hw+2*hw*i/(n-1) for i in range(n)]; random.shuffle(xs)
        for x in xs:
            X=960+x+random.uniform(-j,j)
            if y>780 and X<520: 
                if y<950: continue
                y0=1050
                s+=g(photo(240,168,snap(random.randrange(6),240,168,CM,N,C),C,13),'paper',f'translate({X:.0f},{y0+random.uniform(0,30):.0f}) rotate({random.uniform(-24,24):.0f})'); continue
            sk,la,mk=random.choice([(CM,N,C),(NM,N,C),(CD,N,NM),(N,NM,C),(CM,NL,C)])
            back=random.random()<.16
            inner=rect(-120,-84,240,168,CD) if back else snap(random.randrange(6),240,168,sk,la,mk)
            s+=g(photo(240,168,inner,C if not back else CD,13),'paper',f'translate({X:.0f},{y+random.uniform(-16,16):.0f}) rotate({random.uniform(-38,38):.0f})')
    # 落ちる 1 枚
    s+=g(photo(250,175,snap(1,250,175,CM,N,C),C,14),'paper','translate(1050,420) rotate(-17)')
    s+=g(''.join(line(d,NM,7) for d in ('M868,290 Q856,340 868,386','M918,236 Q908,276 914,306','M1238,470 Q1250,510 1240,552')),'flat')
    # 手（上の右から。指はもう離している）
    h=limb('M1560,128 L1440,196',C,150,N,6)
    h+=path('M1500,90 C1400,80 1300,130 1270,200 C1290,290 1400,320 1500,270 Z',C)
    for d in ('M1300,176 Q1200,168 1120,196','M1296,216 Q1200,226 1130,272','M1310,250 Q1240,280 1186,340','M1350,270 Q1300,320 1268,376'): h+=limb(d,C,48,N,6)
    h+=limb('M1420,250 Q1430,330 1380,394',C,54,N,6)+sleeve(1530,120,239,214,NM,CD)
    s+=g(h)
    return page(4,s,N)

def p5():
    random.seed(21); s=''
    s+=g(path('M0,0 H1920 V1080 H0 Z M960,-60 C420,-60 180,260 200,600 C220,960 560,1130 960,1130 C1380,1130 1700,940 1720,580 C1740,230 1480,-60 960,-60 Z',CD,'fill-rule="evenodd"'))
    # 煙（右上へ）
    sm=[(1330,250,86),(1420,190,100),(1530,150,118),(1650,90,140),(1790,40,170),(1460,290,58),(1590,260,70),(1730,210,84)]
    s+=g(cloud(sm,NM))
    s+=g(cloud([(1300,268,52),(1392,214,66),(1500,168,80),(1620,112,92),(1750,66,104)],N)+swirl(1400,216,40,NM,9,1.4,1,1)+swirl(1625,116,62,NM,11,1.5,-1,3))
    s+=g(line('M1220,330 C1300,300 1330,210 1440,200 S1580,90 1700,96',GP,20)+line('M1250,372 C1340,360 1400,280 1500,270 S1660,190 1760,200',G,11)+line('M1200,280 C1240,230 1290,190 1370,130 S1500,40 1580,30',G,9),'flat')
    w,h=760,530
    m='<defs><mask id="gone"><rect x="-600" y="-500" width="1200" height="1200" fill="#fff"/>'
    m+='<path d="M130,-420 C150,-250 190,-240 210,-190 C236,-150 280,-160 300,-110 C330,-60 372,-90 470,-60 V-420 Z" fill="#000"/>'
    for i in range(70):
        t=random.random(); x=140+t*300; y=-300+t*250+random.gauss(24,34); r=random.uniform(8,30)*(1-.2*t)
        m+=f'<rect x="{x-r:.0f}" y="{y-r:.0f}" width="{2*r:.0f}" height="{2*r:.0f}" transform="rotate({random.randrange(90)} {x:.0f} {y:.0f})" fill="#000"/>'
    m+='</mask></defs>'
    inner=rect(-w/2,-h/2,w,h,CM)+circ(0,-60,200,CD)+path(f'M{-w/2},150 Q0,110 {w/2},150 V{h/2} H{-w/2} Z',NM)+grp(couple(N,N,C,N,NL),'translate(-10,34) scale(1.62)')
    ph=m+f'<g mask="url(#gone)">{photo(w,h,inner,"#F6F1E7",30)}</g>'
    # 後ろの指
    def back():
        t=limb('M340,960 L450,840',N,180,C,0)+path('M400,930 C350,810 430,700 560,690 L720,900 L600,980 Z',N)
        return t+sleeve(385,915,41,226,NL,NM)
    s+=g(back())+g(back(),'paper','translate(1920,0) scale(-1,1)')
    s+=g(ph,'paper','translate(960,545) rotate(-2)')
    def thumb(): return limb('M470,900 Q520,770 672,742',N,80,CD,6)+path('M420,880 L512,850 L520,930 L440,950 Z',N,f'stroke="{N}" stroke-width="24" stroke-linejoin="round"')+line('M654,722 Q682,722 690,744',NM,6)
    s+=g(thumb())+g(thumb(),'paper','translate(1920,0) scale(-1,1)')
    fr=''
    for i in range(110):
        t=random.random()**.8; x=1160+t*640+random.gauss(0,46); y=400-t*350+random.gauss(0,64); r=(1-t)*15+3
        col=random.choice([N,N,NM,CM,G if t<.75 else CM])
        fr+=f'<rect x="{x-r:.0f}" y="{y-r:.0f}" width="{2*r:.0f}" height="{2*r*random.uniform(.6,1):.0f}" transform="rotate({random.randrange(90)} {x:.0f} {y:.0f})" fill="{col}"/>'
    s+=g(fr,'flat')
    s+=g(''.join(circ(x,y,r,N) for x,y,r in [(1240,470,9),(1290,520,6),(1330,440,11),(1385,500,5)]),'flat')
    return page(5,s,C)

def p6():
    random.seed(31); s=''
    s+=g(circ(960,330,300,NL),'flat')+g(circ(960,330,220,NM),'flat')
    s+=g(path('M0,640 Q300,540 640,620 T1300,600 T1920,630 V1080 H0 Z',NL))
    s+=g(tower(0,0,CM,CD,C,N,(math.radians(305),math.radians(60)),CD),'paper','translate(960,800) scale(.77)')
    dark='#121726'
    s+=g(house(40,820,230,200,dark,NM,N)+house(330,800,190,160,NL,dark,N,False)+house(1400,805,200,170,NL,dark,N,False)+house(1660,825,230,210,dark,NM,N))
    s+=g(path('M0,800 Q500,760 960,784 T1920,800 V1080 H0 Z',CM)+path('M0,1010 Q700,960 1920,1020 V1080 H0 Z',mix(CM,N,.2)))
    # 長い影
    ppl=[(250,985,1.12,N,NM,3,None),(520,940,1.0,NM,N,1,None),(690,968,.94,NL,N,0,None),(985,1012,1.2,NM,N,2,None),(1180,960,1.0,N,NM,1,None),(1350,1000,.72,NM,N,0,None),(1500,950,1.1,C,N,0,None),(1720,990,1.08,N,NM,3,None)]
    s+=g(''.join(path(f'M{x-60*z:.0f},{y} L{x+60*z:.0f},{y} L{x+(x-960)*.22+40*z:.0f},{y+190*z:.0f} L{x+(x-960)*.22-40*z:.0f},{y+190*z:.0f} Z',N) for x,y,z,*_ in ppl),'flat','',.3)
    for x,y,z,b,hr,st,_ in ppl:
        ar=NL if b in(N,) else mix(b,N,.25)
        s+=g(person(b,C,hr,'none',style=st,arms=arm('M-40,-160 Q-58,-110 -54,-66',ar,N,20)+arm('M40,-160 Q58,-110 54,-66',ar,N,20)),'paper',f'translate({x},{y}) scale({z})')
    # 落ちたままのカメラと写真
    s+=g(camera(N,CM,NM,N,CM),'paper','translate(820,1030) rotate(14) scale(.2)')
    for x,y,r,k in ((400,1030,-16,0),(1110,1046,22,3),(1610,1040,-8,2)): s+=g(photo(92,62,snap(k,92,62,CM,N,CD),C,6),'paper',f'translate({x},{y}) rotate({r}) scale(1,.72)')
    return page(6,s,N)
for i,f in enumerate((p1,p2,p3,p4,p5,p6),1):
    if len(sys.argv)<2 or str(i) in sys.argv[1:]: open(f'p{i}.html','w',encoding='utf-8').write(f())
