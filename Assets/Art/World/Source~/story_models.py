# 跳ね橋・住人・最後のヌシの枠と戦いの場。world_landmarks.py の部品を使う。-Y が正面（Unity では +Z）、Z が上
import sys, os, re
HERE=os.path.dirname(os.path.abspath(__file__))
src=open([p for p in(HERE+'/world.py',HERE+'/world_landmarks.py') if os.path.exists(p)][0],encoding='utf-8').read()
exec(src[:src.index("ALL={'GiantFrame'")])
PAL={'Skin':(.72,.5,.3),'Cloth':(.12,.2,.36),'ClothCream':(.74,.66,.5),'ClothBlue':(.12,.2,.36)}
for n,c in PAL.items():
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*c,1); b.inputs['Roughness'].default_value=.8; MATS[n]=m
# ---------- 跳ね橋 ----------
L=15.2; HW=2.2
def bridge_leaf():
    A=Asset('DrawbridgeLeaf'); p=bmesh.new(); n=34
    for i in range(n):
        y=-(i+.5)*L/n; w=2*HW+J(.06); box(p,(J(.02),y,-.07+J(.008)),(w,L/n-.025,.14),(J(.4),J(.25),J(.35)))
    A.add(p,'Wood',.018,1)
    b=bmesh.new()
    for x in(-1.75,-.6,.6,1.75): box(b,(x,-L/2,-.32),(.3,L-.1,.36))
    for y in(-.4,-L*.33,-L*.66,-L+.35): box(b,(0,y,-.58),(2*HW-.1,.3,.2))
    for sx in(-1,1): box(b,(sx*(HW-.1),-L/2,.13),(.2,L-.3,.24))
    A.add(b,'Wood',.03,1)
    g=bmesh.new()
    for y in(-.5,-L*.25,-L*.5,-L*.75,-L+.2):
        box(g,(0,y,.012),(2*HW+.1,.16,.03))
        for sx in(-1,1):
            box(g,(sx*(HW+.05),y,.03),(.05,.16,.7))
            for k in(-1.6,-.8,0,.8,1.6): lathe(g,[(.001,-.04),(.035,-.03),(.045,0),(.001,0)],8,T(k,y,.03)@Matrix.Rotation(math.radians(90),4,'X').inverted())
    for sx in(-1,1):   # 鎖をつなぐ輪
        lathe(g,[(.1,-.035),(.17,-.035),(.17,.035),(.1,.035)],16,T(sx*(HW+.1),-L+.6,.3)@Matrix.Rotation(math.radians(90),4,'Z')); box(g,(sx*(HW+.1),-L+.6,.1),(.09,.3,.24))
    A.add(g,'Iron',.008,1); return A.done()
def bridge_gate():
    """ちょうつがいのところに立つ、2 本の塔とはり。原点は道の真ん中で、橋の床の高さ"""
    A=Asset('DrawbridgeGate'); s=bmesh.new(); d=bmesh.new(); cx=HW+1.35
    for sx in(-1,1):
        masonry(s,sx*cx,.5,2.1,2.4,-3.6,7.4,.62,1.05,.5,.03); box(d,(sx*cx,.5,-1.7),(2.5,2.8,3.6),None,.94); box(d,(sx*cx,.5,.3),(2.3,2.6,.34))
        slabs(s,sx*cx,.5,2.6,2.9,7.62,1.3,.3)
        for ox in(-1,1):
            for oy in(-1,1): box(s,(sx*cx+ox*.95,.5+oy*1.1,7.95),(.62,.62,.7),(J(1),J(1),J(2)),.92)
        box(d,(sx*cx,.5,8.05),(1.5,1.8,.9),None,.25)
    box(d,(0,.5,-1.9),(2*cx,2.6,3.6))
    A.add(d,'StoneDark',.05,1); A.add(s,'Stone',.035,1)
    w=bmesh.new()
    for y in(-.25,1.15): box(w,(0,y,6.35),(2*cx-1.6,.34,.42),(0,J(.4),0))
    box(w,(0,-.25,5.75),(2*cx-1.8,.22,.26))
    for sx in(-1,1):
        box(w,(sx*(HW-.55),-.25,5.95),(1.5,.24,.26),(0,sx*42,0)); box(w,(sx*(HW+.12),-1.05,6.75),(.3,2.0,.34)); box(w,(sx*(HW+.12),-.75,6.25),(.22,1.2,.22),(42,0,0))
    # 屋根つきの巻き上げ台
    for x in(-1.4,-.5,.5,1.4): box(w,(x,.45,6.62),(.7,1.7,.09),(J(.6),0,J(.6)))
    A.add(w,'Wood',.03,1)
    i=bmesh.new()
    for sx in(-1,1):
        M=T(sx*(HW+.12),-1.95,6.75)@Matrix.Rotation(math.radians(90),4,'Z'); lathe(i,[(.05,-.13),(.36,-.13),(.36,-.08),(.29,-.05),(.29,.05),(.36,.08),(.36,.13),(.05,.13)],22,M); 
        for q in(-.19,.19): box(i,(sx*(HW+.12)+q,-1.75,6.75),(.05,.62,.26))
    lathe(i,[(.001,-1.7),(.13,-1.7),(.13,1.7),(.001,1.7)],16,T(0,.45,7.0)@Matrix.Rotation(math.radians(90),4,'Z'))
    for x in(-1.1,1.1): lathe(i,[(.1,-.32),(.3,-.32),(.3,-.26),(.2,-.24),(.2,.24),(.3,.26),(.3,.32),(.1,.32)],20,T(x,.45,7.0)@Matrix.Rotation(math.radians(90),4,'Z'))
    A.add(i,'Iron',.01,1,True)
    e=bmesh.new(); lathe(e,[(.001,-.1),(.34,-.06),(.4,0),(.4,.08),(.001,.08)],24,T(0,-.5,6.35)); A.add(e,'Gold',.01,1,True)
    return A.done()
def bridge_landing():
    """向こう岸の受け"""
    A=Asset('DrawbridgeLanding'); s=bmesh.new(); d=bmesh.new()
    box(d,(0,0,-1.9),(5.6,2.4,3.4),None,.96); masonry(s,0,0,5.8,2.6,-3.4,-.32,.6,1.1,.5,.03); slabs(s,0,0,6.2,3.0,-.02,1.55,.32)
    for sx in(-1,1):
        box(s,(sx*2.75,.6,.55),(.7,.8,1.2),(J(1),J(1),J(2)),.86); box(s,(sx*2.75,.6,1.22),(.86,.96,.18))
    A.add(d,'StoneDark',.05,1); A.add(s,'Stone',.035,1)
    g=bmesh.new()
    for sx in(-1,1): lathe(g,[(.001,-.2),(.12,-.17),(.2,-.02),(.17,.12),(.06,.2),(.001,.22)],16,T(sx*2.75,.6,1.5)@Matrix.Rotation(math.radians(90),4,'X'))
    A.add(g,'Brass',.006,1,True); return A.done()
def chain_link():
    A=Asset('ChainLink'); g=bmesh.new(); R=[]; r=.032; N=20; hl=.1; w=.075   # 長さは Y
    pts=[]
    for i in range(N):
        a=2*math.pi*i/N; x=w*math.cos(a); y=w*math.sin(a); y+=hl*(1 if y>=0 else -1); pts.append(Vector((x,y,0)))
    for i,p in enumerate(pts):
        t=(pts[(i+1)%N]-pts[i-1]).normalized(); n=Vector((-t.y,t.x,0)); R.append([g.verts.new(p+n*r*math.cos(b)+Vector((0,0,r*math.sin(b)))) for b in[2*math.pi*k/8 for k in range(8)]])
    for i in range(N):
        a,b=R[i],R[(i+1)%N]
        for k in range(8): g.faces.new((a[k],a[(k+1)%8],b[(k+1)%8],b[k]))
    A.add(g,'Iron',0,1,True); return A.done()
def photo_mark():
    """住人の頭の上に出す、写真の枠の印"""
    A=Asset('PhotoMark'); g=bmesh.new(); sweep_rect(g,.17,.13,[(0,-.03),(.045,-.045),(.06,0),(.045,.045),(0,.03)]); A.add(g,'Gold',.006,1,True)
    p=bmesh.new(); box(p,(0,0,0),(.33,.02,.25)); A.add(p,'ClothCream')
    k=bmesh.new(); box(k,(0,0,-.03),(.16,.05,.1)); box(k,(-.04,0,.03),(.05,.05,.03)); A.add(k,'ClothBlue',.012,2); c=bmesh.new(); lathe(c,[(.001,-.036),(.03,-.036),(.036,0),(.03,.036),(.001,.036)],16,T(0.01,0,-.03)); A.add(c,'Gold',0,1,True); return A.done()
# ---------- 最後のヌシ ----------
def boss_frame():
    A=Asset('EternalFrame'); hw,hh,cz=3.25,2.95,3.75
    M0=lambda y:y+1.35
    b=bmesh.new(); prof=[(.18,M0(-.3)),(.3,M0(-.5)),(.62,M0(-.5)),(.72,M0(-.28)),(.72,M0(.3)),(.18,M0(.3))]
    def run(hz,sg,a,bb):
        R=[]
        for t in(a,bb): R.append([b.verts.new((t,y,cz+sg*(hh+d)) if hz else (sg*(hw+d),y,cz+t)) for d,y in prof])
        n=len(prof); b.faces.new(R[0]); b.faces.new(R[1][::-1])
        for k in range(n): b.faces.new((R[0][k],R[1][k],R[1][(k+1)%n],R[0][(k+1)%n]))
    for hz,half,cnt in((True,hw,5),(False,hh,5)):
        for sg in(-1,1):
            for i in range(cnt): e=half-.35; run(hz,sg,-e+2*e*i/cnt+.012,-e+2*e*(i+1)/cnt-.012)
    A.add(b,'StoneDark',.03,1)
    g=bmesh.new(); sweep_rect(g,hw,hh,[(0,M0(-.12)),(0,M0(-.42)),(.08,M0(-.52)),(.17,M0(-.46)),(.2,M0(-.3)),(.2,M0(.25)),(0,M0(.25))],0,cz); sweep_rect(g,hw,hh,[(.38,M0(-.48)),(.42,M0(-.58)),(.52,M0(-.58)),(.56,M0(-.48))],0,cz); A.add(g,'Gold',.012,1,True)
    c=bmesh.new()
    for sx in(-1,1):
        for sz in(-1,1): box(c,(sx*(hw+.42),M0(-.02),cz+sz*(hh+.42)),(1.3,1.0,1.3),(0,45,0)); box(c,(sx*(hw+.42),M0(0),cz+sz*(hh+.42)),(1.36,.8,1.36))
    A.add(c,'StoneDark',.07,2)
    r=bmesh.new()
    for sx in(-1,1):
        for sz in(-1,1): lathe(r,[(.36,0),(.36,-.1),(.31,-.15),(.26,-.1),(.26,0)],24,T(sx*(hw+.42),M0(-.5),cz+sz*(hh+.42)))
    # 時計の刻みと、上の飾り
    for i in range(12):
        a=2*math.pi*i/12; vx,vz=math.sin(a),math.cos(a); t=min((hw+.1)/max(abs(vx),1e-6),(hh+.1)/max(abs(vz),1e-6)); box_m(r,T(vx*t*.97,M0(-.5),cz+vz*t*.97)@Matrix.Rotation(a,4,'Y'),(.09,.1,.34 if i%3 else .5))
    for k in range(7):   # 光る王冠のような枝
        a=math.radians(-54+18*k); ln=.75+.5*math.cos(a*1.6); box_m(r,T(math.sin(a)*1.6,M0(0),cz+hh+.1+math.cos(a)*1.0+ln*.32)@Matrix.Rotation(a,4,'Y'),(.13,.16,ln))
    A.add(r,'Gold',.015,1,True)
    # 奥の、止まった時間の板（割れた硝子）
    p=bmesh.new()
    random.seed(5); ctr=(J(.6),J(.5)); ring=[]
    N=16
    for i in range(N):
        a=2*math.pi*i/N; vx,vz=math.sin(a),math.cos(a); t=min(hw/max(abs(vx),1e-6),hh/max(abs(vz),1e-6)); ring.append((vx*t,vz*t))
    for i in range(N):
        q=[ctr,ring[i],ring[(i+1)%N]]; m=(sum(v[0] for v in q)/3,sum(v[1] for v in q)/3); q=[(m[0]+(x-m[0])*.965,cz+m[1]+(z-m[1])*.965) for x,z in q]; o=J(.05); prism(p,q,M0(.05+o),M0(.1+o))
    A.add(p,'Glass',.01,1); return A.done()
def boss_gem():
    A=Asset('EternalFrameGem'); g=bmesh.new(); lathe(g,[(.001,-.2),(.15,-.16),(.25,-.05),(.25,0),(.001,0)],10); A.add(g,'Glow'); return A.done()
MATS['Glow']=bpy.data.materials.new('Glow'); MATS['Glow'].diffuse_color=(1,.7,.2,1)
def last_arena():
    """暗がりに浮かぶ、時計の文字盤のような丸い床。手前（Unity の -Z 側）に、入口の橋と小さな丸い足場"""
    A=Asset('LastArena'); R=21; s=bmesh.new(); d=bmesh.new()
    def sector(bm,r0,r1,a0,a1,z0,z1,seg,g=.03):
        ga0=g/max(r0,.5); ga1=g/r1; t=[];bt=[]
        for i in range(seg+1):
            f=i/seg; row=[]
            for r,ga in((r0,ga0),(r1,ga1)):
                a=(a0+ga)+(a1-a0-2*ga)*f; row.append((r*math.sin(a),r*math.cos(a)))
            t.append([bm.verts.new((x,y,z1)) for x,y in row]); bt.append([bm.verts.new((x,y,z0)) for x,y in row])
        for i in range(seg):
            bm.faces.new((t[i][0],t[i][1],t[i+1][1],t[i+1][0])); bm.faces.new((bt[i][0],bt[i+1][0],bt[i+1][1],bt[i][1])); bm.faces.new((t[i][0],t[i+1][0],bt[i+1][0],bt[i][0])); bm.faces.new((t[i][1],bt[i][1],bt[i+1][1],t[i+1][1]))
        bm.faces.new((t[0][0],bt[0][0],bt[0][1],t[0][1])); bm.faces.new((t[-1][0],t[-1][1],bt[-1][1],bt[-1][0]))
    rings=[(3.3,6.2,12),(6.2,9.3,16),(9.9,13.2,24),(13.2,16.5,28),(17.1,19.4,36),(19.4,R,36)]
    for r0,r1,n in rings:
        off=random.random()
        for i in range(n): sector(s,r0+.02,r1-.02,2*math.pi*(i+off)/n,2*math.pi*(i+1+off)/n,-.5,min(0,J(.014)),3)
    A.add(s,'Stone',.03,1)
    c=bmesh.new(); 
    for r0,r1 in((9.3,9.9),(16.5,17.1)):
        for i in range(48): sector(c,r0,r1,2*math.pi*i/48,2*math.pi*(i+1)/48,-.5,-.012,2,.012)
    disc_=lambda bm,r,z0,z1,n:lathe(bm,[(0.001,z0),(r,z0),(r,z1),(0.001,z1)],n,Matrix.Rotation(math.radians(90),4,'X'))
    disc_(c,3.25,-.5,-.008,48); A.add(c,'StoneDark',.02,1)
    g=bmesh.new()
    for r in(3.32,9.32,9.88,16.52,17.08): lathe(g,[(r-.05,-.1),(r+.05,-.1),(r+.05,.006),(r-.05,.006)],96,Matrix.Rotation(math.radians(90),4,'X'))
    for i in range(12):
        a=2*math.pi*i/12; M=Matrix.Rotation(a,4,'Z'); box_m(g,M@T(0,14.85,-.05),(.42 if i%3==0 else .2,2.4,.115))
        if i%3==0: box_m(g,M@T(0,11.6,-.05)@Matrix.Rotation(math.radians(45),4,'Z'),(1.0,1.0,.115))
    for i in range(60):
        if i%5: a=2*math.pi*i/60; box_m(g,Matrix.Rotation(a,4,'Z')@T(0,16.8,-.05),(.08,.42,.13))
    for a,l,w in((math.radians(-34),7.0,.4),(math.radians(62),11.6,.26)):   # 止まった針
        M=Matrix.Rotation(a,4,'Z'); box_m(g,M@T(0,l/2,.0),(w,l,.05)); box_m(g,M@T(0,l,0)@Matrix.Rotation(math.radians(45),4,'Z'),(w*2.2,w*2.2,.05))
    disc_(g,.8,-.05,.05,32); A.add(g,'Brass',.006,1)
    # ふち
    e=bmesh.new(); n=56; gap=math.radians(9.5)
    for i in range(n):
        a=2*math.pi*(i+.5)/n; dd=abs((a-0+math.pi)%(2*math.pi)-math.pi)   # Blender の +Y（Unity の -Z）が入口
        if dd<gap: continue
        box_m(e,Matrix.Rotation(-a,4,'Z')@T(0,R-.4,.38)@Matrix.Rotation(math.radians(J(1.2)),4,'Z'),(2*math.pi*R/n-.05,.75,.85+J(.06)))
        if i%7==3: box_m(e,Matrix.Rotation(-a,4,'Z')@T(0,R-.4,1.3),(1.1,1.1,2.7)); box_m(e,Matrix.Rotation(-a,4,'Z')@T(0,R-.4,2.75),(1.4,1.4,.3))
    A.add(e,'Stone',.05,1)
    # 下の岩
    k=bmesh.new(); random.seed(11)
    def rock(cx,cy,r,h):
        N=40; prev=None; lv=[(1.0,0),(1.02,.05),(.9,.22),(.68,.45),(.42,.72),(.12,1)]
        for f,t in lv:
            row=[]
            for i in range(N):
                a=2*math.pi*i/N; q=r*f*(1+(.0 if t<.04 else .13)*math.sin(i*2.3+t*9)+(.0 if t<.04 else J(.07))); row.append(k.verts.new((cx+q*math.sin(a),cy+q*math.cos(a),-.45-h*t*(1+(0 if t==0 else J(.12))))))
            if prev: 
                for i in range(N): k.faces.new((prev[i],prev[(i+1)%N],row[(i+1)%N],row[i]))
            else: k.faces.new(row)
            prev=row
        k.faces.new(prev[::-1])
    rock(0,0,R+.1,17); rock(0,R+19,6.6,7); A.add(k,'StoneDark')
    # 入口の橋と足場
    q=bmesh.new()
    for i in range(3):
        for j in range(8): box(q,((i-1)*1.75,R-.6+.9+j*1.8,-.25+min(0,J(.012))),(1.71,1.76,.5),(J(.25),J(.25),0))
    for r0,r1,n in((.02,2.2,6),(2.2,4.4,12),(4.4,6.5,18)):
        for i in range(n):
            tmp=len(q.verts); sector(q,max(r0,.3),r1-.02,2*math.pi*i/n,2*math.pi*(i+1)/n,-.5,min(0,J(.01)),3)
            q.verts.ensure_lookup_table()
            for v in list(q.verts)[tmp:]: v.co.y+=R+19
    for sx in(-1,1):
        for j in range(4): box(q,(sx*2.45,R+2+j*3.4,.55),(.5,.5,1.2),(0,0,J(3)),.85)
    A.add(q,'Stone',.03,1); w=bmesh.new()
    for sx in(-1,1): box(w,(sx*2.0,R+6.6,-.8),(.7,14.5,.8)); 
    A.add(w,'StoneDark',.05,1); return A.done()
# ---------- 最後のヌシの手前の浮島 ----------
def float_sector(bm,r0,r1,a0,a1,z0,z1,seg,g=.03):
    """輪の 1 切れの敷石"""
    ga0=g/max(r0,.5); ga1=g/r1; t=[]; b=[]
    for i in range(seg+1):
        f=i/seg; row=[]
        for r,ga in((r0,ga0),(r1,ga1)): a=(a0+ga)+(a1-a0-2*ga)*f; row.append((r*math.sin(a),r*math.cos(a)))
        t.append([bm.verts.new((x,y,z1)) for x,y in row]); b.append([bm.verts.new((x,y,z0)) for x,y in row])
    for i in range(seg):
        bm.faces.new((t[i][0],t[i][1],t[i+1][1],t[i+1][0])); bm.faces.new((b[i][0],b[i+1][0],b[i+1][1],b[i][1])); bm.faces.new((t[i][0],t[i+1][0],b[i+1][0],b[i][0])); bm.faces.new((t[i][1],b[i][1],b[i+1][1],t[i+1][1]))
    bm.faces.new((t[0][0],b[0][0],b[0][1],t[0][1])); bm.faces.new((t[-1][0],t[-1][1],b[-1][1],b[-1][0]))
def float_rock(k,r,h):
    """足場の下の岩"""
    N=36; prev=None
    for f,t in((1.0,0),(1.02,.05),(.88,.24),(.64,.48),(.36,.75),(.1,1)):
        row=[]
        for i in range(N):
            a=2*math.pi*i/N; q=r*f*(1 if t<.04 else 1+.13*math.sin(i*2.3+t*9)+J(.07)); row.append(k.verts.new((q*math.sin(a),q*math.cos(a),-.45-h*t*(1+(0 if t==0 else J(.12))))))
        if prev:
            for i in range(N): k.faces.new((prev[i],prev[(i+1)%N],row[(i+1)%N],row[i]))
        else: k.faces.new(row)
        prev=row
    k.faces.new(prev[::-1])
def memory_island():
    """丸い浮島。半径 11 m。となり合う 2 方向（+Y と +X）のふちが、幅 5.4 m あいている。Unity では -Z と -X"""
    A=Asset('MemoryIsland'); R=11; flat=Matrix.Rotation(math.radians(90),4,'X'); s=bmesh.new(); c=bmesh.new(); g=bmesh.new(); e=bmesh.new(); k=bmesh.new()
    for r0,r1,n in((2.3,4.4,10),(4.4,6.6,16),(7.1,9.1,22),(9.1,R,26)):
        off=random.random()
        for i in range(n):
            if random.random()<.03: continue
            float_sector(s,r0+.02,r1-.02,2*math.pi*(i+off)/n,2*math.pi*(i+1+off)/n,-.5,min(0,J(.018)),3)
    A.add(s,'Stone',.03,1)
    lathe(c,[(.001,-.5),(2.25,-.5),(2.25,-.01),(.001,-.01)],40,flat)
    lathe(c,[(2.2,-.5),(R-.1,-.5),(R-.1,-.16),(2.2,-.16)],56,flat)
    for i in range(36): float_sector(c,6.6,7.1,2*math.pi*i/36,2*math.pi*(i+1)/36,-.5,-.012,2,.012)
    A.add(c,'StoneDark',.02,1)
    for r in(2.32,6.62,7.08): lathe(g,[(r-.05,-.1),(r+.05,-.1),(r+.05,.006),(r-.05,.006)],72,flat)
    for i in range(12): box_m(g,Matrix.Rotation(2*math.pi*i/12,4,'Z')@T(0,8.1,-.05),(.3 if i%3==0 else .14,1.5,.115))
    a=math.radians(38); box_m(g,Matrix.Rotation(a,4,'Z')@T(0,2.6,0),(.26,5.2,.05)); box_m(g,Matrix.Rotation(a,4,'Z')@T(0,5.2,0)@Matrix.Rotation(math.radians(45),4,'Z'),(.58,.58,.05))
    A.add(g,'Brass',.006,1)
    n=30; gap=2.7/R
    for i in range(n):
        a=2*math.pi*(i+.5)/n; near=min(abs((a+math.pi)%(2*math.pi)-math.pi),abs(a-math.pi/2))
        if near<gap: continue
        post=i%5==2 or near<gap+.2; broken=not post and random.random()<.22; h=(.3 if broken else .85)+J(.05); M=Matrix.Rotation(-a,4,'Z')@T(0,R-.4,0)@Matrix.Rotation(math.radians(J(1.6)),4,'Z')
        box_m(e,M@T(0,0,h/2-.05),(2*math.pi*R/n-.06,.7,h))
        if post: box_m(e,M@T(0,0,.95),(.95,.95,2.0)); box_m(e,M@T(0,0,2.05),(1.2,1.2,.26))
    A.add(e,'Stone',.05,1); float_rock(k,R+.1,10); A.add(k,'StoneDark'); return A.done()
def memory_landing():
    """始まりの、小さな丸い足場。半径 6.5 m"""
    A=Asset('MemoryLanding'); R=6.5; flat=Matrix.Rotation(math.radians(90),4,'X'); s=bmesh.new(); c=bmesh.new(); g=bmesh.new(); k=bmesh.new()
    for r0,r1,n in((1.6,3.0,8),(3.0,4.8,12),(4.8,R,18)):
        for i in range(n): float_sector(s,r0+.02,r1-.02,2*math.pi*i/n,2*math.pi*(i+1)/n,-.5,min(0,J(.014)),3)
    A.add(s,'Stone',.03,1); lathe(c,[(.001,-.5),(1.55,-.5),(1.55,-.01),(.001,-.01)],32,flat); lathe(c,[(1.5,-.5),(R-.1,-.5),(R-.1,-.16),(1.5,-.16)],40,flat); A.add(c,'StoneDark',.02,1)
    lathe(g,[(1.55,-.1),(1.65,-.1),(1.65,.006),(1.55,.006)],56,flat); A.add(g,'Brass',.006,1); float_rock(k,R+.1,6.5); A.add(k,'StoneDark'); return A.done()
def memory_bridge(name,L):
    """石の橋。真ん中が原点で、上の面が高さ 0。長さは Y"""
    A=Asset(name); q=bmesh.new(); w=bmesh.new(); n=round(L/1.75)
    for i in range(3):
        for j in range(n): box(q,((i-1)*1.6,-L/2+L*(j+.5)/n,-.25+min(0,J(.012))),(1.56,L/n-.04,.5),(J(.25),J(.25),0))
    m=max(2,round(L/4))
    for sx in(-1,1):
        for j in range(m): box(q,(sx*2.25,-L/2+.6+(L-1.2)*j/(m-1),.5),(.46,.46,1.1),(0,0,J(3)),.85)
        box(w,(sx*1.8,0,-.8),(.6,L-.4,.7))
    A.add(q,'Stone',.03,1); A.add(w,'StoneDark',.05,1); return A.done()
# ---------- 住人 ----------
class Person:
    """体・頭・左右の腕を、付け根を原点にした別々の部品として 1 つの FBX に出す"""
    def __init__(s,name): s.name=name; s.parts={}; s.piv={}
    def part(s,p,piv): s.cur=Asset(s.name+'_'+p); s.parts[p]=s.cur; s.piv[p]=Vector(piv); return s.cur
def ell(bm,c,r,u=16,v=10):
    bmesh.ops.create_uvsphere(bm,u_segments=u,v_segments=v,radius=1,matrix=Matrix.Translation(c)@Matrix.Diagonal((*r,1)))
def tube(bm,rows,seg=20,cap=True):
    """(z, 幅, 奥行き, cx, cy) を積み上げた、丸い筒"""
    R=[]
    for z,w,d,*o in rows:
        cx,cy=(o+[0,0])[:2]; R.append([bm.verts.new((cx+w*math.cos(2*math.pi*i/seg),cy+d*math.sin(2*math.pi*i/seg),z)) for i in range(seg)])
    for a,b in zip(R,R[1:]):
        for i in range(seg): bm.faces.new((a[i],a[(i+1)%seg],b[(i+1)%seg],b[i]))
    if cap: bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
def villager(name='Villager'):
    """木の人形のような、簡単な人。村も町も全員この形で、色と大きさだけを Unity で変える"""
    P=Person(name)
    A=P.part('Body',(0,0,0)); b=bmesh.new()
    tube(b,[(0,.2,.2),(.012,.215,.215),(.05,.22,.22),(.3,.2,.2),(.6,.178,.17),(.85,.168,.155),(1.02,.165,.148),(1.12,.15,.135),(1.18,.115,.108),(1.215,.07,.07)],32); A.add(b,'Cloth',0,1,True)
    A=P.part('Head',(0,0,1.2)); b=bmesh.new(); tube(b,[(1.18,.05,.05),(1.26,.05,.05)],20); ell(b,(0,0,1.39),(.158,.158,.168),32,20); A.add(b,'Skin',0,1,True)
    for nm,sx in(('ArmL',1),('ArmR',-1)):
        A=P.part(nm,(sx*.165,0,1.1)); b=bmesh.new(); at=lambda t:(sx*(.165+.13*t),0,1.1-t*.98)
        tube(b,[(at(t)[2],.05-.008*t,.054-.008*t,at(t)[0],0) for t in(.44,.3,.15,0)],16); ell(b,at(0),(.05,.054,.05),16,10); A.add(b,'Cloth',0,1,True)
        b=bmesh.new(); ell(b,at(.475),(.045,.045,.05),16,10); A.add(b,'Skin',0,1,True)
    sc_=1.0; objs=[]
    for p,a in P.parts.items():
        dg=bpy.context.evaluated_depsgraph_get(); new=[]
        for o in a.parts: me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); q=bpy.data.objects.new(o.name,me); sc.collection.objects.link(q); new.append(q)
        for o in a.parts: bpy.data.objects.remove(o)
        bpy.ops.object.select_all(action='DESELECT'); [q.select_set(True) for q in new]; bpy.context.view_layer.objects.active=new[0]
        if len(new)>1: bpy.ops.object.join()
        o=bpy.context.view_layer.objects.active; o.name=p; o.data.name=name+p; bpy.ops.object.shade_smooth_by_angle(angle=math.radians(48),keep_sharp_edges=True)
        o.data.transform(Matrix.Translation(-P.piv[p])); o.data.transform(Matrix.Scale(sc_,4)); o.location=P.piv[p]*sc_; objs.append(o)
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in objs]; bpy.context.view_layer.objects.active=objs[0]; bpy.context.view_layer.update()
    bpy.ops.export_scene.fbx(filepath=f'{OUT}/{name}.fbx',use_selection=True,object_types={'MESH'},bake_anim=False,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE',use_tspace=False,bake_space_transform=True)
    print('PERSON',name,sum(len(p.vertices)-2 for o in objs for p in o.data.polygons)); return objs
PEOPLE={'Villager':{}}
ALL={'DrawbridgeLeaf':bridge_leaf,'DrawbridgeGate':bridge_gate,'DrawbridgeLanding':bridge_landing,'ChainLink':chain_link,'PhotoMark':photo_mark,'EternalFrame':boss_frame,'EternalFrameGem':boss_gem,'LastArena':last_arena,
     'MemoryIsland':memory_island,'MemoryLanding':memory_landing,'MemoryBridge':lambda:memory_bridge('MemoryBridge',12.4),'MemoryBridgeShort':lambda:memory_bridge('MemoryBridgeShort',4.8)}
for n,k in PEOPLE.items(): ALL[n]=(lambda n=n:villager(n))
objs={}
for n,f in ALL.items():
    if not ONLY or n in ONLY: r=f(); objs[n]=r if isinstance(r,list) else [r]
x=0
for n,l in objs.items():
    w=max(max(o.dimensions.x for o in l),1.2)
    for o in l: o.location.x+=x+w/2
    x+=w+.6
if not ONLY: bpy.ops.wm.save_as_mainfile(filepath=OUT+'/StoryModels.blend')
cam=bpy.data.objects.new('Cam',bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera=cam; cam.data.clip_end=500
for e,rot in((3.0,(50,0,-35)),(1.1,(60,0,130))):
    l=bpy.data.lights.new('S','SUN'); l.energy=e; o=bpy.data.objects.new('S',l); o.rotation_euler=[math.radians(a) for a in rot]; sc.collection.objects.link(o)
w=bpy.data.worlds.new('W'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.3,.33,.4,1)
ids=[i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items]; sc.render.engine='BLENDER_EEVEE' if 'BLENDER_EEVEE' in ids else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform='Standard'
flat=[o for l in objs.values() for o in l]
def shot(l,name,d,res,k=2.5):
    for q in flat: q.hide_render=q not in l
    bpy.context.view_layer.update(); bb=[o.matrix_world@Vector(c) for o in l for c in o.bound_box]; lo=Vector([min(v[i] for v in bb) for i in range(3)]); hi=Vector([max(v[i] for v in bb) for i in range(3)]); c=(lo+hi)/2; R=(hi-lo).length/2; d=Vector(d).normalized(); sc.render.resolution_x,sc.render.resolution_y=res; cam.location=c+d*R*k; cam.rotation_euler=(-d).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{OUT}/r_{name}.png'; bpy.ops.render.render(write_still=True)
pp=[n for n in objs if n in PEOPLE]
if pp: shot([o for n in pp for o in objs[n]],'people',(-.12,-1,.12),(1800,560),2.05 if len(pp)>3 else 2.6)
if pp:
    for k,n in enumerate(pp):
        for q in flat: q.hide_render=q not in objs[n]
        h=next(o for o in objs[n] if o.name.startswith('Head')); c=h.location+Vector((0,0,.12)); d=Vector((-.45,-1,.1)).normalized(); sc.render.resolution_x=sc.render.resolution_y=420; cam.location=c+d*1.9; cam.rotation_euler=(-d).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{OUT}/f_{n}.png'; bpy.ops.render.render(write_still=True)
for n,l in objs.items():
    if n in PEOPLE: continue
    shot(l,n,(.5,.75,.6) if n in('LastArena','MemoryIsland','MemoryLanding') else (-.45,-1,.42),(560,430))
