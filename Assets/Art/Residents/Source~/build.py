import bpy,sys,math,os,numpy as np
from mathutils import Vector as V, Matrix as M
# 使い方: blender -b --factory-startup -P build.py -- <名前>  → out/<名前>.blend
# Quaternius のキャラクター（CC0）の FBX を、プロジェクトの FreeModels に置いてから動かす
HERE=os.path.dirname(os.path.abspath(__file__)).replace('\\','/')+'/'; Q=HERE+'../../../../FreeModels/Quaternius_Characters_CC0/FBX/'; O=HERE+'out/'; os.makedirs(O,exist_ok=True)
# 色（見本の順番が、そのまま色の画像のます目になる）
PAL=dict(skin='E8B48E',eye='2B2320',brown='6B4428',dark='3B2A20',blond='C99A4B',chestnut='7A4A2A',black='2E2723',grey='B9B5AC',white='E9E4D8',
 cream='E4D6B8',linen='CDB98F',olive='6E6B3A',green='5F7D4A',moss='56603F',leather='7B4E2D',strap='54331F',boot='5B3B25',trouser='4A4034',charcoal='3A3733',
 blue='4B6C8F',navy='2C3A5A',sky='6F8FA8',gold='C9A24A',red='9C4A3A',metal='8E9296',steel='5E7079',sand='B99C6B',rust='8C5230',pinkskin='DB9C7C',leaf='7E9A5C')
KEYS=list(PAL)
clear=lambda: bpy.ops.wm.read_factory_settings(use_empty=True)
mats={}
def mat(k):
    if k not in mats:
        m=bpy.data.materials.new('P_'+k); m.use_nodes=True; h=PAL[k]; c=[int(h[i:i+2],16)/255 for i in (0,2,4)]; c=[q/12.92 if q<=.04045 else ((q+.055)/1.055)**2.4 for q in c]; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*c,1); b.inputs['Roughness'].default_value=.85; mats[k]=m
    return mats[k]
parts=[]; arm=[None]
def take(f,cols,zcol=None):
    """f の中の、cols にある材質の面だけを取り出して、色を付ける。zcol は (材質, 高さの上限, 色) の並び"""
    pre=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=Q+f+'.fbx'); new=[o for o in bpy.data.objects if o not in pre]
    o=[q for q in new if q.type=='MESH'][0]; a=[q for q in new if q.type=='ARMATURE'][0]; me=o.data; nm=[m.name.split('.')[0] for m in me.materials]
    miss=set(cols)-set(nm); assert not miss,(f,miss,nm)
    keep=[]; colr=[]
    mw=o.matrix_world.copy()
    for p in me.polygons:
        k=nm[p.material_index]; c=cols.get(k); keep.append(c is not None)
        z=(mw@p.center).z
        for (zk,zm,zc) in (zcol or []):
            if zk==k and z<zm and abs((mw@p.center).x)<.6: c=zc; break
        colr.append(c)
    used=[]; idx=[]
    for c in colr:
        if c is not None and c not in used: used.append(c)
        idx.append(used.index(c) if c is not None else 0)
    me.materials.clear(); [me.materials.append(mat(c)) for c in used]; me.polygons.foreach_set('material_index',idx)
    import bmesh
    bm=bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table(); bmesh.ops.delete(bm,geom=[bm.faces[i] for i,k in enumerate(keep) if not k],context='FACES'); bm.transform(mw); bm.to_mesh(me); bm.free()
    for m in list(o.modifiers): o.modifiers.remove(m)
    o.parent=None; o.matrix_world=M(); 
    if arm[0] is None: arm[0]=a
    else: bpy.data.objects.remove(a)
    parts.append(o); return o
def add(name,V_,F_,col,bone):
    me=bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in V_],[],F_); me.materials.append(mat(col)); o=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(o); g=o.vertex_groups.new(name=bone); g.add(list(range(len(V_))),1,'REPLACE')
    import bmesh
    bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); parts.append(o); return o
def rings(name,R,col,bone,n=12,cap=(True,True),th=0,jag=0):
    """R=[(中心x,y,z,半径x,半径y),…] を順につないだ筒。th を付けると、厚みのある布になる"""
    vs=[];fs=[]
    def lay(R,s):
        b=len(vs)
        for i,(x,y,z,rx,ry) in enumerate(R):
            for j in range(n):
                t=(j+.5)/n*math.tau; vs.append(V((x+math.cos(t)*(rx-s),y+math.sin(t)*(ry-s),z+(jag*(j%2) if i==len(R)-1 else 0))))
        for i in range(len(R)-1):
            for j in range(n): fs.append((b+i*n+j,b+i*n+(j+1)%n,b+(i+1)*n+(j+1)%n,b+(i+1)*n+j))
        return b
    b=lay(R,0); e=len(R)-1
    if th:
        c=lay(R,th)
        for k in (0,e): fs.extend([(b+k*n+j,b+k*n+(j+1)%n,c+k*n+(j+1)%n,c+k*n+j) for j in range(n)])
    else:
        if cap[0]: fs.append(tuple(range(b,b+n)))
        if cap[1]: fs.append(tuple(range(b+e*n,b+e*n+n)))
    return add(name,vs,fs,col,bone)
def rod(name,p,q,r,col,bone,n=8,r2=None):
    p,q=V(p),V(q); d=(q-p).to_track_quat('Z','Y'); L=(q-p).length; r2=r2 or r; vs=[];fs=[]
    for z,rr in ((0,r),(L,r2)):
        for j in range(n): vs.append(p+d@V((math.cos(j/n*math.tau)*rr,math.sin(j/n*math.tau)*rr,z)))
    fs=[(j,(j+1)%n,n+(j+1)%n,n+j) for j in range(n)]+[tuple(range(n)),tuple(range(n,2*n))]
    return add(name,vs,fs,col,bone)
def box(name,c,s,col,bone,tilt=0):
    c=V(c); r=M.Rotation(tilt,3,'Y'); vs=[c+r@V((x*s[0]/2,y*s[1]/2,z*s[2]/2)) for z in(-1,1) for y in(-1,1) for x in(-1,1)]
    return add(name,vs,[(0,1,3,2),(4,5,7,6),(0,1,5,4),(2,3,7,6),(0,2,6,4),(1,3,7,5)],col,bone)
def face(col,tilt=0,lift=0,src='Casual_Male',brow=True):
    """目と眉。眉は、元のままだと怒って見えるので、傾きを直す（tilt は外側へ下げる角度）"""
    o=take(src,{'Face':'eye'}); me=o.data; me.materials.append(mat(col)); n=len(me.vertices); par=list(range(n))
    def f(i):
        while par[i]!=i: par[i]=par[par[i]]; i=par[i]
        return i
    for e in me.edges: par[f(e.vertices[0])]=f(e.vertices[1])
    # 同じ場所の点はつながっているとみなす
    seen={}
    for v in me.vertices:
        k=tuple(round(q,3) for q in v.co)
        if k in seen: par[f(v.index)]=f(seen[k])
        else: seen[k]=v.index
    C={}
    for i in range(n): C.setdefault(f(i),[]).append(i)
    L=[(np.mean([me.vertices[i].co.z for i in c]),c) for c in C.values()]; zs=[l[0] for l in L]; mid=(min(zs)+max(zs))/2
    print('FACE',len(L),[(round(z,2),len(c),round(np.mean([me.vertices[i].co.x for i in c]),2)) for z,c in L]) if src!='x' else 0
    br=set()
    for z,c in L:
        if z<mid: continue
        P=np.array([me.vertices[i].co for i in c]); m=P.mean(0); s=1 if m[0]>0 else -1; A=np.stack([(P[:,0]-m[0])*s,P[:,2]-m[2]],1); w,vec=np.linalg.eigh(A.T@A); ax=vec[:,1]; ax=ax if ax[0]>0 else -ax; cur=math.atan2(ax[1],ax[0]); t=-cur-math.radians(tilt)
        for i,(u,v) in zip(c,A): me.vertices[i].co=(m[0]+s*(u*math.cos(t)-v*math.sin(t)),me.vertices[i].co.y,m[2]+lift+u*math.sin(t)+v*math.cos(t))
        br|=set(c)
    if brow:
        for p in me.polygons:
            if p.vertices[0] in br: p.material_index=1
    else:
        import bmesh
        bm=bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table(); bmesh.ops.delete(bm,geom=[bm.verts[i] for i in br],context='VERTS'); bm.to_mesh(me); bm.free()
    return o
exec(open(O+'../cast.py',encoding='utf-8').read())
nm=sys.argv[-1]; H,wide,static=CAST[nm][:3]
def turn(b,ax,deg):
    pb=arm[0].pose.bones[b]; h=pb.head.copy(); pb.matrix=M.Translation(h)@M.Rotation(math.radians(deg),4,ax)@M.Translation(-h)@pb.matrix; bpy.context.view_layer.update()
clear(); CAST[nm][3](); a=arm[0]
def join():
    bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in parts]; bpy.context.view_layer.objects.active=parts[0]
    if len(parts)>1: bpy.ops.object.join()
    o=parts[0]; parts.clear(); parts.append(o); return o
o=join(); o.name=nm
if static:
    act=[x for x in bpy.data.actions if x.name.endswith('|Idle')][0]; a.animation_data_create(); a.animation_data.action=act
    try: a.animation_data.action_slot=act.slots[0]
    except Exception: pass
    bpy.context.scene.frame_set(1); a.data.pose_position='POSE'; bpy.context.view_layer.update(); keep={b.name:b.matrix.copy() for b in a.pose.bones}; a.animation_data_clear()
    for b in a.pose.bones: b.matrix=keep[b.name]; bpy.context.view_layer.update()
    if len(CAST[nm])>5: CAST[nm][5]()
    md=o.modifiers.new('A','ARMATURE'); md.object=a; bpy.context.view_layer.objects.active=o; bpy.ops.object.modifier_apply(modifier='A')
    bpy.ops.object.select_all(action='DESELECT'); a.select_set(True); bpy.context.view_layer.objects.active=a; bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.armature_apply(); bpy.ops.object.mode_set(mode='OBJECT')
else:
    if a.animation_data: a.animation_data_clear()
    for b in a.pose.bones: b.matrix_basis=M()
if len(CAST[nm])>4 and CAST[nm][4]: CAST[nm][4](a); o=join()
# 骨を整理する（足を、すねの子にする）
RN={'Body':'Hips','Hips':'Spine','Abdomen':'Chest','Torso':'UpperChest','Fist.L':'Hand.L','Fist.R':'Hand.R'}
bpy.ops.object.select_all(action='DESELECT'); a.select_set(True); bpy.context.view_layer.objects.active=a; bpy.ops.object.mode_set(mode='EDIT'); eb=a.data.edit_bones
for s in 'LR': eb['Foot.'+s].parent=eb['LowerLeg.'+s]
eb['Body'].parent=None
for b in list(eb):
    if b.name=='Bone' or b.name.endswith('_end') or 'Pole' in b.name: eb.remove(b)
eb['Body'].name='Hips_'; eb['Hips'].name='Spine'; eb['Abdomen'].name='Chest'; eb['Torso'].name='UpperChest'; eb['Hips_'].name='Hips'; [setattr(eb['Fist.'+s],'name','Hand.'+s) for s in 'LR']
bpy.ops.object.mode_set(mode='OBJECT')
gr=o.vertex_groups; print('GROUPS',[g.name for g in gr])
def rn(x,y):
    if x in gr: gr[x].name=y
if not o.modifiers:
    # 骨の名前替えは、修飾のないメッシュには伝わらない
    rn('Body','Hips_'); rn('Hips','Spine'); rn('Abdomen','Chest'); rn('Torso','UpperChest'); rn('Hips_','Hips'); rn('Fist.L','Hand.L'); rn('Fist.R','Hand.R')
ok={b.name for b in a.data.bones}
for g in list(gr):
    if g.name not in ok:
        tgt={'Bone':'Hips'}.get(g.name)
        if tgt:
            for v in o.data.vertices:
                for q in v.groups:
                    if q.group==g.index: gr[tgt].add([v.index],q.weight,'ADD')
        gr.remove(g)
W0=sum(1 for v in o.data.vertices if sum(q.weight for q in v.groups)<.01)
# 大きさ
top=max(v.co.z for v in o.data.vertices if True); base=min(v.co.z for v in o.data.vertices); s=H/HEAD; T=M.Diagonal((s*wide,s*(1+(wide-1)*.6),s,1))@M.Translation((0,0,-base)); 
o.data.transform(T); bpy.ops.object.select_all(action='DESELECT'); a.data.transform(T); a.scale=(1,1,1)
# 色の画像の場所
me=o.data; uv=me.uv_layers.new(name='UV') if not me.uv_layers else me.uv_layers[0]
for p in me.polygons:
    k=KEYS.index(me.materials[p.material_index].name[2:]); 
    for li in p.loop_indices: uv.data[li].uv=((k%8+.5)/8,1-(k//8+.5)/8)
    p.use_smooth=False
md=o.modifiers.new('Armature','ARMATURE'); md.object=a; o.parent=a; a.name=nm+'Rig'
print('BUILD',nm,'verts',len(me.vertices),'tris',sum(len(p.vertices)-2 for p in me.polygons),'noweight',W0,'top',round(max(v.co.z for v in me.vertices),2),'head',round(HEAD*s,2))
bpy.ops.wm.save_as_mainfile(filepath=O+nm+'.blend')
# 確認の絵
sc=bpy.context.scene; w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; bg=w.node_tree.nodes.get('Background') or w.node_tree.nodes.new('ShaderNodeBackground'); bg.inputs[0].default_value=(.75,.82,.9,1); bg.inputs[1].default_value=.7
l=bpy.data.objects.new('s',bpy.data.lights.new('s','SUN')); l.data.energy=3; l.rotation_euler=(math.radians(50),0,math.radians(30)); sc.collection.objects.link(l)
c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(c); sc.camera=c; c.data.type='ORTHO'; c.data.ortho_scale=2.15; r=sc.render; r.engine='BLENDER_EEVEE'; r.resolution_x=330; r.resolution_y=560; sc.view_settings.view_transform='Standard'
for i,an in enumerate((15,195)):
    t=math.radians(an); c.location=(math.sin(t)*10,-math.cos(t)*10,1.95); c.rotation_euler=(math.radians(84),0,t); r.filepath=O+'%s_%d.png'%(nm,i); bpy.ops.render.render(write_still=True)
