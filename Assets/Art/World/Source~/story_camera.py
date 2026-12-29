# 始まりの場面で拾うカメラ（OldCamera）。world_landmarks.py の部品を使う。-Y が正面（レンズ）、Z が上。原点は底の中心。実物の大きさ
# 使い方：blender -b --python story_camera.py -- 出力フォルダ
import os
HERE=os.path.dirname(os.path.abspath(__file__))
src=open(HERE+'/world_landmarks.py',encoding='utf-8').read(); exec(src[:src.index("ALL={'GiantFrame'")])
for n,c,me_,ro in(('Leather',(.05,.032,.022),0,.75),('Silver',(.62,.6,.56),1,.35),('Black',(.02,.02,.022),0,.45),('Strap',(.24,.11,.05),0,.7),('Lens',(.02,.03,.07),0,.05),('GoldTrim',(.75,.52,.2),1,.3)):
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*c,1); b.inputs['Metallic'].default_value=me_; b.inputs['Roughness'].default_value=ro; MATS[n]=m
def plate(bm,w,d,z0,z1,r,seg=10):
    """角の丸い、平たい板"""
    pts=[]
    for sx,sy,a0 in((1,1,0),(-1,1,90),(-1,-1,180),(1,-1,270)):
        for i in range(seg+1):
            a=math.radians(a0+90*i/seg); pts.append((sx*(w/2-r)+r*math.cos(a),sy*(d/2-r)+r*math.sin(a)))
    lo=[bm.verts.new((x,y,z0)) for x,y in pts]; hi=[bm.verts.new((x,y,z1)) for x,y in pts]; n=len(pts)
    for i in range(n): bm.faces.new((lo[i],lo[(i+1)%n],hi[(i+1)%n],hi[i]))
    bm.faces.new(lo[::-1]); bm.faces.new(hi)
def knob(A,x,y,z,r,h,mat='Silver',ridges=0):
    b=bmesh.new(); n=ridges*2 or 28; lo=[];hi=[]
    for i in range(n):
        a=2*math.pi*i/n; q=r*(1-.07*(i%2)) if ridges else r
        lo.append(b.verts.new((x+q*math.cos(a),y+q*math.sin(a),z))); hi.append(b.verts.new((x+q*math.cos(a),y+q*math.sin(a),z+h)))
    for i in range(n): b.faces.new((lo[i],lo[(i+1)%n],hi[(i+1)%n],hi[i]))
    b.faces.new(lo[::-1]); b.faces.new(hi); A.add(b,mat,.0005,1,True)
def old_camera():
    A=Asset('OldCamera')
    b=bmesh.new(); plate(b,.142,.040,.006,.062,.0185); A.add(b,'Leather',.0008,2,True)
    b=bmesh.new(); plate(b,.145,.043,0,.007,.02); plate(b,.145,.043,.061,.078,.02); A.add(b,'Silver',.0016,3,True)
    b=bmesh.new(); box(b,(0,.0,.0835),(.058,.036,.013),None,.88); A.add(b,'Silver',.003,3,True)
    b=bmesh.new(); box(b,(0,-.0175,.0825),(.034,.004,.0085)); box(b,(0,.0182,.083),(.024,.003,.009)); box(b,(.045,-.0212,.0695),(.017,.002,.0085)); A.add(b,'Black',.0006,1)
    b=bmesh.new(); box(b,(0,-.0194,.0825),(.028,.001,.006)); box(b,(.045,-.0221,.0695),(.0135,.001,.006)); A.add(b,'Lens')
    M=T(0,-.020,.036)
    b=bmesh.new(); lathe(b,[(.0001,0),(.031,0),(.031,-.004),(.0285,-.006),(.0285,-.010),(.0001,-.010)],56,M); A.add(b,'Silver',.0004,1,True)
    b=bmesh.new(); lathe(b,[(.0001,-.009),(.0265,-.009),(.0265,-.017),(.0255,-.018),(.0255,-.026),(.0001,-.026)],56,M); A.add(b,'Black',.0004,1,True)
    b=bmesh.new(); lathe(b,[(.020,-.024),(.0268,-.024),(.0268,-.031),(.0245,-.0335),(.0215,-.0335),(.020,-.028)],56,M); A.add(b,'Silver',.0004,1,True)
    b=bmesh.new(); lathe(b,[(.0268,-.0125),(.0275,-.0125),(.0275,-.0145),(.0268,-.0145)],56,M); lathe(b,[(.0192,-.0265),(.0205,-.0265),(.0205,-.0285),(.0192,-.0285)],56,M); A.add(b,'GoldTrim',0,1,True)
    b=bmesh.new(); prof=[(.0195*math.sin(math.radians(a)),-.0245-.0045*math.cos(math.radians(a))) for a in(90,75,60,45,30,15,.5)]; lathe(b,prof,48,M,False); A.add(b,'Lens',0,1,True)
    for i in range(44):
        a=2*math.pi*i/44; b=bmesh.new(); M2=T(0,-.0425,.036)@Matrix.Rotation(a,4,'Y'); q=box(b,(0,0,.0262),(.0018,.006,.0016)); bmesh.ops.transform(b,matrix=M2,verts=b.verts); A.add(b,'Black')
    knob(A,-.052,0,.077,.0115,.007,'Silver',22); knob(A,-.052,0,.083,.0085,.0015,'Black')
    knob(A,.050,0,.077,.0125,.006,'Silver',26); knob(A,.036,-.008,.077,.0052,.006,'GoldTrim'); knob(A,.036,-.008,.083,.0034,.0016,'Silver')
    # ひもの金具と、地面にゆるく落ちたひも
    for s in(-1,1):
        b=bmesh.new(); lathe(b,[(.0035,-.001),(.0055,-.001),(.0055,.001),(.0035,.001)],20,T(s*.0755,0,.058)@Matrix.Rotation(math.radians(90),4,'Z')); A.add(b,'Silver',0,1,True)
    ctrl=[(.0785,0,.057),(.098,.004,.044),(.118,.022,.012),(.150,.058,.0035),(.158,.112,.0035),(.118,.160,.0035),(.050,.172,.006),(-.012,.150,.0035),(-.060,.168,.0035),(-.122,.158,.0035),(-.154,.108,.0035),(-.146,.052,.0035),(-.116,.018,.012),(-.097,.002,.044),(-.0785,0,.057)]
    P=[Vector(p) for p in ctrl]; path=[]
    for i in range(len(P)-1):
        p0,p1,p2,p3=P[max(i-1,0)],P[i],P[i+1],P[min(i+2,len(P)-1)]
        for k in range(8):
            t=k/8; path.append(.5*((2*p1)+(p2-p0)*t+(2*p0-5*p1+4*p2-p3)*t*t+(3*p1-p0-3*p2+p3)*t**3))
    path.append(P[-1]); b=bmesh.new(); R=[]; hw,ht=.0052,.0011
    for i,p in enumerate(path):
        d=(path[min(i+1,len(path)-1)]-path[max(i-1,0)]).normalized(); side=d.cross(Vector((0,0,1))).normalized(); up=side.cross(d).normalized()
        R.append([b.verts.new(p+side*(hw*x)+up*(ht*y)) for x,y in((-1,-1),(1,-1),(1,1),(-1,1))])
    for a,c in zip(R,R[1:]):
        for k in range(4): b.faces.new((a[k],a[(k+1)%4],c[(k+1)%4],c[k]))
    b.faces.new(R[0][::-1]); b.faces.new(R[-1]); A.add(b,'Strap',0,1,True); return A.done()
o=old_camera()
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/StoryCamera.blend')
cam=bpy.data.objects.new('Cam',bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera=cam; cam.data.clip_start=.001; cam.data.lens=60
for e,rot in((3.0,(50,0,-35)),(1.2,(60,0,130))):
    l=bpy.data.lights.new('S','SUN'); l.energy=e; q=bpy.data.objects.new('S',l); q.rotation_euler=[math.radians(a) for a in rot]; sc.collection.objects.link(q)
w=bpy.data.worlds.new('W'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.45,.5,.6,1)
ids=[i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items]; sc.render.engine='BLENDER_EEVEE' if 'BLENDER_EEVEE' in ids else 'BLENDER_EEVEE_NEXT'
sc.render.resolution_x=900; sc.render.resolution_y=640
for nm,d in(('front',(-.5,-1,.75)),('back',(.4,1,.8))):
    d=Vector(d).normalized(); cam.location=Vector((0,.03,.035))+d*.62; cam.rotation_euler=(-d).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{OUT}/cam_{nm}.png'; bpy.ops.render.render(write_still=True)
