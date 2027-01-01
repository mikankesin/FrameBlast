import bpy,numpy as np,sys
import os
D=os.path.dirname(os.path.dirname(os.path.abspath(__file__))).replace('\\','/')+'/'; O=sys.argv[-1]+'/'
im=bpy.data.images.load(D+'Chameleon_BaseColor.png'); w,h=im.size; a=np.empty(w*h*4,np.float32); im.pixels.foreach_get(a); a=a.reshape(h,w,4); c=a[...,:3]
mx=c.max(-1); mn=c.min(-1); d=mx-mn; sat=d/np.maximum(mx,1e-4); r,g,b=c[...,0],c[...,1],c[...,2]
hue=np.where(d<1e-4,0,np.where(mx==r,((g-b)/np.maximum(d,1e-4))%6,np.where(mx==g,(b-r)/np.maximum(d,1e-4)+2,(r-g)/np.maximum(d,1e-4)+4)))*60
ss=lambda e0,e1,x:(lambda t:t*t*(3-2*t))(np.clip((x-e0)/(e1-e0),0,1))
# クリーム色（腹・角・歯）は残す。黄色い体とは、鮮やかさで分ける
warm=(hue>28)&(hue<75); keep=np.where(warm,1-ss(.40,.58,sat),0)
keep=np.maximum(keep,np.where(sat<.14,1-ss(.07,.14,sat),0))
# 体の色の変わり目（くすんだ灰色の帯）は、明るさで分けて塗り替える
keep*=np.maximum(ss(.84,.91,mx),(sat<.3)*ss(.70,.8,mx)*(hue>20)*(hue<48))
# 目のまわりの茶色・暗いもよう・舌
keep=np.maximum(keep,np.where((hue<45)&(mx<.56),1-ss(.48,.56,mx),0)); keep=np.maximum(keep,1-ss(.16,.28,mx))
keep=np.maximum(keep,np.where((hue>335)&(sat>.5)&(mx>.5),1,0))
lum=(c*[.3,.55,.15]).sum(-1); gx=np.linspace(0,1,w)[None,:]
# 明るさはもようを残し、色だけを属性の濃淡にする
pal={'Fire':('b3261a','ff7a2c','ffc24a'),'Water':('1f4fb0','37a6ff','8fdcff'),'Thunder':('b87a10','ffd63a','fff3a0'),'Ice':('4f9fd0','9fe8ff','effcff')}
hx=lambda s:np.array([int(s[i:i+2],16)/255 for i in(0,2,4)])
l=np.clip((lum-.25)/.55,0,1)
for n,(x,y,z) in pal.items():
    t=l[...,None]; m=np.where(t<.5,hx(x)+(hx(y)-hx(x))*(t*2),hx(y)+(hx(z)-hx(y))*(t*2-1))
    o=a.copy(); o[...,:3]=m*(1-keep[...,None])+c*keep[...,None]
    i=bpy.data.images.new(n,w,h); i.pixels.foreach_set(o.ravel().astype(np.float32)); i.filepath_raw=O+f'Chameleon_{n}.png'; i.file_format='PNG'; i.save()
# 見本: モデルに貼って 4 体並べる
bpy.ops.wm.open_mainfile(filepath=D+'Source~/Chameleon.blend')
ob=[x for x in bpy.data.objects if x.type=='MESH'][0]; sc=bpy.context.scene
mats=[]
for k,n in enumerate(pal):
    o=ob if k==0 else ob.copy()
    if k: o.data=ob.data.copy(); sc.collection.objects.link(o)
    o.parent=None; o.modifiers.clear(); o.location=(k*1.5-2.25,0,0); o.rotation_euler=(0,0,.9)
    mt=bpy.data.materials.new(n); nt=mt.node_tree; t=nt.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load(O+f'Chameleon_{n}.png'); nt.links.new(t.outputs[0],nt.nodes['Principled BSDF'].inputs['Base Color'])
    for s in range(len(o.data.materials)): o.data.materials[s]=mt
for x in list(bpy.data.objects):
    if x.type in('CAMERA','LIGHT'): bpy.data.objects.remove(x)
cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(cam); cam.location=(0,-7.5,2.6); cam.rotation_euler=(1.32,0,0); sc.camera=cam
L=bpy.data.objects.new('l',bpy.data.lights.new('l','SUN')); L.data.energy=3; L.rotation_euler=(.7,.3,0); sc.collection.objects.link(L)
sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=1200; sc.render.resolution_y=420; sc.render.filepath=O+'p.png'; sc.view_settings.view_transform='Standard'; bpy.ops.render.render(write_still=True)
