# 世界に置く目印のモデル。向き：-Y が正面（Unity では +Z）、Z が上。単位は m
import bpy, bmesh, math, random, sys, os
from mathutils import Vector, Matrix, Euler
OUT=sys.argv[sys.argv.index('--')+1]; ONLY=sys.argv[sys.argv.index('--')+2:] 
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
COL={'Stone':(.5,.49,.46),'StoneDark':(.36,.36,.38),'Gold':(.75,.52,.2),'Brass':(.5,.36,.17),'Dial':(.86,.8,.66),'Iron':(.13,.13,.15),'Wood':(.3,.19,.11),'Glass':(.05,.08,.14)}
MATS={}
for n,c in COL.items():
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*c,1); b.inputs['Metallic'].default_value=1 if n in('Gold','Brass') else 0; b.inputs['Roughness'].default_value=.4 if n in('Gold','Brass','Glass') else .85; MATS[n]=m
class Asset:
    def __init__(s,name): s.name=name; s.parts=[]; random.seed(name)
    def add(s,bm,mat,bevel=0,seg=1,smooth=False,ang=35):
        me=bpy.data.meshes.new(mat); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); me.materials.append(MATS[mat])
        o=bpy.data.objects.new(mat,me); sc.collection.objects.link(o)
        if bevel: md=o.modifiers.new('b','BEVEL'); md.width=bevel; md.segments=seg; md.limit_method='ANGLE'; md.angle_limit=math.radians(ang); md.use_clamp_overlap=True
        for p in me.polygons: p.use_smooth=smooth
        s.parts.append(o); return o
    def done(s):
        dg=bpy.context.evaluated_depsgraph_get(); new=[]
        for o in s.parts:
            me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); n=bpy.data.objects.new(o.name,me); sc.collection.objects.link(n); new.append(n)
        for o in s.parts: bpy.data.objects.remove(o)
        bpy.ops.object.select_all(action='DESELECT')
        for n in new: n.select_set(True)
        bpy.context.view_layer.objects.active=new[0]; bpy.ops.object.join(); o=bpy.context.view_layer.objects.active; o.name=s.name; o.data.name=s.name
        # なめらかな面は、角度で折り目を付ける
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(32),keep_sharp_edges=True)
        bpy.ops.export_scene.fbx(filepath=f'{OUT}/{s.name}.fbx',use_selection=True,object_types={'MESH'},bake_anim=False,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE',use_tspace=False,bake_space_transform=True)
        print('ASSET',s.name,'tris',sum(len(p.vertices)-2 for p in o.data.polygons),'size',tuple(round(v,2) for v in o.dimensions),[m.name for m in o.data.materials]); return o
def box(bm,c,s,rot=None,taper=1):
    M=Matrix.Translation(c)@(Euler([math.radians(a) for a in rot]).to_matrix().to_4x4() if rot else Matrix()); v=[]
    for z in(-.5,.5):
        for x,y in((-.5,-.5),(.5,-.5),(.5,.5),(-.5,.5)):
            t=taper if z>0 else 1; v.append(bm.verts.new(M@Vector((x*s[0]*t,y*s[1]*t,z*s[2]))))
    for f in((0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)): bm.faces.new([v[i] for i in f])
    return v
def sweep_rect(bm,hw,hh,prof,cx=0,cz=0,flat=False):
    """四角い枠に沿って、断面 (外へ, 奥行き) を回す。flat なら水平（縁飾り）で、断面は (外へ, 高さ)"""
    R=[]
    for sx,sz in((-1,-1),(1,-1),(1,1),(-1,1)):
        R.append([bm.verts.new((cx+sx*(hw+d),cz+sz*(hh+d),y)) if flat else bm.verts.new((cx+sx*(hw+d),y,cz+sz*(hh+d))) for d,y in prof])
    n=len(prof)
    for i in range(4):
        a,b=R[i],R[(i+1)%4]
        for k in range(n): bm.faces.new((a[k],a[(k+1)%n],b[(k+1)%n],b[k]))
def lathe(bm,prof,seg,M=Matrix(),closed=True,a0=0,a1=360):
    """(半径, 奥行き) の折れ線を Y 軸のまわりに回す"""
    full=abs(a1-a0)>=360; R=[]
    for i in range(seg if full else seg+1):
        a=math.radians(a0+(a1-a0)*i/seg); R.append([bm.verts.new(M@Vector((r*math.sin(a),y,r*math.cos(a)))) for r,y in prof])
    n=len(prof); m=len(R)
    for i in range(m if full else m-1):
        a,b=R[i],R[(i+1)%m]
        for k in range(n if closed else n-1):
            vs=[a[k],a[(k+1)%n],b[(k+1)%n],b[k]]
            try: bm.faces.new(vs)
            except ValueError: pass
    if not full:
        for r in(R[0],R[-1]): bm.faces.new(r)
def disc(bm,r,y0,y1,seg,M=Matrix()):
    a=[bm.verts.new(M@Vector((r*math.sin(2*math.pi*i/seg),y0,r*math.cos(2*math.pi*i/seg)))) for i in range(seg)]; b=[bm.verts.new(M@Vector((r*math.sin(2*math.pi*i/seg),y1,r*math.cos(2*math.pi*i/seg)))) for i in range(seg)]
    bm.faces.new(a); bm.faces.new(b[::-1])
    for i in range(seg): bm.faces.new((a[i],b[i],b[(i+1)%seg],a[(i+1)%seg]))
def prism(bm,pts,y0,y1,M=Matrix()):
    a=[bm.verts.new(M@Vector((x,y0,z))) for x,z in pts]; b=[bm.verts.new(M@Vector((x,y1,z))) for x,z in pts]; n=len(pts)
    bm.faces.new(a); bm.faces.new(b[::-1])
    for i in range(n): bm.faces.new((a[i],b[i],b[(i+1)%n],a[(i+1)%n]))
J=lambda a:random.uniform(-a,a)
def masonry(bm,cx,cy,w,d,z0,z1,course=1.0,blen=2.0,depth=.55,jit=.035,skip=lambda x,y,z:False):
    """石を積んだ四角い壁。上から見て cx,cy を中心に w×d"""
    n=max(1,round((z1-z0)/course)); h=(z1-z0)/n
    for k in range(n):
        z=z0+h*(k+.5)
        for side in range(4):
            L=(w if side%2==0 else d); m=max(1,round(L/blen)); xs=[-L/2+L*i/m for i in range(m+1)]
            if k%2: xs=[xs[0]]+[(xs[i]+xs[i+1])/2 for i in range(m)]+[xs[-1]]
            for i in range(len(xs)-1):
                a,b=xs[i],xs[i+1]; c=(a+b)/2; ln=b-a-.02; o=J(jit)
                if side%2==0:
                    p=(cx+c,cy+(-1 if side==0 else 1)*(d/2-depth/2+o),z); s=(ln,depth,h-.02)
                else:
                    p=(cx+(1 if side==1 else -1)*(w/2-depth/2+o),cy+c,z); s=(depth,ln,h-.02)
                if skip(*p): continue
                box(bm,p,s,(J(.5),J(.5),J(.5)))
    box(bm,(cx,cy,(z0+z1)/2-.05),(w-depth*1.2,d-depth*1.2,z1-z0-.1))
def slabs(bm,cx,cy,w,d,top,size=2.0,th=.3,jit=.018):
    nx=max(1,round(w/size)); ny=max(1,round(d/size))
    for i in range(nx):
        for j in range(ny): box(bm,(cx-w/2+w*(i+.5)/nx,cy-d/2+d*(j+.5)/ny,top-th/2+min(0,J(jit))),(w/nx-.03,d/ny-.03,th),(J(.35),J(.35),0))
CORN=[(-.05,-.55),(.12,-.55),(.16,-.38),(.34,-.3),(.4,-.12),(.4,0),(-.05,0)]
def cornice(bm,cx,cy,w,d,top,k=1):
    sweep_rect(bm,w/2,d/2,[(a*k,top+b*k) for a,b in CORN],cx,cy,flat=True)
def emblem(A,M,r):
    """枠の角に付ける、金の丸い飾り"""
    g=bmesh.new(); lathe(g,[(r,.0),(r,-.22*r),(r*.86,-.34*r),(r*.74,-.22*r),(r*.74,0)],28,M); lathe(g,[(0.001,-.42*r),(r*.3,-.36*r),(r*.42,-.16*r),(r*.42,0),(0.001,0)],20,M)
    for i in range(8): box_m(g,M@Matrix.Rotation(math.radians(45*i),4,'Y')@Matrix.Translation((0,-.1*r,r*.58)),(.07*r,.2*r,.3*r))
    A.add(g,'Gold',.02*r,1,True)
def box_m(bm,M,s):
    v=[bm.verts.new(M@Vector((x*s[0],y*s[1],z*s[2]))) for z in(-.5,.5) for x,y in((-.5,-.5),(.5,-.5),(.5,.5),(-.5,.5))]
    for f in((0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)): bm.faces.new([v[i] for i in f])
def T(x,y,z): return Matrix.Translation((x,y,z))
def giant_frame():
    A=Asset('GiantFrame'); W,H=28,18.7; cz=H/2+1.2; hw,hh=W/2,H/2
    # 石の額ぶち：長さ方向に切り分けた石で組む
    b=bmesh.new(); prof=[(.55,-.5),(.55,-1.0),(.95,-1.05),(1.1,-1.4),(1.9,-1.4),(2.05,-1.0),(2.5,-.9),(2.6,-.6),(2.6,.95),(.55,.95)]
    def seg_run(horizontal,sign,a,bb):
        R=[]
        for t in(a,bb): R.append([b.verts.new((t,y,cz+sign*(hh+d)) if horizontal else (sign*(hw+d),y,cz+t)) for d,y in prof])
        n=len(prof); b.faces.new(R[0]); b.faces.new(R[1][::-1])
        for k in range(n): b.faces.new((R[0][k],R[1][k],R[1][(k+1)%n],R[0][(k+1)%n]))
    for hz,half,cnt in((True,hw,9),(False,hh,6)):
        for sg in(-1,1):
            e=half-.6
            for i in range(cnt): seg_run(hz,sg,-e+2*e*i/cnt+.025,-e+2*e*(i+1)/cnt-.025)
    A.add(b,'Stone',.05,1)
    g=bmesh.new(); sweep_rect(g,hw,hh,[(0,-.35),(0,-1.0),(.2,-1.18),(.42,-1.12),(.58,-.9),(.58,.7),(0,.7)],0,cz); sweep_rect(g,hw,hh,[(1.28,-1.38),(1.34,-1.56),(1.66,-1.56),(1.72,-1.38)],0,cz); A.add(g,'Gold',.03,1,True)
    # 角の石と、金の飾り
    c=bmesh.new()
    for sx in(-1,1):
        for sz in(-1,1): box(c,(sx*(hw+1.3),-.15,cz+sz*(hh+1.3)),(4.1,3.0,4.1)); 
    A.add(c,'StoneDark',.18,2)
    for sx in(-1,1):
        emblem(A,T(sx*(hw+1.3),-1.62,cz+hh+1.3),1.45)
    # 時計のように並ぶ、12 の刻み
    k=bmesh.new()
    for i in range(12):
        a=math.radians(i*30+15); x,z=math.sin(a),math.cos(a); s=min((hw+1.5)/abs(x),(hh+1.5)/abs(z)); x*=s; z*=s
        if abs(abs(x)-hw-1.5)<.01 and abs(abs(z)-hh-1.5)<2.6: continue
        hor=abs(abs(z)-hh-1.5)<.01; box(k,(x,-1.6,cz+z),(.3,.3,1.0) if hor else (1.0,.3,.3))
    A.add(k,'Gold',.05,1)
    # てっぺんの、閉じたシャッター
    M=T(0,-.5,cz+hh+4.1); s=bmesh.new(); lathe(s,[(3.3,.9),(3.3,-.7),(3.05,-1.0),(2.6,-1.0),(2.45,-.6),(2.45,.9)],40,M); A.add(s,'StoneDark',.05,1,True)
    s=bmesh.new(); lathe(s,[(2.5,-.3),(2.5,-.86),(2.32,-1.0),(2.12,-.86),(2.05,-.3)],40,M); A.add(s,'Gold',.02,1,True)
    s=bmesh.new()
    for i in range(8):
        R=M@Matrix.Rotation(math.radians(45*i),4,'Y'); prism(s,[(-.95,2.15),(1.0,2.1),(.62,.52),(.08,.2),(-.3,.36)],-.42-.012*i,-.34-.012*i,R)
    A.add(s,'StoneDark',.015,1); s=bmesh.new(); disc(s,2.2,-.25,.2,32,M); A.add(s,'Glass')
    s=bmesh.new()
    for sx in(-1,1):
        prism(s,[(sx*3.0,cz+hh+2.4),(sx*7.6,cz+hh+2.4),(sx*7.0,cz+hh+3.2),(sx*4.9,cz+hh+3.6),(sx*3.6,cz+hh+5.2),(sx*2.7,cz+hh+5.4)],-1.0,.7)
    A.add(s,'Stone',.12,2)
    f=bmesh.new()
    for sx in(-1,1): box(f,(sx*(hw+1.3),0,.35),(6,4.6,1.5),None,.92); box(f,(sx*(hw+1.3),0,-.15),(7,5.4,.7))
    A.add(f,'Stone',.1,2); return A.done()
def trial_stone():
    A=Asset('TrialStone'); b=bmesh.new(); box(b,(0,0,.06),(2.5,1.5,.36)); box(b,(0,0,.33),(2.15,1.15,.22)); A.add(b,'Stone',.04,2)
    def arch(w,z0,z1,rise,n=10): return [(-w,z0),(w,z0)]+[(w*math.cos(math.pi*i/n),z1+rise*math.sin(math.pi*i/n)) for i in range(n+1)]
    s=bmesh.new(); prism(s,arch(.93,.42,2.62,.6),-.2,.25); A.add(s,'StoneDark',.03,1)
    # 外側の縁
    s=bmesh.new(); o=arch(.95,.42,2.62,.62,12)[1:]; i_=arch(.78,.42,2.62,.47,12)[1:]
    for k in range(len(o)-1): prism(s,[o[k],o[k+1],i_[k+1],i_[k]],-.32,.3)
    prism(s,[o[-1],(-.95,.42),(-.78,.42),i_[-1]],-.32,.3); A.add(s,'Stone',.018,1)
    g=bmesh.new(); sweep_rect(g,.535,.37,[(-.03,-.18),(-.01,-.33),(.05,-.37),(.1,-.33),(.12,-.18)],0,2.05); A.add(g,'Gold',.008,1,True)
    r=bmesh.new(); lathe(r,[(.42,-.18),(.43,-.26),(.48,-.3),(.54,-.26),(.55,-.18)],32,T(0,0,.98)); A.add(r,'Gold',.006,1,True)
    s=bmesh.new()
    for k in range(12): box_m(s,T(0,-.23,.98)@Matrix.Rotation(math.radians(30*k),4,'Y')@T(0,0,.62),(.035,.07,.09))
    A.add(s,'Gold',.006,1); c=bmesh.new(); box(c,(0,0,3.27),(.42,.42,.16)); A.add(c,'Gold',.03,1); return A.done()
def dial(A,M,r,hands=True,brass='Gold',hour=93.5,minute=42):
    d=bmesh.new(); lathe(d,[(.0001*r,-.07*r),(.35*r,-.062*r),(.7*r,-.04*r),(1.0*r,.0),(1.0*r,.05*r),(.0001*r,.05*r)],48,M); A.add(d,'Dial',0,1,True)
    k=bmesh.new()
    for i in range(60):
        big=i%15==0; mid=i%5==0; ln=(.2 if big else .15 if mid else .045)*r; w=(.06 if big else .036 if mid else .012)*r; R=M@Matrix.Rotation(math.radians(6*i),4,'Y'); rr=.92*r-ln/2; box_m(k,R@T(0,-.045*r,rr),(w,.05*r,ln))
    lathe(k,[(.955*r,.0),(.955*r,-.04*r),(.975*r,-.04*r),(.975*r,0)],48,M); A.add(k,'Iron',0)
    if hands:
        h=bmesh.new(); H=[(-.035,-.14),(.035,-.14),(.03,.3),(.075,.36),(.045,.42),(0,.56),(-.045,.42),(-.075,.36),(-.03,.3)]; m=[(-.028,-.2),(.028,-.2),(.018,.6),(.05,.65),(0,.84),(-.05,.65),(-.018,.6)]
        prism(h,[(x*r,z*r) for x,z in H],-.105*r,-.085*r,M@Matrix.Rotation(math.radians(hour),4,'Y')); prism(h,[(x*r,z*r) for x,z in m],-.135*r,-.115*r,M@Matrix.Rotation(math.radians(minute),4,'Y')); A.add(h,'Iron',.004*r,1); c=bmesh.new(); disc(c,.06*r,-.16*r,-.05*r,20,M); A.add(c,brass,.01*r,2,True)
def clock_face():
    A=Asset('ClockFace'); M=Matrix(); dial(A,M,1.0,False)
    s=bmesh.new(); lathe(s,[(1.0,.1),(1.0,-.1),(1.05,-.2),(1.13,-.2),(1.18,-.08),(1.18,.1)],48,M); A.add(s,'Gold',.008,1,True)
    s=bmesh.new()
    for i in range(16):
        a=360/16; lathe(s,[(1.17,.12),(1.17,-.12),(1.36,-.12),(1.36,.12)],3,M,True,i*a+.6,(i+1)*a-.6)
    A.add(s,'Stone',.02,1); s=bmesh.new()
    for i in range(4): box_m(s,Matrix.Rotation(math.radians(90*i),4,'Y')@T(0,-.06,1.34),(.3,.36,.34))
    A.add(s,'StoneDark',.03,2); return A.done()
def clock_hand(name,pts,y0,y1,cap):   # 針だけ。12 時を向いた形で、時計の真ん中が原点
    A=Asset(name); M=Matrix(); h=bmesh.new(); prism(h,pts,y0,y1,M); A.add(h,'Iron',.004,1)
    if cap: c=bmesh.new(); disc(c,.06,-.16,-.05,20,M); A.add(c,'Gold',.01,2,True)
    return A.done()
def clock_hour(): return clock_hand('ClockHourHand',[(-.035,-.14),(.035,-.14),(.03,.3),(.075,.36),(.045,.42),(0,.56),(-.045,.42),(-.075,.36),(-.03,.3)],-.105,-.085,False)
def clock_minute(): return clock_hand('ClockMinuteHand',[(-.028,-.2),(.028,-.2),(.018,.6),(.05,.65),(0,.84),(-.05,.65),(-.018,.6)],-.135,-.115,True)
def ruin_stage():
    A=Asset('RuinStage'); b=bmesh.new(); py=-17; masonry(b,0,py,40,20,.5,5.5,1.0,2.4); masonry(b,0,13,12,8,.5,5.5,1.0,2.0); A.add(b,'Stone',.05,1)
    b=bmesh.new(); 
    for cy,w,d in((py,41.6,21.6),(13,13.2,9.2)): masonry(b,0,cy,w,d,-.4,.62,1.02,2.6,.9,.02)
    A.add(b,'StoneDark',.08,1); b=bmesh.new(); slabs(b,0,py,40.5,20.5,6.0,2.05); slabs(b,0,13,12.4,8.4,6.0,2.05); A.add(b,'StoneDark',.035,1)
    b=bmesh.new(); cornice(b,0,py,39.9,19.9,5.94); cornice(b,0,13,11.9,7.9,5.94); A.add(b,'Stone',0)
    # 付け柱
    b=bmesh.new(); 
    for x in(-19.2,-12.8,-6.4,0,6.4,12.8,19.2):
        for sy in(-1,1): 
            y=py+sy*10.05; box(b,(x,y,2.95),(1.3,.7,4.7)); box(b,(x,y+sy*.05,.95),(1.7,.95,.7)); box(b,(x,y+sy*.05,5.05),(1.6,.95,.5))
    for sx in(-1,1):
        for y in(-24,-17,-10): box(b,(sx*20.05,y,2.95),(.7,1.3,4.7)); box(b,(sx*20.1,y,.95),(.95,1.7,.7)); box(b,(sx*20.1,y,5.05),(.95,1.6,.5))
    A.add(b,'StoneDark',.06,1)
    # 段：上から 5.7, 5.4 …（当たり判定の箱と同じ高さ）
    b=bmesh.new()
    for i in range(20):
        top=6-.3*(i+1); y=17+.55*i+.275; n=4; off=(i%2)*.55
        xs=[-4.5]+[-4.5+9*(k+.5+(.25 if i%2 else -.05))/n for k in range(n)]+[4.5]
        for k in range(len(xs)-1): box(b,((xs[k]+xs[k+1])/2,y-.03,top-.4),(xs[k+1]-xs[k]-.02,.62,.8))
    A.add(b,'Stone',.03,1); b=bmesh.new()
    for sx in(-1,1):
        prism_x=[(17,-.4),(17,6.35),(17.6,6.35),(28.4,.65),(28.4,-.4)]; a=[b.verts.new((sx*4.45,y,z)) for y,z in prism_x]; c=[b.verts.new((sx*5.35,y,z)) for y,z in prism_x]; b.faces.new(a); b.faces.new(c[::-1])
        for k in range(5): b.faces.new((a[k],c[k],c[(k+1)%5],a[(k+1)%5]))
        box(b,(sx*4.9,28.9,.55),(1.5,1.5,2.0)); box(b,(sx*4.9,28.9,1.65),(1.75,1.75,.25)); box(b,(sx*4.9,16.6,6.45),(1.4,1.4,1.0)); box(b,(sx*4.9,16.6,7.05),(1.65,1.65,.24))
    A.add(b,'StoneDark',.07,1); return A.done()
def pillar(name,w):
    A=Asset(name); b=bmesh.new(); masonry(b,0,0,w,w,-1,3.6,.77,1.35,.5,.03); A.add(b,'Stone',.04,1); b=bmesh.new(); slabs(b,0,0,w+.35,w+.35,4.06,1.45,.26,.012); A.add(b,'StoneDark',.03,1); b=bmesh.new(); cornice(b,0,0,w-.05,w-.05,3.84,.62); A.add(b,'Stone',0); return A.done()
def drift_stairs():
    A=Asset('DriftStairs'); b=bmesh.new()
    for i in range(13):
        top=4.06-.3*(i+1); y=2.2+.5*i+.25
        for k in range(2): s=(1.6 if (i+k)%2 else 1.4)-.02; box(b,((-.8 if (i)%2 else -.7)+(.0 if k==0 else 1.5) if k==0 else (.8 if i%2==0 else .7),y-.03,top-.45),(s,.57,.9))
    A.add(b,'Stone',.03,1); b=bmesh.new()
    for sx in(-1,1):
        P=[(2.05,-1.2),(2.05,4.1),(2.5,4.1),(8.9,.25),(8.9,-1.2)]; a=[b.verts.new((sx*1.48,y,z)) for y,z in P]; c=[b.verts.new((sx*1.95,y,z)) for y,z in P]; b.faces.new(a); b.faces.new(c[::-1])
        for k in range(5): b.faces.new((a[k],c[k],c[(k+1)%5],a[(k+1)%5]))
    A.add(b,'StoneDark',.05,1); return A.done()
def lake_plinth():
    A=Asset('LakePlinth'); b=bmesh.new(); masonry(b,0,0,4.6,4.6,-1.9,.8,.68,1.5,.5,.035); A.add(b,'Stone',.045,1); b=bmesh.new(); slabs(b,0,0,4.9,4.9,1.11,1.65,.24,.012); masonry(b,0,0,5.5,5.5,-2.1,-1.0,.55,1.8,.7,.05); A.add(b,'StoneDark',.04,1); b=bmesh.new(); cornice(b,0,0,4.55,4.55,.9,.7); A.add(b,'Stone',0); return A.done()
def gallows():
    A=Asset('PendulumGallows'); b=bmesh.new(); h=8.9
    for sy in(-1,1):
        for sx in(-1,1):
            p=Vector((sx*1.5,sy*4.75,-.4)); q=Vector((sx*.18,sy*4.6,h)); d=q-p; box_m(b,Matrix.Translation((p+q)/2)@d.to_track_quat('Z','Y').to_matrix().to_4x4(),(.4,.4,d.length))
        box(b,(0,sy*4.68,3.0),(2.3,.28,.3)); box(b,(0,sy*4.66,5.9),(1.5,.26,.28))
        p=Vector((0,sy*4.6,6.9)); q=Vector((0,sy*2.9,8.7)); d=q-p; box_m(b,Matrix.Translation((p+q)/2)@d.to_track_quat('Z','X').to_matrix().to_4x4(),(.24,.24,d.length))
    box(b,(0,0,8.75),(.46,11.2,.46)); A.add(b,'Wood',.035,1); b=bmesh.new()
    for y in(-4.62,0,4.62): box(b,(0,y,8.75),(.54,.32,.54))
    for sy in(-1,1): box(b,(0,sy*4.68,3.0),(.5,.36,.38))
    A.add(b,'Iron',.02,1); return A.done()
def pocket_watch():
    A=Asset('PocketWatch'); r=5.0; M=Matrix(); dial(A,M,r,True,'Brass',93.5,42)
    # 小さな秒の盤
    s=bmesh.new(); lathe(s,[(1.05,-.2),(1.05,-.36),(1.18,-.4),(1.28,-.3),(1.28,-.15)],32,T(0,0,-2.3)); 
    A.add(s,'Brass',.01,1,True); s=bmesh.new(); prism(s,[(-.05,-.25),(.05,-.25),(.02,.85),(-.02,.85)],-.46,-.4,T(0,0,-2.3)@Matrix.Rotation(math.radians(200),4,'Y')); A.add(s,'Iron')
    c=bmesh.new(); lathe(c,[(4.95,.15),(4.95,-.35),(5.12,-.62),(5.4,-.66),(5.62,-.45),(5.7,0),(5.62,.45),(5.3,.85),(4.2,1.25),(2.4,1.5),(.001,1.58),(.001,1.2),(4.6,.6)],64,M); A.add(c,'Brass',0,1,True)
    k=bmesh.new()
    for i in range(72): box_m(k,Matrix.Rotation(math.radians(5*i),4,'Y')@T(0,0,5.68),(.16,.5,.14))
    A.add(k,'Brass',.03,1)
    # りゅうずと輪
    n=bmesh.new(); Q=T(0,0,5.6)@Matrix.Rotation(math.radians(-90),4,'X'); lathe(n,[(.001,.0),(.62,0),(.55,-.5),(.55,-.9),(.001,-.9)],24,Q); A.add(n,'Brass',.02,1,True); n=bmesh.new(); lathe(n,[(.001,-.9),(.86,-.9),(.92,-1.0),(.92,-1.75),(.8,-1.95),(.001,-2.0)],24,Q); 
    for i in range(24): box_m(n,T(0,0,5.6)@Matrix.Rotation(math.radians(15*i),4,'Z')@T(0,-.92,1.38),(.12,.12,.7))
    A.add(n,'Brass',.02,1,True)
    def torus(bm,R,t,M,sx=1,n=28,m=10):
        V=[[bm.verts.new(M@Vector(((R+t*math.cos(2*math.pi*j/m))*math.sin(2*math.pi*i/n),t*math.sin(2*math.pi*j/m),sx*(R+t*math.cos(2*math.pi*j/m))*math.cos(2*math.pi*i/n)))) for j in range(m)] for i in range(n)]
        for i in range(n):
            for j in range(m): bm.faces.new((V[i][j],V[i][(j+1)%m],V[(i+1)%n][(j+1)%m],V[(i+1)%n][j]))
    t=bmesh.new(); torus(t,1.45,.2,T(0,0,8.0)); A.add(t,'Brass',0,1,True); return A.done()
def watch_chain():
    A=Asset('WatchChain'); b=bmesh.new(); x=y=0; a=0; random.seed(4)
    for i in range(13):
        a+=J(16)+5; x+=1.12*math.cos(math.radians(a)); y+=1.12*math.sin(math.radians(a)); flat=i%2==0
        M=Matrix.Translation((x,y,.16 if flat else .3))@Matrix.Rotation(math.radians(a),4,'Z')@Matrix.Rotation(math.radians(90),4,'Y')@(Matrix.Rotation(math.radians(90),4,'Z') if flat else Matrix.Rotation(math.radians(J(14)),4,'Z')); n,m=18,8
        V=[[b.verts.new(M@Vector(((.42+.13*math.cos(2*math.pi*j/m))*math.sin(2*math.pi*k/n),.13*math.sin(2*math.pi*j/m),(.78+.13*math.cos(2*math.pi*j/m))*math.cos(2*math.pi*k/n)))) for j in range(m)] for k in range(n)]
        for k in range(n):
            for j in range(m): b.faces.new((V[k][j],V[k][(j+1)%m],V[(k+1)%n][(j+1)%m],V[(k+1)%n][j]))
    A.add(b,'Brass',0,1,True); return A.done()
def camera_statue():
    A=Asset('CameraStatue'); b=bmesh.new(); box(b,(0,0,.12),(3.4,3.4,.5)); box(b,(0,0,.5),(2.9,2.9,.3)); A.add(b,'StoneDark',.05,2); b=bmesh.new(); box(b,(0,0,1.15),(2.3,2.3,1.1)); cornice(b,0,0,2.3,2.3,1.75,.42); sweep_rect(b,1.12,1.12,[(-.02,.62),(.16,.62),(.1,.84),(-.02,.9)],0,0,True); A.add(b,'Stone',.03,1)
    g=bmesh.new(); sweep_rect(g,.62,.32,[(-.02,-1.1),(0,-1.2),(.06,-1.22),(.1,-1.1)],0,1.18); A.add(g,'Gold',.008,1)
    s=bmesh.new(); top=Vector((0,.1,3.55))
    for a in(0,125,235):
        f=Vector((math.sin(math.radians(a))*.95,-math.cos(math.radians(a))*.95*-1,1.72)); t=top+Vector((math.sin(math.radians(a))*.22,math.cos(math.radians(a))*.22,0)); d=t-f; box_m(s,Matrix.Translation((f+t)/2)@d.to_track_quat('Z','Y').to_matrix().to_4x4(),(.15,.2,d.length)); box(s,(f.x,f.y,1.78),(.26,.26,.12))
    box(s,(0,.1,3.6),(.75,.75,.16)); box(s,(0,-.12,3.74),(.6,2.1,.13)); A.add(s,'StoneDark',.02,1)
    s=bmesh.new(); box(s,(0,.62,4.45),(1.35,.5,1.3)); box(s,(0,.36,4.45),(1.5,.12,1.45)); box(s,(0,-.72,4.4),(1.05,.13,1.05))
    for i in range(9):
        t=i/8; w=1.22-.36*t; box(s,(0,.24-.1*i,4.45-.05*t),(w,.055,w)); box(s,(0,.19-.1*i,4.45-.05*t),(w-.13,.06,w-.13))
    A.add(s,'Stone',.015,1)
    l=bmesh.new(); Q=T(0,-.78,4.4); lathe(l,[(.3,.05),(.4,.05),(.4,-.1),(.33,-.14),(.33,-.42),(.4,-.46),(.4,-.6),(.31,-.62),(.28,-.5),(.28,-.05)],28,Q); A.add(l,'Gold',.008,1,True); l=bmesh.new(); lathe(l,[(.001,-.5),(.16,-.47),(.29,-.38),(.29,-.3),(.001,-.3)],24,Q); A.add(l,'Glass',0,1,True)
    # 後ろにかけた布
    c=bmesh.new(); n=22; rows=[]
    for j in range(7):
        z=5.18-.27*j; g_=j/6; row=[]
        for i in range(n+1):
            u=i/n*2-1; w=.8+.1*g_; x=u*w; y=.5+(.55+.18*g_)*(1-abs(u)**5)**.5+(.05*g_)*math.sin(i*2.1); row.append(c.verts.new((x,y,z-.05*math.cos(i*1.3)*g_)))
        rows.append(row)
    for j in range(6):
        for i in range(n): c.faces.new((rows[j][i],rows[j][i+1],rows[j+1][i+1],rows[j+1][i]))
    f=[c.verts.new((v.co.x,.45,5.2)) for v in rows[0]]
    for i in range(n): c.faces.new((f[i],f[i+1],rows[0][i+1],rows[0][i]))
    o=A.add(c,'StoneDark',0,1,True); md=o.modifiers.new('s','SOLIDIFY'); md.thickness=.07; return A.done()
def foot_mark():
    A=Asset('FootMark'); b=bmesh.new(); box(b,(0,0,-.02),(1.2,1.2,.1)); A.add(b,'StoneDark',.02,1); g=bmesh.new()
    for sx in(-1,1):
        def ell(cx,cy,rx,ry,n=14): return [(cx+rx*math.cos(2*math.pi*i/n),cy+ry*math.sin(2*math.pi*i/n)) for i in range(n)]
        for cx,cy,rx,ry in((sx*.17,-.1,.085,.15),(sx*.165,.17,.065,.075)):
            v0=[g.verts.new((x,y,.02)) for x,y in ell(cx,cy,rx,ry)]; v1=[g.verts.new((x,y,.045)) for x,y in ell(cx,cy,rx,ry)]; g.faces.new(v1)
            for i in range(len(v0)): g.faces.new((v0[i],v0[(i+1)%len(v0)],v1[(i+1)%len(v0)],v1[i]))
    for sx in(-1,1):
        for sy in(-1,1): box(g,(sx*.38,sy*.48,.035),(.2,.035,.02)); box(g,(sx*.48,sy*.38,.035),(.035,.2,.02))
    A.add(g,'Gold'); return A.done()
ALL={'GiantFrame':giant_frame,'TrialStone':trial_stone,'ClockFace':clock_face,'ClockHourHand':clock_hour,'ClockMinuteHand':clock_minute,'RuinStage':ruin_stage,'StepPillar':lambda:pillar('StepPillar',4),'StepPillarLarge':lambda:pillar('StepPillarLarge',5),'DriftStairs':drift_stairs,'LakePlinth':lake_plinth,'PendulumGallows':gallows,'PocketWatch':pocket_watch,'WatchChain':watch_chain,'CameraStatue':camera_statue,'FootMark':foot_mark}
objs={}
for n,f in ALL.items():
    if not ONLY or n in ONLY: objs[n]=f()
x=0
for n,o in objs.items(): w=max(o.dimensions.x,3); o.location.x=x+w/2; x+=w+3
if not ONLY: bpy.ops.wm.save_as_mainfile(filepath=OUT+'/WorldLandmarks.blend')
# 確認の絵
cam=bpy.data.objects.new('Cam',bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera=cam; cam.data.clip_end=500
for e,rot in((3.2,(50,0,-35)),(1.1,(60,0,130))):
    l=bpy.data.lights.new('S','SUN'); l.energy=e; o=bpy.data.objects.new('S',l); o.rotation_euler=[math.radians(a) for a in rot]; sc.collection.objects.link(o)
w=bpy.data.worlds.new('W'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.25,.3,.4,1)
ids=[i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items]; sc.render.engine='BLENDER_EEVEE' if 'BLENDER_EEVEE' in ids else 'BLENDER_EEVEE_NEXT'
sc.render.resolution_x=520; sc.render.resolution_y=400; sc.view_settings.view_transform='Standard'
for n,o in objs.items():
    for q in objs.values(): q.hide_render=q is not o
    bpy.context.view_layer.update(); bb=[o.matrix_world@Vector(c) for c in o.bound_box]; c=sum(bb,Vector())/8; R=max((v-c).length for v in bb); d=Vector((-.45,-1,.42)).normalized(); 
    if n in('RuinStage','DriftStairs'): d=Vector((-.6,.9,.55)).normalized()
    cam.location=c+d*R*2.7; cam.rotation_euler=(-d).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{OUT}/r_{n}.png'; bpy.ops.render.render(write_still=True)
