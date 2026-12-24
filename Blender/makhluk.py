"""Hewan dan makhluk glitch 3D. Rangkanya sederhana dan digerakkan langsung oleh permainan (HewanView.cs), bukan Humanoid.

blender -b -P makhluk.py -- <folder fbx> <folder pratinjau atau -> [nama ...]
"""
import math
import os
import sys
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from rakit import KAIN, LOGAM, NYALA, Rakit, campur, halus, hexa, rot, satuan  # noqa: E402
from alat import cakram, gelang, kristal, putaran  # noqa: E402

BULU = KAIN
DAFTAR = {}


def M(f):
    DAFTAR[f.__name__] = f
    return f


def tulang(r, nama, induk, a, b):
    r.tulang[nama] = (induk, tuple(map(float, a)), tuple(map(float, b)))


def rantai(r, nama, titik, induk):
    for i in range(len(titik) - 1):
        tulang(r, f'{nama}_{i}', induk if i == 0 else f'{nama}_{i - 1}', titik[i], titik[i + 1])


def dekat(r, *nama, pangkat=5):
    """Bobot menurut jarak ke ruas tulang terdekat, supaya sendinya melengkung halus."""
    S = [(n, np.array(r.tulang[n][1]), np.array(r.tulang[n][2])) for n in nama]

    def f(p):
        w = {}
        for n, a, b in S:
            e = b - a
            t = np.clip(np.dot(p - a, e) / max(1e-9, e @ e), 0, 1)
            w[n] = 1 / (np.linalg.norm(p - a - e * t) + 0.004) ** pangkat
        k = sorted(w.items(), key=lambda q: -q[1])[:3]
        s = sum(v for _, v in k)
        return {n: v / s for n, v in k}
    return f


def warnai(r, a0, f, a1=None):
    """f(titik) -> (warna, kekuatan) atau None."""
    V, C = np.concatenate(r.V), np.concatenate(r.C)
    for i in range(a0, len(V) if a1 is None else a1):
        h = f(V[i])
        if h is not None:
            C[i, :3] = C[i, :3] * (1 - h[1]) + hexa(h[0])[:3] * h[1]
    r.V, r.C = [V], [C]


def mata(r, p, besar, warna, n, bobot='Kepala', pijar=False, miring=0):
    """Mata bulat: bola mata, pupil tegak, dan kilau."""
    p, n = np.asarray(p, float), satuan(n)
    s = math.copysign(1, p[0]) if abs(p[0]) > 1e-4 else 1
    R = rot(0, 0, math.degrees(math.atan2(n[0], -n[1])))
    r.bola(p, (besar * 0.86, besar * 0.42, besar), hexa(warna), NYALA if pijar else LOGAM, bobot, 16, 11, R @ rot(0, miring * s, 0))
    if not pijar:
        r.bola(p + n * besar * 0.24, (besar * 0.42, besar * 0.28, besar * 0.72), hexa('#15111a'), LOGAM, bobot, 12, 8, R)
    r.bola(p + n * besar * 0.42 + [-besar * 0.26, 0, besar * 0.36], besar * 0.20, hexa('#ffffff'), NYALA, bobot, 8, 6)


# ---------- hewan berkaki empat ----------
def kaki_empat(r, d):
    """Badan, leher, kaki, dan ekor dari titik kendali. d: ukuran dan warna."""
    k, w = d['skala'], d['warna']
    q = lambda x, y, z: (x * k, y * k, z * k)
    zb = d['tinggi']
    pj = d['panjang']
    tulang(r, 'Badan', None, q(0, pj * 0.5, zb), q(0, 0, zb * 1.02))
    tulang(r, 'Dada', 'Badan', q(0, 0, zb * 1.02), q(0, -pj * 0.42, zb * 1.04))
    kp = np.array(d['kepala'], float)
    tulang(r, 'Leher', 'Dada', q(0, -pj * 0.42, zb * 1.04), q(*(kp + [0, 0.035, -0.03])))
    tulang(r, 'Kepala', 'Leher', q(*(kp + [0, 0.035, -0.03])), q(*(kp + [0, -0.06, 0])))
    a0 = r.n
    g = d['gemuk']
    P = [q(0, pj * 0.62, zb * 1.02), q(0, pj * 0.52, zb * 1.0), q(0, pj * 0.28, zb * 0.99), q(0, 0, zb * 0.99), q(0, -pj * 0.26, zb * 0.99), q(0, -pj * 0.44, zb * 1.03), q(0, -pj * 0.56, zb * 1.10)]
    J = [(0.030, 0.034), (0.062, 0.070), (0.074, 0.080), (0.070, 0.074), (0.076, 0.088), (0.066, 0.080), (0.040, 0.050)]
    r.tabung(P, [(a * g * k, b * g * k) for a, b in J], hexa(w), BULU, dekat(r, 'Badan', 'Dada', 'Leher'), 22, sampel=22)
    lh = d.get('leher', 0.050)
    r.tabung([q(0, -pj * 0.36, zb * 1.02), q(*((kp + [0, -pj * 0.36, zb * 1.02]) / 2 + [0, 0.004, 0.0])), q(*(kp + [0, 0.028, -0.012]))], [(lh * 1.35 * k, lh * 1.45 * k), (lh * 1.05 * k, lh * 1.1 * k), (lh * k, lh * k)], hexa(w), BULU, dekat(r, 'Dada', 'Leher', 'Kepala'), 18, sampel=9)
    t = d['kaki']
    for s, n in ((1, 'K'), (-1, 'N')):
        x = d['lebar']
        for depan in (True, False):
            y = -pj * 0.36 if depan else pj * 0.40
            if depan:
                L = [(x * 0.85, y, zb * 1.0), (x, y + 0.012, zb * 0.52), (x, y - 0.004, 0.030)]
                R = [0.044, 0.030, 0.022, 0.020]
                jalur = [L[0], (x * 0.98, y + 0.012, zb * 0.74), L[1], L[2]]
            else:
                L = [(x * 0.85, y, zb * 1.0), (x * 1.05, y - 0.030, zb * 0.55), (x * 1.02, y + 0.012, 0.030)]
                R = [0.056, 0.048, 0.030, 0.022, 0.021]
                jalur = [L[0], (x * 1.05, y - 0.022, zb * 0.78), L[1], (x * 1.04, y + 0.046, zb * 0.33), L[2]]
            nm = ('KakiD' if depan else 'KakiB') + n
            sg = lambda p: q(p[0] * s, p[1], p[2])
            tulang(r, nm + '_0', 'Dada' if depan else 'Badan', sg(L[0]), sg(L[1]))
            tulang(r, nm + '_1', nm + '_0', sg(L[1]), sg(L[2]))
            r.tabung([sg(p) for p in jalur], [(a * t * k, a * t * k * 1.12) for a in R], hexa(w), BULU, dekat(r, nm + '_0', nm + '_1', pangkat=6), 14, (0, -1, 0), 14)
            c = np.array(sg((L[2][0], L[2][1] - 0.014, 0.020)))
            r.bola(c, (0.026 * t * k, 0.036 * t * k, 0.020 * k), hexa(d.get('telapak', w)), BULU, nm + '_1', 14, 9)
    ek = [q(*p) for p in d['ekor']]
    rantai(r, 'Ekor', ek, 'Badan')
    r.tabung(ek, [(a * k, a * k) for a in d['ekor_r']], hexa(w), BULU, dekat(r, 'Badan', *[f'Ekor_{i}' for i in range(len(ek) - 1)], pangkat=6), 16, sampel=26)
    return a0, q, kp


def telinga(r, q, p, tinggi, lebar, warna, dalam, buka=0.35, tengah=0.0):
    for s in (1, -1):
        a = np.array(q(tengah + p[0] * s, p[1], p[2]))
        u = np.array(q(tengah + p[0] * s * (1 + buka), p[1] + 0.004, p[2] + tinggi))
        k = np.linalg.norm(q(1, 0, 0))
        r.tabung([a, a * 0.5 + u * 0.5, u], [(lebar * k, lebar * 0.42 * k), (lebar * 0.68 * k, lebar * 0.28 * k), (0.002 * k, 0.002 * k)], hexa(warna), BULU, 'Kepala', 12, (0, -1, 0), 7)
        g = np.array(q(0, -lebar * 0.30, 0.004))
        r.tabung([a + g, (a * 0.5 + u * 0.5) + g * 0.8, u * 0.86 + a * 0.14 + g * 0.4], [(lebar * 0.62 * k, lebar * 0.2 * k), (lebar * 0.40 * k, lebar * 0.14 * k), (0.002 * k, 0.002 * k)], hexa(dalam), BULU, 'Kepala', 10, (0, -1, 0), 6)


def garis_kucing(p):
    y, z, x = p[1], p[2], abs(p[0])
    m = 0.5 + 0.5 * math.sin(y * 74 + math.sin(z * 30) * 1.1 + x * 14)
    return ('#c9621c', 0.85) if m > 0.70 and z > 0.17 else None


def kepala_kucing(r, q, kp, k, tutup=False):
    c = np.array(q(*kp))
    a = r.n
    r.bola(c, (0.088 * k, 0.076 * k, 0.074 * k), hexa('#e98a35'), BULU, 'Kepala', 24, 16)
    warnai(r, a, lambda p: ('#c9621c', 0.8) if p[2] > c[2] + 0.030 * k and abs(math.sin((p[0]) * 95 / k)) > 0.80 else ('#fff3e2', 1) if p[1] < c[1] - 0.030 * k and p[2] < c[2] - 0.022 * k else None)
    for s in (1, -1):
        r.bola(c + np.array([0.020 * s, -0.064, -0.028]) * k, np.array([0.027, 0.022, 0.019]) * k, hexa('#fff6ea'), BULU, 'Kepala', 14, 9)
        for i in range(3):
            b = c + np.array([0.040 * s, -0.070, -0.026 - 0.008 * i]) * k
            r.tabung([b, b + np.array([0.066 * s, 0.012, 0.010 - 0.012 * i]) * k], [0.0014 * k, 0.0005 * k], hexa('#fffaf0'), BULU, 'Kepala', 5)
        if tutup:
            e = c + np.array([0.040 * s, -0.066, 0.006]) * k
            r.tabung([e + np.array([dx * s, 0.004 if abs(dx) > .01 else 0, dz]) * k for dx, dz in ((-0.020, 0.006), (-0.010, -0.002), (0.002, -0.004), (0.014, 0.0), (0.022, 0.007))], 0.0032 * k, hexa('#40241c'), BULU, 'Kepala', 7, sampel=11)
        else:
            mata(r, c + np.array([0.038 * s, -0.058, 0.008]) * k, 0.023 * k, '#7fc25a', (0.45 * s, -1, 0.05))
    r.bola(c + np.array([0, -0.085, -0.016]) * k, np.array([0.0095, 0.007, 0.0065]) * k, hexa('#e27f86'), LOGAM, 'Kepala', 10, 7)
    telinga(r, q, (0.050, kp[1] + 0.004, kp[2] + 0.050), 0.075, 0.034, '#e98a35', '#f7b9ae', tengah=kp[0])


@M
def Kucing(r):
    k = 1.25
    d = dict(skala=k, warna='#e98a35', tinggi=0.230, panjang=0.30, kepala=(0, -0.235, 0.330), gemuk=0.98, kaki=0.92, lebar=0.046, leher=0.046, telapak='#fff3e2',
             ekor=[(0, 0.170, 0.245), (0, 0.235, 0.255), (0, 0.290, 0.310), (0, 0.300, 0.385), (0, 0.270, 0.450)], ekor_r=[0.026, 0.024, 0.023, 0.022, 0.014])
    a0, q, kp = kaki_empat(r, d)

    def f(p):
        p = p / k
        if p[2] < 0.052 or p[2] > 0.415 and p[1] > 0.1:
            return '#fff3e2', 1
        if p[1] < -0.10 and p[2] < 0.215 + (-0.10 - p[1]) * 0.4 and abs(p[0]) < 0.040 and p[2] > 0.13:
            return '#fff3e2', 1
        return garis_kucing(p)
    warnai(r, a0, f)
    gelang(r, q(0, -0.186, 0.285), 0.050 * k, 0.007 * k, '#3a62b8', BULU, dekat(r, 'Leher', 'Dada'), (0, -0.62, 0.78), 22, 7)
    r.bola(q(0, -0.232, 0.252), 0.012 * k, hexa('#e8b84a'), LOGAM, 'Leher', 10, 7)
    kepala_kucing(r, q, kp, k)


@M
def KucingTidur(r):
    k = 1.25
    q = lambda x, y, z: (x * k, y * k, z * k)
    tulang(r, 'Badan', None, (0, 0, 0), (0, 0, 0.12))
    tulang(r, 'Kepala', 'Badan', q(0.05, -0.10, 0.07), q(-0.03, -0.17, 0.07))
    a0 = r.n
    th = np.radians(np.linspace(-62, 205, 9))
    P = [q(0.105 * math.cos(t), 0.095 * math.sin(t), 0.072 + 0.010 * math.sin(t)) for t in th]
    r.tabung(P, [(a * k, b * k) for a, b in ((0.045, 0.048), (0.070, 0.070), (0.080, 0.080), (0.084, 0.084), (0.086, 0.086), (0.086, 0.084), (0.080, 0.076), (0.062, 0.060), (0.030, 0.034))], hexa('#e98a35'), BULU, 'Badan', 22, sampel=34)
    warnai(r, a0, lambda p: ('#c9621c', 0.85) if math.sin(math.atan2(p[1], p[0]) * 11 + p[2] * 9) > 0.45 and p[2] > 0.05 else None)
    a1 = r.n
    th = np.radians(np.linspace(190, 318, 7))
    r.tabung([q(0.150 * math.cos(t), 0.165 * math.sin(t), 0.030) for t in th], [0.028 * k, 0.026 * k, 0.025 * k, 0.018 * k], hexa('#e98a35'), BULU, 'Badan', 14, sampel=20)
    warnai(r, a1, lambda p: ('#fff3e2', 1) if p[0] > 0.085 * k else ('#c9621c', 0.8) if math.sin(math.atan2(p[1], p[0]) * 16) > 0.5 else None)
    kp = np.array([0.045, -0.105, 0.088])
    kepala_kucing(r, q, kp, k, True)
    for s in (-1, 1):
        r.bola(q(0.045 + 0.034 * s, -0.170, 0.022), (0.026 * k, 0.040 * k, 0.020 * k), hexa('#fff3e2'), BULU, 'Badan', 12, 8)


@M
def Rubah(r):
    k = 1.45
    w, w2, cy = '#8f7df0', '#cfc6ff', '#e4dcff'
    d = dict(skala=k, warna=w, tinggi=0.265, panjang=0.31, kepala=(0, -0.250, 0.375), gemuk=0.84, kaki=0.80, lebar=0.042, leher=0.046, telapak='#5a49c4',
             ekor=[(0, 0.170, 0.275), (0, 0.250, 0.275), (0, 0.340, 0.315), (0, 0.410, 0.400), (0, 0.405, 0.510)], ekor_r=[0.022, 0.044, 0.074, 0.066, 0.006])
    a0, q, kp = kaki_empat(r, d)

    def f(p):
        p = p / k
        if p[1] > 0.24:
            return w2, float(halus(0.30, 0.46, p[1] * 0.5 + p[2] * 0.6))
        if p[2] < 0.13:
            return '#5a49c4', float(halus(0.13, 0.05, p[2]))
        if p[1] < -0.10 and p[2] < 0.29 and abs(p[0]) < 0.045 and p[2] > 0.17:
            return w2, 0.9
        return None
    warnai(r, a0, f)
    c = np.array(q(*kp))
    a = r.n
    r.bola(c, np.array([0.070, 0.066, 0.060]) * k, hexa(w), BULU, 'Kepala', 22, 14)
    r.tabung([c + np.array([0, -0.030, -0.012]) * k, c + np.array([0, -0.075, -0.020]) * k, c + np.array([0, -0.118, -0.024]) * k], [(0.044 * k, 0.034 * k), (0.026 * k, 0.021 * k), (0.011 * k, 0.010 * k)], hexa(w), BULU, 'Kepala', 16, sampel=9)
    for s in (1, -1):   # bulu pipi
        r.tabung([c + np.array([0.046 * s, -0.012, -0.012]) * k, c + np.array([0.074 * s, 0.000, -0.034]) * k, c + np.array([0.086 * s, 0.014, -0.060]) * k], [(0.030 * k, 0.026 * k), (0.022 * k, 0.018 * k), (0.002 * k, 0.002 * k)], hexa(w2), BULU, 'Kepala', 10, sampel=7)
        mata(r, c + np.array([0.036 * s, -0.052, 0.008]) * k, 0.018 * k, cy, (0.5 * s, -1, 0), pijar=True, miring=-18)
    warnai(r, a, lambda p: (w2, 0.95) if p[2] < c[2] - 0.014 * k and p[1] < c[1] - 0.01 else None)
    r.bola(c + np.array([0, -0.128, -0.020]) * k, 0.0095 * k, hexa('#33256e'), LOGAM, 'Kepala', 10, 7)
    telinga(r, q, (kp[0] + 0.038, kp[1] + 0.006, kp[2] + 0.040), 0.105, 0.030, w, '#5a49c4', 0.30)
    for s in (1, -1):   # pusaran cahaya di bahu dan paha
        for y, z, R0, b in ((-0.105, 0.268, 0.034, 'Dada'), (0.120, 0.262, 0.036, 'Badan')):
            Q = []
            for i in range(16):
                t = i / 15
                e = 0.8 + t * 8.2
                h = R0 * t
                yy, zz = y + math.cos(e) * h, z + math.sin(e) * h
                Q.append(q((0.0665 - 0.09 * h) * s * (0.94 if y > 0 else 1.0), yy, zz))
            r.tabung(Q, [0.0018 * k, 0.0042 * k, 0.0034 * k], hexa(cy), NYALA, b, 6, (s, 0, 0), 26)


@M
def RoboAnjing(r):
    k = 1.3
    pt, em, gl, cy = '#f4efe2', '#c98f36', '#2c3440', '#46eef4'
    q = lambda x, y, z: np.array((x * k, y * k, z * k), float)
    zb, pj = 0.285, 0.30
    tulang(r, 'Badan', None, q(0, 0.14, zb), q(0, 0, zb))
    tulang(r, 'Dada', 'Badan', q(0, 0, zb), q(0, -0.14, zb))
    tulang(r, 'Leher', 'Dada', q(0, -0.14, zb + 0.03), q(0, -0.20, zb + 0.10))
    tulang(r, 'Kepala', 'Leher', q(0, -0.20, zb + 0.10), q(0, -0.28, zb + 0.11))
    r.tabung([q(0, 0.18, zb), q(0, 0.155, zb), q(0, 0.06, zb), q(0, 0.03, zb)], [(0.030 * k, 0.030 * k), (0.064 * k, 0.062 * k), (0.070 * k, 0.066 * k), (0.060 * k, 0.056 * k)], hexa(pt), LOGAM, 'Badan', 22, pangkat=2.8, sampel=12)
    r.tabung([q(0, -0.17, zb + 0.02), q(0, -0.145, zb + 0.012), q(0, -0.05, zb), q(0, -0.02, zb)], [(0.036 * k, 0.036 * k), (0.068 * k, 0.068 * k), (0.076 * k, 0.074 * k), (0.060 * k, 0.056 * k)], hexa(pt), LOGAM, 'Dada', 22, pangkat=2.8, sampel=12)
    r.tabung([q(0, 0.05, zb), q(0, -0.03, zb)], 0.052 * k, hexa(gl), LOGAM, dekat(r, 'Badan', 'Dada'), 18, sampel=6)
    for i in range(4):
        z = i / 3
        gelang(r, q(0, -0.155 - 0.045 * z, zb + 0.040 + 0.055 * z), 0.030 * k, 0.010 * k, em if i % 2 else gl, LOGAM, dekat(r, 'Dada', 'Leher'), (0, -0.62, 0.78), 18, 7)
    c = q(0, -0.225, zb + 0.125)
    r.bola(c, np.array([0.072, 0.084, 0.066]) * k, hexa(pt), LOGAM, 'Kepala', 24, 16)
    r.bola(c + q(0, -0.038, -0.006), np.array([0.058, 0.058, 0.046]) * k, hexa('#101826'), LOGAM, 'Kepala', 24, 16)
    for s in (1, -1):
        r.bola(c + q(0.026 * s, -0.090, 0.004), np.array([0.0105, 0.006, 0.017]) * k, hexa(cy), NYALA, 'Kepala', 12, 9, rot(0, 0, 24 * s))
        r.tabung([c + q(0.064 * s, 0.022, 0.034), c + q(0.090 * s, 0.026, 0.006), c + q(0.086 * s, 0.022, -0.050)], [(0.012 * k, 0.024 * k), (0.013 * k, 0.034 * k), (0.008 * k, 0.020 * k)], hexa(em), LOGAM, 'Kepala', 14, (0, -1, 0), 9)
    for depan in (True, False):
        y = -0.105 if depan else 0.110
        for s, n in ((1, 'K'), (-1, 'N')):
            nm = ('KakiD' if depan else 'KakiB') + n
            x = 0.078 * s
            A, B, C = q(x, y, zb - 0.01), q(x, y + (0.014 if depan else -0.018), 0.150), q(x, y + (-0.006 if depan else 0.016), 0.032)
            tulang(r, nm + '_0', 'Dada' if depan else 'Badan', A, B)
            tulang(r, nm + '_1', nm + '_0', B, C)
            cakram(r, A + q(0.004 * s, 0, 0), 0.044 * k, 0.016 * k, em, LOGAM, nm + '_0', (s, 0, 0), 24)
            cakram(r, A + q(0.020 * s, 0, 0), 0.022 * k, 0.006 * k, cy, NYALA, nm + '_0', (s, 0, 0), 18)
            r.tabung([A, A * 0.45 + B * 0.55, B], [(0.036 * k, 0.040 * k), (0.030 * k, 0.034 * k), (0.018 * k, 0.020 * k)], hexa(pt), LOGAM, nm + '_0', 14, (0, -1, 0), 8)
            cakram(r, B, 0.023 * k, 0.020 * k, em, LOGAM, {nm + '_0': 0.5, nm + '_1': 0.5}, (s, 0, 0), 18)
            r.tabung([B, B * 0.5 + C * 0.5, C], [(0.016 * k, 0.017 * k), (0.024 * k, 0.026 * k), (0.019 * k, 0.020 * k)], hexa(pt), LOGAM, nm + '_1', 14, (0, -1, 0), 8)
            r.bola(C + q(0, -0.012, -0.008), np.array([0.030, 0.042, 0.024]) * k, hexa(em), LOGAM, nm + '_1', 16, 10)
    ek = [q(0, 0.175, zb + 0.02), q(0, 0.215, zb + 0.06), q(0, 0.235, zb + 0.12), q(0, 0.225, zb + 0.18)]
    rantai(r, 'Ekor', ek, 'Badan')
    r.tabung(ek, [0.012 * k, 0.014 * k, 0.012 * k, 0.007 * k], hexa(em), LOGAM, dekat(r, 'Ekor_0', 'Ekor_1', 'Ekor_2'), 12, sampel=16)
    r.bola(ek[-1], 0.013 * k, hexa(cy), NYALA, 'Ekor_2', 12, 8)


# ---------- burung ----------
def burung(r, k, w, leher, sayap, garis, paruh, kaki, iris, panjang=1.0):
    q = lambda x, y, z: np.array((x * k, y * k, z * k), float)
    tulang(r, 'Badan', None, q(0, 0.03, 0.135), q(0, -0.05, 0.150))
    tulang(r, 'Leher', 'Badan', q(0, -0.055, 0.165), q(0, -0.085, 0.205))
    tulang(r, 'Kepala', 'Leher', q(0, -0.085, 0.205), q(0, -0.13, 0.215))
    tulang(r, 'EkorB', 'Badan', q(0, 0.075, 0.125), q(0, 0.17, 0.105))
    a0 = r.n
    L = panjang
    r.tabung([q(0, 0.105 * L, 0.118), q(0, 0.070, 0.126), q(0, 0.010, 0.133), q(0, -0.045, 0.150), q(0, -0.078, 0.185), q(0, -0.090, 0.212)], [(0.014 * k, 0.013 * k), (0.036 * k, 0.034 * k), (0.052 * k, 0.050 * k), (0.047 * k, 0.050 * k), (0.030 * k, 0.034 * k), (0.026 * k, 0.026 * k)], hexa(w), BULU, dekat(r, 'Badan', 'Leher', 'Kepala'), 20, sampel=20)
    warnai(r, a0, lambda p: (leher, float(halus(0.150, 0.185, p[2] / k))))
    c = q(0, -0.098, 0.222)
    r.bola(c, np.array([0.030, 0.034, 0.029]) * k, hexa(leher), BULU, 'Kepala', 18, 12)
    r.tabung([c + q(0, -0.026, -0.002), c + q(0, -0.046, -0.004), c + q(0, -0.066 * L, -0.012)], [(0.011 * k, 0.011 * k), (0.008 * k, 0.008 * k), (0.0015 * k, 0.0015 * k)], hexa(paruh), LOGAM, 'Kepala', 10, sampel=7)
    for s in (1, -1):
        r.bola(c + q(0.0255 * s, -0.012, 0.005), np.array([0.005, 0.0085, 0.0085]) * k, hexa(iris), LOGAM, 'Kepala', 12, 8)
        r.bola(c + q(0.0290 * s, -0.013, 0.005), np.array([0.003, 0.0048, 0.0048]) * k, hexa('#120e14'), LOGAM, 'Kepala', 10, 7)
        A = q(0.022 * s, 0.012, 0.095)
        r.tabung([A, q(0.024 * s, 0.006, 0.052), q(0.024 * s, 0.000, 0.012)], [0.012 * k, 0.006 * k, 0.005 * k], hexa(kaki), LOGAM, 'Badan', 8, sampel=7)
        for a in (-26, 0, 26, 180):
            R = rot(0, 0, a) @ np.array([0, -1, 0])
            r.tabung([q(0.024 * s, 0, 0.008), q(0.024 * s, 0, 0.006) + R * (0.034 if a != 180 else 0.022) * k], [0.005 * k, 0.002 * k], hexa(kaki), LOGAM, 'Badan', 6)
        # sayap terbentang; di permainan dilipat ke belakang
        n = 'SayapK' if s > 0 else 'SayapN'
        tulang(r, n + '_0', 'Badan', q(0.040 * s, -0.030, 0.165), q(0.125 * s, -0.030, 0.168))
        tulang(r, n + '_1', n + '_0', q(0.125 * s, -0.030, 0.168), q(0.255 * s, -0.005, 0.168))
        bb = dekat(r, n + '_0', n + '_1', pangkat=6)
        r.tabung([q(0.032 * s, -0.024, 0.163), q(0.085 * s, -0.036, 0.168), q(0.130 * s, -0.036, 0.168), q(0.200 * s, -0.022, 0.168)], [(0.024 * k, 0.012 * k), (0.022 * k, 0.010 * k), (0.017 * k, 0.008 * k), (0.004 * k, 0.003 * k)], hexa(sayap), BULU, bb, 10, sampel=12)
        for lap, (m, tz, wr) in enumerate(((13, 0.0, sayap), (10, 0.006, campur(hexa(sayap), hexa(garis), 0.35)))):
            for i in range(m):
                u = i / (m - 1)
                x0 = 0.045 + 0.155 * u
                buka = math.radians(-6 + 74 * u ** 1.9)
                pjg = ((0.105 + 0.045 * math.sin(u * 2.6)) if lap == 0 else 0.060 + 0.02 * u) * (0.9 + 0.1 * L)
                a = q(x0 * s, -0.030 + 0.012 * u, 0.166 + tz)
                b = a + q(math.sin(buka) * pjg * s, math.cos(buka) * pjg, -0.004)
                ww = hexa(wr) if isinstance(wr, str) else wr
                r.tabung([a, a * 0.5 + b * 0.5, b], [(0.012 * k, 0.0030 * k), (0.015 * k, 0.0026 * k), (0.005 * k, 0.0014 * k)], [ww, ww, hexa(garis)], BULU, bb, 8, (0, 0, 1), 7)
    for i in range(7):
        a = math.radians((i - 3) * 9)
        p = q(0, 0.070, 0.124 + 0.002 * abs(i - 3))
        b = p + q(math.sin(a) * 0.12 * L, math.cos(a) * 0.12 * L, -0.024)
        r.tabung([p, p * 0.45 + b * 0.55, b], [(0.010 * k, 0.004 * k), (0.015 * k, 0.003 * k), (0.012 * k, 0.0015 * k)], [hexa(sayap), hexa(sayap), hexa(garis)], BULU, 'EkorB', 8, (0, 0, 1), 7)


@M
def Merpati(r):
    burung(r, 1.45, '#aab0c0', '#5f8a86', '#8f96aa', '#4a5066', '#4a4650', '#c25a52', '#f0923a')


@M
def Gagak(r):
    burung(r, 2.0, '#2c2d3c', '#27283a', '#33354a', '#191a26', '#34343e', '#2c2c34', '#c7ccd8', 1.22)


# ---------- makhluk glitch ----------
def muka_jam(r, c, R, bobot, normal=(0, -1, 0), jarum='Jarum', angka=True):
    """Muka jam kecil dengan jarum bertulang sendiri."""
    c, n = np.asarray(c, float), satuan(normal)
    x = satuan(np.cross((0, 0, 1), -n))
    y = np.cross(-n, x)
    B = np.stack([x, np.cross(n, x), n], 1)
    putaran(r, c, [(R, -R * 0.1), (R, R * 0.06), (R * 0.88, R * 0.1), (R * 0.72, R * 0.1), (R * 0.4, R * 0.1), (0.0, R * 0.1)], '#fbf0d8', KAIN, bobot, 34, B)
    gelang(r, c + n * R * 0.06, R * 1.02, R * 0.115, '#c98f36', LOGAM, bobot, n, 36, 9)
    if angka:
        for i in range(12):
            a = math.pi / 6 * i
            e = x * math.sin(a) + y * math.cos(a)
            r.tabung([c + n * R * 0.115 + e * R * (0.70 if i % 3 else 0.62), c + n * R * 0.115 + e * R * 0.84], R * (0.022 if i % 3 else 0.036), hexa('#3a2a30'), LOGAM, bobot, 6)
    for i, (pj, a) in enumerate(((0.62, 0.55), (0.42, 3.3))):
        nm = f'{jarum}_{i}'
        d = x * math.sin(a) + y * math.cos(a)
        p = c + n * R * (0.17 + 0.05 * i)
        tulang(r, nm, bobot if isinstance(bobot, str) else 'Badan', p, p + n * R * 0.3)
        r.tabung([p - d * R * 0.12, p + d * R * pj * 0.72, p + d * R * pj], [(R * 0.040, R * 0.02), (R * 0.055, R * 0.02), (R * 0.004, R * 0.01)], hexa('#2a2030'), LOGAM, nm, 8, n, 6)
    r.bola(c + n * R * 0.24, R * 0.075, hexa('#c98f36'), LOGAM, bobot, 12, 8)


@M
def Lendir(r):
    ungu, tua, cy = '#4a2c92', '#2a1660', '#3fe6ff'
    H, R0 = 0.80, 0.50
    tulang(r, 'Badan', None, (0, 0, 0), (0, 0, 0.26))
    tulang(r, 'Tengah', 'Badan', (0, 0, 0.26), (0, 0, 0.54))
    tulang(r, 'Atas', 'Tengah', (0, 0, 0.54), (0, 0, 0.80))
    b = dekat(r, 'Badan', 'Tengah', 'Atas', pangkat=4)
    rng = np.random.default_rng(3)
    nu, nv = 48, 26
    V, C = [], []
    t = np.linspace(0, 1, nv)
    for v in t:
        z = H * math.sin(v * math.pi / 2) ** 1.04
        rr = R0 * (math.cos(v * math.pi / 2) ** 0.60) * 0.93 + 0.13 * math.exp(-(z / 0.050) ** 1.3)
        for j in range(nu):
            a = 2 * math.pi * j / nu
            g = 1 + 0.035 * math.sin(a * 3 + 1.1) + 0.030 * math.sin(a * 5 + z * 6) + math.exp(-(z / 0.06)) * 0.075 * math.sin(a * 7 + 0.4)
            V.append((rr * g * math.sin(a), -rr * g * math.cos(a) * 0.94, z + 0.012 * math.sin(a * 6) * v))
            w = campur(hexa(tua), hexa(ungu), float(halus(0.0, 0.6, z)))
            C.append(campur(w, hexa('#7a56d0'), float(halus(0.62, 0.80, z)) * 0.55))
    F = r.kisi((nv, nu), True)
    r.tambah(V, F, np.array(C), LOGAM, b)
    # Benjolan dan tetes yang meleleh
    for i in range(9):
        a = i * 2.4 + 0.5
        h = 0.12 + 0.42 * (i * 0.37 % 1)
        e = R0 * math.cos(math.asin(min(1, h / H))) ** 0.6 * 0.90
        if math.cos(a) > 0.55 and h > 0.2:
            continue
        s = 0.05 + 0.04 * (i * 0.61 % 1)
        r.bola((math.sin(a) * e, -math.cos(a) * e * 0.94, h), (s, s, s * 1.25), hexa(ungu), LOGAM, b, 14, 9)
    n = satuan((0, -1, 0.30))
    muka_jam(r, (0, -0.395, 0.50), 0.185, 'Tengah', n)
    # Mulut: rongga gelap bergigi cyan yang membuka saat menyerang
    tulang(r, 'Mulut', 'Badan', (0, -0.44, 0.215), (0, -0.52, 0.215))
    r.bola((0, -0.440, 0.205), (0.175, 0.060, 0.050), hexa('#140a30'), KAIN, 'Mulut', 24, 12)
    for i in range(7):
        x = (i - 3) * 0.045
        for s in (1, -1):
            if s < 0 and i % 2 == 0:
                continue
            r.tabung([(x, -0.488 + 0.5 * x * x * 4, 0.205 + s * 0.040), (x, -0.500 + 0.5 * x * x * 4, 0.205 + s * 0.006)], [0.016, 0.001], hexa('#a8f6ff'), NYALA, 'Mulut', 6)
    for i, (a, h, L) in enumerate(((62, 0.34, 0.16), (70, 0.27, 0.10), (-66, 0.42, 0.14), (-58, 0.22, 0.18), (150, 0.45, 0.16), (200, 0.30, 0.20), (120, 0.18, 0.14), (-128, 0.52, 0.12))):
        q = math.radians(a)
        e = R0 * math.cos(math.asin(h / H)) ** 0.6 * 0.955
        d = L / e / 2
        P = [(math.sin(q + k * d) * e, -math.cos(q + k * d) * e * 0.94, h) for k in (-1, -0.3, 0.3, 1)]
        r.tabung(P, [(0.012, 0.010), (0.016, 0.012), (0.004, 0.006)], hexa(cy), NYALA, b, 6, sampel=8)
    for i in range(5):
        a = 0.9 + i * 1.2566
        p = np.array([math.sin(a) * 0.62, -math.cos(a) * 0.56, 0.42 + 0.18 * math.sin(i * 2.1)])
        nm = f'Tetes_{i}'
        tulang(r, nm, 'Badan', p, p + [0, 0, 0.06])
        s = 0.034 + 0.018 * (i * 0.43 % 1)
        r.bola(p, (s, s, s * 1.35), hexa('#6a44c4'), LOGAM, nm, 14, 10)


@M
def Ngengat(r):
    ungu, tua, mg, em, gd = '#5a2468', '#3a1546', '#ff5fd8', '#a4703a', '#f2e2c0'
    z0 = 0.50
    tulang(r, 'Badan', None, (0, 0.02, z0 - 0.16), (0, 0, z0 + 0.02))
    tulang(r, 'Kepala', 'Badan', (0, 0, z0 + 0.04), (0, -0.04, z0 + 0.22))
    r.tabung([(0, 0.06, z0 - 0.30), (0, 0.04, z0 - 0.20), (0, 0.01, z0 - 0.08), (0, 0, z0 + 0.03), (0, 0, z0 + 0.08)], [0.020, 0.080, 0.118, 0.100, 0.070], hexa(ungu), BULU, dekat(r, 'Badan', 'Kepala'), 22, (0, -1, 0), 20)
    for l in range(4):   # bulu badan
        z, R, m = z0 + 0.05 - 0.075 * l, 0.098 + 0.012 * math.sin(l * 1.2), 16
        for i in range(m):
            a = 2 * math.pi * (i + 0.5 * (l % 2)) / m
            e = np.array([math.sin(a), -math.cos(a), 0])
            p = np.array([0, 0.01 + 0.012 * l, z]) + e * R * 0.92
            r.tabung([p, p + e * 0.024 + [0, 0, -0.030], p + e * 0.022 + [0, 0, -0.074]], [(0.022, 0.012), (0.020, 0.010), (0.002, 0.002)], hexa(ungu if l % 2 else '#6c3080'), BULU, 'Badan', 7, tuple(e), 5)
    c = np.array([0, -0.022, z0 + 0.165])
    r.bola(c, (0.128, 0.112, 0.110), hexa(ungu), BULU, 'Kepala', 24, 16)
    for i in range(18):
        a = 2 * math.pi * i / 18
        e = np.array([math.sin(a), -math.cos(a), 0])
        p = c + e * 0.085 + [0, 0, -0.075]
        r.tabung([p, p + e * 0.046 + [0, 0, -0.018], p + e * 0.066 + [0, 0, -0.052]], [(0.024, 0.013), (0.020, 0.010), (0.002, 0.002)], hexa('#7b3a8c'), BULU, 'Kepala', 7, (0, 0, 1), 5)
    for s in (1, -1):
        mata(r, c + [0.056 * s, -0.080, 0.006], 0.046, mg, (0.5 * s, -1, 0.05), pijar=True, miring=14)
        nm = 'SungutK' if s > 0 else 'SungutN'
        A = [c + [0.034 * s, -0.02, 0.095], c + [0.060 * s, -0.04, 0.165], c + [0.105 * s, -0.06, 0.215], c + [0.160 * s, -0.08, 0.215]]
        rantai(r, nm, A, 'Kepala')
        ab = dekat(r, nm + '_0', nm + '_1', nm + '_2')
        r.tabung(A, [0.010, 0.012, 0.010, 0.006], hexa(tua), BULU, ab, 8, sampel=16)
        r.bola(A[-1], 0.017, hexa(mg), NYALA, nm + '_2', 10, 8)
        # Empat sayap bermuka jam
        for atas in (True, False):
            nw = ('SayapA' if atas else 'SayapB') + ('K' if s > 0 else 'N')
            pk = np.array([0.055 * s, 0.055, z0 + (0.045 if atas else -0.05)])
            ar = satuan((s, 0.10, 0.62 if atas else -0.42))
            pj = 0.62 if atas else 0.40
            tulang(r, nw, 'Badan', pk, pk + ar * pj)
            samp = satuan(np.cross(ar, (0, 1, 0))) * (-s)      # sisi atas sayap
            nn = satuan(np.cross(ar, samp))
            if nn[1] > 0:
                nn = -nn
            tp = np.linspace(0, 1, 15)
            la = np.interp(tp, [0, 0.12, 0.4, 0.72, 0.92, 1], [0.02, 0.07, 0.13, 0.165, 0.12, 0.05]) * (1 if atas else 0.86)
            lb = np.interp(tp, [0, 0.12, 0.4, 0.72, 0.92, 1], [0.02, 0.08, 0.17, 0.205, 0.15, 0.06]) * (1 if atas else 0.92)
            m = 13
            L = np.zeros((15, m, 3))
            W = np.zeros((15, m, 4))
            for i in range(15):
                for j in range(m):
                    u = j / (m - 1)
                    d = la[i] * (1 - u) - lb[i] * u
                    gg = 1 + 0.05 * math.sin(i * 2.3 + j)
                    L[i, j] = pk + ar * pj * tp[i] * gg + samp * d + nn * (0.035 * math.sin(tp[i] * 3) + 0.018 * math.cos((u - 0.5) * 3))
                    pinggir = min(1 - tp[i], u, 1 - u) < 0.10 or i < 1
                    urat = j in (3, 6, 9) and tp[i] < 0.42
                    W[i, j] = hexa(em) if pinggir or urat else hexa(gd)
            Lb = L - nn * 0.008
            VV = np.concatenate([L.reshape(-1, 3), Lb.reshape(-1, 3)])
            FF = r.kisi((15, m)) + [tuple(q + 15 * m for q in f) for f in r.kisi((15, m), balik=True)]
            lp = [i * m for i in range(15)] + [14 * m + j for j in range(1, m)] + [i * m + m - 1 for i in range(13, -1, -1)] + list(range(m - 2, 0, -1))
            FF += [(a, b, b + 15 * m, a + 15 * m) for a, b in zip(lp, lp[1:] + lp[:1])]
            r.tambah(VV, FF, np.concatenate([W.reshape(-1, 4)] * 2), KAIN, nw)
            tepi = [L[i, 0] for i in range(15)] + [L[14, j] for j in range(1, m)] + [L[i, m - 1] for i in range(13, -1, -1)]
            r.tabung(tepi, [0.010, 0.014, 0.014, 0.010], hexa(em), LOGAM, nw, 7, tuple(nn), 44)
            cc = pk + ar * pj * 0.66 + nn * 0.045 - samp * (0.018 if atas else 0.02)
            Rj = 0.098 if atas else 0.066
            for sisi in ((1, -1)):
                p = cc + nn * (0.006 if sisi > 0 else -0.030)
                gelang(r, p, Rj, 0.0065, em, LOGAM, nw, nn, 26, 6)
                x, y = samp, ar
                for i in range(12):
                    a = math.pi / 6 * i
                    e = x * math.sin(a) + y * math.cos(a)
                    r.tabung([p + e * Rj * 0.76, p + e * Rj * 0.92], 0.0042, hexa('#5a3a2a'), LOGAM, nw, 5)
                for a, pjj in ((0.6, 0.72), (3.9, 0.5)):
                    e = x * math.sin(a) + y * math.cos(a)
                    r.tabung([p - e * Rj * 0.1, p + e * Rj * pjj], [0.0075, 0.003], hexa('#5a3a2a'), LOGAM, nw, 6)
        r.tabung([(0.045 * s, -0.075, z0 - 0.02), (0.085 * s, -0.130, z0 - 0.05), (0.060 * s, -0.150, z0 - 0.10)], [0.018, 0.013, 0.008], hexa(tua), BULU, 'Badan', 8, sampel=8)
    Q = []
    for i in range(22):
        t = i / 21
        a = 1.0 + t * 10.5
        Q.append((math.cos(a) * 0.052 * t, -0.112 - 0.012 * (1 - t), z0 - 0.09 + math.sin(a) * 0.052 * t))
    r.tabung(Q, [0.004, 0.0095, 0.008], hexa(mg), NYALA, 'Badan', 7, (0, -1, 0), 34)


@M
def Weker(r):
    em, em2, bt, cy = '#cf9238', '#9c6726', '#615e70', '#3fe6ff'
    zc, R = 0.62, 0.36
    tulang(r, 'Badan', None, (0, 0, 0.30), (0, 0, zc))
    tulang(r, 'Atas', 'Badan', (0, 0, zc + 0.30), (0, 0, zc + 0.46))
    RX = rot(90, 0, 0)
    putaran(r, (0, 0, zc), [(0.0, -0.235), (0.20, -0.225), (0.30, -0.18), (R, -0.08), (R * 1.015, 0.02), (R, 0.12), (0.325, 0.185), (0.300, 0.195), (0.0, 0.195)], em, LOGAM, 'Badan', 36, RX)
    for y, q in ((-0.08, 1.02), (0.10, 1.02)):
        gelang(r, (0, y, zc), R * q, 0.016, em2, LOGAM, 'Badan', (0, 1, 0), 36, 7)
    muka_jam(r, (0, -0.200, zc), 0.275, 'Badan')
    # Mata menyala marah di muka jam
    for s in (1, -1):
        r.bola((0.100 * s, -0.236, zc + 0.052), (0.040, 0.012, 0.024), hexa(cy), NYALA, 'Badan', 14, 9, rot(0, 24 * s, 0))
        r.tabung([(0.040 * s, -0.240, zc + 0.070), (0.150 * s, -0.236, zc + 0.122)], [(0.016, 0.008), (0.010, 0.006)], hexa('#2a2030'), LOGAM, 'Badan', 8)
        # bel
        nb = 'BelK' if s > 0 else 'BelN'
        d = satuan((0.62 * s, 0, 1))
        p = np.array([0.215 * s, 0, zc + 0.325])
        tulang(r, nb, 'Atas', p, p + d * 0.16)
        r.tabung([p - d * 0.04, p + d * 0.05], 0.020, hexa(em2), LOGAM, nb, 10)
        z = np.array([0, 0, 1.0])
        ang = math.degrees(math.atan2(d[0], d[2]))
        putaran(r, p + d * 0.05, [(0.135, 0.0), (0.138, 0.018), (0.128, 0.062), (0.092, 0.108), (0.040, 0.128), (0.0, 0.130)], em, LOGAM, nb, 26, rot(0, ang, 0))
        gelang(r, p + d * 0.062, 0.137, 0.010, em2, LOGAM, nb, d, 26, 6)
        r.bola(p + d * 0.192, 0.022, hexa(em2), LOGAM, nb, 10, 8)
        # kepalan batu yang melayang
        nt = 'TinjuK' if s > 0 else 'TinjuN'
        c = np.array([0.56 * s, -0.10, 0.50])
        tulang(r, nt, 'Badan', c, c + [0, 0, 0.15])
        rng = np.random.default_rng(11)
        for i, (x, y, zz, u) in enumerate(((0, 0, 0.03, 0.150), (-0.050, -0.105, 0.045, 0.066), (0.012, -0.120, 0.035, 0.068), (0.070, -0.100, 0.025, 0.062), (-0.095, -0.045, -0.05, 0.068), (0.04, 0.05, 0.12, 0.092), (0.02, -0.075, -0.075, 0.082), (-0.03, 0.09, -0.03, 0.090))):
            q = c + np.array([x * s, y, zz])
            a = r.n
            r.bola(q, (u, u * 0.95, u * 0.95), hexa(bt), KAIN, nt, 9, 6)
            V = np.concatenate(r.V)
            V[a:] += (rng.random((len(V) - a, 3)) - 0.5) * u * 0.30
            r.V = [V]
            warnai(r, a, lambda p, q=q, u=u: ('#8b879c', 0.6) if p[2] > q[2] + u * 0.35 else None)
        for P in (((-0.13, -0.07, 0.10), (-0.05, -0.145, 0.06), (0.02, -0.150, -0.01), (0.07, -0.15, -0.06)), ((0.02, -0.150, -0.01), (0.10, -0.115, 0.03), (0.155, -0.02, 0.06))):
            r.tabung([c + np.array([x * s, y, zz]) * 1.03 for x, y, zz in P], [0.007, 0.016, 0.006], hexa(cy), NYALA, nt, 6, (0, -1, 0), 12)
        # kaki batu
        nk = 'KakiK' if s > 0 else 'KakiN'
        p = np.array([0.155 * s, 0.0, 0.30])
        tulang(r, nk, 'Badan', p, (0.165 * s, -0.01, 0.02))
        r.tabung([p + [0, 0, 0.03], p + [0.008 * s, 0, -0.14]], [0.060, 0.070], hexa(em2), LOGAM, nk, 14)
        for x, y, zz, u in ((0.0, 0.02, 0.105, 0.105), (0.0, -0.085, 0.062, 0.080), (0.05, -0.03, 0.060, 0.075), (-0.045, -0.04, 0.058, 0.072)):
            a = r.n
            r.bola((0.165 * s + x * s, y, zz), (u, u, u * 0.80), hexa(bt), KAIN, nk, 9, 6)
            V = np.concatenate(r.V)
            V[a:] += (rng.random((len(V) - a, 3)) - 0.5) * u * 0.26
            V[a:, 2] = np.maximum(V[a:, 2], 0.0)
            r.V = [V]
        r.tabung([(0.13 * s, -0.12, 0.13), (0.17 * s, -0.145, 0.08), (0.15 * s, -0.17, 0.04)], [0.005, 0.012, 0.004], hexa(cy), NYALA, nk, 6, (0, -1, 0), 8)
    # palu dan pegangan
    r.tabung([(0, 0, zc + 0.33), (0, 0, zc + 0.47)], 0.014, hexa(em2), LOGAM, 'Atas', 9)
    r.tabung([(-0.045, 0, zc + 0.47), (0.045, 0, zc + 0.47)], 0.030, hexa(em), LOGAM, 'Atas', 14)
    r.tabung([(-0.115, 0, zc + 0.34), (-0.135, 0, zc + 0.56), (0, 0, zc + 0.645), (0.135, 0, zc + 0.56), (0.115, 0, zc + 0.34)], [0.020, 0.024, 0.026, 0.024, 0.020], hexa(em), LOGAM, 'Badan', 12, sampel=26)
    for P in (((0.30, -0.13, 0.80), (0.27, -0.185, 0.90), (0.20, -0.17, 0.96)), ((-0.33, -0.12, 0.52), (-0.36, -0.03, 0.44), (-0.33, 0.06, 0.37)), ((-0.24, -0.17, 0.90), (-0.17, -0.15, 0.965), (-0.13, -0.06, 0.985)), ((0.31, 0.11, 0.80), (0.36, 0.02, 0.70), (0.36, -0.05, 0.58))):
        r.tabung([np.array(p) for p in P], [0.005, 0.013, 0.004], hexa(cy), NYALA, 'Badan', 6, sampel=10)


def rakit(nama):
    r = Rakit()
    r.rng = np.random.default_rng(4)
    DAFTAR[nama](r)
    return r


if __name__ == '__main__':
    import time
    import susun
    a = sys.argv[sys.argv.index('--') + 1:]
    df, dp = a[:2]
    for nama in a[2:] or list(DAFTAR):
        t0 = time.time()
        susun.kosongkan()
        r = rakit(nama)
        V = np.concatenate(r.V)
        besar = max(np.ptp(V[:, 0]), np.ptp(V[:, 1]), V[:, 2].max())
        ob = susun.buat_mesh(r, nama, jarak_ao=besar * 0.12)
        ar = susun.buat_tulang(r, ob)
        os.makedirs(df, exist_ok=True)
        susun.ekspor(f'{df}/{nama}.fbx', [ar, ob])
        print(f'MAKHLUK {nama}: titik {len(ob.data.vertices)} segitiga {sum(len(p.vertices) - 2 for p in ob.data.polygons)} tulang {len(r.tulang)} tinggi {V[:, 2].max():.2f} panjang {np.ptp(V[:, 1]):.2f} waktu {time.time() - t0:.1f}s')
        if dp != '-':
            os.makedirs(dp, exist_ok=True)
            susun.pratinjau(f'{dp}/{nama}', ob, ar, sudut=(0, 40, 90, 180), tinggi=besar * 1.28, pose=False, garis=0.0012 * besar / 0.6, dekat=False)
