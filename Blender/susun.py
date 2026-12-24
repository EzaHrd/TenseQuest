"""Menjadikan hasil Rakit sebagai mesh, tulang, FBX, dan gambar pratinjau di Blender."""
import math
import os
import bpy
import bmesh
import numpy as np
from mathutils import Vector
from mathutils.bvhtree import BVHTree


def kosongkan():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def buat_mesh(r, nama, ao=True, jarak_ao=0.14, kuat_ao=0.62, sinar=20):
    V = np.concatenate(r.V)
    C, U, K = np.concatenate(r.C), np.concatenate(r.U), np.concatenate(r.K)
    bm = bmesh.new()
    vs = [bm.verts.new(v) for v in V]
    bm.verts.ensure_lookup_table()
    for f in r.F:
        g = []
        for i in f:
            if i not in g:
                g.append(i)
        if len(g) < 3:
            continue
        try:
            bm.faces.new([vs[i] for i in g]).smooth = True
        except ValueError:
            pass
    kecil = [f for f in bm.faces if f.calc_area() < 1e-10]
    if kecil:
        bmesh.ops.delete(bm, geom=kecil, context='FACES_ONLY')
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bm.normal_update()
    N = np.array([v.normal[:] for v in bm.verts])
    for i, n in r.N.items():
        N[i] = n
    if ao:
        pohon = BVHTree.FromBMesh(bm)
        rng = np.random.default_rng(5)
        D = rng.normal(size=(sinar, 3))
        D /= np.linalg.norm(D, axis=1, keepdims=True)
        gelap = np.zeros(len(V))
        asal = np.array([v.normal[:] for v in bm.verts])
        for i in range(len(V)):
            n = asal[i]
            q = Vector(V[i] + n * 0.0025)
            for d in D:
                e = d + n * 1.05
                hit = pohon.ray_cast(q, Vector(e / np.linalg.norm(e)), jarak_ao)
                if hit[0] is not None:
                    gelap[i] += 1 - hit[3] / jarak_ao
        a = 1 - kuat_ao * np.clip(gelap / sinar * 1.5, 0, 1)
        C = C.copy()
        t = np.stack([a ** 0.85, a, a ** 0.92], 1)   # bayangan sudut sedikit hangat
        C[:, :3] *= t
    me = bpy.data.meshes.new(nama)
    bm.to_mesh(me)
    bm.free()
    idx = np.empty(len(me.loops), int)
    me.loops.foreach_get('vertex_index', idx)
    ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca.data.foreach_set('color_srgb', np.clip(C[idx], 0, 1).astype(np.float32).ravel())
    for nm, A in (('UVMap', U), ('UV2', K)):
        l = me.uv_layers.new(name=nm)
        l.data.foreach_set('uv', A[idx].astype(np.float32).ravel())
    me.normals_split_custom_set_from_vertices(N.astype(np.float32).tolist())
    ob = bpy.data.objects.new(nama, me)
    bpy.context.collection.objects.link(ob)
    return ob


def buat_tulang(r, ob, nama='Rangka'):
    arm = bpy.data.armatures.new(nama)
    ao = bpy.data.objects.new(nama, arm)
    bpy.context.collection.objects.link(ao)
    bpy.context.view_layer.objects.active = ao
    bpy.ops.object.mode_set(mode='EDIT')
    for n, (induk, a, b) in r.tulang.items():
        e = arm.edit_bones.new(n)
        e.head, e.tail = a, b
        if (Vector(b) - Vector(a)).length < 1e-4:
            e.tail = Vector(a) + Vector((0, 0, 0.02))
        if induk:
            e.parent = arm.edit_bones[induk]
        if n.endswith('_ujung'):
            e.use_deform = True
    bpy.ops.object.mode_set(mode='OBJECT')
    grup = {n: ob.vertex_groups.new(name=n) for n in r.tulang}
    for i, w in enumerate(r.W):
        it = sorted(w.items(), key=lambda q: -q[1])[:4]
        s = sum(v for _, v in it) or 1
        for n, v in it:
            grup[n].add([i], v / s, 'REPLACE')
    ob.parent = ao
    m = ob.modifiers.new('Rangka', 'ARMATURE')
    m.object = ao
    return ao


def ekspor(path, objek):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objek:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objek[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'ARMATURE', 'MESH', 'EMPTY'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='Z', axis_up='Y',
                             add_leaf_bones=False, bake_anim=False, mesh_smooth_type='OFF', use_mesh_modifiers=False, colors_type='SRGB', use_tspace=False, path_mode='STRIP')


# -- pratinjau ----------------------------------------------------------------------
def bahan_toon(wajah=None, H=0.305):
    m = bpy.data.materials.new('Toon')
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    N, L = nt.nodes.new, nt.links.new
    out = N('ShaderNodeOutputMaterial')
    em = N('ShaderNodeEmission')
    col = N('ShaderNodeVertexColor'); col.layer_name = 'Col'
    warna = col.outputs[0]
    if wajah:
        uv = N('ShaderNodeUVMap'); uv.uv_map = 'UVMap'
        uk = N('ShaderNodeUVMap'); uk.uv_map = 'UV2'
        pisah = N('ShaderNodeSeparateXYZ'); L(uv.outputs[0], pisah.inputs[0])
        pk = N('ShaderNodeSeparateXYZ'); L(uk.outputs[0], pk.inputs[0])
        im = bpy.data.images.load(wajah)

        def hitung(op, a, b):
            q = N('ShaderNodeMath'); q.operation = op
            for i, v in enumerate((a, b)):
                if isinstance(v, (int, float)):
                    q.inputs[i].default_value = v
                else:
                    L(v, q.inputs[i])
            return q.outputs[0]
        for (x0, x1, y0, y1), (u0, v0, uw, vh) in (((0.17, 0.83, 0.28, 0.64), (0, 0.75, 0.5, 0.25)), ((0.33, 0.67, 0.10, 0.28), (0, 0.125, 0.25, 0.125))):
            u = hitung('DIVIDE', hitung('SUBTRACT', pisah.outputs[0], x0), x1 - x0)
            v = hitung('DIVIDE', hitung('SUBTRACT', pisah.outputs[1], y0), y1 - y0)
            dlm = hitung('MULTIPLY', hitung('MULTIPLY', hitung('GREATER_THAN', u, 0.0), hitung('LESS_THAN', u, 1.0)), hitung('MULTIPLY', hitung('GREATER_THAN', v, 0.0), hitung('LESS_THAN', v, 1.0)))
            dlm = hitung('MULTIPLY', dlm, hitung('GREATER_THAN', pk.outputs[1], 0.5))
            dlm = hitung('MULTIPLY', dlm, hitung('LESS_THAN', hitung('ABSOLUTE', hitung('SUBTRACT', pk.outputs[0], 0.3), 0), 0.05))
            g = N('ShaderNodeCombineXYZ')
            L(hitung('ADD', hitung('MULTIPLY', u, uw), u0), g.inputs[0])
            L(hitung('ADD', hitung('MULTIPLY', v, vh), v0), g.inputs[1])
            tx = N('ShaderNodeTexImage'); tx.image = im; L(g.outputs[0], tx.inputs[0])
            mx = N('ShaderNodeMixRGB'); L(hitung('MULTIPLY', tx.outputs[1], dlm), mx.inputs[0]); L(warna, mx.inputs[1]); L(tx.outputs[0], mx.inputs[2])
            warna = mx.outputs[0]
    df = N('ShaderNodeBsdfDiffuse')
    s2 = N('ShaderNodeShaderToRGB'); L(df.outputs[0], s2.inputs[0])
    ramp = N('ShaderNodeValToRGB'); L(s2.outputs[0], ramp.inputs[0])
    ramp.color_ramp.elements[0].position, ramp.color_ramp.elements[1].position = 0.30, 0.38
    ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[1].color = (0.52, 0.46, 0.62, 1), (1, 1, 1, 1)
    kali = N('ShaderNodeMixRGB'); kali.blend_type = 'MULTIPLY'; kali.inputs[0].default_value = 1
    L(warna, kali.inputs[1]); L(ramp.outputs[0], kali.inputs[2])
    L(kali.outputs[0], em.inputs[0]); L(em.outputs[0], out.inputs[0])
    return m


def bahan_garis():
    m = bpy.data.materials.new('Garis')
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    o, e, c, g = nt.nodes.new('ShaderNodeOutputMaterial'), nt.nodes.new('ShaderNodeEmission'), nt.nodes.new('ShaderNodeVertexColor'), nt.nodes.new('ShaderNodeMixRGB')
    c.layer_name = 'Col'
    g.blend_type = 'MULTIPLY'; g.inputs[0].default_value = 1; g.inputs[2].default_value = (0.16, 0.10, 0.12, 1)
    nt.links.new(c.outputs[0], g.inputs[1]); nt.links.new(g.outputs[0], e.inputs[0]); nt.links.new(e.outputs[0], o.inputs[0])
    m.use_backface_culling = True
    return m


def pratinjau(path, ob, rangka, sudut=(0, 32, 90, 180), wajah=None, tinggi=1.6, dekat_z=1.35, pose=True, garis=0.0016, dekat=True):
    """Dua render: badan dari empat arah, dan kepala dari tiga arah."""
    from mathutils import Matrix, Quaternion
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_EEVEE'
    sc.view_settings.view_transform = 'Standard'
    w = bpy.data.worlds.new('W'); sc.world = w
    w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = (0.62, 0.74, 0.84, 1)
    w.node_tree.nodes['Background'].inputs[1].default_value = 0.35
    sc.eevee.taa_render_samples = 8
    if pose and rangka:
        for s, n in ((1, 'Left'), (-1, 'Right')):
            for b, r in ((f'{n}UpperArm', 64), (f'{n}LowerArm', 10)):
                pb = rangka.pose.bones.get(b)
                if pb is None:
                    continue
                q = pb.bone.matrix_local.to_quaternion()
                pb.rotation_mode = 'QUATERNION'
                pb.rotation_quaternion = q.inverted() @ Quaternion((0, 1, 0), math.radians(r * s)) @ q
            if rangka.pose.bones.get('Tegak_' + n[0]):
                pb = rangka.pose.bones[f'{n}LowerArm']
                q = pb.bone.matrix_local.to_quaternion()
                pb.rotation_quaternion = q.inverted() @ Quaternion((0, 0, 1), math.radians(-88 * s)) @ q
        bpy.context.view_layer.update()
        for pb in rangka.pose.bones:   # benda di tangan tetap tegak, seperti di Unity
            if pb.name.startswith(('Tegak_', 'Gantung_')):
                pb.matrix = Matrix.Translation(pb.head) @ pb.bone.matrix_local.to_quaternion().to_matrix().to_4x4()
    bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    ob.hide_render = True
    me.materials.clear()
    me.materials.append(bahan_toon(wajah))
    me.materials.append(bahan_garis())
    lm = bpy.data.objects.new('Matahari', bpy.data.lights.new('Matahari', 'SUN'))
    lm.data.energy, lm.data.angle = 3.4, 0.01
    lm.rotation_euler = (math.radians(48), 0, math.radians(-24))
    sc.collection.objects.link(lm)
    kam = bpy.data.objects.new('Kamera', bpy.data.cameras.new('Kamera'))
    sc.collection.objects.link(kam)
    sc.camera = kam
    kam.data.type = 'ORTHO'
    lebar = tinggi * 0.80
    O = []
    for i, az in enumerate(sudut):
        o = bpy.data.objects.new(f'P{i}', me)
        o.location = ((i - (len(sudut) - 1) / 2) * lebar, 0, 0)
        o.rotation_euler = (0, 0, -math.radians(az))
        sc.collection.objects.link(o)
        s = o.modifiers.new('Garis', 'SOLIDIFY')
        s.thickness, s.offset, s.use_flip_normals, s.material_offset, s.use_rim = garis, 1, True, 1, False
        O.append(o)

    def jepret(nm, z, luas, res):
        sc.render.resolution_x, sc.render.resolution_y = res
        kam.data.ortho_scale = luas
        e = math.radians(4)
        kam.location = (0, -8 * math.cos(e), z + 8 * math.sin(e))
        kam.rotation_euler = (math.radians(90) - e, 0, 0)
        sc.render.filepath = f'{path}_{nm}.png'
        bpy.ops.render.render(write_still=True)
    jepret('badan', tinggi * 0.5, lebar * len(sudut), (1500, int(1500 * tinggi * 1.06 / (lebar * len(sudut)))))
    if dekat:
        for i, o in enumerate(O):
            o.location = ((i - 1) * 0.62, 0, 0)
            o.hide_render = i > 2
        jepret('dekat', dekat_z, 1.86, (1500, 560))
