"""Perlengkapan tokoh: topi, tudung, kacamata, janggut, zirah, dan benda di tangan.

Tulang berawalan Tegak_ (lengan terangkat) dan Gantung_ (lengan turun) dijaga tetap tegak di Unity.
"""
import math
import numpy as np
from rakit import *

EMAS, BAJA, KAYU = '#e0b04a', '#aab4c4', '#7a4c2c'
Z = np.array([0, 0, 1.0])


def kisi_kain(t, L, tebal, warna, kelas=KAIN, bobot='Hips', dalam=None, tepi=None, sisi='', pusat=None, tutup=False, sepanjang=None, alfa=0.0):
    """Kain dua sisi dari kisi titik [baris, kolom, 3]. sisi: tepi yang diberi warna lain (l r t b)."""
    L = np.asarray(L, float)
    r, c = L.shape[:2]
    du = (np.roll(L, -1, 1) - np.roll(L, 1, 1)) / 2 if tutup else np.gradient(L, axis=1)
    N = satuan(np.cross(du, np.gradient(L, axis=0)))
    p = L.reshape(-1, 3).mean(0) if pusat is None else np.asarray(pusat, float)
    s = ((L - p) * N).sum(-1)
    if np.median(s) < 0:
        N = -N
    w = np.asarray(warna if not isinstance(warna, str) else hexa(warna, alfa), float)
    C = np.repeat(np.repeat(w[None, None], r, 0), c, 1) if w.ndim == 1 else np.repeat(w[:, None], c, 1)
    if tepi is not None:
        e = hexa(tepi)
        if 't' in sisi: C[0] = e
        if 'b' in sisi: C[-1] = e
        if 'l' in sisi: C[:, 0] = e
        if 'r' in sisi: C[:, -1] = e
    D = C.copy()
    if dalam is not None:
        D[:] = hexa(dalam)
    else:
        D[..., :3] *= 0.70
    m = r * c
    F = t.kisi((r, c), tutup) + [tuple(i + m for i in f[::-1]) for f in t.kisi((r, c), tutup)]
    k = c if tutup else c - 1
    for i in (0, r - 1):
        F += [(i * c + j, i * c + (j + 1) % c, i * c + (j + 1) % c + m, i * c + j + m) for j in range(k)]
    if not tutup:
        for j in (0, c - 1):
            F += [(i * c + j, (i + 1) * c + j, (i + 1) * c + j + m, i * c + j + m) for i in range(r - 1)]
    sp = np.repeat(np.linspace(0, 1, r), c)
    return t.tambah(np.concatenate([L.reshape(-1, 3), (L - N * tebal).reshape(-1, 3)]), F, np.concatenate([C.reshape(-1, 4), D.reshape(-1, 4)]), kelas, bobot, None, np.concatenate([sp, sp]))


def putaran(t, pusat, profil, warna, kelas=KAIN, bobot='Hips', n=16, putar=None, pipih=1.0):
    """Benda putar: profil [(jari-jari, z)] mengelilingi sumbu Z lokal. warna boleh daftar per baris."""
    P = np.asarray(profil, float)
    th = np.linspace(0, 2 * math.pi, n, endpoint=False)
    V = np.stack([P[:, :1] * np.cos(th), P[:, :1] * np.sin(th) * pipih, np.repeat(P[:, 1:], n, 1)], -1).reshape(-1, 3)
    if putar is not None:
        V = V @ np.asarray(putar).T
    if isinstance(warna, (list, tuple)):
        C = np.repeat(np.array([hexa(w) if isinstance(w, str) else w for w in warna], float), n, 0)
    else:
        C = hexa(warna) if isinstance(warna, str) else warna
    m = len(P)
    F = t.kisi((m, n), True)
    for i, k in ((0, 0), (m - 1, 1)):
        if P[i, 0] > 1e-4:
            f = tuple(i * n + j for j in range(n))
            F.append(f if k else f[::-1])
    return t.tambah(V + np.asarray(pusat, float), F, C, kelas, bobot)


def gelang(t, pusat, r, tebal, warna, kelas=LOGAM, bobot='Head', normal=(0, 0, 1), n=20, m=8, lonjong=1.0):
    N = satuan(normal)
    a = satuan(np.cross(N, (1, 0, 0) if abs(N[0]) < 0.8 else (0, 1, 0)))
    b = np.cross(N, a)
    th = np.linspace(0, 2 * math.pi, n, endpoint=False)
    ph = np.linspace(0, 2 * math.pi, m, endpoint=False)
    e = np.cos(th)[:, None] * a + np.sin(th)[:, None] * b * lonjong
    V = (e * r)[:, None] + e[:, None] * (np.cos(ph) * tebal)[None, :, None] + N * (np.sin(ph) * tebal)[None, :, None]
    F = [(i * m + j, i * m + (j + 1) % m, ((i + 1) % n) * m + (j + 1) % m, ((i + 1) % n) * m + j) for i in range(n) for j in range(m)]
    return t.tambah(V.reshape(-1, 3) + np.asarray(pusat, float), F, hexa(warna) if isinstance(warna, str) else warna, kelas, bobot)


def cakram(t, pusat, r, tebal, warna, kelas=LOGAM, bobot='Hips', normal=(0, -1, 0), n=20):
    N = satuan(normal)
    z = np.array([0, 0, 1.0])
    v = np.cross(z, N)
    c = float(z @ N)
    if np.linalg.norm(v) < 1e-6:
        R = np.eye(3) * (1 if c > 0 else -1)
    else:
        K = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]])
        R = np.eye(3) + K + K @ K / (1 + c)
    return putaran(t, pusat, [(r * 0.93, -tebal), (r, -tebal * 0.6), (r, tebal * 0.6), (r * 0.93, tebal)], warna, kelas, bobot, n, R)


def tegak(t, sisi='Right', angkat=True, geser=(0, 0, 0)):
    """Tulang yang selalu tegak di tangan; mengembalikan (nama tulang, titik genggam)."""
    p = t.titik_tangan(sisi) + geser
    n = ('Tegak_' if angkat else 'Gantung_') + sisi[0]
    if n not in t.tulang:
        t.tulang[n] = (sisi + 'Hand', tuple(p), tuple(p + Z * 0.08))
    return n, p


# -- kepala ----------------------------------------------------------------------------
def cincin(t, zn, o):
    F, S, B = pchip(t.KEPALA[:, 0], t.KEPALA[:, 1:], zn) * t.H
    return [t.z_dagu + zn * t.H, S + o, (F + B) / 2 + o, 0.004 + (B - F) / 2]


def topi_jerami(t, warna='#e6bd62', pita='#8a4a2c', lebar=0.105, bunga=False, o=0.036):
    t.batas_topi = (0.76, 0.014)
    a, b, c = cincin(t, 0.76, o), cincin(t, 0.86, o + 0.002), cincin(t, 0.96, o + 0.010)
    H = t.H
    z = t.z_dagu
    B = [(z + 1.17 * H, 0.004, 0.004, 0.018), (z + 1.165 * H, 0.055, 0.056, 0.018), (z + 1.12 * H, 0.088, 0.090, 0.018), (c[0], c[1] + 0.016, c[2] + 0.014, c[3]), (b[0], b[1], b[2], b[3]),
         (a[0], a[1] + 0.004, a[2] + 0.004, a[3]), (a[0] - 0.006, a[1] + 0.032, a[2] + 0.030, a[3]), (a[0] - 0.020, a[1] + lebar, a[2] + lebar, a[3]), (a[0] - 0.030, a[1] + lebar + 0.010, a[2] + lebar + 0.010, a[3])]
    t.selubung(B, -180, 180, hexa(warna), KAIN, 'Head', 34, 26, 0.007, hexa(warna) * [.82, .78, .72, 1], 0.007, 'b', 0.018, 5, 0.6, penuh=True)
    t.selubung([(b[0] + 0.006, b[1] + 0.006, b[2] + 0.006, b[3]), (a[0] + 0.004, a[1] + 0.007, a[2] + 0.007, a[3])], -180, 180, hexa(pita), KAIN, 'Head', 30, 3, 0.004, penuh=True)
    for i, az in enumerate((52, 66, 40) if bunga else ()):
        q = math.radians(az)
        p = np.array([(b[1] + 0.012) * math.sin(q), b[3] - (b[2] + 0.012) * math.cos(q), a[0] + 0.016 + 0.010 * (i == 0)])
        w = ('#f07a8c', '#fff2e0', '#7aa8e8')[i]
        for k in range(5):
            s = 2 * math.pi * k / 5
            d = np.array([math.cos(q) * math.cos(s), math.sin(q) * math.cos(s), math.sin(s)]) * 0.012
            t.bola(p + d, 0.0088, hexa(w), KAIN, 'Head', 7, 5)
        t.bola(p + [0.004 * math.sin(q), -0.006 * math.cos(q), 0], 0.0072, hexa('#f2c23c'), KAIN, 'Head', 7, 5)


def topi_pet(t, warna='#1f3a5c', pita=EMAS, lidah='#141c28', lencana=EMAS, o=0.030, tinggi=0.30):
    t.batas_topi = (0.72, 0.012)
    a, b = cincin(t, 0.70, o), cincin(t, 0.86, o + 0.006)
    z, H = t.z_dagu, t.H
    zt = z + (0.86 + tinggi) * H
    B = [(zt, 0.004, 0.004, 0.02), (zt - 0.002, b[1] * 0.75, b[2] * 0.75, 0.014), (zt - 0.012, b[1] * 1.16, b[2] * 1.16, 0.010), (zt - 0.034, b[1] * 1.20, b[2] * 1.20, 0.008), (b[0], b[1], b[2], b[3]), (a[0] + 0.004, a[1], a[2], a[3])]
    t.selubung(B, -180, 180, hexa(warna), KAIN, 'Head', 32, 22, 0.006, penuh=True)
    t.selubung([(b[0] - 0.004, b[1] + 0.005, b[2] + 0.005, b[3]), (a[0] + 0.012, a[1] + 0.006, a[2] + 0.006, a[3])], -180, 180, hexa(warna) * [.66, .66, .7, 1], KAIN, 'Head', 32, 3, 0.004, penuh=True)
    t.selubung([(a[0] + 0.017, a[1] + 0.009, a[2] + 0.009, a[3]), (a[0] + 0.007, a[1] + 0.009, a[2] + 0.009, a[3])], -180, 180, hexa(pita), LOGAM, 'Head', 32, 3, 0.004, penuh=True)
    # Lidah topi
    az = np.radians(np.linspace(-62, 62, 17))
    L = []
    for k, (m, d) in enumerate(((0, 0), (0.026, 0.006), (0.050, 0.020), (0.056, 0.026))):
        e = m * np.cos(az * 1.35) ** 0.8
        L.append(np.stack([(a[1] + e * 0.7) * np.sin(az), a[3] - (a[2] + e) * np.cos(az), np.full(17, a[0] + 0.006) - d * np.cos(az * 1.3)], -1))
    kisi_kain(t, L, -0.005, lidah, LOGAM, 'Head', dalam=lidah)
    p = np.array([0, b[3] - b[2] - 0.010, (a[0] + b[0]) / 2 + 0.012])
    cakram(t, p, 0.019, 0.005, lencana, LOGAM, 'Head', (0, -1, 0.1))
    t.bola(p + [0, -0.004, 0], (0.009, 0.005, 0.009), hexa('#fff0c0'), LOGAM, 'Head', 8, 6)
    for s in (-1, 1):
        t.bola(p + [0.026 * s, 0.002, 0.004], (0.016, 0.004, 0.006), hexa(lencana), LOGAM, 'Head', 8, 5, rot(0, -18 * s, 0))


def topi_koki(t, o=0.032):
    t.batas_topi = (0.73, 0.014)
    a, b = cincin(t, 0.72, o), cincin(t, 0.95, o + 0.018)
    t.selubung([(b[0], b[1], b[2], b[3]), (a[0], a[1], a[2], a[3])], -180, 180, hexa('#fdf8ee'), KAIN, 'Head', 34, 6, 0.007, lipat=0.02, n_lipat=14, penuh=True)
    c = np.array([0, b[3] + 0.006, b[0] + 0.040])
    t.bola(c, (b[1] * 1.20, b[2] * 1.18, 0.062), hexa('#fffaf2'), KAIN, 'Head', 26, 14)
    for i in range(7):
        q = 2 * math.pi * i / 7 + 0.3
        t.bola(c + [b[1] * 0.80 * math.cos(q), b[2] * 0.80 * math.sin(q), 0.012 + 0.010 * (i % 2)], (0.060, 0.060, 0.054), hexa('#fffaf2'), KAIN, 'Head', 14, 9)
    t.bola(c + [0, 0, 0.040], (0.075, 0.075, 0.040), hexa('#fffdf8'), KAIN, 'Head', 16, 9)


def baret(t, warna='#1f7a78', o=0.028):
    t.batas_topi = (0.86, 0.014)
    a = cincin(t, 0.80, o)
    R = rot(10, 14, 0)
    c = np.array([0.012, a[3] + 0.006, a[0] + 0.026])
    a0 = t.n
    putaran(t, c, [(a[1] * 0.98, -0.022), (a[1] * 1.10, -0.016), (a[1] * 1.36, 0.006), (a[1] * 1.38, 0.022), (a[1] * 1.20, 0.050), (a[1] * 0.80, 0.074), (a[1] * 0.35, 0.082), (0.0, 0.084)], hexa(warna), KAIN, 'Head', 26, R)
    putaran(t, c, [(a[1] * 1.0, -0.034), (a[1] * 1.03, -0.032), (a[1] * 1.03, -0.016), (a[1] * 0.98, -0.014)], hexa(warna) * [.72, .72, .74, 1], KAIN, 'Head', 26, R)
    p = c + R @ np.array([0, 0, 0.082])
    t.tabung([p, p + [0.002, 0.004, 0.018]], 0.005, hexa(warna) * [.72, .72, .74, 1], KAIN, 'Head', 7)


def tudung(t, warna, tepi=None, dalam=None, lancip=0.05, buka=56, o=0.030, dahi=0.80, kaku=False):
    """Tudung kepala sampai bahu."""
    t.batas_topi = (dahi - 0.02, 0.017)
    zn = np.array([0.9999, 0.985, 0.95, 0.90, dahi + 0.03, dahi - 0.05, 0.62, 0.48, 0.34, 0.20, 0.08])
    bk = np.array([0, 0, 0, 0, 2, 0.72 * buka, 0.96 * buka, buka * 1.02, buka, 0.92 * buka, 0.76 * buka])
    n = 34
    L = []
    for z, b in zip(zn, bk):
        az = np.radians(np.linspace(b, 360 - b, n))
        P, _ = t.kepala(az, np.full(n, max(z, 0.42)), o + 0.004 * np.cos(az * 3))
        if z < 0.42:
            P[:, 2] -= (0.42 - z) * t.H
        k = np.exp(-((z - 0.80) / 0.20) ** 2) * np.clip(-np.cos(az), 0, 1) ** 2
        P[:, 1] += lancip * k
        P[:, 2] += lancip * 0.35 * k
        L.append(P)
    zl = t.z_leher
    for z, rx, ry, cy, b in ((zl + 0.030, 0.092, 0.088, 0.016, 26), (zl - 0.010, 0.120, 0.094, 0.012, 14), (zl - 0.045, 0.150 * t.p['lebar'], 0.106, 0.010, 8)):
        az = np.radians(np.linspace(b, 360 - b, n))
        g = 1 + 0.04 * np.cos(az * 7)
        L.append(np.stack([rx * np.sin(az) * g, cy - ry * np.cos(az) * g, np.full(n, z) - 0.018 * np.cos(az) ** 2], -1))
    za, zb = t.z_dagu + 0.16 * t.H, zl + 0.02

    def bobot(p):
        a = float(halus(zb, za, p[2]))
        w = {k: v * (1 - a) for k, v in t.bobot_badan(p).items()}
        w['Head'] = w.get('Head', 0) + a
        return w
    L = np.array(L)
    q = np.linspace(0, len(L) - 1, 26)
    L = pchip(np.arange(len(L)), L.reshape(len(L), -1), q).reshape(26, n, 3)
    kisi_kain(t, L, 0.008, warna, KAIN, bobot, dalam=dalam, tepi=tepi, sisi='lr', pusat=(0, 0.01, t.z_dagu + 0.3 * t.H))


def kacamata(t, warna='#3a2a22', r=0.118, bentuk=1.0, lensa=None):
    H, z = t.H, t.z_dagu
    y = t.kepala(math.radians(24), 0.43)[0][1] - 0.020
    for s in (-1, 1):
        c = np.array([0.172 * H * s, y + 0.004, z + 0.415 * H])
        N = np.array([0.20 * s, -1, 0.0])
        gelang(t, c, r * H, 0.0026, warna, LOGAM, 'Head', N, 24, 6, bentuk)
        q = t.kepala(math.radians(88 * s), 0.46, 0.010)[0]
        t.tabung([c + [r * H * s * 0.98, 0.004, 0.006], q], 0.0024, hexa(warna), LOGAM, 'Head', 6)
    t.tabung([(-0.060 * H, y - 0.002, z + 0.435 * H), (0, y - 0.006, z + 0.452 * H), (0.060 * H, y - 0.002, z + 0.435 * H)], 0.0024, hexa(warna), LOGAM, 'Head', 6, sampel=7)


def goggle(t, tali='#5a3520', logam='#c08a3c', kaca='#f0a03c', zn=0.80, o=0.034):
    a, b = cincin(t, zn + 0.045, o), cincin(t, zn - 0.045, o + 0.003)
    t.selubung([a, b], -180, 180, hexa(tali), KAIN, 'Head', 30, 4, 0.006, penuh=True)
    for s in (-1, 1):
        q = math.radians(26 * s)
        m = cincin(t, zn, o + 0.012)
        p = np.array([m[1] * math.sin(q), m[3] - m[2] * math.cos(q), m[0]])
        N = np.array([math.sin(q), -math.cos(q), 0.30])
        cakram(t, p, 0.034, 0.012, logam, LOGAM, 'Head', N, 18)
        cakram(t, p + satuan(N) * 0.009, 0.026, 0.006, kaca, NYALA if kaca == 'x' else LOGAM, 'Head', N, 18)
        gelang(t, p + satuan(N) * 0.012, 0.030, 0.004, logam, LOGAM, 'Head', N, 18, 6)
    m = cincin(t, zn, o + 0.018)
    t.tabung([(-0.014, m[3] - m[2], m[0]), (0.014, m[3] - m[2], m[0])], 0.005, hexa(logam), LOGAM, 'Head', 6)


def janggut(t, warna, terang=None, panjang=0.10, lebat=1.0, kumis=True, n=9, sebar=74, fisika=False, gelombang=0.0):
    """Janggut dari rahang; panjang meter di bawah dagu."""
    H = t.H
    b = 'Head'
    if fisika:
        q = t.kepala(0, 0.06, 0.02)[0]
        d = np.array([0, -0.012, 0])
        r = t.rantai('Janggut', [q + [0, 0, 0.0], q + d - Z * panjang * 0.36, q + d * 1.6 - Z * panjang * 0.70, q + d * 2 - Z * panjang], 'Head')
        b = t.bobot_rantai([r], lambda p: {'Head': 1.0}, 0.05)
    lama = t.d['rambut'].get('terang')
    t.d['rambut']['terang'] = terang or warna
    n += 4
    for l in range(3):
        for i, az in enumerate(np.linspace(-sebar, sebar, n - l)):
            x = abs(az) / sebar
            k = max(0.0, 1 - x ** 1.5)
            a = t.kepala(math.radians(az), 0.165 + 0.17 * x ** 2 - 0.045 * l, 0.001)[0]
            m = t.kepala(math.radians(az * 0.95), 0.070 + 0.10 * x ** 2 - 0.02 * l, (0.011 + 0.003 * l) * lebat)[0]
            e = t.kepala(math.radians(az * 0.84), 0.012 + 0.03 * x, (0.013 + 0.003 * l) * lebat)[0]
            pj = panjang * (0.10 + 0.90 * k) * (1 - 0.20 * l) * (1 + t.rng.uniform(-0.08, 0.08))
            u = np.array([e[0] * (0.92 - 0.62 * k * min(1, panjang / 0.16)), e[1] - 0.006 * k, t.z_dagu - pj])
            P = [a, m, e] + ([e * 0.45 + u * 0.55 + np.array([gelombang * math.sin(i * 2.1), -0.004 * k, 0])] if pj > 0.03 else []) + [u]
            t.helai(P, 0.036 * lebat * (1 + 0.2 * k), 0.0095 * lebat, warna, b, 15, (0.6, 1.0, 1.0, 0.75, 0.0), 'dunia', normal=(math.sin(math.radians(az)) * 1.1, -math.cos(math.radians(az)), 0.05))
    if kumis:
        kumis_(t, warna, 0.9)
    t.d['rambut']['terang'] = lama or t.d['rambut']['warna']


def kumis_(t, warna, besar=1.0, naik=0.0, tebal=0.011):
    H = t.H
    for s in (-1, 1):
        P = [t.kepala(math.radians(a * s), z, o)[0] for a, z, o in ((1, 0.262, 0.010), (11, 0.258, 0.015), (24, 0.226, 0.012), (36, 0.196 + naik, 0.012))]
        t.helai(P, 0.024 * besar, tebal, warna, 'Head', 11, (0.8, 1.0, 0.75, 0.0), 'dunia', normal=(0, -1, 0.15))


def mahkota(t, warna=EMAS, permata='#39d08a', n=7, tinggi=0.052, zn=0.80, o=0.036):
    a = cincin(t, zn, o)
    t.selubung([(a[0] + 0.010, a[1], a[2], a[3]), (a[0] - 0.010, a[1] + 0.002, a[2] + 0.002, a[3])], -180, 180, hexa(warna), LOGAM, 'Head', 34, 4, 0.006, penuh=True)
    for i in range(n):
        q = math.radians((i - (n - 1) / 2) * 24)
        h = tinggi * (1 - 0.13 * abs(i - (n - 1) / 2))
        p = np.array([a[1] * math.sin(q), a[3] - a[2] * math.cos(q), a[0] + 0.006])
        e = np.array([math.sin(q), -math.cos(q), 0])
        t.tabung([p, p + e * 0.008 + Z * h * 0.45, p + e * 0.012 + Z * h], [(0.013, 0.005), (0.0085, 0.004), (0.001, 0.001)], hexa(warna), LOGAM, 'Head', 6, e, 7)
        if i % 2 == ((n - 1) // 2) % 2:
            t.bola(p + e * 0.009 + Z * h * 0.22, (0.0075, 0.0075, 0.010), hexa(permata), NYALA, 'Head', 8, 6)


# -- badan --------------------------------------------------------------------------------
def permukaan(t, az, z, tebal=0.012):
    """Titik dan arah ke luar di permukaan badan (z ketinggian baku)."""
    q = t.torso(np.array([t.zt(z)]))[0]
    a = math.radians(az)
    return np.array([(q[0] + tebal) * math.sin(a), q[2] - (q[1] + tebal) * math.cos(a), t.zt(z)]), np.array([math.sin(a), -math.cos(a), 0])


def tali_silang(t, warna, bahu=1, lebar=0.011, tebal=0.024, pinggul=0.80):
    """Tali dari bahu ke pinggul seberang, mengelilingi badan."""
    P = []
    for k in np.linspace(0, 1, 9):
        z = 1.150 + (pinggul - 1.150) * k
        P.append(permukaan(t, bahu * (34 - 116 * k), z, tebal)[0])
    for k in np.linspace(0.12, 1, 8):
        z = pinggul + (1.150 - pinggul) * k
        P.append(permukaan(t, bahu * (-82 - 112 * k - 20 * k), z, tebal)[0])
    P.append(np.array([bahu * 0.062, 0.010, t.zt(1.178)]))
    P.append(P[0])
    t.tabung(P, (lebar, 0.004), hexa(warna), KAIN, t.bobot_badan, 6, (0, -1, 0.2), 44, (False, False))


def tas(t, warna='#6b4128', sisi=-1, z=0.735, ukuran=(0.085, 0.045, 0.080), gesper=EMAS):
    p, e = permukaan(t, 82 * sisi, 0.79, 0.040)
    c = np.array([p[0], p[1], t.zt(z)])
    r = t.rantai('Tas', [c + Z * 0.06, c, c - Z * 0.05], 'Hips')
    b = t.bobot_rantai([r], None, 0.01)
    R = rot(0, 0, 82 * sisi)
    t.kotak(c, ukuran, hexa(warna), KAIN, b, 0.35, R)
    t.kotak(c + e * 0.010 + Z * ukuran[2] * 0.20, (ukuran[0] * 1.04, ukuran[1], ukuran[2] * 0.62), hexa(warna) * [1.16, 1.14, 1.12, 1], KAIN, b, 0.35, R)
    t.kotak(c + e * (ukuran[1] / 2 + 0.012) - Z * 0.010, (0.014, 0.006, 0.018), hexa(gesper), LOGAM, b, 0.3, R)


def pundak(t, warna=BAJA, tepi=EMAS, besar=1.0, tumpuk=2, duri=0, sisi=(1, -1)):
    for s in sisi:
        n = 'Left' if s > 0 else 'Right'
        b = {n + 'Shoulder': 0.45, n + 'UpperArm': 0.55}
        for k in range(tumpuk)[::-1]:
            c = np.array([(t.x_bahu + 0.010 + 0.034 * k * besar) * s, 0.004, t.z_bahu + 0.004 - 0.014 * k])
            r = np.array([0.074, 0.080, 0.068]) * besar * (1 - 0.07 * k)
            f = np.array([(0.0, 1.0), (0.30, 0.955), (0.58, 0.815), (0.80, 0.60), (0.94, 0.34), (0.985, 0.16), (1.035, 0.15), (1.045, 0.03), (1.0, 0.0), (0.93, 0.04), (0.90, 0.20)])
            w = [warna] * 6 + [tepi] * 3 + [hexa(warna) * [.4, .4, .4, 1]] * 2
            putaran(t, c, f * [r[1], r[2]], w, LOGAM, b, 22, rot(0, 30 * s, 0))
        for k in range(duri):
            q = np.array([(t.x_bahu + 0.030 + 0.034 * k) * s, 0.004 + 0.018 * (k % 2) - 0.009, t.z_bahu + (0.060 - 0.014 * k) * besar])
            t.tabung([q, q + [0.022 * s, 0, 0.030], q + [0.030 * s, 0.004, 0.066 * besar]], [0.014, 0.009, 0.001], hexa(tepi), LOGAM, b, 8, sampel=8)


def pelat_kaki(t, warna=BAJA, tepi=EMAS):
    """Pelindung lutut dan tulang kering dua sisi."""
    a0 = t.n
    t.kaki_kiri = True
    k = t.p['kaki']
    zz = np.linspace(0.315, 0.095, 8) * k
    rr = t.r_kaki(zz) + 0.017
    t.tabung([(t.x_kaki(z), t.y_kaki(z) - 0.002, z) for z in zz], np.stack([rr, rr * 1.05], 1), hexa(warna), LOGAM, t.bobot_kaki, 14, (0, -1, 0), 12, (False, False))
    for z in (0.318, 0.100):
        r = t.r_kaki(z * k) + 0.017
        gelang(t, (t.x_kaki(z * k), t.y_kaki(z * k) - 0.002, z * k), r, 0.004, tepi, LOGAM, t.bobot_kaki, (0, 0, 1), 16, 6)
    z = t.z_lutut
    t.bola((t.x_kaki(z), t.y_kaki(z) - 0.036, z), (0.040, 0.030, 0.044), hexa(warna) * [1.05, 1.05, 1.05, 1], LOGAM, t.bobot_kaki, 14, 8)
    t.bola((t.x_kaki(z), t.y_kaki(z) - 0.062, z), (0.012, 0.008, 0.016), hexa(tepi), LOGAM, t.bobot_kaki, 8, 6)
    zz = np.linspace(0.60, 0.41, 6) * k
    rr = t.r_kaki(zz) + 0.016
    t.tabung([(t.x_kaki(z), t.y_kaki(z) - 0.004, z) for z in zz], np.stack([rr, rr], 1), hexa(warna) * [.94, .94, .96, 1], LOGAM, t.bobot_kaki, 14, (0, -1, 0), 8, (False, False))
    t.cermin(a0)
    t.kaki_kiri = False


def pelat_lengan(t, warna=BAJA, tepi=EMAS):
    a0 = t.n
    zb, xs, xt = t.z_bahu, t.x_siku, t.x_tangan
    X = np.linspace(xs + 0.040, xt - 0.004, 6)
    t.tabung([(x, 0, zb) for x in X], np.linspace(0.047, 0.038, 6), hexa(warna), LOGAM, t.bobot_lengan, 14, sampel=8, tumpul=(False, False))
    for x, r in ((xs + 0.042, 0.047), (xt - 0.006, 0.0385)):
        gelang(t, (x, 0, zb), r, 0.004, tepi, LOGAM, t.bobot_lengan, (1, 0, 0), 16, 6)
    t.bola((xs, 0.022, zb), (0.036, 0.028, 0.036), hexa(warna), LOGAM, t.bobot_lengan, 12, 8)
    t.cermin(a0)


def pelat_dada(t, warna=BAJA, tepi=EMAS, tebal=0.020):
    zs = np.linspace(1.140, 0.835, 12)
    B = t.baris_torso(zs, tebal)
    m = np.exp(-((zs - 1.03) / 0.07) ** 2) * 0.012
    B[:, 2] += m
    B[:, 3] -= m
    t.selubung(B, -180, 180, hexa(warna), LOGAM, t.bobot_badan, 30, 16, 0.006, hexa(tepi), 0.011, 'tb', penuh=True)


def lempeng_pinggul(t, warna=BAJA, tepi=EMAS, bawah=0.56, n=6, buka=16):
    """Lempeng zirah menggantung di pinggul, ikut fisika."""
    p0 = t.baris_torso([0.82], 0.020)[0]
    z1 = bawah * t.p['kaki']
    for i in range(n):
        az = buka + (360 - 2 * buka) * (i + 0.5) / n
        l = (360 - 2 * buka) / n * 0.50
        u = np.linspace(0, 1, 7)
        B = np.stack([p0[0] + (z1 - p0[0]) * u, p0[1] + 0.055 * u ** 0.7, p0[2] + 0.055 * u ** 0.7, np.full(7, p0[3])], 1)
        a = math.radians(az)
        r = t.rantai(f'Lempeng{i}', [(q[1] * math.sin(a), q[3] - q[2] * math.cos(a), q[0]) for q in B[[0, 3, 6]]], 'Hips')
        t.selubung(B, az - l, az + l, hexa(warna), LOGAM, t.bobot_rantai([r], t.bobot_badan, 0.04), 8, 8, 0.006, hexa(tepi), 0.007, 'lrb')


def lengan_lebar(t, warna, tepi=None, dalam=None, jari=0.100, mulai=0.0, panjang=0.16, robek=0.0, alfa=0.0, lebar_tepi=0.012, sampai=0.0):
    """Lengan jubah melebar; bagian bawahnya menggantung dengan fisika."""
    zb, xs, xt = t.z_bahu, t.x_siku, t.x_tangan + sampai
    n = 22
    th = np.linspace(0, 2 * math.pi, n, endpoint=False)
    for s, nama in ((1, 'Left'), (-1, 'Right')):
        r = t.rantai('Lengan' + nama[0], [(s * (xt - 0.030), 0.004, zb - 0.02), (s * (xt - 0.028), 0.004, zb - 0.02 - panjang * 0.5), (s * (xt - 0.024), 0.004, zb - 0.02 - panjang)], nama + 'LowerArm')
        f = t.bobot_rantai([r], None, 0.03)

        def bobot(p):
            a = float(halus(zb - 0.035, zb - 0.075, p[2]) * halus(xs + 0.03, xt - 0.05, abs(p[0])))
            w = {k: v * (1 - a) for k, v in t.bobot_lengan(p).items()}
            if a > 0.01:
                for k, v in f(p).items():
                    w[k] = w.get(k, 0) + v * a
            return w
        L = []
        e = lebar_tepi / (xt - xs + 0.04)
        for u in np.unique(np.concatenate([np.linspace(0, 1, 11), [1 - e]])):
            x = xs - 0.040 + mulai + (xt - xs + 0.040 - mulai) * u
            g = u ** 1.5
            ra = 0.046 + (jari * 0.62 - 0.046) * g
            bawah = 0.046 + (panjang - 0.046) * g
            k = np.sin(th)
            zz = np.where(k < 0, k * bawah, k * (0.046 + 0.014 * g))
            y = 0.004 + np.cos(th) * ra * (1 - 0.35 * np.clip(-k, 0, 1) * g)
            rb = robek * g * (np.sin(th * 5 + 1) * 0.5 + np.sin(th * 9) * 0.5) if robek else 0.0
            L.append(np.stack([np.full(n, x) * s + rb * s, y, zb + zz], -1))
        L = np.array(L)
        C = np.repeat(hexa(warna, alfa)[None], len(L), 0)
        if tepi:
            C[-2:] = hexa(tepi)
        kisi_kain(t, L, 0.006, C, KAIN, bobot, dalam=dalam, pusat=None, tutup=True)


def pita_ikat(t, p, warna, besar=1.0, bobot='Head', arah=(0, 1, 0)):
    """Simpul pita kupu-kupu."""
    p = np.asarray(p, float)
    c = hexa(warna)
    for s in (-1, 1):
        q = p + np.array([0.030 * s, 0, 0.008]) * besar
        t.bola(q, np.array([0.030, 0.012, 0.021]) * besar, c, KAIN, bobot, 12, 7, rot(0, -16 * s, 0))
        t.tabung([p, p + np.array([0.016 * s, 0.002, -0.026]) * besar, p + np.array([0.028 * s, 0.002, -0.052]) * besar], [(0.005 * besar, 0.003), (0.011 * besar, 0.003), (0.013 * besar, 0.002)], c * [.92, .92, .92, 1], KAIN, bobot, 6, arah, 7)
    t.bola(p, np.array([0.011, 0.013, 0.012]) * besar, c * [.86, .86, .86, 1], KAIN, bobot, 8, 6)


# -- benda di tangan ------------------------------------------------------------------------
def tongkat(t, warna=KAYU, sisi='Right', bawah=0.92, atas=0.50, r=0.0105, kelas=KAIN, bengkok=0.0):
    b, p = tegak(t, sisi)
    k = np.linspace(-bawah, atas, 9)
    P = [p + Z * z + np.array([bengkok * math.sin(z * 7.0), bengkok * math.cos(z * 9.0) * 0.6, 0]) for z in k]
    t.tabung(P, r, hexa(warna), kelas, b, 9, (0, -1, 0), 18)
    return b, p, P[-1]


def lentera(t, sisi='Right', angkat=True, warna='#b8813a', nyala='#ffc55a', besar=1.0, tangkai=0.05):
    """Lentera menggantung pada rantai fisika di bawah genggaman."""
    b, p = tegak(t, sisi, angkat)
    k = besar
    c = p - Z * (tangkai + 0.085 * k)
    r = t.rantai('Lentera' + sisi[0], [p, p - Z * (tangkai + 0.02 * k), c - Z * 0.06 * k], b)
    w = t.bobot_rantai([r], None, 0.002)
    th = np.linspace(0.15, math.pi - 0.15, 9)
    t.tabung([p + [0.046 * k * math.cos(a), 0, -tangkai + (tangkai + 0.0) * math.sin(a) - 0.010 * k] for a in th], 0.0035, hexa(warna) * [.8, .8, .8, 1], LOGAM, w, 6, (0, -1, 0))
    putaran(t, c, [(0.0, 0.082 * k), (0.012 * k, 0.080 * k), (0.018 * k, 0.066 * k), (0.046 * k, 0.050 * k), (0.050 * k, 0.040 * k), (0.040 * k, 0.038 * k)], warna, LOGAM, w, 14)
    putaran(t, c, [(0.030 * k, 0.040 * k), (0.037 * k, 0.020 * k), (0.037 * k, -0.018 * k), (0.030 * k, -0.036 * k)], nyala, NYALA, w, 14)
    putaran(t, c, [(0.038 * k, -0.034 * k), (0.050 * k, -0.040 * k), (0.052 * k, -0.056 * k), (0.044 * k, -0.062 * k), (0.0, -0.062 * k)], warna, LOGAM, w, 14)
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        e = np.array([math.cos(a), math.sin(a), 0]) * 0.041 * k
        t.tabung([c + e + Z * 0.042 * k, c + e - Z * 0.038 * k], 0.0032 * k, hexa(warna), LOGAM, w, 6)
    return c


def buku(t, sisi='Left', warna='#7a3b2e', terbuka=False, angkat=True, ukuran=(0.120, 0.155), hal='#fbf1d8'):
    b, p = tegak(t, sisi, angkat)
    s = 1 if sisi == 'Left' else -1
    w, h = ukuran
    if terbuka:
        c = p + np.array([-s * 0.050, -0.030, 0.030])
        for q in (-1, 1):
            R = rot(38, 0, 0) @ rot(0, 14 * q, 0)
            t.kotak(c + R @ np.array([q * w * 0.52, 0, -0.004]), (w * 1.04, h * 1.05, 0.006), hexa(warna), KAIN, b, 0.2, R)
            t.kotak(c + R @ np.array([q * w * 0.50, 0, 0.006]), (w * 0.96, h * 0.97, 0.014), hexa(hal), KAIN, b, 0.3, R)
            for k in range(5):
                t.kotak(c + R @ np.array([q * w * 0.50, h * (0.30 - 0.14 * k), 0.0135]), (w * 0.66, 0.0045, 0.0012), hexa('#a08c74'), KAIN, b, 0.1, R)
    else:
        c = p + np.array([-s * 0.030, -0.020, 0.012])
        R = rot(0, 0, 8 * s) @ rot(0, -8 * s, 0)
        t.kotak(c, (w, 0.030, h), hexa(hal), KAIN, b, 0.1, R)
        for q in (-1, 1):
            t.kotak(c + R @ np.array([0, q * 0.018, 0]), (w * 1.07, 0.007, h * 1.06), hexa(warna), KAIN, b, 0.3, R)
        t.kotak(c + R @ np.array([w * 0.53 * s, 0, 0]), (0.008, 0.042, h * 1.06), hexa(warna) * [.8, .8, .8, 1], KAIN, b, 0.3, R)
        t.bola(c + R @ np.array([0, -0.023, 0.01]), (0.020, 0.004, 0.020), hexa(EMAS), LOGAM, b, 12, 6)


def palu(t, sisi='Right', kepala='#8f959c', gagang=KAYU, besar=1.0, kayu=False):
    """Palu dipegang tangan yang turun; gagang searah ibu jari."""
    p = t.titik_tangan(sisi)
    b = sisi + 'Hand'
    t.tabung([p + [0, 0.075 * besar, 0], p + [0, -0.150 * besar, 0]], 0.0095 * besar, hexa(gagang), KAIN, b, 9)
    c = p + np.array([0, -0.165 * besar, 0])
    if kayu:
        t.tabung([c - Z * 0.050 * besar, c + Z * 0.050 * besar], 0.032 * besar, hexa('#a8743f'), KAIN, b, 14)
    else:
        t.kotak(c, (0.052 * besar, 0.060 * besar, 0.122 * besar), hexa(kepala), LOGAM, b, 0.22)
        t.kotak(c, (0.058 * besar, 0.066 * besar, 0.030 * besar), hexa(kepala) * [.8, .8, .82, 1], LOGAM, b, 0.2)


def kunci_inggris(t, sisi='Right', warna='#b8923e'):
    p = t.titik_tangan(sisi)
    b = sisi + 'Hand'
    t.tabung([p + [0, 0.080, 0], p + [0, -0.100, 0]], [(0.011, 0.006), (0.009, 0.006)], hexa(warna), LOGAM, b, 8, (1, 0, 0), 4)
    for y in (0.092, -0.118):
        c = p + np.array([0, y, 0])
        d = np.sign(y)
        t.bola(c, (0.026, 0.024, 0.009), hexa(warna), LOGAM, b, 12, 7)
        for s in (-1, 1):
            t.tabung([c + [0.016 * s, 0.006 * d, 0], c + [0.019 * s, 0.032 * d, 0]], [(0.009, 0.008), (0.006, 0.007)], hexa(warna), LOGAM, b, 7, Z, 3)


def gembor(t, sisi='Right', warna='#b9a05a'):
    b, p = tegak(t, sisi, False)
    c = p - Z * 0.100
    t.tabung([p + [0, 0.056 * math.cos(a) * -1, 0.052 * math.sin(a) - 0.050] for a in np.linspace(0.1, math.pi - 0.1, 9)], 0.005, hexa(warna) * [.85, .85, .85, 1], LOGAM, b, 7, (1, 0, 0))
    putaran(t, c, [(0.0, 0.046), (0.036, 0.046), (0.046, 0.036), (0.056, -0.050), (0.050, -0.056), (0.0, -0.056)], warna, LOGAM, b, 18)
    q = c + np.array([0, -0.046, -0.026])
    t.tabung([q, q + [0, -0.050, 0.032], q + [0, -0.086, 0.076]], [0.013, 0.009, 0.0075], hexa(warna), LOGAM, b, 9, (1, 0, 0), 9)
    e = satuan(np.array([0, -0.6, 0.75]))
    cakram(t, q + [0, -0.092, 0.084], 0.024, 0.008, hexa(warna) * [.9, .9, .9, 1], LOGAM, b, e, 14)


def keranjang(t, sisi='Right', warna='#b9803f'):
    b, p = tegak(t, sisi, False)
    c = p - Z * 0.150
    t.tabung([p + [0.074 * math.cos(a), 0, -0.120 + 0.124 * math.sin(a)] for a in np.linspace(0.05, math.pi - 0.05, 13)], 0.0075, hexa(warna) * [.85, .82, .8, 1], KAIN, b, 7, (0, -1, 0))
    n = 24
    for k in range(5):
        r = 0.062 + 0.0045 * k
        w = hexa(warna) * ([1, 1, 1, 1] if k % 2 else [.84, .82, .8, 1])
        gelang(t, c + Z * (-0.050 + 0.018 * k), r, 0.0105, w, KAIN, b, (0, 0, 1), n, 7, 1.20)
    putaran(t, c, [(0.0, -0.056), (0.060, -0.054), (0.060, 0.012), (0.0, 0.012)], hexa(warna) * [.6, .58, .55, 1], KAIN, b, 16, pipih=1.2)
    for i, (x, y, a, l) in enumerate(((-0.022, -0.030, 20, 0.056), (0.020, -0.004, -14, 0.062), (-0.014, 0.034, 32, 0.054), (0.026, 0.044, 8, 0.046))):
        R = rot(0, 18 if i % 2 else -18, a)
        q = c + np.array([x, y, 0.036 + 0.008 * (i % 2)])
        t.bola(q, (l, 0.023, 0.020), hexa('#d9964a'), KAIN, b, 14, 9, R)
        for k in (-0.5, 0, 0.5):
            t.bola(q + R @ np.array([k * l, 0, 0.0165]), (0.006, 0.013, 0.005), hexa('#f6d596'), KAIN, b, 7, 5, R @ rot(0, 0, 24))


def gulungan(t, p, arah, panjang=0.15, r=0.016, bobot='UpperChest', pita=None):
    d = satuan(arah) * panjang / 2
    p = np.asarray(p, float)
    t.tabung([p - d, p + d], r, hexa('#f3e2b8'), KAIN, bobot, 12)
    for s in (-1, 1):
        t.tabung([p + s * d * 1.001, p + s * d * 1.02], r * 0.60, hexa('#c8a874'), KAIN, bobot, 10)
    if pita:
        t.tabung([p - d * 0.10, p + d * 0.10], r * 1.10, hexa(pita), KAIN, bobot, 12, tumpul=(False, False))


def api(t, p, bobot, besar=1.0, warna=('#ff8a2a', '#ffd45a')):
    p = np.asarray(p, float)
    for w, k in zip(warna, (1.0, 0.62)):
        t.tabung([p + Z * z * besar + np.array([x * besar, 0, 0]) for z, x in ((-0.010, 0), (0.030, 0.003), (0.075, -0.006), (0.125, 0.006))], [0.020 * k * besar, 0.036 * k * besar, 0.024 * k * besar, 0.002], hexa(w), NYALA, bobot, 12, (0, -1, 0), 12)


def kristal(t, p, h, r, warna, bobot, n=6, putar=None, kelas=NYALA):
    w = hexa(warna)
    putaran(t, p, [(0.0, -h * 0.5), (r, -h * 0.10), (r * 0.92, h * 0.12), (0.0, h * 0.5)], [w * [.62, .62, .72, 1], w, np.clip(w * [1.15, 1.15, 1.1, 1], 0, 1), np.clip(w * [1.5, 1.5, 1.3, 1], 0, 1)], kelas, bobot, n, putar)


def lingkar(t, p, r, warna, bobot, n=10, tebal=0.004, normal=(0, -1, 0), kelas=LOGAM):
    gelang(t, p, r, tebal, warna, kelas, bobot, normal, max(18, n * 2), 6)


def selongsong(t, warna, x0=-0.050, x1=0.120, tebal=0.024, tepi=None, kelas=KAIN):
    """Kain menutupi lengan atas (x relatif terhadap sendi bahu), misalnya selendang dan jubah pendek."""
    a0 = t.n
    zb, xb = t.z_bahu, t.x_bahu
    x = np.linspace(xb + x0, xb + x1, 10)
    r = np.interp(x, [xb - 0.055, xb - 0.020, xb + 0.020, xb + 0.09, xb + 0.2], [0.030, 0.044, 0.050, 0.044, 0.036]) * t.p['tebal_lengan'] + tebal * halus(xb - 0.07, xb + 0.01, x)
    n = 20
    th = np.linspace(0, 2 * math.pi, n, endpoint=False)
    k = np.linspace(0, 1, 10)[:, None]
    L = np.stack([np.repeat(x[:, None], n, 1), 0.004 + r[:, None] * np.cos(th), zb + r[:, None] * np.sin(th) * np.where(np.sin(th) < 0, 1 + 0.55 * k, 1.0)], -1)
    C = np.repeat(hexa(warna)[None], 10, 0)
    if tepi:
        C[-1:] = hexa(tepi)
    kisi_kain(t, L, 0.006, C, kelas, t.bobot_lengan, tutup=True)
    t.cermin(a0)


def kain_depan(t, B, warna, tepi, lebar=60, tebal=0.012, bawah=0.80, atas=0.0, lipat=0.05, n_lipat=12, ujung=1.0):
    """Celemek atau panel yang menempel di atas rok: B baris rok, ikut rantai fisika rok yang sama."""
    u = np.linspace(atas, bawah, 12)
    q = pchip(np.linspace(0, 1, len(B)), B, u)
    q[:, 1:3] += tebal
    s = np.linspace(0, 1, 12)
    a = lebar * (1 - (1 - ujung) * s)
    L = []
    for i in range(12):
        az = np.radians(np.linspace(-a[i], a[i], 21))
        g = 1 + lipat * u[i] * np.cos(az * n_lipat)
        L.append(np.stack([q[i, 1] * np.sin(az) * g, q[i, 3] - q[i, 2] * np.cos(az) * g, np.full(21, q[i, 0])], -1))
    kisi_kain(t, L, 0.005, warna, KAIN, t.bobot_rantai(t.rk, t.bobot_badan, 0.07), tepi=tepi, sisi='lrb', pusat=(0, 0.3, t.zt(0.5)))
