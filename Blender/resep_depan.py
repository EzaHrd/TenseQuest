"""Future World: keramik putih, kaca, taman menggantung, dan cahaya biru kehijauan."""
import math
import numpy as np
from bagian import *
from benda import campur, hexa, satuan
from resep_kini import gugus_kristal, kubah_kaca

P = PALET['depan']
SEMUA = {}
PU, AB, GL, CY = '#f2f6fa', '#c9d4e0', '#33415a', '#5fe6ff'


def R(nama):
    def d(f):
        SEMUA[nama] = f
        return f
    return d


def pil(w, d, r, n=6):
    """Persegi bersudut bundar (x, y)."""
    T = []
    for cx, cy, a0 in ((w / 2 - r, d / 2 - r, 0), (-w / 2 + r, d / 2 - r, 90), (-w / 2 + r, -d / 2 + r, 180), (w / 2 - r, -d / 2 + r, 270)):
        for i in range(n + 1):
            a = math.radians(a0 + 90 * i / n)
            T.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    return T


def cangkang(b, w, d, r, lapis, bahan='Halus', warna=PU, tutup=True, n=6):
    """Badan bersudut bundar; lapis = [(z, skala), ...]."""
    n = n if b.rinci else 3
    T = np.array(pil(w, d, r, n))
    m = len(T)
    e = np.roll(T, -1, 0) - np.roll(T, 1, 0)
    N0 = satuan(np.stack([e[:, 1], -e[:, 0]], 1))
    V, N, F, U = [], [], [], []
    kel = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(np.vstack([T, T[:1]]), axis=0), axis=1))])
    for i in range(len(lapis) - 1):
        (z0, s0), (z1, s1) = lapis[i], lapis[i + 1]
        miring = (s0 - s1) * min(w, d) / 2 / max(1e-3, abs(z1 - z0))
        k = len(V)
        for z, s in ((z0, s0), (z1, s1)):
            for j in range(m + 1):
                q = T[j % m]
                V.append((q[0] * s, q[1] * s, z))
                N.append((N0[j % m][0], N0[j % m][1], miring))
                U.append((kel[j], z))
        F += [(k + j, k + j + 1, k + m + 1 + j + 1, k + m + 1 + j) for j in range(m)]
    b.tambah(bahan, V, N, F, b.ragam(warna, 0.015), U)
    if tutup:
        for z, s, a in ((lapis[-1][0], lapis[-1][1], 1),):
            V = [(q[0] * s, q[1] * s, z) for q in T]
            b.tambah(bahan, V, [(0, 0, a)] * m, [tuple(range(m))], warna, T)


def garis_pil(b, w, d, r, z, t=0.06, warna=CY, lebih=0.02):
    """Garis cahaya mengelilingi badan."""
    cangkang(b, w + lebih * 2, d + lebih * 2, r + lebih, [(z - t / 2, 1), (z + t / 2, 1)], 'Pijar', warna, tutup=False)


def pintu_geser(b, x, z, w=1.2, h=2.1):
    with b.di((x, 0, z)):
        L = [(q[0], q[1]) for q in ((-w / 2 - 0.18, 0), (w / 2 + 0.18, 0), (w / 2 + 0.18, h - 0.2), (w / 2 - 0.12, h + 0.18), (-w / 2 + 0.12, h + 0.18), (-w / 2 - 0.18, h - 0.2))]
        D = [(-w / 2, 0), (w / 2, 0), (w / 2, h - 0.25), (w / 2 - 0.25, h), (-w / 2 + 0.25, h), (-w / 2, h - 0.25)]
        b.lempeng(L, 0.22, 'Halus', AB, (0, -0.16, 0), lubang=D, bevel=0.03)
        b.lempeng(D, 0.06, 'Halus', GL, (0, -0.04, 0))
        for s in (-1, 1):
            b.kotak((s * w * 0.25, -0.05, h * 0.52), (w * 0.4, 0.03, h * 0.5), 'Jendela', '#1f4a68', bevel=0.01)
        b.kotak((0, -0.06, h * 0.5), (0.025, 0.03, h * 0.96), 'Pijar', CY, bevel=0)
        b.kotak((0, -0.18, h + 0.24), (w * 0.8, 0.05, 0.05), 'Pijar', CY, bevel=0)


@R('Bangunan/Future_Rumah')
def _(b):
    """Rumah kapsul dua tingkat dengan kebun atap."""
    w, d = 5.2, 4.8
    cangkang(b, w + 0.3, d + 0.3, 1.5, [(-0.2, 1), (0.22, 1), (0.3, 0.97)], 'Batu', AB)
    cangkang(b, w, d, 1.4, [(0.3, 0.95), (0.55, 1.0), (2.5, 1.0), (2.75, 0.97)])
    garis_pil(b, w, d, 1.4, 0.62)
    # jendela pita
    cangkang(b, w * 1.004, d * 1.004, 1.4, [(1.25, 1), (2.2, 1)], 'Jendela', '#234f6e', tutup=False)
    if b.rinci:
        for x in np.linspace(-1.2, 1.2, 4):
            for s in (-1, 1):
                b.kotak((x, s * d * 0.503, 1.72), (0.07, 0.05, 0.98), 'Halus', AB, bevel=0.01)
        for y in np.linspace(-1, 1, 3):
            for s in (-1, 1):
                b.kotak((s * w * 0.503, y, 1.72), (0.05, 0.07, 0.98), 'Halus', AB, bevel=0.01)
    cangkang(b, w + 0.5, d + 0.5, 1.6, [(2.75, 0.96), (2.86, 1.0), (3.05, 1.0), (3.12, 0.98)])
    garis_pil(b, w + 0.5, d + 0.5, 1.6, 2.95, 0.05)
    with b.di((0.7, 0.45, 3.1)):
        cangkang(b, 3.0, 2.9, 1.2, [(0, 1.0), (1.2, 1.0), (1.45, 0.94)])
        cangkang(b, 3.012, 2.912, 1.2, [(0.35, 1), (1.0, 1)], 'Jendela', '#234f6e', tutup=False)
        cangkang(b, 3.3, 3.2, 1.3, [(1.42, 0.97), (1.5, 1), (1.62, 1), (1.68, 0.97)])
        b.kotak((0, 0, 1.75), (1.7, 1.3, 0.08), 'Panel', '#2a5fae', (0, 0, 0), 0.01)
        b.tabung([(1.0, 0.8, 1.6), (1.0, 0.8, 2.6)], [0.03, 0.015], 'Logam', AB, 6)
        b.bola((1.0, 0.8, 2.62), 0.06, 'Pijar', CY, 8, 6)
    for x, y, s in ((-1.9, -1.4, 0.45), (-2.0, 0.2, 0.55), (-1.7, 1.5, 0.45), (0.3, -1.75, 0.38)):
        semak(b, x, y, 3.05, s, P, 26)
    with b.di((0, -d / 2 - 0.02, 0)):
        pintu_geser(b, 0, 0.26)
        b.kotak((0, -0.5, 0.1), (2.2, 1.0, 0.26), 'Halus', AB, bevel=0.04)
        b.kotak((0, -1.01, 0.15), (1.8, 0.03, 0.05), 'Pijar', CY, bevel=0)
        cangkang(b, 0.01, 0.01, 0.001, [(0, 1), (0.001, 1)]) if False else None
        b.kotak((0, -0.45, 2.66), (2.3, 1.1, 0.1), 'Halus', PU, bevel=0.04)
    b.lampu(0, -d / 2 - 1.0, 2.2)


@R('Bangunan/Future_Kios')
def _(b):
    with b.di((0, 0.2, 0)):
        cangkang(b, 3.3, 1.6, 0.5, [(-0.1, 0.9), (0.12, 0.92), (0.2, 1.0), (0.95, 1.0)])
        cangkang(b, 3.5, 1.8, 0.55, [(0.93, 0.98), (0.98, 1.0), (1.05, 1.0), (1.09, 0.98)], 'Halus', AB)
        garis_pil(b, 3.3, 1.6, 0.5, 0.26, 0.05)
    b.kotak((0, -0.62, 0.62), (2.2, 0.03, 0.4), 'Panel', '#2a5fae', bevel=0.01)
    for s in (-1, 1):
        b.tabung([(s * 1.5, 0.8, 0.9), (s * 1.62, 0.75, 1.8), (s * 1.4, 0.3, 2.6), (s * 0.9, -0.1, 2.85)], [0.08, 0.07, 0.06, 0.05], 'Halus', AB, 8, 11)
    with b.di((0, -0.05, 2.75), (-6, 0, 0)):
        cangkang(b, 3.7, 2.4, 0.9, [(0, 0.95), (0.07, 1.0), (0.17, 1.0), (0.25, 0.95)])
        garis_pil(b, 3.7, 2.4, 0.9, 0.12, 0.05)
    for i, c in enumerate(('#ff9a6a', '#8fe08a', '#6fd0ff', '#ffd46a')):
        b.bubut((-1.05 + i * 0.5, -0.05, 1.08), [(0, 0), (0.11, 0), (0.13, 0.06), (0.1, 0.34), (0.05, 0.4), (0.05, 0.46), (0, 0.46)], 'Kristal', c, 12)
    with b.di((1.0, 0.1, 1.08), (0, 0, -14)):
        b.kotak((0, 0, 0.04), (0.6, 0.35, 0.07), 'Halus', GL, bevel=0.02)
        b.kotak((0, 0.08, 0.34), (0.66, 0.04, 0.44), 'Pijar', '#58c8f0', (-10, 0, 0), 0.015)
    b.lampu(0, -1.2, 2.2)


@R('Bangunan/Future_RumahKaca')
def _(b):
    b.bubut((0, 0, 0), [(0, -0.2), (2.7, -0.2), (2.7, 0.2), (2.55, 0.32), (2.5, 0.72), (2.6, 0.8), (2.6, 0.92), (2.3, 0.92), (0, 0.75)], 'Halus', PU, 28)
    b.bubut((0, 0, 0.44), [(2.535, 0), (2.525, 0.07)], 'Pijar', CY, 28)
    kubah_kaca(b, 2.42, 2.9, 0.88, AB, 12, 5)
    b.bubut((0, 0, 3.7), [(0.42, 0), (0.42, 0.08), (0.2, 0.2), (0, 0.24)], 'Halus', PU, 14)
    b.bola((0, 0, 3.98), 0.08, 'Pijar', CY, 8, 6)
    with b.di((0, -2.42, 0)):
        pintu_geser(b, 0, 0.3, 1.0, 1.75)
        b.kotak((0, -0.45, 0.1), (1.8, 0.8, 0.3), 'Halus', AB, bevel=0.04)
    b.tabung([(0, 0.3, 0.7), (0.1, 0.3, 1.6), (0, 0.3, 2.3)], [0.13, 0.09, 0.05], 'Kulit', '#7a6a5a', 8, 7)
    b.tajuk([(0, 0.3, 2.55, 1.05, 1.05, 0.7)], 74, 0.85, P['daun'], P['daun2'], goyang=lambda q: 0.004)
    b.bola((0, 0.3, 2.5), (0.7, 0.7, 0.45), 'Halus', campur(P['daun'], '#000000', 0.4), 10, 7)
    for i in range(6):
        a = math.radians(20 + 60 * i)
        semak(b, math.cos(a) * 1.55, math.sin(a) * 1.55, 0.72, 0.42, P, 18, warna2=('#83e3b9', '#d2f0a0', '#ff9ad0')[i % 3])
    b.lampu(0, -3.0, 2.0)


@R('Bangunan/Future_Stasiun')
def _(b):
    """Stasiun kereta melayang: peron dan atap sayap melengkung."""
    with b.di((0, 0, 0)):
        cangkang(b, 10.6, 4.5, 0.8, [(-0.2, 0.98), (0.3, 1.0), (0.42, 1.0), (0.48, 0.985)], 'Halus', AB)
        garis_pil(b, 10.6, 4.5, 0.8, 0.3, 0.06)
        b.kotak((0, -1.75, 0.485), (9.4, 0.12, 0.02), 'Pijar', '#ffd46a', bevel=0)
    n = 13 if b.rinci else 6
    for lap, (dz, tb, bahan, w) in enumerate(((0, 0, 'Halus', PU), (-0.14, 0, 'Halus', AB))):
        V, N, F, U = [], [], [], []
        m = 9
        for i in range(n + 1):
            x = -5.3 + 10.6 * i / n
            f = 1 - 0.18 * (x / 5.3) ** 2
            for j in range(m + 1):
                t = j / m
                y = 2.0 - 4.2 * t * f
                z = 3.3 + 1.25 * math.sin(math.pi * (0.16 + 0.62 * t)) - 0.35 * (x / 5.3) ** 2 + dz
                V.append((x, y, z)); U.append((x, t * 5))
        V = np.array(V).reshape(n + 1, m + 1, 3)
        nn = satuan(np.cross(np.gradient(V, axis=0), np.gradient(V, axis=1)))
        nn = np.where(nn[..., 2:] < 0, -nn, nn) * (1 if lap == 0 else -1)
        F = [(i * (m + 1) + j, i * (m + 1) + j + 1, (i + 1) * (m + 1) + j + 1, (i + 1) * (m + 1) + j) for i in range(n) for j in range(m)]
        b.tambah(bahan, V.reshape(-1, 3), nn.reshape(-1, 3), F, w, U)
        if lap == 0:
            for j in (0, m):
                b.tabung(V[:, j] + (0, 0, -0.07), 0.085, 'Halus', PU, 6, n + 1)
            for i in (0, n):
                b.tabung(V[i, :] + (0, 0, -0.07), 0.085, 'Halus', PU, 6, m + 1)
            b.tabung(V[:, m] + (0, -0.02, -0.16), 0.03, 'Pijar', CY, 5, n + 1)
    for x in (-3.7, 0, 3.7):
        b.tabung([(x, 1.5, 0.45), (x, 1.62, 1.7), (x, 1.3, 2.9), (x, 0.4, 4.1)], [0.2, 0.13, 0.11, 0.08], 'Halus', AB, 10, 11)
        b.tabung([(x, 1.55, 2.0), (x, 0.7, 2.9), (x, -0.5, 4.15)], [0.09, 0.07, 0.05], 'Halus', AB, 8, 8)
    b.kotak((0, 0.9, 2.95), (3.0, 0.14, 0.75), 'Halus', GL, bevel=0.05)
    b.kotak((0, 0.82, 2.95), (2.75, 0.02, 0.55), 'Panel', '#2a5fae', bevel=0)
    for i in range(3):
        b.kotak((-0.4, 0.805, 3.1 - i * 0.15), (1.6 - 0.3 * i, 0.01, 0.05), 'Pijar', CY, bevel=0)
    jam(b, 1.05, 0.79, 2.95, 0.22, dict(P, besi=GL))
    for x in (-2.0, 2.0):
        with b.di((x, 0.9, 0.48)):
            b.kotak((0, 0, 0.42), (1.9, 0.55, 0.1), 'Halus', PU, bevel=0.04)
            b.kotak((0, 0.26, 0.75), (1.9, 0.08, 0.5), 'Halus', PU, (-10, 0, 0), 0.03)
            for s in (-1, 1):
                b.kotak((s * 0.7, 0, 0.2), (0.12, 0.42, 0.4), 'Halus', GL, bevel=0.03)
    b.lampu(0, -1.6, 2.9)


@R('Bangunan/Future_Pembangkit')
def _(b):
    """Pembangkit energi: inti kristal di antara dua turbin."""
    cangkang(b, 7.6, 5.6, 1.0, [(-0.2, 1), (0.35, 1), (0.45, 0.98)], 'Batu', AB)
    with b.di((0, 0.9, 0.4)):
        cangkang(b, 6.4, 3.2, 0.7, [(0, 0.98), (0.2, 1), (2.4, 1), (2.65, 0.95)])
        garis_pil(b, 6.4, 3.2, 0.7, 0.4, 0.06)
        with b.di((0, -1.62, 0)):
            pintu_geser(b, 0, 0, 1.4, 1.95)
            for s in (-1, 1):
                b.kotak((s * 2.0, -0.02, 1.3), (1.3, 0.08, 0.8), 'Panel', '#2a5fae', bevel=0.02)
                for k in range(4):
                    b.kotak((s * 2.0, -0.04, 0.55 + k * 0.11), (1.3, 0.08, 0.05), 'Halus', GL, bevel=0.01)
    for s in (-1, 1):
        with b.di((s * 2.0, 0.9, 3.0)):
            b.bubut((0, 0, 0), [(1.15, 0), (1.1, 0.2), (0.78, 1.5), (0.72, 2.2), (0.85, 3.3), (0.78, 3.36), (0.66, 3.2), (0.6, 2.6), (0, 2.6)], 'Halus', PU, 24)
            for q, rr in ((0.35, 1.075), (2.2, 0.735), (3.2, 0.86)):
                b.cincin((0, 0, q), rr, 0.035, 'Pijar', CY, n=26, m=5)
            b.tanda('Asap', (0, 0, 3.5))
    with b.di((0, 0.9, 3.0)):
        b.bubut((0, 0, 0), [(0.62, 0), (0.55, 0.3), (0.4, 0.45), (0, 0.45)], 'Halus', AB, 16)
        b.kristal((0, 0, 0.6), 0.36, 1.7, (0, 0, 0), CY, n=6)
        for rr, z, lj in ((0.6, 1.1, 50), (0.72, 1.45, -38), (0.6, 1.8, 50)):
            with b.bagian('Cincin', (0, 0, z), 'z', lj):
                b.cincin((0, 0, 0), rr, 0.04, 'Logam', '#d8e2ec', n=26, m=6)
                for k in range(3):
                    a = 2 * math.pi * k / 3
                    b.bola((math.cos(a) * rr, math.sin(a) * rr, 0), 0.08, 'Pijar', CY, 8, 6)
    for s in (-1, 1):
        b.tabung([(s * 3.4, -1.6, 0.2), (s * 3.4, -1.6, 1.5), (s * 3.3, -0.2, 1.9), (s * 3.1, 0.3, 1.9)], 0.16, 'Logam', '#8fa2b8', 10, 12)
        b.tabung([(s * 3.0, -1.7, 0.2), (s * 3.0, -1.7, 1.0), (s * 3.0, -0.4, 1.2)], 0.11, 'Logam', '#b8763f', 9, 10)
        b.bubut((s * 3.4, -1.6, 0.9), [(0.2, 0), (0.24, 0.03), (0.24, 0.1), (0.2, 0.13)], 'Pijar', CY, 12)
    b.lampu(0, -1.6, 2.6)


def gedung(b, w, h, putar, benih):
    """Menara tinggi dengan balkon taman."""
    d = w * 0.94
    cangkang(b, w + 0.5, d + 0.5, 1.2, [(-0.2, 1), (0.5, 1), (0.62, 0.97)], 'Batu', AB)
    n = int(h / (1.75 if b.rinci else 3.5))
    lt = (h - 1.4) / n
    for i in range(n):
        z = 0.6 + i * lt
        s = 1 - 0.2 * (i / n) ** 2
        with b.di((0, 0, z), (0, 0, putar * i)):
            cangkang(b, w * s * 0.93, d * s * 0.93, 1.05 * s, [(0, 1), (lt, 1)], 'Panel', '#25506f', tutup=False)
            cangkang(b, w * s, d * s, 1.15 * s, [(lt - 0.42, 0.95), (lt - 0.34, 1), (lt - 0.08, 1), (lt, 0.96)])
            if b.rinci:
                for sx, sy, L in ((0, -1, w), (0, 1, w), (-1, 0, d), (1, 0, d)):
                    for k in range(4):
                        q = (k - 1.5) / 3 * (L * s * 0.93 - 1.7 * s)
                        b.kotak((sx * w * s * 0.468 + (q if sy else 0), sy * d * s * 0.468 + (q if sx else 0), (lt - 0.4) / 2), (0.1, 0.1, lt - 0.36), 'Halus', AB, bevel=0.015)
                    for k in range(3):  # tirai cahaya: sebagian jendela menyala
                        if b.acak.random() < 0.3:
                            q = (k - 1) / 3 * (L * s * 0.93 - 1.7 * s)
                            u = (L * s * 0.93 - 1.7 * s) / 3 - 0.16
                            b.kotak((sx * w * s * 0.466 + (q if sy else 0), sy * d * s * 0.466 + (q if sx else 0), (lt - 0.4) / 2), (u if sy else 0.02, u if sx else 0.02, (lt - 0.4) * 0.8), 'Jendela', '#ffd98a', bevel=0)
            else:
                for sx, sy in ((0, -1), (0, 1), (-1, 0), (1, 0)):
                    if b.acak.random() < 0.45:
                        b.kotak((sx * w * s * 0.468, sy * d * s * 0.468, (lt - 0.4) / 2), (w * s * 0.2 if sy else 0.03, d * s * 0.2 if sx else 0.03, (lt - 0.4) * 0.7), 'Jendela', '#ffd98a', bevel=0)
            if i % 2 == benih % 2:
                garis_pil(b, w * s, d * s, 1.15 * s, lt - 0.2, 0.05)
            elif i < n - 1:
                for k in range(3 if b.rinci else 1):
                    a = math.radians(-90 + (k - 1) * 58 + 40 * i)
                    semak(b, math.cos(a) * w * s * 0.42, math.sin(a) * w * s * 0.4, lt - 0.04, 0.4, P, 14)
    z = 0.6 + n * lt
    s = 0.8
    with b.di((0, 0, z), (0, 0, putar * n)):
        cangkang(b, w * s * 0.9, d * s * 0.9, 0.9, [(0, 1), (0.3, 1), (0.42, 0.95)])
        b.bubut((0, 0, 0.4), [(0.7, 0), (0.6, 0.25), (0.18, 0.4), (0.09, 1.2), (0.03, 2.4), (0, 2.4)], 'Halus', AB, 14)
        b.bola((0, 0, 2.8), 0.1, 'Pijar', '#ff7a7a', 8, 6)
        for k in range(3):
            a = 2.1 * k
            semak(b, math.cos(a) * w * 0.27, math.sin(a) * w * 0.27, 0.35, 0.5, P, 18)
    with b.di((0, -d / 2 - 0.02, 0)):
        pintu_geser(b, 0, 0.1, 1.4, 2.0)
    b.lampu(0, -d / 2 - 0.9, 2.2)


@R('Bangunan/Future_Gedung')
def _(b):
    gedung(b, 4.5, 16.5, 5, 0)


@R('Bangunan/Future_Gedung2')
def _(b):
    gedung(b, 4.1, 11.6, 0, 1)


@R('Bangunan/Future_MenaraSurya')
def _(b):
    b.bubut((0, 0, 0), [(2.4, -0.2), (2.4, 0.4), (2.2, 0.6), (1.5, 0.9), (0.95, 2.2), (0.62, 5.2), (0.62, 8.2), (0.85, 9.4), (1.6, 10.2), (1.7, 10.35), (1.7, 10.55), (0, 10.6)], 'Halus', PU, 28)
    for z, rr in ((0.5, 2.31), (2.2, 0.97), (5.2, 0.64), (8.2, 0.64), (10.45, 1.72)):
        b.cincin((0, 0, z), rr, 0.05, 'Pijar', CY, n=30, m=6)
    with b.bagian('Bunga', (0, 0, 10.7), 'z', 5):
        for i in range(8):
            with b.di((0, 0, 0), (0, 0, 45 * i)):
                with b.di((0, -0.55, 0.25), (52, 0, 0)):
                    L = [(-0.28, 0), (0.28, 0), (0.66, 1.3), (0.4, 2.2), (0, 2.45), (-0.4, 2.2), (-0.66, 1.3)]
                    b.lempeng(L, 0.08, 'Halus', PU, bevel=0.02)
                    b.lempeng([(q[0] * 0.86, 0.12 + q[1] * 0.92) for q in L], 0.02, 'Panel', '#2a5fae', (0, -0.02, 0))
        b.bola((0, 0, 0.55), 0.55, 'Pijar', '#ffe08a', 18, 11)
    with b.di((0, -2.05, 0)):
        pintu_geser(b, 0, 0.1, 1.2, 1.9)
    for i in range(5):
        a = math.radians(-20 + 55 * i)
        semak(b, math.cos(a) * 2.1, math.sin(a) * 2.1, 0.45, 0.4, P, 18)
    b.lampu(0, -2.0, 11.3)


@R('Prop/Future_Pohon')
def _(b):
    b.bubut((0, 0, 0), [(0, -0.1), (0.95, -0.1), (1.1, 0.15), (1.12, 0.5), (1.02, 0.55), (0.95, 0.42), (0, 0.42)], 'Halus', PU, 22)
    b.cincin((0, 0, 0.3), 1.12, 0.03, 'Pijar', CY, n=30, m=5)
    with b.di((0, 0, 0.45)):
        pohon(b, P, 4.1, 1.4, batang='#8a8f9a', warna='#1f8f86', warna2='#8ff0c0', banyak=320, daun=0.72, tebal=0.17)


@R('Prop/Future_Semak')
def _(b):
    cangkang(b, 1.8, 0.9, 0.3, [(-0.1, 0.94), (0.1, 1), (0.38, 1), (0.42, 0.97)])
    garis_pil(b, 1.8, 0.9, 0.3, 0.16, 0.05)
    for x, r in ((-0.45, 0.42), (0.42, 0.46), (0, 0.4)):
        semak(b, x, 0, 0.34, r, P, 22)


@R('Prop/Future_Mesin')
def _(b):
    with b.di((-0.15, 0, 0)):
        cangkang(b, 1.0, 0.75, 0.2, [(-0.05, 0.94), (0.1, 1), (1.45, 1), (1.6, 0.9)])
        b.kotak((0, -0.38, 1.12), (0.74, 0.03, 0.44), 'Pijar', '#4fc0ea', bevel=0.02)
        b.kotak((0, -0.5, 0.78), (0.8, 0.3, 0.06), 'Halus', GL, (18, 0, 0), 0.02)
        for i in range(8):
            b.kotak((-0.28 + (i % 4) * 0.19, -0.5 - (i // 4) * 0.1, 0.82 - (i // 4) * 0.03), (0.12, 0.06, 0.03), 'Pijar', (CY, '#ffd46a', '#8fe08a', CY)[i % 4], (18, 0, 0), 0.006)
    b.bubut((0.68, 0.05, 0), [(0.24, 0), (0.28, 0.06), (0.28, 0.9), (0.2, 1.02), (0, 1.05)], 'Logam', '#8fa2b8', 14)
    for z in (0.25, 0.7):
        b.cincin((0.68, 0.05, z), 0.285, 0.02, 'Pijar', CY, n=18, m=5)
    b.tabung([(0.68, 0.05, 1.02), (0.68, 0.05, 1.3), (0.3, 0.1, 1.45)], 0.04, 'Logam', '#b8763f', 7, 8)


@R('Prop/Future_Panel')
def _(b):
    b.bubut((0, 0.1, 0), [(0.34, -0.1), (0.34, 0.08), (0.12, 0.16), (0.08, 1.2)], 'Halus', AB, 12)
    with b.di((0, 0, 1.3), (32, 0, 0)):
        b.kotak((0, 0, 0), (2.6, 1.5, 0.09), 'Halus', PU, bevel=0.03)
        for i in range(4):
            for k in range(2):
                b.kotak((-0.93 + i * 0.62, -0.35 + k * 0.7, 0.05), (0.58, 0.66, 0.02), 'Panel', '#2a5fae', bevel=0.005)
    b.silinder((-0.2, 0.1, 1.2), 0.09, 0.09, 0.4, 'Logam', '#8fa2b8', 10, (0, 90, 0))


@R('Prop/Future_Hologram')
def _(b):
    b.bubut((0, 0, 0), [(0.52, -0.1), (0.52, 0.15), (0.4, 0.3), (0.36, 0.42), (0.28, 0.44), (0, 0.38)], 'Halus', PU, 20)
    b.cincin((0, 0, 0.22), 0.465, 0.025, 'Pijar', CY, n=24, m=5)
    b.bubut((0, 0, 0.4), [(0.2, 0), (0.48, 1.7)], 'Kaca', '#8feaff', 20)
    with b.bagian('Bola', (0, 0, 1.45), 'z', 34):
        b.kristal((0, 0, -0.45), 0.26, 0.9, (0, 0, 0), CY, n=6)
    for rr, sm, lj, rx in ((0.5, 'z', -40, 18), (0.4, 'z', 55, -24)):
        with b.bagian('Cincin', (0, 0, 1.45), sm, lj):
            b.cincin((0, 0, 0), rr, 0.018, 'Pijar', CY, (rx, 0, 0), 28, 5)
    b.lampu(0, -0.4, 1.4)


@R('Prop/Future_Pagar')
def _(b):
    for x in (-1.92, 0, 1.92):
        b.kotak((x, 0, 0.45), (0.13, 0.16, 1.1), 'Halus', PU, bevel=0.035)
        b.kotak((x, -0.085, 0.6), (0.04, 0.01, 0.5), 'Pijar', CY, bevel=0)
    for s in (-1, 1):
        b.kotak((s * 0.96, 0, 0.5), (1.7, 0.02, 0.62), 'Kaca', '#a8f0ff', bevel=0)
        b.kotak((s * 0.96, 0, 0.86), (1.8, 0.07, 0.07), 'Halus', AB, bevel=0.02)
        b.kotak((s * 0.96, 0, 0.17), (1.8, 0.07, 0.07), 'Halus', AB, bevel=0.02)


@R('Prop/Future_Kristal')
def _(b):
    gugus_kristal(b, dict(P, lumut='#4fae98'), '#48e0ff', '#eaffff')


@R('Prop/Future_Baterai')
def _(b):
    b.bubut((0, 0, 0), [(0.82, -0.1), (0.82, 0.35), (0.7, 0.55), (0.62, 0.6), (0, 0.6)], 'Halus', PU, 22)
    b.bubut((0, 0, 0.6), [(0.5, 0), (0.5, 1.9)], 'Kaca', '#a8f0ff', 18)
    b.bubut((0, 0, 0.62), [(0.3, 0), (0.36, 0.5), (0.26, 0.95), (0.36, 1.4), (0.3, 1.86)], 'Pijar', '#4fd8f0', 14)
    b.bubut((0, 0, 2.48), [(0.6, 0), (0.75, 0.08), (0.75, 0.3), (0.5, 0.42), (0.26, 0.46), (0.26, 0.62), (0, 0.64)], 'Halus', PU, 22)
    for i in range(4):
        a = math.radians(45 + 90 * i)
        b.balok((math.cos(a) * 0.64, math.sin(a) * 0.64, 0.5), (math.cos(a) * 0.64, math.sin(a) * 0.64, 2.6), 0.09, 'Logam', '#8fa2b8')
    for z in (0.3, 2.66):
        b.cincin((0, 0, z), 0.8 if z < 1 else 0.76, 0.03, 'Pijar', CY, n=26, m=5)
    b.lampu(0, -0.9, 1.5)


@R('Prop/Future_Lampu')
def _(b):
    b.bubut((0, 0, 0), [(0.26, -0.1), (0.26, 0.1), (0.12, 0.3), (0.07, 0.7), (0.055, 2.4)], 'Halus', PU, 12)
    b.tabung([(0, 0, 2.35), (0, 0, 3.1), (0.2, 0, 3.6), (0.62, 0, 3.72)], [0.055, 0.05, 0.045, 0.03], 'Halus', PU, 8, 11)
    with b.di((0.62, 0, 3.66)):
        b.bubut((0, 0, 0), [(0, -0.04), (0.2, -0.04), (0.24, 0.02), (0.14, 0.1), (0, 0.12)], 'Halus', PU, 14)
        b.bubut((0, 0, -0.07), [(0, 0), (0.18, 0), (0.18, 0.03)], 'Pijar', CY, 14)
    b.cincin((0, 0, 0.7), 0.075, 0.02, 'Pijar', CY, n=14, m=5)
    b.lampu(0.6, -0.1, 3.4)


@R('Prop/Future_Bangku')
def _(b):
    n = 9
    P0 = [(-0.98, 0.42), (-0.9, 0.5), (0.9, 0.5), (0.98, 0.42), (0.8, 0.02), (0.55, 0.02), (0.68, 0.34), (-0.68, 0.34), (-0.55, 0.02), (-0.8, 0.02)]
    b.lempeng(P0, 0.6, 'Halus', PU, (0, -0.3, 0), bevel=0.035)
    b.kotak((0, -0.302, 0.42), (1.5, 0.01, 0.04), 'Pijar', CY, bevel=0)
    b.kotak((0, 0, 0.515), (1.6, 0.46, 0.05), 'Kayu', '#b08a64', bevel=0.02)


@R('Prop/Future_Kontainer')
def _(b):
    def ktk(x, y, z, s, r, w):
        with b.di((x, y, z), (0, 0, r), s):
            b.kotak((0, 0, 0.5), (0.94, 0.94, 0.94), 'Halus', w, bevel=0.05)
            for sx in (-1, 1):
                for sy in (-1, 1):
                    b.kotak((sx * 0.45, sy * 0.45, 0.5), (0.16, 0.16, 1.0), 'Halus', GL, bevel=0.04)
            for nama, L in sisi(b, 0.94, 0.94):
                b.kotak((0, -0.005, 0.5), (0.5, 0.03, 0.5), 'Halus', AB, bevel=0.03)
                b.kotak((0, -0.025, 0.5), (0.3, 0.01, 0.05), 'Pijar', CY, bevel=0)
    ktk(-0.6, 0.05, 0, 1.0, 0, PU)
    ktk(0.68, -0.02, 0, 0.9, 14, '#f0a35a')
    ktk(-0.42, 0.05, 1.0, 0.72, 24, '#7fc4e8')


@R('Prop/Future_Trem')
def _(b):
    """Trem melayang."""
    w, d = 6.2, 2.1
    n = 11
    X = np.linspace(-1, 1, 15 if b.rinci else 7)
    m = 16 if b.rinci else 8
    V, N, U = [], [], []
    for x in X:
        s = (1 - abs(x) ** 3.4) ** 0.42 if abs(x) < 1 else 0.0
        s = max(s, 0.12)
        for j in range(m + 1):
            a = 2 * math.pi * j / m
            c, q = math.cos(a), math.sin(a)
            cy, cz = np.sign(c) * abs(c) ** 0.62, np.sign(q) * abs(q) ** 0.62
            V.append((x * w / 2, cy * d / 2 * (0.55 + 0.45 * s), 1.62 + cz * 1.12 * s))
            U.append((x * 3, a))
    V = np.array(V).reshape(len(X), m + 1, 3)
    nn = satuan(np.cross(np.gradient(V, axis=1), np.gradient(V, axis=0)))
    pus = np.array([0, 0, 1.62])
    nn = np.where(((V - pus) * (0.12, 1, 1) * nn).sum(-1, keepdims=True) < 0, -nn, nn)
    F = [(i * (m + 1) + j, i * (m + 1) + j + 1, (i + 1) * (m + 1) + j + 1, (i + 1) * (m + 1) + j) for i in range(len(X) - 1) for j in range(m)]
    b.tambah('Halus', V.reshape(-1, 3), nn.reshape(-1, 3), F, PU, U)
    for s in (-1, 1):
        b.kotak((0, s * 1.03, 1.95), (4.3, 0.06, 0.72), 'Jendela', '#234f6e', bevel=0.02)
        b.kotak((0, s * 1.055, 1.38), (4.9, 0.03, 0.06), 'Pijar', CY, bevel=0)
        for x in (-1.45, 0, 1.45):
            b.kotak((x, s * 1.05, 1.95), (0.09, 0.07, 0.76), 'Halus', AB, bevel=0.015)
        b.bubut((s * 2.86, 0, 1.75), [(0, 0), (0.3, 0.0), (0.2, 0.16), (0, 0.2)], 'Jendela', '#234f6e', 14, (0, 90 * s, 0))
        b.bola((s * 2.86, -0.45, 1.25), 0.1, 'Pijar', '#fff2c0', 8, 6)
        b.bola((s * 2.86, 0.45, 1.25), 0.1, 'Pijar', '#fff2c0', 8, 6)
    b.kotak((0, 0, 0.42), (4.6, 1.1, 0.16), 'Halus', GL, bevel=0.05)
    b.kotak((0, 0, 0.33), (4.2, 0.8, 0.05), 'Pijar', CY, bevel=0.01)
    b.kotak((0, 0, 2.78), (3.2, 0.9, 0.14), 'Halus', AB, bevel=0.05)
    b.lampu(0, -1.4, 1.8)


def latar(b, w, h, putar, bentuk):
    """Gedung kejauhan yang sangat ringan."""
    b.rinci = 0
    n = max(4, int(h / 4))
    for i in range(n):
        s = 1 - 0.25 * i / n
        with b.di((0, 0, h * i / n), (0, 0, putar * i)):
            cangkang(b, w * s * 0.93, w * s * 0.93, 1.0, [(0, 1), (h / n, 1)], 'Panel', '#25506f', tutup=False)
            for sx, sy in ((0, -1), (0, 1), (-1, 0), (1, 0)):
                if b.acak.random() < 0.35:
                    q, u, t = (b.acak.random() - 0.5) * w * s * 0.4, w * s * 0.22, h / n - 1.2
                    b.kotak((sx * w * s * 0.468 + (q if sy else 0), sy * w * s * 0.468 + (q if sx else 0), t / 2), (u if sy else 0.04, u if sx else 0.04, t * 0.8), 'Jendela', '#ffd98a', bevel=0)
            cangkang(b, w * s, w * s, 1.1, [(h / n - 0.9, 1), (h / n, 1)])
    b.bubut((0, 0, h), [(w * 0.3, 0), (0.2, 1.5), (0.05, 6), (0, 6)], 'Halus', AB, 8)


for _i, _a in enumerate(((7, 34, 6, 0), (8, 24, 0, 1), (6, 44, -5, 2))):
    SEMUA[f'Latar/Gedung{_i + 1}'] = lambda b, a=_a: latar(b, *a)
