# 使い方: blender -b --factory-startup -P export.py -- <名前> ...  → ../People/<名前>.fbx と色の画像
import bpy,sys,os,re,numpy as np
S=os.path.dirname(os.path.abspath(__file__)).replace('\\','/')+'/'; O=S+'out/'; X=S+'../People/'
src=open(S+'build.py',encoding='utf-8').read(); exec(src[src.index('PAL='):src.index('KEYS=')]); K=list(PAL)
im=np.ones((128,128,4),np.float32)
for i,k in enumerate(K):
    h=PAL[k]; r=i//8; c=i%8; im[128-16*(r+1):128-16*r,16*c:16*(c+1),:3]=[int(h[j:j+2],16)/255 for j in (0,2,4)]
for nm in sys.argv[sys.argv.index('--')+1:]:
    bpy.ops.wm.open_mainfile(filepath=O+nm+'.blend'); o=[q for q in bpy.data.objects if q.type=='MESH'][0]; a=[q for q in bpy.data.objects if q.type=='ARMATURE'][0]
    m=bpy.data.materials.new('People'); o.data.polygons.foreach_set('material_index',[0]*len(o.data.polygons)); o.data.materials.clear(); o.data.materials.append(m)
    o.name=o.data.name=nm; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); a.select_set(True); bpy.context.view_layer.objects.active=a
    bpy.ops.export_scene.fbx(filepath=X+nm+'.fbx',use_selection=True,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE',object_types={'ARMATURE','MESH'}); print('EXP',nm,[b.name for b in a.data.bones])
i=bpy.data.images.new('c',128,128); i.colorspace_settings.name='sRGB'; i.pixels.foreach_set(im.ravel()); i.filepath_raw=X+'People_Colors.png'; i.file_format='PNG'; i.save()
