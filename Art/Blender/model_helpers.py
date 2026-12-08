import bpy
import math
import os

def image(name):
    img = bpy.data.images.get(name)
    if img is not None:
        return img
    path = f'D:/Work/game4/Assets/Art/Blender/Textures/{name}.png'
    img = bpy.data.images.load(path)
    img.name = name
    return img

def texmat(name, img, rough=0.85, metallic=0.0):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial')
    bsdf = nt.nodes.new('ShaderNodeBsdfPrincipled')
    tx = nt.nodes.new('ShaderNodeTexImage')
    tx.image = image(img)
    tx.extension = 'REPEAT'
    bsdf.inputs['Roughness'].default_value = rough
    bsdf.inputs['Metallic'].default_value = metallic
    nt.links.new(tx.outputs['Color'], bsdf.inputs['Base Color'])
    nt.links.new(bsdf.outputs['BSDF'], out.inputs['Surface'])
    return m

def colmat(name, rgb, rough=0.8):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    b.inputs['Base Color'].default_value = (rgb[0], rgb[1], rgb[2], 1)
    b.inputs['Roughness'].default_value = rough
    return m

wood = texmat('M_Wood', 'tex_wood')
wood_dark = texmat('M_WoodDark', 'tex_wood_dark')
red_wood = texmat('M_RedWood', 'tex_red_wood')
white = texmat('M_White', 'tex_white')
cream = texmat('M_Cream', 'tex_cream')
roof_red = texmat('M_RoofRed', 'tex_roof_red')
roof_dark = texmat('M_RoofDark', 'tex_roof_dark')
roof_blue = texmat('M_RoofBlue', 'tex_roof_blue')
stone = texmat('M_Stone', 'tex_stone')
brick = texmat('M_Brick', 'tex_brick')
metal = texmat('M_Metal', 'tex_metal', 0.55, 0.6)
silo_m = texmat('M_Silo', 'tex_silo')
hay = texmat('M_Hay', 'tex_hay')
soil = texmat('M_Soil', 'tex_soil')
grass = texmat('M_Grass', 'tex_grass')
glass = texmat('M_Glass', 'tex_glass', 0.2)
paper = texmat('M_Paper', 'tex_paper')
fabric_red = texmat('M_FabricRed', 'tex_fabric_red')
fabric_white = texmat('M_FabricWhite', 'tex_fabric_white')
fabric_purple = texmat('M_FabricPurple', 'tex_fabric_purple')
copper = texmat('M_Copper', 'tex_copper')
dirt = texmat('M_Dirt', 'tex_dirt')
road_stone = texmat('M_RoadStone', 'tex_road_stone')

red = colmat('M_Red', (0.62, 0.10, 0.08))
green = colmat('M_Green', (0.15, 0.37, 0.10))
green2 = colmat('M_Green2', (0.25, 0.52, 0.14))
yellow = colmat('M_Yellow', (0.93, 0.74, 0.15))
orange = colmat('M_Orange', (0.90, 0.42, 0.08))
pink = colmat('M_Pink', (0.88, 0.52, 0.55))
black = colmat('M_Black', (0.05, 0.04, 0.04))
brown = colmat('M_Brown', (0.34, 0.20, 0.08))
white_cloth = colmat('M_WhiteCloth', (0.94, 0.92, 0.86))

def uv_cube(o, size=1.0):
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.cube_project(cube_size=size)
    bpy.ops.object.mode_set(mode='OBJECT')

def uv_cyl(o):
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.cylinder_project()
    bpy.ops.object.mode_set(mode='OBJECT')

def uv_smart(o):
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=1.15, island_margin=0.02)
    bpy.ops.object.mode_set(mode='OBJECT')

def box(scale, loc, mat_, rot=(0, 0, 0), bevel=0.02, uv=True):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc, rotation=rot)
    o = bpy.context.object
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(mat_)
    if bevel:
        m = o.modifiers.new('B', 'BEVEL')
        m.width = bevel
        m.segments = 1
        bpy.context.view_layer.objects.active = o
        bpy.ops.object.modifier_apply(modifier=m.name)
    if uv:
        uv_cube(o)
    return o

def cyl(v, r, d, loc, mat_, rot=(0, 0, 0), uv=True):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=rot)
    o = bpy.context.object
    o.data.materials.append(mat_)
    if uv:
        uv_cyl(o)
    return o

def cone(v, r1, r2, d, loc, mat_, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=v, radius1=r1, radius2=r2, depth=d, location=loc, rotation=rot)
    o = bpy.context.object
    o.data.materials.append(mat_)
    uv_smart(o)
    return o

def sph(seg, rings, scale, loc, mat_):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=rings, radius=1.0, location=loc)
    o = bpy.context.object
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(mat_)
    uv_smart(o)
    return o

def gable(w, d, rh, loc, mat_, uv=True):
    verts = [(-w/2, -d/2, 0), (w/2, -d/2, 0), (0, -d/2, rh),
             (-w/2, d/2, 0), (w/2, d/2, 0), (0, d/2, rh)]
    faces = [(0, 1, 2), (3, 5, 4), (0, 2, 5, 3), (1, 4, 5, 2), (0, 3, 4, 1)]
    me = bpy.data.meshes.new('G')
    me.from_pydata(verts, [], faces)
    me.update()
    o = bpy.data.objects.new('G', me)
    bpy.context.collection.objects.link(o)
    o.location = loc
    o.data.materials.append(mat_)
    if uv:
        uv_smart(o)
    return o

def join_export(objs, name, folder='Buildings'):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.object
    o.name = name
    bpy.ops.object.shade_flat()
    bpy.context.scene.cursor.location = (0, 0, 0)
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    path = f'D:/Work/game4/Assets/_Project/Resources/Art/Textured/{folder}/{name}.fbx'
    os.makedirs(os.path.dirname(path), exist_ok=True)
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             bake_space_transform=True, embed_textures=True, path_mode='COPY')
    print('EXPORT', name, len(o.data.vertices))
    o.location = (0, 0, 0)
    return o
