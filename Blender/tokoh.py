"""Merakit tokoh 3D Tense Quest di Blender.

Pakai: blender -b -P tokoh.py -- <dir_wajah> <dir_fbx> <dir_pratinjau|-> [nama ...]
Tokoh menghadap -Y dengan pose T. Nama tulang mengikuti kerangka Humanoid Unity; tulang berawalan Kain_ digerakkan fisika di Unity.
"""
import math
import os
import sys
import numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from rakit import *
from daftar import TOKOH


class Tokoh(Rakit):
    kaki_kiri = False

    def __init__(self, nama, d):
        super().__init__()
        self.nama, self.d = nama, d
        self.rng = np.random.default_rng(abs(hash_tetap(nama)) % 2 ** 32)
        p = dict(kaki=1.0, badan=1.0, bahu=1.0, lebar=1.0, pinggang=1.0, dada=0.0, pinggul=1.0, lengan=1.0, tebal_kaki=1.0, kepala=1.0, perut=0.0, tebal_lengan=1.0, rahang=0.0, leher=0.0)
        if d.get('jenis') == 'P':
            p.update(bahu=0.90, lebar=0.94, pinggang=0.88, dada=1.0, pinggul=1.05, tebal_lengan=0.86)
        p.update(d.get('badan', {}))
        self.p = p
        self.kulit = hexa(d.get('kulit', '#ffdcc6'))
        # Ketinggian sendi
        k, b = p['kaki'], p['badan']
        self.z_mata_kaki, self.z_lutut, self.z_paha = 0.075 * k, 0.355 * k, 0.690 * k
        o = self.z_paha - 0.690
        self.o = o
        self.zt = lambda z: (z - 0.690) * b + 0.690 + o    # ketinggian badan baku -> tokoh ini
        self.z_bahu, self.z_leher = self.zt(1.121), self.zt(1.180)
        self.H = 0.322 * p['kepala']
        self.z_dagu = self.zt(1.235 + p['leher'])
        self.batas_topi = None
        self.x_bahu = 0.140 * p['bahu'] * (0.5 + 0.5 * p['lebar'])
        self.x_siku = self.x_bahu + 0.205 * p['lengan']
        self.x_tangan = self.x_siku + 0.195 * p['lengan']
        self.x_paha = 0.062 * (0.5 + 0.5 * p['pinggul']) * (0.6 + 0.4 * p['lebar'])
        g, l = p['pinggang'], p['lebar']
        ds, pr = p['dada'], p['perut']
        T = [(0.640, 0.085, 0.062, 0.002), (0.690, 0.112, 0.082, 0.004), (0.745, 0.116, 0.087, 0.003), (0.800, 0.103, 0.079, 0.0), (0.865, 0.090, 0.070, -0.002), (0.930, 0.098, 0.074, -0.002),
             (0.990, 0.111, 0.081, 0.0), (1.050, 0.121, 0.082, 0.002), (1.105, 0.119, 0.074, 0.006), (1.145, 0.094, 0.060, 0.008), (1.172, 0.056, 0.047, 0.008), (1.190, 0.041, 0.041, 0.007)]
        R = []
        for z, rx, ry, cy in T:
            w = math.exp(-((z - 0.865) / 0.07) ** 2)
            h = math.exp(-((z - 0.725) / 0.07) ** 2)
            c = math.exp(-((z - 1.015) / 0.05) ** 2)
            pp = math.exp(-((z - 0.85) / 0.10) ** 2)
            skala = l if z < 1.14 else 1 + (l - 1) * 0.4
            R.append((self.zt(z), rx * skala * (1 + (g - 1) * w) * (1 + (p['pinggul'] - 1) * h) * (1 + pr * 0.35 * pp), ry * skala * (1 + (g - 1) * w * 0.6) * (1 + ds * 0.10 * c) * (1 + pr * 0.75 * pp), cy - ds * 0.010 * c - pr * 0.030 * pp))
        self.T = np.array(R)
        self.kerangka()

    # -- ukuran ------------------------------------------------------------------
    def torso(self, z):
        r = pchip(self.T[:, 0], self.T[:, 1:], np.clip(z, self.T[0, 0], self.T[-1, 0]))
        return r

    def baris_torso(self, zs, tebal):
        """Baris selubung mengikuti badan ditambah ketebalan (angka atau daftar)."""
        zs = np.array([self.zt(z) for z in zs])
        r = self.torso(zs)
        t = np.broadcast_to(tebal, len(zs))
        return np.stack([zs, r[:, 0] + t, r[:, 1] + t, r[:, 2]], 1)

    KEPALA = np.array([  # zn, depan, samping, belakang
        (0.000, 0.262, 0.030, -0.060), (0.018, 0.312, 0.085, -0.030), (0.050, 0.338, 0.142, 0.030), (0.110, 0.346, 0.206, 0.120), (0.190, 0.346, 0.266, 0.215), (0.280, 0.344, 0.314, 0.300),
        (0.380, 0.338, 0.348, 0.368), (0.480, 0.342, 0.368, 0.405), (0.600, 0.348, 0.378, 0.420), (0.720, 0.330, 0.366, 0.408), (0.820, 0.282, 0.318, 0.362), (0.900, 0.216, 0.248, 0.286),
        (0.960, 0.134, 0.156, 0.184), (0.990, 0.066, 0.078, 0.092), (1.000, 0.0, 0.0, 0.0)])

    def kepala(self, az, zn, off=0.0):
        """Titik di permukaan kepala; az radian dari depan, zn 0 (dagu) sampai 1 (ubun-ubun), off meter ke luar."""
        az, zn = np.broadcast_arrays(np.asarray(az, float), np.asarray(zn, float))
        t = np.arcsin(np.clip(zn, 0, 1) * 2 - 1)      # lebih rapat di ujung supaya ubun-ubun bulat
        tk = np.arcsin(self.KEPALA[:, 0] * 2 - 1)
        F, S, B = np.moveaxis(pchip(tk, self.KEPALA[:, 1:], t), -1, 0)
        if self.p['rahang']:
            S = S * (1 + self.p['rahang'] * np.exp(-((zn - 0.09) / 0.12) ** 2))
        c, s = np.cos(az), np.sin(az)
        e = 2 / 2.15
        x = S * np.sign(s) * np.abs(s) ** e
        y = np.where(c > 0, -F * np.abs(c) ** e, B * np.abs(c) ** e)
        P = np.stack([x, y, zn - 0.0], -1) * self.H
        N = satuan(np.stack([x / 0.40 ** 2, y / 0.42 ** 2, (zn - 0.52) / 0.48 ** 2], -1))
        P = P + N * np.asarray(off, float)[..., None]
        return P + [0, 0.004, self.z_dagu], N

    def permukaan_rambut(self, az, zn, off=0.0):
        """Seperti kepala(), tetapi di bawah telinga rambut jatuh lurus dan tidak mengikuti rahang."""
        zn = np.asarray(zn, float)
        b = 0.46
        P, N = self.kepala(az, np.clip(np.maximum(zn, b), 0, 0.999), 0.0)
        turun = np.maximum(b - zn, 0)
        N = satuan(N * np.stack([np.ones_like(turun), np.ones_like(turun), 1 - halus(0, 0.12, turun)], -1))
        P = P - turun[..., None] * [0, 0, self.H]
        P[..., :2] *= (1 - 0.16 * halus(0, 0.5, turun))[..., None]
        return P + N * np.asarray(off, float)[..., None], N

    # -- tulang --------------------------------------------------------------------
    def kerangka(self):
        z = self.zt
        t = self.tulang
        t['Hips'] = (None, (0, 0, z(0.735)), (0, 0, z(0.800)))
        t['Spine'] = ('Hips', (0, 0, z(0.800)), (0, 0, z(0.905)))
        t['Chest'] = ('Spine', (0, 0, z(0.905)), (0, 0, z(1.020)))
        t['UpperChest'] = ('Chest', (0, 0, z(1.020)), (0, 0.004, self.z_leher))
        t['Neck'] = ('UpperChest', (0, 0.006, self.z_leher), (0, 0.004, self.z_dagu + 0.012))
        t['Head'] = ('Neck', (0, 0.004, self.z_dagu + 0.012), (0, 0.004, self.z_dagu + self.H))
        zb = self.z_bahu
        for s, n in ((1, 'Left'), (-1, 'Right')):
            t[n + 'Shoulder'] = ('UpperChest', (0.028 * s, 0.004, zb - 0.004), (self.x_bahu * s, 0.004, zb))
            t[n + 'UpperArm'] = (n + 'Shoulder', (self.x_bahu * s, 0.004, zb), (self.x_siku * s, 0.006, zb))
            t[n + 'LowerArm'] = (n + 'UpperArm', (self.x_siku * s, 0.006, zb), (self.x_tangan * s, 0.0, zb))
            t[n + 'Hand'] = (n + 'LowerArm', (self.x_tangan * s, 0.0, zb), ((self.x_tangan + 0.05) * s, 0.0, zb))
            for j, (y, a, b, c) in {'Index': (-0.018, 0.058, 0.080, 0.100), 'Middle': (0.006, 0.060, 0.083, 0.104)}.items():
                x = self.x_tangan
                t[f'{n}{j}Proximal'] = (n + 'Hand', ((x + a) * s, y, zb), ((x + b) * s, y, zb))
                t[f'{n}{j}Intermediate'] = (f'{n}{j}Proximal', ((x + b) * s, y, zb), ((x + c) * s, y, zb))
            x = self.x_tangan
            t[n + 'ThumbProximal'] = (n + 'Hand', ((x + 0.016) * s, -0.020, zb - 0.002), ((x + 0.036) * s, -0.040, zb - 0.004))
            t[n + 'ThumbIntermediate'] = (n + 'ThumbProximal', ((x + 0.036) * s, -0.040, zb - 0.004), ((x + 0.056) * s, -0.052, zb - 0.005))
            xp = self.x_paha * s
            t[n + 'UpperLeg'] = ('Hips', (xp, 0.0, self.z_paha), (xp * 0.98, -0.004, self.z_lutut))
            t[n + 'LowerLeg'] = (n + 'UpperLeg', (xp * 0.98, -0.004, self.z_lutut), (xp * 0.95, 0.012, self.z_mata_kaki))
            t[n + 'Foot'] = (n + 'LowerLeg', (xp * 0.95, 0.012, self.z_mata_kaki), (xp * 1.05, -0.068, 0.022))
            t[n + 'Toes'] = (n + 'Foot', (xp * 1.05, -0.068, 0.022), (xp * 1.08, -0.118, 0.018))

    def bobot_badan(self, p):
        z = p[2]
        t = self.tulang
        rantai = ['Hips', 'Spine', 'Chest', 'UpperChest', 'Neck', 'Head']
        batas = [t[b][1][2] for b in rantai[1:]]
        w, sisa = {}, 1.0
        for i in range(len(batas), 0, -1):
            l = 0.05 if i < 4 else 0.014
            a = float(halus(batas[i - 1] - l, batas[i - 1] + l, z)) * sisa
            if a > 1e-3:
                w[rantai[i]] = a
            sisa -= a
        if sisa > 1e-3:
            w['Hips'] = sisa
        # Bahu ikut bergerak sedikit saat lengan turun.
        a = float(halus(self.x_bahu * 0.55, self.x_bahu * 1.10, abs(p[0])) * halus(self.zt(1.02), self.zt(1.11), z)) * 0.62
        if a > 1e-3:
            n = 'Left' if p[0] > 0 else 'Right'
            w = {k: v * (1 - a) for k, v in w.items()}
            w[n + 'Shoulder'] = a * 0.55
            w[n + 'UpperArm'] = a * 0.45
        return w

    def bobot_lengan(self, p):
        x, n = abs(p[0]), 'Left' if p[0] > 0 else 'Right'
        a = float(halus(self.x_bahu - 0.035, self.x_bahu + 0.040, x))
        b = float(halus(self.x_siku - 0.035, self.x_siku + 0.035, x))
        c = float(halus(self.x_tangan - 0.016, self.x_tangan + 0.012, x))
        w = {n + 'Shoulder': (1 - a), n + 'UpperArm': a * (1 - b), n + 'LowerArm': a * b * (1 - c), n + 'Hand': a * b * c}
        return {k: v for k, v in w.items() if v > 1e-3}

    def bobot_kaki(self, p):
        z, n = p[2], 'Left' if p[0] > 0 or self.kaki_kiri else 'Right'
        a = float(1 - halus(self.z_paha - 0.055, self.z_paha + 0.050, z))
        b = float(1 - halus(self.z_lutut - 0.045, self.z_lutut + 0.045, z))
        c = float(1 - halus(self.z_mata_kaki - 0.012, self.z_mata_kaki + 0.030, z))
        d = float(1 - halus(-0.082, -0.052, p[1])) * c
        w = {'Hips': 1 - a, n + 'UpperLeg': a * (1 - b), n + 'LowerLeg': a * b * (1 - c), n + 'Foot': a * b * c * (1 - d), n + 'Toes': a * b * c * d}
        return {k: v for k, v in w.items() if v > 1e-3}

    def bobot_pinggul(self, p):
        a = float(1 - halus(self.z_paha - 0.055, self.z_paha + 0.050, p[2])) * float(halus(0.0, 0.05, abs(p[0])))
        w = {k: v * (1 - a) for k, v in self.bobot_badan(p).items()}
        w[('Left' if p[0] > 0 else 'Right') + 'UpperLeg'] = a
        return {k: v for k, v in w.items() if v > 1e-3}

    # -- rantai kain -----------------------------------------------------------------
    def rantai(self, nama, titik, induk):
        """Tulang fisika dari pangkal ke ujung; ujung terakhir hanya penanda."""
        titik = [tuple(map(float, q)) for q in titik]
        for i in range(len(titik) - 1):
            self.tulang[f'Kain_{nama}_{i}'] = (induk if i == 0 else f'Kain_{nama}_{i - 1}', titik[i], titik[i + 1])
        a, b = np.array(titik[-2]), np.array(titik[-1])
        self.tulang[f'Kain_{nama}_ujung'] = (f'Kain_{nama}_{len(titik) - 2}', titik[-1], tuple(b + satuan(b - a) * 0.02))
        return nama, np.array(titik), induk

    @staticmethod
    def bobot_rantai(rs, dasar=None, pudar=0.04):
        def f(p):
            hasil = []
            for nama, T, induk in rs:
                a, b = T[:-1], T[1:]
                d = b - a
                L = np.linalg.norm(d, axis=1)
                t = ((p - a) * d).sum(1) / L ** 2
                tc = np.clip(t, 0, 1)
                j = np.linalg.norm(a + d * tc[:, None] - p, axis=1)
                i = int(np.argmin(j))
                hasil.append((float(j[i]), i, float(tc[i]), nama, induk, len(L), float(((p - a[0]) * d[0]).sum() / L[0])))
            hasil.sort(key=lambda h: h[0])
            hasil = hasil[:2]
            q = [1 / (h[0] + 0.004) ** 2 for h in hasil]
            w = {}
            for h, g in zip(hasil, q):
                g /= sum(q)
                _, i, t, nama, induk, m, awal = h
                pd = dasar(p) if dasar else {induk: 1.0}
                k0 = f'Kain_{nama}_{i}'
                if i == 0:
                    s = float(halus(-pudar * 0.5, pudar, awal))
                    bag = [(k0, s)] + [(k, v * (1 - s)) for k, v in pd.items()]
                    if t > 0.6 and m > 1:
                        z = (t - 0.6) * 1.25
                        bag = [(k0, s * (1 - z)), (f'Kain_{nama}_1', s * z)] + bag[1:]
                else:
                    z = max(0.0, 0.5 - t * 1.25)
                    y = max(0.0, (t - 0.6) * 1.25) if i < m - 1 else 0.0
                    bag = [(k0, 1 - z - y), (f'Kain_{nama}_{i - 1}', z), (f'Kain_{nama}_{i + 1}', y)]
                for k, v in bag:
                    if v * g > 1e-3:
                        w[k] = w.get(k, 0) + v * g
            return w
        return f

    # -- kepala, rambut -----------------------------------------------------------------
    def buat_kepala(self, telinga=True):
        H = self.H
        zn = np.unique(np.concatenate([(np.sin(np.linspace(-math.pi / 2, math.pi / 2, 30)) + 1) / 2, np.linspace(0.20, 0.42, 9)]))
        zn = zn[(zn > 1e-6)]
        az = np.radians(np.concatenate([np.linspace(-84, 84, 29), np.linspace(98, 262, 13)]))
        A, Z = np.meshgrid(az, zn)
        P, N = self.kepala(A, Z)
        x, z = P[..., 0] / H, (P[..., 2] - self.z_dagu) / H
        depan = np.cos(A) > 0.05
        hd = self.d['wajah'].get('hidung', 1.0)
        g = np.exp(-(x / 0.030) ** 2 - ((z - 0.292) / np.where(z > 0.292, 0.050, 0.020)) ** 2) * depan
        P[..., 1] -= g * 0.030 * hd * H
        for s in (-1, 1):   # lekuk mata dan pipi
            P[..., 1] += np.exp(-((x - s * 0.165) / 0.085) ** 2 - ((z - 0.43) / 0.075) ** 2) * depan * 0.016 * H
            P[..., 1] -= np.exp(-((x - s * 0.18) / 0.08) ** 2 - ((z - 0.25) / 0.06) ** 2) * depan * 0.010 * H
        P[..., 1] -= np.exp(-(x / 0.05) ** 2 - ((z - 0.185) / 0.03) ** 2) * depan * 0.007 * H
        r, c = A.shape
        V = P.reshape(-1, 3)
        uv = np.stack([V[:, 0] / H + 0.5, (V[:, 2] - self.z_dagu) / H], 1)
        muka = halus(0.12, 0.30, np.cos(A)).reshape(-1)
        F = self.kisi((r, c), True)
        dagu = len(V)
        V = np.vstack([V, V[:c].mean(0) + [0, 0, -0.002]])
        F += [((j + 1) % c, j, dagu) for j in range(c)]
        uv = np.vstack([uv, [0.5, 0]])
        muka = np.append(muka, 0)
        C = np.repeat(self.kulit[None], len(V), 0)
        a0, a1 = self.tambah(V, F, C, KULIT, 'Head', uv, muka)
        # Normal wajah dibulatkan supaya bayangan anime bersih.
        nn = satuan((V - [0, 0.02, self.z_dagu + 0.50 * H]) * [1.0, 0.9, 0.55])
        for i in range(len(V)):
            self.N[a0 + i] = nn[i]
        if telinga:
            for s in (-1, 1):
                q, _ = self.kepala(math.radians(96 * s), 0.40)
                a = self.n
                self.bola(q + [0.010 * s, 0.004, 0], (0.012, 0.022, 0.036), self.kulit, KULIT, 'Head', 10, 8, rot(0, 12 * s, -28 * s))
        # Leher
        self.tabung([(0, 0.008, self.zt(1.140)), (0, 0.008, self.zt(1.185)), (0, 0.004, self.z_dagu + 0.02), (0, 0.006, self.z_dagu + 0.055)],
                    [(0.055, 0.046), (0.041, 0.040), (0.038, 0.038), (0.042, 0.042)], [self.kulit * [.93, .88, .87, 1], self.kulit * [.93, .88, .87, 1], self.kulit * [.86, .78, .78, 1], self.kulit * [.84, .76, .76, 1]], KULIT, self.bobot_badan, 14, (0, -1, 0), 8)

    def tudung_rambut(self, warna, batas=((0, 0.80), (40, 0.74), (75, 0.52), (110, 0.30), (180, 0.14)), off=0.007):
        """Dasar rambut menutup batok kepala, tepinya mengikuti batas (az, zn)."""
        B = np.array(batas, float)
        az = np.radians(np.linspace(-180, 180, 37)[:-1])
        bz = np.interp(np.degrees(np.abs(az)), B[:, 0], B[:, 1])
        t = np.linspace(0, 1, 12)
        tb, ta = np.arcsin(bz * 2 - 1), math.pi / 2
        zn = (np.sin(tb[None] + (ta - tb)[None] * t[:, None]) + 1) / 2
        P, _ = self.kepala(np.broadcast_to(az, zn.shape), np.minimum(zn, 0.9999), np.broadcast_to(off * (0.35 + 0.65 * halus(0, .2, t))[:, None], zn.shape))
        self.tambah(P.reshape(-1, 3), self.kisi((12, 36), True), hexa(warna) * [.72, .68, .72, 1], RAMBUT, 'Head', None, np.repeat(0.15 + 0.5 * t[::-1], 36))

    def helai(self, jalur, lebar, tebal=0.010, warna=None, bobot='Head', n=13, bentuk=(0.62, 1.0, 0.86, 0.0), ruang='kepala', variasi=0.05, normal=None):
        """Satu gumpal rambut: jalur [(az derajat, zn, off)] di kepala, atau titik dunia bila ruang='dunia'."""
        J = catmull(np.asarray(jalur, float), n)
        if ruang == 'kepala':
            P, N = self.permukaan_rambut(np.radians(J[:, 0]), J[:, 1], J[:, 2])
        else:
            P = J
            N = np.broadcast_to(satuan(normal), P.shape) if normal is not None else satuan(P - [0, 0.0, self.z_dagu + 0.5 * self.H])
        T = satuan(np.gradient(P, axis=0))
        S = satuan(np.cross(T, N))
        N = np.cross(S, T)
        s = np.linspace(0, 1, n)
        w = np.maximum(pchip(np.linspace(0, 1, len(bentuk)), np.array(bentuk, float), s), 0.004)[:, None, None]
        L = np.array([(-1, 0), (-0.56, 0.72), (0, 1), (0.56, 0.72), (1, 0), (0, -0.35)])
        q = np.where(w < 0.4, w / 0.4, 1.0)
        V = P[:, None] + S[:, None] * (L[None, :, :1] * lebar / 2 * w) + N[:, None] * (L[None, :, 1:] * tebal * (0.35 + 0.65 * q))
        c0 = hexa(warna or self.d['rambut']['warna'])
        c1 = hexa(self.d['rambut'].get('terang', self.d['rambut']['warna'])) if warna is None else c0 * [1.18, 1.16, 1.14, 1]
        j = 1 + self.rng.uniform(-variasi, variasi)
        g = pchip([0, 0.35, 0.8, 1], np.stack([c0 * [.80, .78, .82, 1], c0, campur(c0, c1, .45), campur(c0, c1, .8)]), s) * [j, j, j, 1]
        C = np.repeat(np.clip(g, 0, 1)[:, None], 6, 1)
        C[:, 5, :3] *= 0.72
        m = 6
        F = self.kisi((n, m), True, True)
        ujung = [tuple(range((n - 1) * m, n * m))[::-1], tuple(range(m))]
        return self.tambah(V.reshape(-1, 3), F + ujung, C.reshape(-1, 4), RAMBUT, bobot, None, np.repeat(s, m))

    # -- lengan, tangan, kaki --------------------------------------------------------------
    def lengan(self, bahan, sampai='tangan', tebal=0.006, kerut=True, manset=None, longgar=0.0, sarung=None, zirah=None):
        """Lengan kiri lalu dicerminkan. sampai: 'siku', 'tangan', 'tiga' (tiga perempat), 'bahu' (tanpa lengan baju)."""
        a0 = self.n
        zb, tl = self.z_bahu, self.p['tebal_lengan']
        xb, xs, xt = self.x_bahu, self.x_siku, self.x_tangan
        X = [xb - 0.055, xb - 0.020, xb + 0.020, xb + 0.09, xs - 0.02, xs + 0.045, xs + 0.12, xt]
        R = np.array([0.046, 0.050, 0.047, 0.041, 0.034, 0.036, 0.031, 0.0235]) * tl
        r = lambda x: np.interp(x, X, R)
        akhir = {'siku': xs - 0.035, 'tangan': xt - 0.004, 'tiga': xs + 0.10, 'bahu': xb - 0.0}[sampai]
        if sampai != 'bahu':
            xx = np.linspace(xb - 0.070, akhir, 18)
            rr = (r(xx) + tebal + longgar * halus(xs - 0.02, xt, xx)) * (0.62 + 0.38 * halus(xb - 0.075, xb + 0.012, xx))
            if kerut:
                rr = rr * (1 + 0.035 * np.sin(np.linspace(0, 1, 18) * 21) * halus(xb + 0.03, xb + 0.08, xx))
            self.tabung([(x, 0.004 - 0.004 * halus(xs, xt, x), zb - 0.010 * (1 - halus(xb - 0.07, xb + 0.02, x))) for x in xx], np.stack([rr, rr * 1.03], 1), bahan, KAIN, self.bobot_lengan, 14, tumpul=(False, 0.05))
            if manset is not None:
                lebar, w, tambah = manset
                self.tabung([(akhir - lebar, 0, zb), (akhir - lebar * 0.98, 0, zb), (akhir - 0.002, 0, zb), (akhir + 0.003, 0, zb)],
                            [rr[-1] + 0.002, rr[-1] + 0.006 + tambah, rr[-1] + 0.007 + tambah * 1.4, rr[-1] - 0.002], w, KAIN, self.bobot_lengan, 14, tumpul=(False, 0.05))
        # Kulit di bawah lengan baju
        if sampai != 'tangan' or True:
            x0 = akhir - 0.03 if sampai != 'bahu' else xb - 0.055
            xx = np.linspace(x0, xt + 0.006, 12)
            self.tabung([(x, 0, zb) for x in xx], r(xx), self.kulit, KULIT, self.bobot_lengan, 12, tumpul=(False, True))
        w = self.kulit if sarung is None else hexa(sarung)
        kl = KULIT if sarung is None else KAIN
        t = 0.0 if sarung is None else 0.0022
        n = 'Left'
        self.tabung([(xt - 0.006, 0, zb), (xt + 0.010, -0.001, zb), (xt + 0.032, -0.002, zb), (xt + 0.056, -0.001, zb), (xt + 0.066, 0, zb)],
                    np.array([(0.019, 0.0165), (0.025, 0.0155), (0.0315, 0.0150), (0.0305, 0.0130), (0.024, 0.0095)]) + t, w, kl, n + 'Hand', 12, sampel=9, pangkat=2.6)
        if sarung is not None:
            self.tabung([(xt - 0.050, 0, zb), (xt - 0.047, 0, zb), (xt - 0.012, 0, zb), (xt + 0.004, 0, zb)], [r(xt - 0.05) + 0.004, r(xt - 0.05) + 0.009, r(xt) + 0.007, 0.018], w, kl, self.bobot_lengan, 12, tumpul=(True, False))
        for y, l, rj, g in ((-0.0215, 0.046, 0.0078, 'Index'), (-0.0065, 0.052, 0.0082, 'Middle'), (0.0085, 0.048, 0.0078, 'Middle'), (0.0225, 0.038, 0.0068, 'Middle')):
            def bj(p, g=g):
                a = float(halus(xt + 0.050, xt + 0.066, p[0]))
                b = float(halus(xt + 0.074, xt + 0.090, p[0]))
                return {k: v for k, v in {n + 'Hand': 1 - a, f'{n}{g}Proximal': a * (1 - b), f'{n}{g}Intermediate': a * b}.items() if v > 1e-3}
            self.tabung([(xt + 0.050, y * 0.92, zb), (xt + 0.066, y, zb + 0.001), (xt + 0.066 + l * 0.5, y * 1.05, zb - 0.001), (xt + 0.066 + l, y * 1.08, zb - 0.005)],
                        np.array([rj, rj, rj * 0.92, rj * 0.62]) + t, w, kl, bj, 8, sampel=8)

        def bp(p):
            a = float(halus(xt + 0.012, xt + 0.026, p[0]))
            b = float(halus(xt + 0.032, xt + 0.046, p[0]))
            return {k: v for k, v in {n + 'Hand': 1 - a, n + 'ThumbProximal': a * (1 - b), n + 'ThumbIntermediate': a * b}.items() if v > 1e-3}
        self.tabung([(xt + 0.004, -0.010, zb - 0.001), (xt + 0.020, -0.027, zb - 0.003), (xt + 0.040, -0.042, zb - 0.005), (xt + 0.062, -0.052, zb - 0.007)],
                    np.array([0.0115, 0.0112, 0.0092, 0.0060]) + t, w, kl, bp, 8, sampel=8)
        self.cermin(a0)

    def r_kaki(self, z):
        k, o, t = self.p['kaki'], self.o, self.p['tebal_kaki']
        Z = np.array([0.0, 0.075, 0.16, 0.25, 0.30, 0.355, 0.42, 0.55, 0.66, 0.72]) * k
        R = np.array([0.034, 0.0335, 0.043, 0.0535, 0.0530, 0.0490, 0.0545, 0.0660, 0.0720, 0.0700]) * t
        return pchip(Z, R, z)

    def x_kaki(self, z):
        return np.interp(z, [0, self.z_mata_kaki, self.z_lutut, self.z_paha], np.array([0.95, 0.95, 0.98, 1.0]) * self.x_paha)

    def y_kaki(self, z):
        return np.interp(z, [0, self.z_mata_kaki, self.z_lutut * 0.72, self.z_lutut, self.z_paha], [0.012, 0.012, 0.010, -0.004, 0.0])

    def kaki(self, celana='#3a3440', sampai=0.10, tebal=0.006, kaus=None, longgar=0.0, sepatu=None, kerut=0.03):
        self.selubung(self.baris_torso(np.linspace(0.84, 0.642, 9), tebal + 0.001), -180, 180, hexa(celana), KAIN, self.bobot_pinggul, 28, 9, 0.004, penuh=True)
        a0 = self.n
        self.kaki_kiri = True  # kaki kiri dibuat dulu, lalu dicerminkan
        z1 = sampai * self.p['kaki']
        zz = np.linspace(self.z_paha + 0.035, z1, 20)
        s = np.linspace(0, 1, 20)
        rr = (self.r_kaki(zz) + tebal + longgar * halus(0.25, 1, s)) * (1 + kerut * np.sin(s * 26) * halus(0.35, 0.6, s) * (1 - halus(0.93, 1, s)))
        c = hexa(celana)
        self.tabung([(self.x_kaki(z), self.y_kaki(z), z) for z in zz], np.stack([rr, rr * 1.04], 1), [c, c, c * [.93, .93, .95, 1]], KAIN, self.bobot_kaki, 14, (0, -1, 0), 20, (False, 0.05))
        if z1 > 0.14:
            zz = np.linspace(z1 + 0.03, 0.05, 12)
            self.tabung([(self.x_kaki(z), self.y_kaki(z), z) for z in zz], self.r_kaki(zz) + (0.002 if kaus else 0), hexa(kaus) if kaus else self.kulit, KAIN if kaus else KULIT, self.bobot_kaki, 12, (0, -1, 0), tumpul=(False, False))
        self.sepatu(**(sepatu or {}))
        self.cermin(a0)
        self.kaki_kiri = False

    def sepatu(self, warna='#6b4128', sol='#33201a', tinggi=0.0, lipatan=None, tali=None, besar=1.0, logam=False, hak=0.0):
        """Sepatu bot kiri: kaki, sol, dan batang setinggi 'tinggi' (0 = sepatu biasa)."""
        x = self.x_kaki(0.0)
        c, cs = hexa(warna), hexa(sol)
        kl = LOGAM if logam else KAIN
        b = besar
        P = [(x, 0.050, 0.040), (x, 0.030, 0.052), (x * 1.01, -0.004, 0.050), (x * 1.03, -0.040, 0.040), (x * 1.06, -0.080, 0.033), (x * 1.08, -0.112, 0.027), (x * 1.08, -0.128, 0.022)]
        R = np.array([(0.022, 0.024), (0.036, 0.042), (0.037, 0.042), (0.039, 0.031), (0.043, 0.025), (0.036, 0.019), (0.018, 0.010)]) * b
        self.tabung(P, R, c, kl, self.bobot_kaki, 14, (0, 0, 1), 16, pangkat=2.3)
        P2 = [(q[0], q[1] * 1.03 + 0.001, 0.0095) for q in P]
        R2 = np.stack([R[:, 0] * 1.10 + 0.002, np.full(len(R), 0.0095)], 1)
        self.tabung(P2, R2, cs, KAIN, self.bobot_kaki, 14, (0, 0, 1), 16, pangkat=3.2)
        if tinggi > 0:
            z1 = tinggi * self.p['kaki']
            zz = np.linspace(0.035, z1, 12)
            rr = self.r_kaki(zz) + 0.0125 * b
            self.tabung([(self.x_kaki(z), self.y_kaki(z), z) for z in zz], np.stack([rr, rr * 1.05], 1), [c * [.92, .92, .92, 1], c], kl, self.bobot_kaki, 14, (0, -1, 0), 12, (False, 0.05))
            if lipatan:
                l = hexa(lipatan)
                r1 = self.r_kaki(z1) + 0.0125 * b
                self.tabung([(self.x_kaki(z), self.y_kaki(z), z) for z in (z1 - 0.040, z1 - 0.037, z1 - 0.003, z1 + 0.003)], [r1 + 0.002, r1 + 0.008, r1 + 0.010, r1 - 0.002], l, KAIN, self.bobot_kaki, 14, (0, -1, 0), tumpul=(False, 0.05))
        if tali:
            t = hexa(tali)
            for z in ([0.085, 0.15] if tinggi > 0.17 else [0.070]):
                z *= self.p['kaki']
                r1 = self.r_kaki(z) + 0.0145 * b
                self.tabung([(self.x_kaki(z), self.y_kaki(z), z + d) for d in (-0.009, -0.007, 0.007, 0.009)], [r1, r1 + 0.004, r1 + 0.004, r1], t, KAIN, self.bobot_kaki, 14, (0, -1, 0), tumpul=(False, False))
                self.kotak((self.x_kaki(z) + 0.0, self.y_kaki(z) - r1 * 1.05 - 0.005, z), (0.022, 0.007, 0.022), hexa('#d9a441'), LOGAM, self.bobot_kaki)

    # -- pakaian badan ---------------------------------------------------------------------
    def baju(self, warna, tebal=0.004, dari=0.66, ke=1.172, kelas=KAIN, nu=28):
        zs = np.linspace(ke, dari, 18)
        self.selubung(self.baris_torso(zs, tebal), -180, 180, hexa(warna), kelas, self.bobot_badan, nu, 22, 0.004, penuh=True)

    def rompi(self, warna, dalam=14, tebal=0.009, dari=0.80, ke=1.150, tepi=None, kancing=None):
        zs = np.linspace(ke, dari, 10)
        t = np.linspace(0, 1, 10)
        a = dalam * 2.4 * (1 - halus(0, 0.45, t)) + 2.0
        self.selubung(self.baris_torso(zs, tebal), a, 360 - a, hexa(warna), KAIN, self.bobot_badan, 34, 14, 0.004, tepi and hexa(tepi), 0.007, 'lr')
        if kancing:
            for z in np.linspace(0.985, 0.83, 4):
                self.kancing(z, 4, tebal + 0.003, kancing)

    def kancing(self, z, az, tebal, warna='#e0b04a', r=0.0062, kelas=LOGAM):
        q = self.torso(np.array([self.zt(z)]))[0]
        a = math.radians(az)
        p = ((q[0] + tebal) * math.sin(a), q[2] - (q[1] + tebal) * math.cos(a), self.zt(z))
        self.bola(p, (r, r * 0.55, r), hexa(warna), kelas, self.bobot_badan, 8, 5, rot(0, 0, az))

    def sabuk(self, z=0.815, warna='#5a3520', lebar=0.026, tebal=0.013, gesper='#e0b04a', kelas=KAIN):
        zs = [z + lebar / 2, z + lebar * 0.42, z - lebar * 0.42, z - lebar / 2]
        self.selubung(self.baris_torso(zs, np.array([tebal - 0.003, tebal, tebal, tebal - 0.003])), -180, 180, hexa(warna), kelas, self.bobot_badan, 28, 4, 0.006, penuh=True)
        if gesper:
            q = self.torso(np.array([self.zt(z)]))[0]
            y = q[2] - q[1] - tebal - 0.002
            self.kotak((0, y, self.zt(z)), (0.040, 0.008, lebar * 1.35), hexa(gesper), LOGAM, self.bobot_badan)
            self.kotak((0, y - 0.003, self.zt(z)), (0.024, 0.008, lebar * 0.75), hexa(warna) * [.6, .6, .6, 1], KAIN, self.bobot_badan)

    def kerah(self, warna, tinggi=0.040, buka=16, tebal=0.010, lebar=0.012, tepi=None, kelas=KAIN, miring=1.0):
        z = self.zt(1.158)
        B = [(z + tinggi, 0.060 + lebar, 0.056 + lebar, 0.006), (z + tinggi * 0.5, 0.058 + tebal, 0.054 + tebal, 0.007), (z - 0.012, 0.072 + tebal, 0.056 + tebal, 0.009)]
        self.selubung(B, [buka * 1.7 * miring, buka, buka * 0.8], [360 - buka * 1.7 * miring, 360 - buka, 360 - buka * 0.8], hexa(warna), kelas, self.bobot_badan, 26, 7, 0.005, tepi and hexa(tepi), 0.006, 'tlr')

    def kerah_kemeja(self, warna='#f6efe2'):
        """Dua ujung kerah kemeja yang terlipat ke bawah."""
        z = self.zt(1.186)
        self.selubung([(z + 0.006, 0.047, 0.046, 0.006), (z - 0.020, 0.062, 0.058, 0.006), (z - 0.036, 0.078, 0.066, 0.006)], [5, 9, 20], [355, 351, 340], hexa(warna), KAIN, self.bobot_badan, 28, 6, 0.004)

    def dasi(self, warna, panjang=0.12):
        z = self.zt(1.160)
        q = self.torso(np.array([z]))[0]
        self.bola((0, q[2] - 0.066, z), (0.013, 0.010, 0.012), hexa(warna), KAIN, self.bobot_badan, 8, 6)
        P = []
        for t in np.linspace(0, 1, 6):
            zz = z - 0.008 - t * panjang
            r = self.torso(np.array([zz]))[0]
            P.append((0, min(r[2] - r[1] - 0.010, q[2] - 0.060), zz))
        self.tabung(P, [(0.008, 0.004), (0.013, 0.005), (0.016, 0.005), (0.018, 0.005), (0.019, 0.005), (0.003, 0.003)], hexa(warna), KAIN, self.bobot_badan, 8, (0, -1, 0), 12)

    def mantel(self, warna, tepi='#e0b04a', bawah=0.30, buka=(30, 22, 16, 24, 34), mekar=0.10, belah=True, tebal=0.013, alfa=1.0, n_rantai=8, dalam=None, lebar_tepi=0.010, lipat=0.05, nama='Mantel', segmen=3, ke=1.164, bahu=True):
        """Mantel panjang: bagian atas mengikuti badan, bagian bawah menempel pada rantai fisika."""
        k = self.p['kaki']
        zs = np.linspace(ke, 0.80, 9)
        A = self.baris_torso(zs, np.linspace(tebal * 0.9, tebal, 9))
        zp = self.zt(0.80)
        z1 = bawah * k
        tz = np.linspace(0.12, 1, 8)
        p0 = A[-1]
        rx = p0[1] + 0.020 * halus(0, 0.3, tz) + mekar * tz ** 1.1
        ry = p0[2] + 0.026 * halus(0, 0.3, tz) + mekar * tz ** 1.1
        Bw = np.stack([zp + (z1 - zp) * tz, rx, ry, np.full(8, p0[3] + 0.004)], 1)
        bk = np.interp(np.linspace(0, 1, 17), np.linspace(0, 1, len(buka)), buka)
        rs = self.rk = self.rantai_melingkar(nama, np.vstack([A[-1:], Bw]), bk[8:], n_rantai, segmen, belah)
        f = self.bobot_rantai(rs, self.bobot_badan, 0.06)

        def b(p):
            return self.bobot_badan(p) if p[2] > zp + 0.004 else f(p)
        w = np.append(hexa(warna)[:3], alfa)
        if belah:
            for s in (1, -1):
                # Dua sisi, terbelah di punggung bawah.
                a0 = np.concatenate([np.full(9, 180.0), 180 - np.linspace(0, 1, 8) ** 0.8 * 7])
                x, y = bk, a0
                self.selubung(np.vstack([A, Bw]), x if s > 0 else -y, y if s > 0 else -x, w, KAIN, b, 22, 30, 0.005, hexa(tepi) if tepi else None, lebar_tepi, 'lb' if s > 0 else 'rb', lipat, 9, 0.4, dalam and hexa(dalam))
        else:
            self.selubung(np.vstack([A, Bw]), bk, 360 - bk, w, KAIN, b, 44, 30, 0.005, hexa(tepi) if tepi else None, lebar_tepi, 'lrb', lipat, 9, 0.4, dalam and hexa(dalam))

    def rantai_melingkar(self, nama, B, buka, n, seg, belah=False, induk='Hips', penuh=False, pusat=180.0):
        rs = []
        baris = np.linspace(0, len(B) - 1, seg + 1)
        Q = pchip(np.arange(len(B)), np.asarray(B, float), baris)
        bk = np.interp(baris, np.arange(len(B)), np.broadcast_to(buka, len(B)))
        for i in range(n):
            T = []
            for j in range(seg + 1):
                if penuh:
                    az = 360 * i / n
                elif belah and n % 2 == 0:
                    m = n // 2
                    a = bk[j] + (174 - bk[j]) * ((i % m) + 0.12) / (m - 1 + 0.24)
                    az = a if i < m else -a
                else:
                    az = bk[j] + (360 - 2 * bk[j]) * (i + 0.15) / (n - 1 + 0.3)
                a = math.radians(az)
                T.append((Q[j, 1] * math.sin(a), Q[j, 3] - Q[j, 2] * math.cos(a), Q[j, 0]))
            rs.append(self.rantai(f'{nama}{i}', T, induk))
        return rs

    def rok(self, warna, bawah=0.06, mekar=0.16, tepi=None, lipat=0.07, n_lipat=11, dari=0.83, tebal=0.012, nama='Rok', n_rantai=9, segmen=3, lebar_tepi=0.022, bentuk=0.8, dalam=None, atas=None, alfa=0.0, gembung=0.030):
        z1 = bawah * self.p['kaki']
        p0 = self.baris_torso([dari], tebal)[0]
        t = np.linspace(0, 1, 9)
        B = np.stack([p0[0] + (z1 - p0[0]) * t, p0[1] + gembung * halus(0, .25, t) + mekar * t ** bentuk, p0[2] + gembung * 1.2 * halus(0, .25, t) + mekar * t ** bentuk, np.full(9, p0[3])], 1)
        rs = self.rk = self.rantai_melingkar(nama, B, 0, n_rantai, segmen, penuh=True)
        c = hexa(warna)
        self.baris_rok = B
        self.selubung(B, -180, 180, np.append(c[:3], alfa), KAIN, self.bobot_rantai(rs, self.bobot_badan, 0.07), 56, 18, 0.006, tepi and hexa(tepi), lebar_tepi, 'b', lipat, n_lipat, 0.0, dalam and hexa(dalam), penuh=True)
        return B

    def celemek(self, warna, dari=1.06, bawah=0.42, lebar=62, tepi=None, tebal=0.016, dada=True, mekar=0.03, nama='Celemek', tali=None):
        k = self.p['kaki']
        z1 = bawah * k
        zs = np.linspace(dari if dada else 0.82, 0.80, 7)
        A = self.baris_torso(zs, tebal)
        p0 = A[-1]
        t = np.linspace(0.15, 1, 6)
        Bw = np.stack([p0[0] + (z1 - p0[0]) * t, p0[1] + 0.018 + mekar * t, p0[2] + 0.030 + mekar * t, np.full(6, p0[3])], 1)
        a = np.concatenate([np.linspace(32, lebar, 7) if dada else np.full(7, lebar), np.full(6, lebar)])
        rs = []
        for i, az in enumerate((-0.7, 0, 0.7)):
            ang = math.radians(az * lebar)
            T = [(q[1] * math.sin(ang), q[3] - q[2] * math.cos(ang), q[0]) for q in np.vstack([A[-1:], Bw])[[0, 3, 6]]]
            rs.append(self.rantai(f'{nama}{i}', T, 'Hips'))
        self.rk = rs
        f = self.bobot_rantai(rs, self.bobot_badan, 0.07)
        self.selubung(np.vstack([A, Bw]), -a, a, hexa(warna), KAIN, lambda p: self.bobot_badan(p) if p[2] > self.zt(0.80) + 0.004 else f(p), 22, 20, 0.005, tepi and hexa(tepi), 0.008, 'lrb')
        if dada:
            for s in (-1, 1):
                P = []
                for t, az in zip(np.linspace(0, 1, 8), np.linspace(30, 32, 8)):
                    z = self.zt(dari + (1.158 - dari) * t)
                    r = self.torso(np.array([z]))[0]
                    P.append(((r[0] + tebal) * math.sin(math.radians(az)) * s, r[2] - (r[1] + tebal) * math.cos(math.radians(az)), z))
                P += [(0.052 * s, 0.012, self.zt(1.172)), (0.040 * s, 0.075, self.zt(1.10)), (0.0, 0.086, self.zt(1.0)), (-0.03 * s, 0.086, self.zt(0.86))]
                self.tabung(P, (0.0085, 0.0035), hexa(tali or warna), KAIN, self.bobot_badan, 6, (0, -1, 0.3), 24)
        self.sabuk(0.812, tali or warna, 0.020, tebal + 0.003, None)

    def jubah(self, warna, tepi=None, bawah=0.14, mekar=0.17, nama='Jubah', n_rantai=7, segmen=4, buka=74, dalam=None, atas=1.150, lipat=0.08, tebal=0.022, robek=False, lebar_tepi=0.012, alfa=0.0):
        k = self.p['kaki']
        A = self.baris_torso([atas, atas - 0.03, atas - 0.075], [tebal * 0.7, tebal * 1.25, tebal * 1.5])
        p0 = A[-1]
        z1 = bawah * k
        t = np.linspace(0.12, 1, 9)
        Bw = np.stack([p0[0] + (z1 - p0[0]) * t, p0[1] + 0.012 + mekar * t ** 0.9, p0[2] + 0.028 + mekar * t ** 0.9, np.full(9, p0[3] + 0.01)], 1)
        B = np.vstack([A, Bw])
        bk = np.linspace(buka * 0.62, buka, len(B))
        rs = self.rantai_melingkar(nama, B[2:], bk[2:], n_rantai, segmen, induk='UpperChest')
        f = self.bobot_rantai(rs, self.bobot_badan, 0.05)
        a0 = self.n
        self.selubung(B, bk, 360 - bk, np.append(hexa(warna)[:3], alfa), KAIN, lambda p: self.bobot_badan(p) if p[2] > p0[0] else f(p), 44, 24, 0.006, tepi and hexa(tepi), lebar_tepi, 'lrb', lipat, 8, 0.0, dalam and hexa(dalam))
        if robek:
            V = np.concatenate(self.V)
            s = V[a0:]
            az = np.arctan2(s[:, 0], s[:, 1])
            m = halus(p0[0] + (z1 - p0[0]) * 0.55, z1, s[:, 2])
            s[:, 2] += m * (0.05 + 0.055 * np.sin(az * 11) + 0.04 * np.sin(az * 23 + 1)) * 1.0
            V[a0:] = s
            self.V = [V]

    def syal(self, warna, ekor=0.26, tebal=0.024, sisi=1, tepi=None, nama='Syal', dua=True):
        z = self.zt(1.172)
        th = np.linspace(0, 2 * math.pi, 17)
        P = [(0.070 * math.sin(a), 0.008 - 0.066 * math.cos(a), z + 0.006 * math.cos(a * 2 + 0.6) + 0.010 * math.cos(a)) for a in th]
        self.tabung(P, (tebal * 0.72, tebal), hexa(warna), KAIN, self.bobot_badan, 10, (0, 0, 1), tumpul=(False, False))
        if ekor:
            for i, (x, y, l) in enumerate(((0.030 * sisi, 0.074, 1.0), (0.058 * sisi, 0.062, 0.78))[:2 if dua else 1]):
                T = [(x, y, z - 0.004), (x * 1.15, y + 0.030, z - ekor * l * 0.34), (x * 1.3, y + 0.040, z - ekor * l * 0.68), (x * 1.4, y + 0.044, z - ekor * l)]
                r = self.rantai(f'{nama}{i}', T, 'UpperChest')
                c = hexa(warna)
                self.tabung(T, [(0.020, 0.008), (0.027, 0.007), (0.031, 0.006), (0.034, 0.004)], [c, c, c, hexa(tepi) if tepi else c * [.9, .9, .9, 1]], KAIN, self.bobot_rantai([r], self.bobot_badan, 0.03), 8, (0, -1, 0), 12)

    def ratakan_rambut(self, a0):
        """Rambut di dalam topi atau tudung dirapatkan ke kepala supaya tidak menembus."""
        z0, o = self.batas_topi
        V = np.concatenate(self.V)
        S = V[a0:]
        zn = np.clip((S[:, 2] - self.z_dagu) / self.H, 0, 0.985)
        F, Sp, B = np.moveaxis(pchip(self.KEPALA[:, 0], self.KEPALA[:, 1:], zn) * self.H, -1, 0)
        rx, ry, cy = Sp + o, (F + B) / 2 + o, 0.004 + (B - F) / 2
        d = np.sqrt((S[:, 0] / rx) ** 2 + ((S[:, 1] - cy) / ry) ** 2)
        k = np.where(d > 1, 1 / np.maximum(d, 1e-6), 1)
        k = 1 + (k - 1) * halus(z0 - 0.07, z0, (S[:, 2] - self.z_dagu) / self.H)
        S[:, 0] *= k
        S[:, 1] = cy + (S[:, 1] - cy) * k
        S[:, 2] = np.minimum(S[:, 2], self.z_dagu + self.H + o * 0.6)
        V[a0:] = S
        self.V = [V]

    # -- benda di tangan, dipegang tangan kanan (-X) ------------------------------------------
    def titik_tangan(self, sisi='Right'):
        s = 1 if sisi == 'Left' else -1
        return np.array([(self.x_tangan + 0.058) * s, -0.002, self.z_bahu - 0.020])


def hash_tetap(s):
    h = 2166136261
    for c in s.encode():
        h = ((h ^ c) * 16777619) & 0xffffffff
    return h


def rakit(nama):
    import rambut
    import busana
    d = TOKOH[nama]
    t = Tokoh(nama, d)
    (busana.BUSANA.get(nama) or busana.BUSANA[d['busana']])(t)
    t.buat_kepala()
    g = d['rambut']['gaya']
    if g:
        a = t.n
        rambut.GAYA[g](t)
        if t.batas_topi:
            t.ratakan_rambut(a)
    return t


if __name__ == '__main__':
    import time
    import bpy
    import susun
    a = sys.argv[sys.argv.index('--') + 1:]
    dw, df, dp = a[:3]
    for nama in a[3:] or list(TOKOH):
        t0 = time.time()
        susun.kosongkan()
        t = rakit(nama)
        ob = susun.buat_mesh(t, nama)
        ar = susun.buat_tulang(t, ob)
        os.makedirs(df, exist_ok=True)
        susun.ekspor(f'{df}/{nama}.fbx', [ar, ob])
        tg = t.z_dagu + t.H
        print(f'TOKOH {nama}: titik {len(ob.data.vertices)} segitiga {sum(len(p.vertices) - 2 for p in ob.data.polygons)} tulang {len(t.tulang)} tinggi {tg:.2f} waktu {time.time() - t0:.1f}s')
        if dp != '-':
            os.makedirs(dp, exist_ok=True)
            w = f'{dw}/Wajah_{nama}.png'
            susun.pratinjau(f'{dp}/{nama}', ob, ar, wajah=w if os.path.exists(w) else None, tinggi=tg + 0.03, dekat_z=t.z_dagu + t.H * 0.42)
            print('PRATINJAU', time.time() - t0)
