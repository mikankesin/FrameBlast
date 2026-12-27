# 「見つめる瞳」 石の輪に守られた、大きなレンズの目。モデル・骨・動きを全部ここで作る
import bpy, bmesh, math, random, sys
from mathutils import Vector, Matrix, Euler
OUT=sys.argv[sys.argv.index('--')+1]
random.seed(7)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene; sc.render.fps=30
def mat(name,col,metal=0,rough=.6,emit=None,es=0):
    m=bpy.data.materials.new(name); m.use_nodes=True; b=m.node_tree.nodes.get('Principled BSDF')
    b.inputs['Base Color'].default_value=(*col,1); b.inputs['Metallic'].default_value=metal; b.inputs['Roughness'].default_value=rough
    if emit: b.inputs['Emission Color'].default_value=(*emit,1); b.inputs['Emission Strength'].default_value=es
    return m
STONE=mat('EyeStone',(.33,.34,.38),0,.85); DARK=mat('EyeDark',(.09,.1,.13),.2,.55); GOLD=mat('EyeGold',(.72,.5,.2),1,.35); GLASS=mat('EyeGlass',(.03,.05,.09),.1,.06); GLOW=mat('EyeGlow',(.3,.9,1),0,.4,(.3,.9,1),4)
parts=[]   # (object, bone)
def obj(name,bm,mt,bone,smooth=False,bevel=0,seg=2):
    me=bpy.data.meshes.new(name); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
    o=bpy.data.objects.new(name,me); sc.collection.objects.link(o); me.materials.append(mt)
    if bevel:
        md=o.modifiers.new('b','BEVEL'); md.width=bevel; md.segments=seg; md.limit_method='ANGLE'; md.angle_limit=math.radians(35); md.harden_normals=False
    for p in me.polygons: p.use_smooth=smooth
    parts.append((o,bone,smooth)); return o
# 作る向き：Y- が正面（Unity では +Z になる）。中心は原点、あとで高さ 2.6 に上げる
H=2.6
def lathe(profile,seg,axis='Y',jag=0):
    """(r,y) の折れ線を回す。閉じた輪郭"""
    bm=bmesh.new(); rings=[]
    for i in range(seg):
        a=2*math.pi*i/seg; rings.append([bm.verts.new((r*math.cos(a),y,r*math.sin(a))) for r,y in profile])
    n=len(profile)
    for i in range(seg):
        for k in range(n):
            a,b=rings[i],rings[(i+1)%seg]; bm.faces.new((a[k],a[(k+1)%n],b[(k+1)%n],b[k]))
    return bm
def sector(r0,r1,y0,y1,a0,a1,seg=4,rough=0):
    """輪を切り分けた石"""
    bm=bmesh.new(); vs=[]
    for i in range(seg+1):
        a=a0+(a1-a0)*i/seg; row=[]
        for r,y in((r0,y0),(r1,y0),(r1,y1),(r0,y1)):
            j=lambda:random.uniform(-rough,rough)
            row.append(bm.verts.new(((r+j())*math.cos(a),y+j(),(r+j())*math.sin(a))))
        vs.append(row)
    for i in range(seg):
        for k in range(4): bm.faces.new((vs[i][k],vs[i][(k+1)%4],vs[i+1][(k+1)%4],vs[i+1][k]))
    bm.faces.new(vs[0][::-1]); bm.faces.new(vs[-1]); return bm
def box(sx,sy,sz,loc=(0,0,0),rot=(0,0,0),taper=1,rough=0):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1)
    for v in bm.verts:
        t=taper if v.co.z<0 else 1; v.co=Vector((v.co.x*sx*t,v.co.y*sy*t,v.co.z*sz))+Vector([random.uniform(-rough,rough) for _ in range(3)])
    bmesh.ops.transform(bm,matrix=Matrix.Translation(loc)@Euler(rot).to_matrix().to_4x4(),verts=bm.verts); return bm
# --- 胴（鏡筒）: 後ろが丸い石、前が段つきの筒 ---
prof=[(0.02,1.18),(.45,1.12),(.8,.95),(1.02,.68),(1.12,.35),(1.14,-.1),(1.14,-.42),(.98,-.42),(.98,-.2),(.02,-.2)]
obj('Shell',lathe(prof,40),STONE,'Body',True,.02)
obj('BandA',lathe([(1.13,-.05),(1.2,-.05),(1.2,-.2),(1.13,-.2)],48),GOLD,'Body',True,.015)
obj('BandB',lathe([(1.0,.66),(1.09,.62),(1.13,.5),(1.05,.5)],48),GOLD,'Body',True,.01)
for i in range(24):   # 鏡筒のすべり止め
    a=2*math.pi*i/24; bm=box(.1,.34,.09); bmesh.ops.transform(bm,matrix=Matrix.Rotation(-a,4,'Y')@Matrix.Translation((1.15,.2,0)),verts=bm.verts); obj(f'Grip{i}',bm,DARK,'Body',False,.012)
# 正面の縁（石の目地つき）
for i in range(12):
    a=2*math.pi*i/12; g=.022; obj(f'Rim{i}',sector(.93,1.3,-.62,-.34,a+g,a+2*math.pi/12-g,4,.008),STONE,'Body',False,.03)
obj('RimGold',lathe([(.86,-.6),(.94,-.67),(.98,-.6),(.94,-.4),(.86,-.4)],48),GOLD,'Body',True)
# 瞳（レンズ）
lens=[(.01,-.36),(.3,-.335),(.55,-.27),(.86,-.14),(.86,-.1),(.01,-.1)]
obj('Lens',lathe(lens,40),GLASS,'Eye',True)
obj('Iris',lathe([(.24,-.385),(.27,-.4),(.46,-.35),(.47,-.32),(.24,-.32)],40),GLOW,'Eye',True)
for i in range(12):   # 瞳のすじ
    a=2*math.pi*i/12; bm=box(.24,.02,.022,(.62,-.265,0),(0,0,math.radians(-21))); bmesh.ops.transform(bm,matrix=Matrix.Rotation(-a,4,'Y'),verts=bm.verts); obj(f'Ray{i}',bm,GLOW,'Eye',False)
obj('Pupil',lathe([(.005,-.41),(.1,-.4),(.15,-.37),(.005,-.36)],24),GLOW,'Eye',True)
# --- 絞り羽根 8 枚。閉じた形で作り、骨で外へ回して開く ---
NB=8; PIV=.93
blade_pivots=[]
for i in range(NB):
    a=2*math.pi*i/NB; bm=bmesh.new()
    # 羽根の形（支点を通る、弓なりの板）
    pts=[]
    a1=a+2*math.pi/NB*1.25
    c=Vector((0,0,0))
    out=[(.92*math.cos(a+(a1-a)*k/6),.92*math.sin(a+(a1-a)*k/6)) for k in range(7)]
    inn=[(.05*math.cos(a1+.6),.05*math.sin(a1+.6)),(-.06*math.cos(a+.3),-.06*math.sin(a+.3))]
    poly=out+inn; y=-.47-.007*i
    f=[bm.verts.new((x,y,z)) for x,z in poly]; b=[bm.verts.new((x,y+.02,z)) for x,z in poly]
    bm.faces.new(f); bm.faces.new(b[::-1])
    for k in range(len(poly)): bm.faces.new((f[k],b[k],b[(k+1)%len(poly)],f[(k+1)%len(poly)]))
    bone=f'Blade{i}'; blade_pivots.append((bone,Vector((PIV*math.cos(a),-.47,PIV*math.sin(a)))))
    obj(bone+'M',bm,DARK,bone,False)
    # 羽根の縁の金の線
    e0=Vector((out[0][0],y-.012,out[0][1])); e1=Vector((inn[1][0],y-.012,inn[1][1])); d=e1-e0
    bm=box(d.length*.96,.012,.025); ang=math.atan2(d.z,d.x); bmesh.ops.transform(bm,matrix=Matrix.Translation((e0+e1)/2)@Matrix.Rotation(-ang,4,'Y'),verts=bm.verts); obj(bone+'E',bm,GOLD,bone,False)
# --- まぶた（上のひさし） ---
for i in range(5):
    a=math.radians(40+20*i); obj(f'Brow{i}',sector(1.33,1.62+.1*math.sin(math.pi*(i+.5)/5),-.72,-.2,a+.02,a+math.radians(20)-.02,3,.015),STONE,'Brow',False,.04)
obj('BrowGem',box(.2,.16,.3,(0,-.76,1.52),(0,math.radians(45),0)),GLOW,'Brow',False,.02)
# --- 外の輪 2 本（割れた石と金具） ---
def ring(bone,r0,r1,w,n,gap,skip,rot):
    for i in range(n):
        if i in skip: continue
        a=2*math.pi*i/n; bm=sector(r0,r1,-w/2,w/2,a+gap,a+2*math.pi/n-gap,4,.018); bmesh.ops.transform(bm,matrix=rot,verts=bm.verts); obj(f'{bone}S{i}',bm,STONE,bone,False,.035)
        bm=sector(r1-.015,r1+.02,-w*.16,w*.16,a+gap*1.6,a+2*math.pi/n-gap*1.6,4); bmesh.ops.transform(bm,matrix=rot,verts=bm.verts); obj(f'{bone}G{i}',bm,GLOW if i%3==0 else GOLD,bone,False)
        if i%2==0:   # 飛び出た石
            bm=box(.2,w*.62,.26,(r1+.08,0,0),(0,0,0),1,.02); bmesh.ops.transform(bm,matrix=rot@Matrix.Rotation(-(a+math.pi/n),4,'Y'),verts=bm.verts); obj(f'{bone}K{i}',bm,DARK,bone,False,.03)
ring('RingA',1.86,2.1,.36,14,.03,(5,),Matrix.Identity(4))
ring('RingB',2.32,2.52,.26,18,.028,(3,4,11),Matrix.Identity(4))
# --- 浮いている石の爪 4 本（たたきつけに使う） ---
claws=[]
for i,(sx,sz) in enumerate(((1,.42),(-1,.42),(1,-.62),(-1,-.62))):
    bone=f'Claw{i}'; base=Vector((sx*2.95,-.15,sz*1.35)); claws.append((bone,base))
    for nm,b,m in(('A',box(.46,.5,.95,(0,0,.1),(0,0,0),.72,.03),STONE),('B',box(.34,.38,.7,(0,0,-.66),(0,0,0),.12,.02),DARK),('C',box(.5,.54,.09,(0,0,-.32)),GOLD),('D',box(.08,.06,.42,(0,-.255,.14)),GLOW)):
        bmesh.ops.transform(b,matrix=Matrix.Translation(base)@Matrix.Rotation(sx*math.radians(-10),4,'Y'),verts=b.verts); obj(bone+nm,b,m,bone,False,.035 if nm!='D' else 0)
# --- 背中の管と飾り ---
for i in range(6):
    a=2*math.pi*i/6+.3; obj(f'Fin{i}',(lambda b:(bmesh.ops.transform(b,matrix=Matrix.Rotation(-a,4,'Y')@Matrix.Translation((.72,1.0,0))@Matrix.Rotation(math.radians(-38),4,'Z'),verts=b.verts),b)[1])(box(.12,.62,.16,(0,0,0),(0,0,0),1,.012)),DARK,'Body',False,.03)
obj('BackGem',lathe([(.01,1.36),(.16,1.28),(.22,1.16),(.01,1.1)],8),GLOW,'Body',False)
# ===== 骨 =====
arm=bpy.data.armatures.new('Rig'); rig=bpy.data.objects.new('Rig',arm); sc.collection.objects.link(rig); bpy.context.view_layer.objects.active=rig
bpy.ops.object.mode_set(mode='EDIT')
UP=Vector((0,0,H)); eb=arm.edit_bones
def bone(n,head,parent=None,tail=Vector((0,0,.3))):
    b=eb.new(n); b.head=head; b.tail=head+tail; b.roll=0
    if parent: b.parent=eb[parent]
    return b
bone('Root',Vector((0,0,0))); bone('Body',UP,'Root'); bone('Eye',UP,'Body'); bone('Brow',UP,'Body'); bone('RingA',UP,'Root'); bone('RingB',UP,'Root')
FR=Vector((0,-.3,0))
for n,p in blade_pivots: bone(n,UP+p,'Body',FR)
for n,p in claws: bone(n,UP+p,'Root')
bpy.ops.object.mode_set(mode='OBJECT')
# ===== まとめて 1 つのメッシュにする =====
for o,bn,_ in parts:
    o.location=UP; bpy.context.view_layer.update()
    bpy.context.view_layer.objects.active=o; o.select_set(True)
    for md in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=md.name)
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True); o.select_set(False)
    vg=o.vertex_groups.new(name=bn); vg.add(range(len(o.data.vertices)),1,'REPLACE')
for o,_,_ in parts: o.select_set(True)
body=parts[0][0]; bpy.context.view_layer.objects.active=body; bpy.ops.object.join(); body.name='EyeBoss'; body.data.name='EyeBoss'
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.cube_project(cube_size=2.0); bpy.ops.object.mode_set(mode='OBJECT')
body.modifiers.new('Armature','ARMATURE').object=rig; body.parent=rig
# ===== 動き =====
PB=rig.pose.bones
for b in PB: b.rotation_mode='XYZ'
import itertools
def pose(fr,**k):
    """骨ごとに (位置, 回転(度)) を入れる。位置・回転はモデルの向き（X 右 / Y 奥 / Z 上）で書く"""
    for b in PB:
        loc,rot=k.get(b.name,((0,0,0),(0,0,0)))
        rest=b.bone.matrix_local.to_3x3()
        b.location=rest.inverted()@Vector(loc)
        q=Euler([math.radians(x) for x in rot],'XYZ').to_matrix(); b.rotation_euler=(rest.inverted()@q@rest).to_euler('XYZ')
        if b.name.startswith('Blade'):
            op=k.get('_op',0); b.scale=(1-.78*op,)*3; b.keyframe_insert('scale',frame=fr)
        b.keyframe_insert('location',frame=fr); b.keyframe_insert('rotation_euler',frame=fr)
def blades(open_):   # 0 閉 → 1 開
    d={'_op':open_}
    for i in range(NB): d[f'Blade{i}']=((0,0,0),(0,-58*open_,0))
    return d
def base(t,op=0,hy=0,**o):
    d={'Body':((0,0,hy),(0,0,0)),'RingA':((0,0,hy),(0,0,0)),'RingB':((0,0,hy),(0,0,0))}
    for i in range(4): d[f'Claw{i}']=((0,0,hy),(0,0,0))
    d.update(blades(op)); d.update(o); return d
acts=[]
def clip(name,frames):
    a=bpy.data.actions.new(name); a.use_fake_user=True
    if rig.animation_data is None: rig.animation_data_create()
    rig.animation_data.action=a
    for fr,d in frames: pose(fr,**d)
    acts.append(a); rig.animation_data.action=None
S=math.sin
def rings(ang,hy=0,tx=0,sc_=1): return {'RingA':((0,0,hy),(tx+10*S(ang),ang*180/math.pi if False else 0,0)),'RingB':((0,0,hy),(0,0,0))}
def hover(fr,n,op=0,amp=.14,spin=1,tilt=8):
    p=2*math.pi*fr/n; hy=amp*S(p)
    d=base(0,op,hy); d['Body']=((0,0,hy),(2.5*S(p+.6),0,2*S(p)))
    d['RingA']=((0,0,hy*.8),(tilt*S(p),0,18*S(p+1))); d['RingB']=((0,0,hy*.6),(-tilt*1.3*S(p+.8),0,-26*S(p)))
    for i in range(4): d[f'Claw{i}']=((0,0,.16*S(p+i*1.4)),(4*S(p+i),0,5*S(p+i*2)))
    return d
clip('Idle',[(f,hover(f,80)) for f in range(0,81,8)])
def mv(fr,n):
    d=hover(fr,n,0,.1); d['Body']=((0,0,.1*S(2*math.pi*fr/n)),(12,0,0))
    for i in range(4): d[f'Claw{i}']=((0,.35,.12*S(2*math.pi*fr/n+i)),(24,0,0))
    return d
clip('Move',[(f,mv(f,40)) for f in range(0,41,5)])
# 眠り：地面に落ちて、輪が崩れている
def asleep():
    d=base(0,0); d['Body']=((0,.1,-1.45),(-24,0,9)); d['RingA']=((.1,.35,-2.35),(84,0,12)); d['RingB']=((-.2,.1,-2.44),(88,0,-20))
    P=[(.3,.5,-2.6,0,78,20),(-.4,-.6,-2.6,8,-80,-30),(.5,-.5,-1.35,82,0,40),(-.3,.7,-1.35,-80,0,-20)]
    for i,(x,y,z,a,b,c) in enumerate(P): d[f'Claw{i}']=((x,y,z),(a,b,c))
    return d
clip('Sleep',[(0,asleep()),(30,asleep())])
mid=base(0,0,.3); mid['Body']=((0,0,.25),(10,0,0)); mid['RingA']=((0,0,.1),(20,0,90)); mid['RingB']=((0,0,.1),(-28,0,-120))
wide=hover(0,80,1); wide['Brow']=((0,0,.22),(-8,0,0)); wide['Body']=((0,-.15,.1),(-6,0,0)); 
for i in range(4): wide[f'Claw{i}']=((.5 if i%2==0 else -.5,0,.35),(0,(18 if i%2==0 else -18),0))
half=asleep(); half['Body']=((0,0,-1.0),(-8,0,4))
clip('Rise',[(0,asleep()),(10,half),(34,mid),(46,wide),(66,wide),(80,hover(0,80))])
def shake(s,op=1):
    d={k:v for k,v in wide.items()}; d.update(blades(op)); d['Body']=((0,-.15,.1),(-8+3*s,0,4*s)); d['RingA']=((0,0,.05),(14*s,0,60)); d['RingB']=((0,0,.05),(-18*s,0,-80)); return d
clip('Roar',[(0,hover(0,80)),(8,base(0,0,-.2)),(16,shake(1)),(22,shake(-1)),(28,shake(1)),(34,shake(-1)),(40,shake(1)),(48,shake(0)),(60,hover(0,80))])
# 弾：絞りを開いて、続けて撃つ
def aimp(k,back=0):
    d=hover(0,80,1); d['Body']=((0,back,0),(-3-6*back,0,0)); d['RingA']=((0,-.3*k,0),(0,0,0)); d['RingB']=((0,-.6*k,0),(0,0,0)); 
    for i in range(4): d[f'Claw{i}']=((-.35 if i%2==0 else .35,-.5*k,0),(-30*k,0,0))
    return d
clip('Shoot',[(0,hover(0,80)),(8,aimp(.7)),(20,aimp(1)),(23,aimp(1,.35)),(29,aimp(1)),(32,aimp(1,.35)),(38,aimp(1)),(41,aimp(1,.35)),(49,aimp(1)),(60,hover(0,80))])
# 光線
clip('Beam',[(0,hover(0,80)),(12,aimp(.8)),(36,aimp(1.2)),(42,aimp(1,.4)),(60,aimp(1.05,.3)),(80,aimp(1,.38)),(102,aimp(1.05,.3)),(108,aimp(.6)),(120,hover(0,80))])
# たたきつけ：爪を上げて、体ごと落ちる
up=hover(0,80,0); up['Body']=((0,.1,.9),(-14,0,0)); up['RingA']=((0,0,.9),(12,0,0)); up['RingB']=((0,0,.9),(-12,0,0))
for i in range(4): up[f'Claw{i}']=((-.7 if i%2==0 else .7,-.6,2.1 if i<2 else 2.6),(-28,0,0))
dn=hover(0,80,1); dn['Body']=((0,-.3,-.95),(12,0,0)); dn['RingA']=((0,-.2,-.6),(6,0,0)); dn['RingB']=((0,-.1,-.4),(4,0,0))
for i in range(4): dn[f'Claw{i}']=((-1.1 if i%2==0 else 1.1,-1.7 if i<2 else -.9,-1.95 if i<2 else -.62),(10,0,0))
clip('Slam',[(0,hover(0,80)),(18,up),(29,up),(34,dn),(56,dn),(75,hover(0,80))])
hurt=hover(0,80,1); hurt['Body']=((0,.55,.1),(-22,0,10)); hurt['RingA']=((0,.3,0),(20,0,20)); hurt['RingB']=((0,.2,0),(-24,0,-20))
clip('Hurt',[(0,hover(0,80,1)),(4,hurt),(10,hover(0,80,.9)),(18,hover(0,80))])
def fallen(w=0):
    d=asleep(); d.update(blades(1)); d['Body']=((0,-.1,-1.42),(-6+2*w,0,3*w)); return d
clip('Down',[(0,hover(0,80,1)),(5,hurt),(16,fallen()),(20,fallen(1)),(26,fallen()),(50,fallen(.6)),(76,fallen())])
end=fallen(); 
for i in range(4): end[f'Claw{i}']=((end[f'Claw{i}'][0][0]*2.4,end[f'Claw{i}'][0][1]*1.8,end[f'Claw{i}'][0][2]),end[f'Claw{i}'][1])
end['Body']=((0,0,-1.45),(-30,0,-14)); end['Brow']=((0,-.5,-.2),(30,0,0)); end.update(blades(.35))
clip('Die',[(0,hurt),(8,shake(1)),(14,shake(-1)),(20,shake(1)),(26,shake(-1)),(40,end),(44,end),(60,end)])
# 書き出し
for t in rig.animation_data.nla_tracks: rig.animation_data.nla_tracks.remove(t)
for a in acts:
    t=rig.animation_data.nla_tracks.new(); t.name=a.name; st=t.strips.new(a.name,int(a.frame_range[0]),a); st.name=a.name
    if hasattr(st,'action_slot') and a.slots: st.action_slot=a.slots[0]
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/EyeBoss.blend')
bpy.ops.object.select_all(action='DESELECT'); rig.select_set(True); body.select_set(True)
bpy.ops.export_scene.fbx(filepath=OUT+'/EyeBoss.fbx',use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=False,bake_anim_use_nla_strips=True,bake_anim_simplify_factor=0.2,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE')
print('TRIS',sum(len(p.vertices)-2 for p in body.data.polygons),'BONES',len(arm.bones),'CLIPS',len(acts))
# 確認用の絵
import os
if '--render' in sys.argv:
    cam=bpy.data.objects.new('Cam',bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera=cam
    tgt=Vector((0,0,2.3)); 
    for nm,e,loc in(('K',900,(4,-6,7)),('F',300,(-6,-4,3)),('B',500,(2,6,5))):
        l=bpy.data.lights.new(nm,'AREA'); l.energy=e; l.size=3; lo=bpy.data.objects.new(nm,l); lo.location=loc; lo.rotation_euler=(tgt-lo.location).to_track_quat('-Z','Y').to_euler(); sc.collection.objects.link(lo)
    w=bpy.data.worlds.new('W'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.05,.06,.09,1)
    sc.render.engine='BLENDER_EEVEE' if 'BLENDER_EEVEE' in [i.identifier for i in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
    sc.render.resolution_x=640; sc.render.resolution_y=560
    for t in rig.animation_data.nla_tracks: t.mute=True
    shots=[('Beam',42,(2.5,-8.5,3)),('Shoot',4,(0,-6,2.6)),('Down',50,(3,-8,3.4)),('Shoot',20,(0,-6,2.6))]
    for k,(c,f,p) in enumerate(shots):
        a=bpy.data.actions[c]; rig.animation_data.action=a
        if a.slots: rig.animation_data.action_slot=a.slots[0]
        sc.frame_set(f); cam.location=p; cam.rotation_euler=(tgt-cam.location).to_track_quat('-Z','Y').to_euler(); cam.data.lens=38
        sc.render.filepath=f'{OUT}/shot{k}.png'; bpy.ops.render.render(write_still=True)
