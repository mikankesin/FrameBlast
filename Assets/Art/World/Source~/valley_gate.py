# 村の南の谷の門と、横に立つ風車。world_landmarks.py の部品を使う。-Y が正面（Unity では +Z）、Z が上。単位は m
# 使い方：blender -b --python valley_gate.py -- 出力フォルダ
import os
HERE=os.path.dirname(os.path.abspath(__file__))
src=open(HERE+'/world_landmarks.py',encoding='utf-8').read(); exec(src[:src.index("ALL={'GiantFrame'")])
m=bpy.data.materials.new('Sail'); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(.74,.66,.5,1); b.inputs['Roughness'].default_value=.85; MATS['Sail']=m
RX=Matrix.Rotation(math.radians(90),4,'X'); RZ=Matrix.Rotation(math.radians(90),4,'Z')
HALF=2.6; TW=2.8; TOWER=HALF+TW/2; END=12.5
# ---------- 門 ----------
def gate():
    """原点は道の真ん中の地面。左右の壁は岩の中まで伸ばしてある"""
    A=Asset('ValleyGate'); s=bmesh.new(); d=bmesh.new(); inner=HALF+TW
    for sx in(-1,1):
        masonry(s,sx*TOWER,0,TW,3.0,-1.4,6.6,.62,1.1,.5,.035); box(d,(sx*TOWER,0,.16),(TW+.3,3.3,.42)); slabs(s,sx*TOWER,0,TW+.4,3.4,6.86,1.3,.3)
        for ox in(-1,1):
            for oy in(-1,1): box(s,(sx*TOWER+ox*1.12,oy*1.3,7.2),(.72,.62,.75),(J(1),J(1),J(2)),.92)
        w=END-inner; masonry(s,sx*(inner+w/2-.1),0,w+.2,1.9,-1.4,4.6,.62,1.25,.5,.04); slabs(s,sx*(inner+w/2),0,w,2.3,4.84,1.2,.28)
        for i in range(4): box(s,(sx*(inner+.95+i*1.75),-.8,5.15),(.95,.5,.66),(J(1.2),J(1.2),J(2.5)),.93)
    # 入口の上の石のアーチ
    # だ円に沿って、同じ間隔で並べる。上のすき間は、奥の暗い石でふさぐ
    n=13; r=HALF+.05; P=[(r*math.cos(math.radians(q)),4.05+r*.5*math.sin(math.radians(q))) for q in range(0,181)]; D=[0]
    for p,q in zip(P,P[1:]): D.append(D[-1]+math.hypot(q[0]-p[0],q[1]-p[1]))
    for i in range(n):
        k=min(range(181),key=lambda j:abs(D[j]-D[-1]*(i+.5)/n)); q=math.radians(k)
        box(s,(P[k][0],0,P[k][1]),(D[-1]/n-.03,2.5+J(.06),.86),(0,math.degrees(math.atan2(math.cos(q),2*math.sin(q))),0),1.12)
    for i in range(12):
        x0,z0=P[i*15]; x1,z1=P[(i+1)*15]; prism(d,[(x0,z0),(x1,z1),(x1,6.4),(x0,6.4)],-.7,.7)
    masonry(s,0,0,2*HALF+.5,1.9,5.7,6.6,.45,1.0,.5,.03); slabs(s,0,0,2*HALF+.4,2.4,6.84,1.2,.28)
    A.add(d,'StoneDark',.05,1); A.add(s,'Stone',.035,1)
    i=bmesh.new()
    for sx in(-1,1):
        for z in(.85,3.05): lathe(i,[(.05,-.11),(.13,-.11),(.13,.11),(.05,.11)],14,T(sx*(HALF-.02),0,z)@RX)
        box(i,(sx*(HALF+.35),-1.62,3.5),(.12,.3,.5)); box(i,(sx*(HALF+.35),-1.86,3.62),(.07,.36,.07))   # 灯りを掛ける金具
        lathe(i,[(.001,-.2),(.13,-.17),(.15,-.13),(.06,-.12),(.001,-.12)],8,T(sx*(HALF+.35),-2.0,3.4)@RX); lathe(i,[(.001,.2),(.1,.2),(.15,.14),(.001,.14)],8,T(sx*(HALF+.35),-2.0,3.4)@RX)
        for q in range(4):
            a=math.radians(45+90*q); box(i,(sx*(HALF+.35)+.11*math.cos(a),-2.0+.11*math.sin(a),3.4),(.02,.02,.3))
    A.add(i,'Iron',.006,1); return A.done()
def leaf(sx,name):
    """門の扉 1 枚。原点はちょうつがいの下。閉じたとき、sx=-1 は +X、sx=1 は -X へ伸びる"""
    A=Asset(name); w=bmesh.new(); g=bmesh.new(); W=HALF-.015; k=-sx; n=6
    top=lambda x:3.95+.5*HALF*math.sqrt(max(0,1-((HALF-x)/HALF)**2))-.12
    for i in range(n):
        x=.06+(i+.5)*(W-.06)/n; h=top(x)-.1; box(w,(k*x,0,.1+h/2),((W-.06)/n-.018,.13,h+J(.03)),(0,J(.15),0))
    for z in(.55,1.95,3.35): box(w,(k*W/2,.13,z),(W-.1,.13,.3))
    for z0,z1 in((.55,1.95),(1.95,3.35)):
        L=math.hypot(W-.5,z1-z0); box(w,(k*W/2,.12,(z0+z1)/2),(L,.1,.22),(0,-k*math.degrees(math.atan2(z1-z0,W-.5)),0))
    A.add(w,'Wood',.018,1)
    for z in(.85,3.05):
        box(g,(k*.95,-.085,z),(1.95,.035,.17)); 
        for j in range(4): lathe(g,[(.001,-.03),(.03,-.022),(.04,0),(.001,0)],8,T(k*(.25+j*.5),-.1,z))
        lathe(g,[(.001,-.14),(.075,-.14),(.075,.14),(.001,.14)],14,T(0,0,z)@RX)
    lathe(g,[(.11,-.022),(.15,-.022),(.15,.022),(.11,.022)],18,T(k*(W-.3),-.12,1.75)); box(g,(k*(W-.3),-.09,1.9),(.1,.06,.12))
    A.add(g,'Iron',.005,1); return A.done()
# ---------- 風車 ----------
H=7.4; R0=2.55; R1=1.75; HUB=(0,-2.55,8.15)
def ring_wall(bm,z0,z1,r0,r1,course=.55,blen=.95,skip=lambda a,z:False):
    n=round((z1-z0)/course); h=(z1-z0)/n
    for k in range(n):
        z=z0+h*(k+.5); r=r0+(r1-r0)*(z-z0)/(z1-z0); m=round(2*math.pi*r/blen)
        for i in range(m):
            a=2*math.pi*(i+.5*(k%2))/m; dd=.42
            if skip(math.degrees(math.atan2(math.sin(a),math.cos(a))),z): continue
            rr=r-dd/2+J(.03); box(bm,(rr*math.cos(a),rr*math.sin(a),z),(dd,2*math.pi*r/m-.03,h-.025),(J(.6),J(.6)-math.degrees(math.atan((r0-r1)/(z1-z0))),math.degrees(a)+J(.6)))
def tower():
    A=Asset('WindmillTower'); s=bmesh.new(); d=bmesh.new()
    door=lambda a,z: abs(a+90)<18 and z<2.35; win=lambda a,z:(abs(a+90)<11 and 4.2<z<5.2) or (abs(a)<11 and 3.0<z<4.0) or (abs(abs(a)-180)<11 and 3.0<z<4.0)
    ring_wall(s,-1.2,H,R0+.2,R1,skip=lambda a,z:door(a,z) or win(a,z))
    lathe(d,[(.001,-1.2),(R0-.2,-1.2),(R1-.3,H),(.001,H)],28,RX); lathe(d,[(R0-.3,-1.2),(R0+.42,-1.2),(R0+.36,.22),(R0-.3,.22)],28,RX)
    lathe(s,[(R1-.4,H-.02),(R1+.2,H-.02),(R1+.24,H+.22),(R1-.4,H+.22)],30,RX)
    A.add(d,'StoneDark',.02,1); A.add(s,'Stone',.03,1)
    w=bmesh.new(); r=R0+.0
    for i in range(4): box(w,(-.54+i*.36,-r+.22,1.15),(.34,.1,2.3))
    for x in(-.82,.82): box(w,(x,-r+.1,1.2),(.2,.5,2.5))
    box(w,(0,-r+.1,2.5),(2.0,.55,.24))
    for x,y,rz in((0,-(R0-.42),0),): 
        for q in(-.3,.3): box(w,(x+q,y,4.7),(.09,.22,1.0))
        box(w,(x,y,4.7),(.6,.1,.08)); box(w,(x,y,4.22),(.85,.34,.1)); box(w,(x,y,5.2),(.85,.34,.1))
    # かぶり屋根：六角のたる形。板を張る
    prof=[(R1+.32,H+.2),(R1+.36,H+.42),(R1+.02,H+1.25),(R1-.65,H+2.0),(.001,H+2.5)]
    seg=16
    for a0 in range(seg):
        for (ra,za),(rb,zb) in zip(prof[1:-1],prof[2:]):
            q0=2*math.pi*a0/seg+.012; q1=2*math.pi*(a0+1)/seg-.012; o=J(.012); th=.07; v=[]
            for t in(0,th):
                for r_,z_,q in((ra+.03,za-.05,q0),(ra+.03,za-.05,q1),(rb,zb,q1),(rb,zb,q0)): v.append(w.verts.new(((r_+t+o)*math.cos(q),(r_+t+o)*math.sin(q),z_+t*.6)))
            for f in((0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)): w.faces.new([v[i] for i in f])
    lathe(w,[(.001,H+.18),(R1+.3,H+.18),(R1+.3,H+.34),(.001,H+.34)],seg,RX); lathe(w,[(.001,H+2.4),(.2,H+2.4),(.12,H+2.75),(.001,H+2.95)],10,RX)
    # 羽根の軸を通す張り出し
    box(w,(0,-1.55,HUB[2]),(1.15,1.2,1.05)); box(w,(0,-1.6,HUB[2]+.62),(1.45,1.45,.12)); 
    for x in(-.5,.5): box(w,(x,-1.75,HUB[2]-.68),(.16,1.0,.16),(-28,0,0))
    A.add(w,'Wood',.014,1)
    g=bmesh.new(); lathe(g,[(.001,-2.5),(.13,-2.5),(.13,-1.2),(.001,-1.2)],14,T(0,0,HUB[2])); lathe(g,[(.12,-2.2),(.24,-2.2),(.24,-2.1),(.12,-2.1)],16,T(0,0,HUB[2])); lathe(g,[(.07,-.02),(.1,-.02),(.1,.02),(.07,.02)],14,T(.42,-r+.14,1.2))
    for z in(.55,1.8): box(g,(-.1,-r+.155,z),(1.2,.03,.09))
    A.add(g,'Iron',.005,1); return A.done()
def rotor():
    """羽根。原点は軸の先。Y 軸のまわりに回る"""
    A=Asset('WindmillRotor'); w=bmesh.new(); c=bmesh.new(); L=4.7
    for q in range(4):
        M=Matrix.Rotation(math.radians(90*q),4,'Y'); 
        def B(c_,s_,rot=None,bm=w):
            v=box(bm,c_,s_,rot); bmesh.ops.transform(bm,matrix=M,verts=v)
        B((0,-.06,L/2),(.17,.17,L)); 
        tilt=9
        for i in range(8):
            z=1.0+i*(L-1.1)/7; B((.5,-.04,z),(1.15,.06,.07),(0,0,-tilt))
        for x in(.38,.72,1.05): B((x,-.04-x*math.tan(math.radians(tilt)),1.0+(L-1.1)/2),(.05,.05,L-1.0))
        # 帆：下がふくらんだ布
        nx,nz=6,14; g=[]
        for i in range(nz+1):
            z=1.04+i*(L-1.2)/nz; row=[]
            for j in range(nx+1):
                u=j/nx; x=.1+u*.98; y=.0-x*math.tan(math.radians(tilt))-.11-.09*math.sin(math.pi*u)*(.55+.45*abs(math.sin(math.pi*3.5*i/nz)))
                row.append(M@Vector((x,y,z)))
            g.append(row)
        for off in(0,.014):
            V=[[c.verts.new(p+Vector((0,off,0))) for p in row] for row in g]
            for i in range(nz):
                for j in range(nx):
                    f=(V[i][j],V[i][j+1],V[i+1][j+1],V[i+1][j]); c.faces.new(f if off==0 else f[::-1])
    A.add(w,'Wood',.01,1); A.add(c,'Sail',0,1,True)
    g=bmesh.new(); lathe(g,[(.001,-.32),(.16,-.3),(.27,-.2),(.3,-.06),(.3,.14),(.001,.14)],20); 
    for q in range(4): v=box(g,(0,-.06,.55),(.22,.22,.07)); bmesh.ops.transform(g,matrix=Matrix.Rotation(math.radians(90*q),4,'Y'),verts=v)
    A.add(g,'Iron',.01,1); return A.done()
gate(); L_=leaf(-1,'ValleyGateLeafL'); R_=leaf(1,'ValleyGateLeafR'); t_=tower(); r_=rotor()
L_.location=(-HALF,0,0); R_.location=(HALF,0,0); t_.location=(14.5,-9,0); r_.location=(14.5+HUB[0],-9+HUB[1],HUB[2]); r_.rotation_euler=(0,math.radians(20),0)
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/ValleyGate.blend')
cam=bpy.data.objects.new('Cam',bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera=cam; cam.data.lens=28
sun=bpy.data.objects.new('Sun',bpy.data.lights.new('Sun','SUN')); sun.data.energy=3.5; sun.rotation_euler=(math.radians(50),0,math.radians(-35)); sc.collection.objects.link(sun)
wd=bpy.data.worlds.new('W'); sc.world=wd; wd.use_nodes=True; wd.node_tree.nodes['Background'].inputs[0].default_value=(.5,.6,.75,1); wd.node_tree.nodes['Background'].inputs[1].default_value=.7
try: sc.render.engine='BLENDER_EEVEE_NEXT'
except TypeError: sc.render.engine='BLENDER_EEVEE'
sc.eevee.taa_render_samples=12; sc.render.resolution_x=800; sc.render.resolution_y=450; sc.render.image_settings.file_format='JPEG'
for n,(p,l) in enumerate((((1,-24,2.2),(3,0,4)),((4,-20,3),(14.5,-9,6.5)),((-3,-8,2),(0,0,2.8)),((6,16,3),(0,0,3)))):
    cam.location=p; cam.rotation_euler=(Vector(l)-Vector(p)).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{OUT}/v{n}.jpg'; bpy.ops.render.render(write_still=True)
