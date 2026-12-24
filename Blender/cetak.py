"""Mencetak resep benda menjadi berkas .benda (dibaca langsung oleh Unity) dan gambar pratinjau.

blender -b -P cetak.py -- <folder keluaran> <folder pratinjau atau -> <saringan nama ...>
"""
import json
import math
import os
import struct
import sys
import time
import traceback
import zlib

import bpy
import numpy as np
from mathutils.bvhtree import BVHTree

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import benda as BD  # noqa: E402

KARTU = {'Daun', 'Pinus', 'Kain'}
TANPA_AO = {'Daun', 'Pinus', 'Pijar', 'Api', 'Kaca', 'Air'}


def arah_bola(n):
    i = np.arange(n) + 0.5
    ph, th = np.arccos(1 - 2 * i / n), math.pi * (1 + 5 ** 0.5) * i
    return np.stack([np.cos(th) * np.sin(ph), np.sin(th) * np.sin(ph), np.cos(ph)], 1)


ARAH = arah_bola(44)


def gabung(w):
    r = {}
    for k in sorted(w.isi, key=BD.BAHAN.index):
        V, N, C, U, G, F, _ = w.isi[k]
        r[k] = [np.concatenate(x) for x in (V, N, C, U, G, F)]
    return r


def bayangan_sudut(bagian, tanah=True, jauh=1.8):
    """Ambient occlusion tiap titik, disimpan sebagai alfa warna."""
    VV, FF, k = [], [], 0
    for b, (V, N, C, U, G, F) in bagian.items():
        if b in KARTU or b in ('Kaca', 'Api'):
            continue
        VV.append(V); FF.append(F + k); k += len(V)
    ao = {b: np.ones(len(x[0]), np.float32) for b, x in bagian.items()}
    if not VV:
        return ao
    V, F = np.concatenate(VV), np.concatenate(FF)
    if tanah:
        z = 0.0
        V = np.vstack([V, [(-60, -60, z), (60, -60, z), (60, 60, z), (-60, 60, z)]])
        F = np.vstack([F, [(k, k + 1, k + 2), (k, k + 2, k + 3)]])
    bvh = BVHTree.FromPolygons(V.tolist(), F.tolist(), all_triangles=True)
    for b, (V, N, C, U, G, F) in bagian.items():
        if b in TANPA_AO:
            continue
        # Titik sampel digeser sedikit ke tengah sisinya, supaya ujung yang terbenam di benda lain tidak menggelapkan seluruh sisi.
        pusat = V[F].mean(1)
        jml, brt = np.zeros_like(V), np.zeros(len(V))
        for k in range(3):
            np.add.at(jml, F[:, k], pusat)
            np.add.at(brt, F[:, k], 1)
        g = jml / np.maximum(brt, 1)[:, None] - V
        g -= (g * N).sum(1, keepdims=True) * N  # tetap di bidang singgung agar tidak masuk ke badan yang melengkung
        L = np.linalg.norm(g, axis=1, keepdims=True)
        VS = V + g * np.minimum(1.0, 0.24 / np.maximum(L, 1e-6)) * 0.9
        kunci = np.round(np.hstack([VS * 60, N * 4])).astype(np.int32)
        _, satu, balik = np.unique(kunci, axis=0, return_index=True, return_inverse=True)
        h = np.empty(len(satu), np.float32)
        for a, i in enumerate(satu):
            p, n = VS[i], N[i]
            d = ARAH[ARAH @ n > 0.12]
            c = d @ n
            q = (p + n * 0.025).tolist()
            t = 0.0
            for dd, cc in zip(d.tolist(), c.tolist()):
                kena = bvh.ray_cast(q, dd, jauh)
                if kena[0] is not None:
                    t += cc * (1 - kena[3] / jauh) ** 0.7
            h[a] = 1 - t / c.sum()
        ao[b] = np.clip(h, 0.12, 1)[balik.ravel()]
    return ao


def satu(nama, resep, tanah=True):
    lod = []
    for rinci in (1, 0):
        b = BD.Benda(nama, rinci)
        resep(b)
        U = gabung(b.utama)
        ao = bayangan_sudut(U, tanah)
        lod.append((b, U, ao, [(w, gabung(w)) for w in b.anak]))
    return lod


def tulis(path, lod):
    data = bytearray()

    def kepingan(U, ao):
        r = []
        for k, (V, N, C, UV, G, F) in U.items():
            F = F.astype(np.uint32)
            nv = len(V)
            data.extend(np.stack([V[:, 0], V[:, 2], V[:, 1]], 1).astype('<f4').round(4).tobytes())
            data.extend(np.clip(np.round(np.stack([N[:, 0], N[:, 2], N[:, 1]], 1) * 127), -127, 127).astype(np.int8).tobytes())
            a = ao[k] if ao is not None else np.ones(nv)
            data.extend(np.clip(np.round(np.hstack([np.clip(C, 0, 1), a[:, None]]) * 255), 0, 255).astype(np.uint8).tobytes())
            data.extend((np.round(UV * 1024) / 1024).astype('<f4').tobytes())
            data.extend(np.round(np.clip(G * 1000, 0, 255)).astype(np.uint8).tobytes())
            data.extend(F[:, ::-1].astype('<u4').tobytes())
            r.append({'bahan': k, 'nv': nv, 'ni': int(F.size)})
        return r
    kepala = {'lod': [], 'anak': [], 'titik': []}
    for b, U, ao, anak in lod:
        kepala['lod'].append({'bagian': kepingan(U, ao)})
    b, U, ao, anak = lod[0]
    for w, u in anak:
        kepala['anak'].append({'nama': w.nama, 'pusat': [float(w.pusat[0]), float(w.pusat[2]), float(w.pusat[1])], 'sumbu': w.sumbu, 'laju': w.laju, 'bagian': kepingan(u, None)})
    for n, p in b.titik:
        kepala['titik'].append({'nama': n, 'p': [float(p[0]), float(p[2]), float(p[1])]})
    j = json.dumps(kepala, separators=(',', ':')).encode()
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'wb') as f:
        f.write(b'BNDA' + struct.pack('<I', len(j)) + j + zlib.compress(bytes(data), 9))


# ---------- pratinjau ----------
def bahan_blender():
    r = {}
    for k in BD.BAHAN:
        m = bpy.data.materials.new(k)
        m.use_nodes = True
        t = m.node_tree
        p = t.nodes['Principled BSDF']
        a = t.nodes.new('ShaderNodeVertexColor')
        a.layer_name = 'Col'
        mix = t.nodes.new('ShaderNodeMix')
        mix.data_type = 'RGBA'
        mix.blend_type = 'MULTIPLY'
        mix.inputs[0].default_value = 1
        t.links.new(a.outputs[0], mix.inputs[6])
        t.links.new(a.outputs[1], mix.inputs[7])
        t.links.new(mix.outputs[2], p.inputs['Base Color'])
        p.inputs['Roughness'].default_value = {'Logam': 0.3, 'Kristal': 0.1, 'Jendela': 0.1, 'Halus': 0.4, 'Kaca': 0.05, 'Cermin': 0.02}.get(k, 0.85)
        p.inputs['Metallic'].default_value = 0.8 if k in ('Logam', 'Cermin') else 0
        if k in ('Pijar', 'Api', 'Kristal'):
            t.links.new(a.outputs[0], p.inputs['Emission Color'])
            p.inputs['Emission Strength'].default_value = {'Pijar': 2.5, 'Api': 5, 'Kristal': 0.5}[k]
        if k in ('Daun', 'Pinus'):
            im = bpy.data.images.load(os.path.join(TEKS, k + '.png'), check_existing=True)
            g = t.nodes.new('ShaderNodeTexImage')
            g.image = im
            t.links.new(g.outputs['Alpha'], p.inputs['Alpha'])
        if k == 'Kaca':
            p.inputs['Alpha'].default_value = 0.3
        r[k] = m
    return r


def objek(nama, U, ao, mats, geser):
    o = []
    for k, (V, N, C, UV, G, F) in U.items():
        me = bpy.data.meshes.new(nama + k)
        me.from_pydata(V.tolist(), [], F.tolist())
        c = me.color_attributes.new('Col', 'FLOAT_COLOR', 'POINT')
        lin = np.where(C <= 0.04045, C / 12.92, ((np.clip(C, 0, 2) + 0.055) / 1.055) ** 2.4)
        a = np.ones(len(V)) if ao is None else ao[k]
        c.data.foreach_set('color', np.hstack([lin, a[:, None]]).astype(np.float32).ravel())
        uv = me.uv_layers.new(name='UV')
        uv.data.foreach_set('uv', UV[F.ravel()].astype(np.float32).ravel())
        me.shade_smooth()
        me.normals_split_custom_set_from_vertices(N.tolist())
        me.materials.append(mats[k])
        ob = bpy.data.objects.new(nama + k, me)
        ob.location = geser
        bpy.context.collection.objects.link(ob)
        o.append(ob)
    return o


def pratinjau(path, daftar, sudut=28, naik=16, lebar=1600, jauh_lod=0):
    sc = bpy.context.scene
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o)
    mats = bahan_blender()
    x = 0.0
    tinggi = 0
    dalam = 0
    for nama, lod in daftar:
        b, U, ao, anak = lod[jauh_lod]
        S = np.concatenate([v[0] for v in U.values()] + [v[0] + w.pusat for w, u in anak for v in u.values()])
        w = np.abs(S[:, 0]).max()
        d = np.abs(S[:, 1]).max()
        x += w + d * 0.35 + 0.3
        objek(nama, U, ao, mats, (x, 0, 0))
        for wd, u in anak:
            objek(nama + wd.nama, u, None, mats, tuple(np.array([x, 0, 0]) + wd.pusat))
        x += w + d * 0.35 + 0.3
        tinggi = max(tinggi, S[:, 2].max())
        dalam = max(dalam, d)
    me = bpy.data.meshes.new('t')
    me.from_pydata([(-200, -200, 0), (200, -200, 0), (200, 200, 0), (-200, 200, 0)], [], [(0, 1, 2, 3)])
    m = bpy.data.materials.new('t')
    m.use_nodes = True
    m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (0.16, 0.22, 0.1, 1)
    me.materials.append(m)
    bpy.context.collection.objects.link(bpy.data.objects.new('t', me))
    s = bpy.data.lights.new('m', 'SUN')
    s.energy, s.angle, s.color = 4.2, 0.03, (1, 0.93, 0.82)
    so = bpy.data.objects.new('m', s)
    so.rotation_euler = (math.radians(48), 0, math.radians(-38))
    bpy.context.collection.objects.link(so)
    wd = bpy.data.worlds.new('w')
    wd.use_nodes = True
    wd.node_tree.nodes['Background'].inputs[0].default_value = (0.42, 0.58, 0.85, 1)
    wd.node_tree.nodes['Background'].inputs[1].default_value = 0.75
    sc.world = wd
    c = bpy.data.cameras.new('k')
    c.type = 'ORTHO'
    naikr, putr = math.radians(naik), math.radians(sudut)
    c.ortho_scale = max(x * math.cos(putr) + 1.0, 2.0)
    c.clip_end = 500
    co = bpy.data.objects.new('k', c)
    pusat = np.array([x / 2, 0, tinggi / 2])
    arah = np.array([math.sin(putr) * math.cos(naikr) * -1, -math.cos(putr) * math.cos(naikr), math.sin(naikr)])
    co.location = pusat + arah * 120
    co.rotation_euler = (math.pi / 2 - naikr, 0, -putr)
    bpy.context.collection.objects.link(co)
    sc.camera = co
    sc.render.resolution_x = lebar
    sc.render.resolution_y = int(min(lebar, lebar * (tinggi * math.cos(naikr) + (x * math.sin(putr) + dalam * 2) * math.sin(naikr) + 0.8) / c.ortho_scale))
    sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
    sc.eevee.taa_render_samples = 16
    sc.view_settings.view_transform = 'Standard'
    sc.render.filepath = path
    bpy.ops.render.render(write_still=True)


if __name__ == '__main__':
    a = sys.argv[sys.argv.index('--') + 1:]
    keluar, prat, saring = a[0], a[1], a[2:]
    TEKS = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'tekstur')
    import resep
    jadi = []
    for nama, f in resep.SEMUA.items():
        cocok = [s for s in saring if (s[1:] == nama.split('/')[-1] if s.startswith('=') else s in nama)]
        if saring and not cocok:
            continue
        t = time.time()
        try:
            lod = satu(nama, f, tanah=nama not in resep.MELAYANG)
            if keluar != '-':
                tulis(os.path.join(keluar, nama + '.benda'), lod)
            S = np.concatenate([v[0] for v in lod[0][1].values()])
            n = [sum(len(v[5]) for v in l[1].values()) + sum(len(v[5]) for w, u in l[3] for v in u.values()) for l in lod]
            print(f'BENDA {nama:28s} sisi {n[0]:6d}/{n[1]:5d}  ukuran {np.ptp(S[:, 0]):.1f}x{np.ptp(S[:, 1]):.1f}x{S[:, 2].max():.1f}  {time.time() - t:.1f}s')
            jadi.append((nama, lod))
        except Exception:
            print('GAGAL', nama)
            traceback.print_exc()
    if prat != '-' and jadi:
        pratinjau(prat, jadi, jauh_lod=int(os.environ.get('LOD', 0)), sudut=float(os.environ.get('SUDUT', 28)))
        print('PRATINJAU', prat)
