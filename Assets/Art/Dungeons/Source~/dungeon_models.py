# ダンジョンに置くモデル。world_landmarks.py の部品を使う。-Y が正面（Unity では +Z）、Z が上
import sys, os
HERE=os.path.dirname(os.path.abspath(__file__))
src=open([p for p in(HERE+'/world.py',HERE+'/../../World/Source~/world_landmarks.py') if os.path.exists(p)][0],encoding='utf-8').read()
exec(src[:src.index("ALL={'GiantFrame'")])
def outline():
    """欠けた石壁の、正面から見た形。左下から時計まわり（x, z）"""
    return [(-2.32,0),(-2.4,.9),(-2.28,1.0),(-2.36,1.9),(-2.22,2.5),(-2.3,2.95),(-1.95,3.2),(-1.5,3.12),(-1.05,3.36),(-.35,3.42),(.1,3.3),(.75,3.44),(1.2,3.26),(1.42,2.98),(1.85,3.02),(2.14,2.74),(2.2,2.3),(2.38,2.1),(2.3,1.3),(2.42,.6),(2.34,0)]
def ability_mural_wall():
    """能力の眠る壁画の石壁。絵の面（幅 3.9 × 高さ 2.6、中心の高さ 1.72）は AbilityMuralFace として別に作る"""
    A=Asset('AbilityMuralWall'); P=outline(); w=bmesh.new(); prism(w,P,-.02,.5); A.add(w,'StoneDark',.05,2)
    s=bmesh.new(); hw,hh,cz=1.99,1.34,1.72   # 絵のまわりに残った、石の縁
    for side in range(4):
        L=2*hw+.3 if side%2==0 else 2*hh-.02; n=6 if side%2==0 else 4
        for i in range(n):
            if (side,i) in((2,4),(2,5),(1,3)): continue   # 欠けたところ
            u=-L/2+L*(i+.5)/n; t=.22+J(.03); d=.2+J(.05); c=(u,-.06+J(.02),cz+(-1 if side==0 else 1)*(hh+t/2)) if side%2==0 else ((1 if side==1 else -1)*(hw+t/2),-.06+J(.02),cz+u)
            box(s,c,(L/n-.02,d,t) if side%2==0 else (t,d,L/n-.02),(J(1.2),J(1.2),J(1.2)))
    slabs(s,0,-.25,5.2,1.5,.12,.86,.14,.012); A.add(s,'Stone',.025,1)
    r=bmesh.new()   # 足もとの、くずれた石
    for x,y,k in((-2.35,-.62,.34),(-1.95,-.8,.2),(1.7,-.72,.26),(2.25,-.55,.42),(2.55,-.2,.24),(-2.6,-.1,.28),(2.05,-.95,.15),(1.45,-.95,.12),(-1.6,-.6,.13)): box(r,(x,y,.12+k*.38),(k*1.25,k*.95,k*.8),(J(18),J(18),J(60)),.86)
    A.add(r,'StoneDark',.03,1); return A.done()
def ability_mural_face():
    bm=bmesh.new(); hw,hh,cz=1.99,1.34,1.72; nx,nz=12,8; uv=bm.loops.layers.uv.new('UVMap'); V=[[bm.verts.new((-hw+2*hw*i/nx,-.035-.012*math.sin(i*1.7+j)*(0<i<nx and 0<j<nz),cz-hh+2*hh*j/nz)) for j in range(nz+1)] for i in range(nx+1)]
    for i in range(nx):
        for j in range(nz):
            f=bm.faces.new((V[i][j],V[i+1][j],V[i+1][j+1],V[i][j+1]))
            for l,(a,b) in zip(f.loops,((i,j),(i+1,j),(i+1,j+1),(i,j+1))): l[uv].uv=(a/nx,b/nz)
    A=Asset('AbilityMuralFace'); A.add(bm,'StoneDark'); return A.done()
ALL={'AbilityMuralWall':ability_mural_wall,'AbilityMuralFace':ability_mural_face}
objs={}
for n,f in ALL.items():
    if not ONLY or n in ONLY: r=f(); objs[n]=r if isinstance(r,list) else [r]
x=0
for n,l in objs.items():
    w=max(max(o.dimensions.x for o in l),1.2)
    for o in l: o.location.x+=x+w/2
    x+=w+.6
if not ONLY: bpy.ops.wm.save_as_mainfile(filepath=OUT+"/DungeonModels.blend")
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
pp=[n for n in objs if False]
for n,l in objs.items():
    if False: continue
    shot(l,n,(.5,.75,.6) if n=='LastArena' else (-.45,-1,.42),(560,430))
