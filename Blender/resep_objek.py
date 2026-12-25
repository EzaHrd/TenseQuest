"""Benda permainan: muka jam, roda gigi, lonceng, kristal kata, pecahan waktu, jam teleport, dan papan petunjuk.

Muka jam, roda, kristal, dan pecahan berpusat di titik (0, 0, 0). Lonceng dan lentera menggantung dari titik itu.
"""
import math
import numpy as np
from bagian import *
from benda import campur, hexa, satuan

P = PALET['kini']
EMAS, EMAS2, BESI, GADING = '#d9a441', '#b57d2c', '#3b3a44', '#fbf3df'
SEMUA = {}


def R(nama):
    def d(f):
        SEMUA['Objek/' + nama] = f
        return f
    return d


ROMAWI = {1: 'I', 2: 'II', 3: 'III', 4: 'IV', 5: 'V', 6: 'VI', 7: 'VII', 8: 'VIII', 9: 'IX', 10: 'X', 11: 'XI', 12: 'XII'}


def romawi(b, teks, x, z, s, sudut, warna, bahan='Logam', y=-0.062):
    """Angka Romawi dari batang tipis, tegak menghadap pusat."""
    lebar = {'I': 0.34, 'V': 0.72, 'X': 0.72}
    w = sum(lebar[c] for c in teks) * s
    with b.di((x, y, z), (0, sudut, 0)):
        k = -w / 2
        for c in teks:
            m = k + lebar[c] * s / 2
            g = [(m, m)] if c == 'I' else [(m - 0.24 * s, m), (m + 0.24 * s, m)] if c == 'V' else [(m - 0.22 * s, m + 0.22 * s), (m + 0.22 * s, m - 0.22 * s)]
            for i, (a, e) in enumerate(g):
                b.balok((a, 0, s * 0.5), (e, 0, -s * 0.5), 0.012, bahan, warna, lebar=s * (0.15 if i == 0 or c == 'I' else 0.08), atas=(0, 1, 0), bevel=0)
            k += lebar[c] * s


@R('MukaJam')
def _(b):
    r = 0.70
    b.silinder((0, 0.05, 0), r, r, 0.09, 'Halus', GADING, 40, (90, 0, 0))
    b.silinder((0, 0.12, 0), r * 1.02, r * 1.02, 0.09, 'Kayu', '#6b4a35', 32, (90, 0, 0))
    b.cincin((0, -0.02, 0), r * 1.03, 0.075, 'Logam', EMAS, (90, 0, 0), 44, 10)
    b.cincin((0, -0.075, 0), r * 1.03, 0.022, 'Logam', EMAS2, (90, 0, 0), 44, 6)
    b.cincin((0, -0.045, 0), r * 0.62, 0.007, 'Logam', EMAS2, (90, 0, 0), 36, 5)
    b.cincin((0, -0.045, 0), r * 0.92, 0.007, 'Logam', EMAS2, (90, 0, 0), 40, 5)
    for i in range(1, 13):
        a = math.radians(30 * i)
        romawi(b, ROMAWI[i], math.sin(a) * r * 0.77, math.cos(a) * r * 0.77, r * 0.18, 30 * i, '#3a2c30', y=-0.045)
    for i in range(4):
        a = math.pi / 2 * i
        with b.di((math.sin(a) * r * 1.16, -0.02, math.cos(a) * r * 1.16), (0, math.degrees(a), 0)):
            b.bola((0, 0, 0.0), 0.052, 'Logam', EMAS, 12, 8)
            b.bubut((0, 0, 0.03), [(0.03, 0), (0.05, 0.03), (0.0, 0.13)], 'Logam', EMAS, 10)
            for s in (-1, 1):
                b.tabung([(0, 0, 0), (0.07 * s, 0, 0.03), (0.085 * s, 0, 0.085)], [0.026, 0.02, 0.008], 'Logam', EMAS, 7, 7)


def _jarum(b, pj, lb, warna='#2f3f78'):
    b.lempeng([(-lb * 0.5, -0.10), (lb * 0.5, -0.10), (lb * 0.45, pj * 0.45), (lb * 1.25, pj * 0.62), (0, pj), (-lb * 1.25, pj * 0.62), (-lb * 0.45, pj * 0.45)], 0.022, 'Logam', warna, (0, -0.075, 0), bevel=0.004)
    b.silinder((0, -0.04, 0), 0.05, 0.05, 0.06, 'Logam', EMAS, 16, (90, 0, 0))


@R('JarumJam')
def _(b):
    _jarum(b, 0.36, 0.062)


@R('JarumMenit')
def _(b):
    with b.di((0, -0.03, 0)):
        _jarum(b, 0.56, 0.042)


@R('Roda')
def _(b):
    b.gir((0, 0, 0), 0.86, 16, 0.15, 'Logam', EMAS, jari=6, tinggi_gigi=0.13, dalam=0.76)
    for y in (-0.075, 0.075):
        b.cincin((0, y, 0), 0.64, 0.02, 'Logam', EMAS2, (90, 0, 0), 32, 6)
        b.cincin((0, y, 0), 0.12, 0.03, 'Logam', EMAS2, (90, 0, 0), 20, 6)
    for i in range(6):
        a = math.pi / 3 * (i + 0.5)
        b.bola((math.cos(a) * 0.64, -0.08, math.sin(a) * 0.64), 0.03, 'Logam', EMAS, 8, 5)


@R('Lonceng')
def _(b):
    b.cincin((0, 0, -0.02), 0.075, 0.022, 'Logam', BESI, (90, 0, 0), 16, 6)
    b.kotak((0, 0, -0.13), (0.62, 0.13, 0.11), 'Kayu', '#7a4a2c', bevel=0.03)
    for s in (-1, 1):
        b.kotak((0.26 * s, 0, -0.13), (0.05, 0.15, 0.13), 'Logam', BESI, bevel=0.01)
        b.cincin((0.05 * s, 0, -0.21), 0.05, 0.018, 'Logam', EMAS2, (0, 90, 0), 14, 6)
    p = [(0.0, -0.23), (0.10, -0.24), (0.155, -0.275), (0.185, -0.36), (0.205, -0.50), (0.245, -0.64), (0.315, -0.75), (0.365, -0.80), (0.365, -0.835), (0.32, -0.835), (0.21, -0.66), (0.165, -0.42), (0.0, -0.34)]
    b.bubut((0, 0, 0), p[::-1], 'Logam', EMAS, 30, sudut=50)
    for z, r in ((-0.30, 0.168), (-0.62, 0.240), (-0.66, 0.256), (-0.775, 0.340)):
        b.cincin((0, 0, z), r, 0.012, 'Logam', EMAS2, (0, 0, 0), 30, 5)
    b.tabung([(0, 0, -0.40), (0.02, 0, -0.80)], [0.016, 0.02], 'Logam', BESI, 6)
    b.bola((0.02, 0, -0.86), 0.055, 'Logam', BESI, 12, 8)


@R('Lentera')
def _(b):
    for i in range(3):
        b.cincin((0, 0, -0.03 - 0.055 * i), 0.026, 0.009, 'Logam', BESI, (90, 0, 90 * (i % 2)), 10, 5)
    lentera(b, 0, 0, -0.80, P, 1.45)
    b.bubut((0, 0, -0.86), [(0, -0.05), (0.03, -0.03), (0.06, 0.02), (0, 0.04)], 'Logam', EMAS2, 8)


@R('Pecahan')
def _(b):
    """Jam pasir kecil berisi sisa waktu."""
    for s in (-1, 1):
        b.silinder((0, 0, 0.30 * s - 0.03), 0.21, 0.21, 0.06, 'Logam', EMAS, 26, bevel=0.018)
        b.silinder((0, 0, 0.345 * s - 0.018), 0.16, 0.16, 0.036, 'Logam', EMAS2, 22, bevel=0.012)
        b.bola((0, 0, 0.385 * s), 0.035, 'Logam', EMAS, 10, 6)
    for i in range(4):
        a = math.pi / 2 * (i + 0.5)
        x, y = math.cos(a) * 0.165, math.sin(a) * 0.165
        b.bubut((x, y, -0.28), [(0.022, 0), (0.014, 0.05), (0.018, 0.14), (0.026, 0.28), (0.018, 0.42), (0.014, 0.51), (0.022, 0.56)], 'Logam', EMAS, 8)
    kaca = [(0.05, -0.27), (0.125, -0.24), (0.14, -0.16), (0.10, -0.07), (0.022, 0.0), (0.10, 0.07), (0.14, 0.16), (0.125, 0.24), (0.05, 0.27)]
    b.bubut((0, 0, 0), kaca, 'Kaca', '#dff6ff', 20, sudut=80)
    b.bubut((0, 0, 0), [(0, -0.262), (0.115, -0.235), (0.124, -0.17), (0.07, -0.125), (0, -0.10)], 'Pijar', '#ffcf5a', 16, sudut=70)
    b.bubut((0, 0, 0), [(0, 0.004), (0.016, 0.01), (0.085, 0.07), (0.112, 0.12), (0, 0.10)], 'Pijar', '#ffcf5a', 16, sudut=70)
    b.tabung([(0, 0, 0.01), (0, 0, -0.12)], [0.005, 0.005], 'Pijar', '#ffe08a', 5)


@R('KristalKata')
def _(b):
    b.bubut((0, 0, 0), [(0, -0.44), (0.155, -0.17), (0.19, 0.04), (0.14, 0.23), (0, 0.44)], 'Kristal', '#f4fbff', 7, segi=True)
    P_ = []
    for i in range(34):
        u = i / 33
        z = -0.27 + 0.54 * u
        a = u * 2 * math.pi * 1.75
        r = 0.205 + 0.02 * math.sin(u * 9) - 0.075 * abs(2 * u - 1) ** 2
        P_.append((math.cos(a) * r, math.sin(a) * r, z))
    b.tabung(P_, [0.008, 0.026, 0.030, 0.026, 0.008], 'Logam', EMAS, 8, 60)


@R('Kristal')
def _(b):
    """Kristal dunia di atas altar; warnanya diberi oleh permainan."""
    b.bubut((0, 0, 0), [(0, -0.62), (0.22, -0.24), (0.30, 0.06), (0.20, 0.34), (0, 0.62)], 'Kristal', '#ffffff', 8, segi=True)
    for i in range(4):
        a = math.pi / 2 * i + 0.4
        with b.di((math.cos(a) * 0.36, math.sin(a) * 0.36, -0.12 + 0.12 * (i % 2)), (0, 0, 0)):
            b.bubut((0, 0, 0), [(0, -0.20), (0.06, -0.03), (0.055, 0.05), (0, 0.20)], 'Kristal', '#ffffff', 6, segi=True)
    with b.bagian('Gelang', (0, 0, 0), 'z', 40):
        b.cincin((0, 0, 0), 0.50, 0.018, 'Logam', EMAS, (18, 0, 0), 40, 6)
        for i in range(12):
            a = math.pi / 6 * i
            with b.di((0, 0, 0), (18, 0, 0)):
                b.kotak((math.cos(a) * 0.50, math.sin(a) * 0.50, 0), (0.05, 0.022, 0.05), 'Logam', EMAS2, (0, 0, math.degrees(a)), 0.006)


@R('Teleport')
def _(b):
    """Gerbang jam: cincin batu berangka, pusaran cahaya, dan tiga anak tangga."""
    for i, (w, d) in enumerate(((2.7, 1.5), (2.25, 1.2), (1.8, 0.92))):
        b.kotak((0, 0, 0.07 + 0.14 * i), (w, d, 0.16), 'Batu', campur(P['batu'], P['batu2'], 0.5 * (i % 2)), bevel=0.04, bagi=0.5)
    zc, r = 1.52, 1.0
    n = 18
    for i in range(n):
        a = 2 * math.pi * (i + 0.5) / n
        with b.di((math.sin(a) * r, 0, zc + math.cos(a) * r), (0, math.degrees(a), 0)):
            b.kotak((0, 0, 0), (2 * math.pi * r / n * 1.02, 0.40, 0.30), 'Batu', P['batu'], bevel=0.035, runcing=(1.14, 1), ragam=0.12)
    for y in (-0.19, 0.19):
        b.cincin((0, y, zc), r * 0.845, 0.028, 'Logam', EMAS, (90, 0, 0), 44, 7)
        b.cincin((0, y, zc), r * 1.0, 0.012, 'Pijar', '#6ff0ff', (90, 0, 0), 44, 5)
    for a in (0, 90, 270):
        q = math.radians(a)
        with b.di((math.sin(q) * 1.16, 0, zc + math.cos(q) * 1.16), (0, a, 0)):
            b.kotak((0, 0, 0), (0.30, 0.46, 0.30), 'Logam', EMAS, (0, 45, 0), 0.03)
            for y in (-0.24, 0.24):
                b.bubut((0, y, 0), [(0, -0.12), (0.09, 0), (0, 0.12)], 'Kristal', '#8ff4ff', 4, segi=True)
    b.silinder((0, 0.02, zc), r * 0.83, r * 0.83, 0.04, 'Pijar', '#1d7fae', 40, (90, 0, 0), bevel=0.002)
    with b.bagian('Pusaran', (0, -0.05, zc), 'y', 36):
        for k in range(5):
            Q = [(math.cos(t * 3.6 + k * 1.2566) * r * 0.80 * t, 0, math.sin(t * 3.6 + k * 1.2566) * r * 0.80 * t) for t in np.linspace(0.06, 1, 12)]
            b.tabung(Q, [0.012, 0.045, 0.035, 0.008], 'Pijar', '#9ff6ff', 5, 18)
        b.bola((0, 0, 0), 0.10, 'Pijar', '#eaffff', 12, 8)
    for i in range(1, 13):
        a = math.radians(30 * i)
        romawi(b, ROMAWI[i], math.sin(a) * r * 0.70, zc + math.cos(a) * r * 0.70, 0.15, 30 * i, '#e6ffff', 'Pijar', -0.09)


@R('Meteor')
def _(b):
    b.batu((0, 0, 0), (0.85, 0.8, 0.8), '#5a4038', benih=5)
    for i in range(16):
        a, h = i * 2.4, -0.8 + 1.6 * i / 15
        q = np.array([math.cos(a) * math.sqrt(1 - h * h), math.sin(a) * math.sqrt(1 - h * h), h]) * 0.36
        b.bola(tuple(q), (0.07, 0.07, 0.07), 'Pijar', '#ff8a2a', 8, 5)
    for i in range(9):
        a = 2 * math.pi * i / 9
        c, s = math.cos(a) * 0.30, math.sin(a) * 0.30
        L = 1.3 + 0.5 * (i % 3)
        b.tabung([(0.1, c, s), (-0.5, c * 1.1, s * 1.1), (-L, c * 0.5, s * 0.5)], [0.15, 0.13, 0.01], 'Pijar', '#ffb03a' if i % 2 else '#ff6a22', 7, 9)


def _loyang(b):
    b.kotak((0, 0, 0.03), (0.66, 0.44, 0.05), 'Logam', BESI, bevel=0.015)
    for x, y, u in ((0, 0.23, (0.70, 0.03, 0.13)), (0, -0.23, (0.70, 0.03, 0.13)), (0.34, 0, (0.03, 0.46, 0.13)), (-0.34, 0, (0.03, 0.46, 0.13))):
        b.kotak((x, y, 0.08), u, 'Logam', BESI, bevel=0.01)
    for s in (-1, 1):
        b.tabung([(0.35 * s, -0.09, 0.12), (0.43 * s, -0.07, 0.13), (0.43 * s, 0.07, 0.13), (0.35 * s, 0.09, 0.12)], 0.014, 'Logam', BESI, 6, 10)


@R('Adonan')
def _(b):
    _loyang(b)
    b.bola((0, 0, 0.09), (0.27, 0.17, 0.14), 'Halus', '#f3e6cd', 20, 10)


@R('Roti')
def _(b):
    _loyang(b)
    b.bola((0, 0, 0.10), (0.29, 0.18, 0.18), 'Halus', '#c9803a', 22, 11)
    for i in range(-2, 3):
        x = i * 0.10
        k = math.sqrt(max(0, 1 - (x / 0.29) ** 2))
        b.tabung([(x - 0.03, -0.12 * k, 0.10 + 0.13 * k), (x, 0, 0.105 + 0.175 * k), (x + 0.03, 0.12 * k, 0.10 + 0.13 * k)], [0.006, 0.020, 0.006], 'Halus', '#f2cf8c', 6, 9)


@R('Penunjuk')
def _(b):
    """Papan petunjuk: papan kayu beratap kecil dengan catatan tertempel."""
    for s in (-1, 1):
        b.kotak((0.46 * s, 0, 0.75), (0.09, 0.09, 1.5), 'Kayu', P['kayu'], (0, 1.0 * s, 0), 0.02)
        b.kotak((0.46 * s, 0, 0.05), (0.15, 0.15, 0.12), 'Batu', P['batu'], bevel=0.03)
    b.kotak((0, 0, 0.98), (0.88, 0.05, 0.66), 'Kayu', '#a97b50', bevel=0.01, bagi=0.22)
    for z in (0.63, 1.33):
        b.kotak((0, -0.01, z), (0.96, 0.08, 0.07), 'Kayu', P['kayu'], bevel=0.015)
    for s in (-1, 1):
        b.kotak((0, 0.10 * s, 1.52), (1.16, 0.28, 0.045), 'Genteng', P['atap'], (-34 * s, 0, 0), 0.012)
    b.kotak((0, 0, 1.60), (1.18, 0.07, 0.06), 'Kayu', P['kayu'], bevel=0.015)
    for x, z, w, h, r, c in ((-0.22, 1.02, 0.30, 0.40, -4, '#fbf0d2'), (0.16, 1.10, 0.26, 0.24, 5, '#f4e2b8'), (0.20, 0.82, 0.30, 0.20, -3, '#fff6e0')):
        b.kotak((x, -0.033, z), (w, 0.008, h), 'Halus', c, (0, r, 0), 0.0)
        b.bola((x, -0.042, z + h * 0.42), 0.016, 'Logam', '#c8453c', 8, 5)
        for i in range(int(h / 0.055) - 1):
            b.kotak((x, -0.039, z + h * 0.30 - i * 0.05), (w * (0.72 if i % 3 != 2 else 0.45), 0.004, 0.010), 'Halus', '#7a6350', (0, r, 0), 0)
    b.cincin((-0.24, -0.05, 0.86), 0.060, 0.012, 'Logam', EMAS, (90, 0, 0), 20, 6)
    b.balok((-0.195, -0.05, 0.815), (-0.13, -0.05, 0.75), 0.022, 'Kayu', '#6b3f28')


@R('Surat')
def _(b):
    b.kotak((0, 0, 0), (0.62, 0.035, 0.42), 'Halus', '#f3e2bd', bevel=0.012)
    b.lempeng([(-0.30, 0.20), (0.0, -0.03), (0.30, 0.20)], 0.012, 'Halus', '#e6cd9c', (0, -0.028, 0), bevel=0.003)
    for s in (-1, 1):
        b.balok((-0.30 * s, -0.02, -0.20), (-0.05 * s, -0.02, 0.0), 0.006, 'Halus', '#d2b684', bevel=0)
    b.silinder((0, -0.026, -0.02), 0.075, 0.07, 0.024, 'Halus', '#b8262c', 18, (90, 0, 0), bevel=0.008)
    b.cincin((0, -0.050, -0.02), 0.045, 0.006, 'Halus', '#8a1a20', (90, 0, 0), 16, 5)


@R('Gantungan')
def _(b):
    """Gawang kayu tempat lonceng atau lentera berayun; kaitnya setinggi 2,85 m."""
    for s in (-1, 1):
        b.kotak((1.15 * s, 0, 0.09), (0.42, 0.62, 0.18), 'Batu', P['batu'], bevel=0.04)
        b.kotak((1.15 * s, 0, 1.55), (0.17, 0.17, 2.9), 'Kayu', P['kayu'], bevel=0.025)
        b.balok((1.12 * s, 0, 2.25), (0.55 * s, 0, 2.90), 0.11, 'Kayu', P['kayu'], bevel=0.02)
        for y in (-1, 1):
            b.balok((1.15 * s, 0.27 * y, 0.15), (1.15 * s, 0.05 * y, 0.95), 0.09, 'Kayu', P['kayu'], bevel=0.015)
        b.kotak((1.15 * s, 0, 2.55), (0.21, 0.21, 0.07), 'Logam', BESI, bevel=0.01)
    b.kotak((0, 0, 2.99), (2.75, 0.20, 0.19), 'Kayu', P['kayu'], bevel=0.03)
    for s in (-1, 1):
        b.kotak((0, 0.15 * s, 3.17), (2.95, 0.40, 0.05), 'Genteng', P['atap'], (-30 * s, 0, 0), 0.012)
    b.kotak((0, 0, 3.27), (3.0, 0.09, 0.07), 'Kayu', P['kayu'], bevel=0.015)
    b.cincin((0, 0, 2.87), 0.055, 0.018, 'Logam', BESI, (90, 0, 0), 14, 6)


@R('DudukanRoda')
def _(b):
    """Rangka penyangga dua roda gigi; porosnya setinggi 1,1 m dan 1,45 m."""
    b.kotak((0.78, 0.30, 0.08), (2.9, 0.46, 0.16), 'Batu', P['batu'], bevel=0.04)
    for x, z in ((0, 1.10), (1.55, 1.45)):
        for s in (-1, 1):
            b.balok((x + 0.36 * s, 0.30, 0.14), (x, 0.30, z + 0.10), 0.13, 'Kayu', P['kayu'], bevel=0.02)
        b.balok((x - 0.21, 0.30, 0.58), (x + 0.21, 0.30, 0.58), 0.08, 'Kayu', P['kayu'], bevel=0.01)
        b.silinder((x, 0.14, z), 0.07, 0.07, 0.42, 'Logam', BESI, 14, (90, 0, 0))
        b.silinder((x, 0.30, z), 0.16, 0.16, 0.18, 'Logam', EMAS2, 18, (90, 0, 0), bevel=0.02)


@R('TiangJam')
def _(b):
    """Tiang besi jam jalan, tinggi 2 m sampai bawah muka jam."""
    b.bubut((0, 0, 0), [(0.0, 0), (0.30, 0), (0.30, 0.10), (0.24, 0.14), (0.20, 0.36), (0.13, 0.44), (0.10, 0.52), (0.075, 0.70), (0.065, 1.55), (0.085, 1.62), (0.12, 1.66), (0.085, 1.72), (0.075, 2.02), (0, 2.02)], 'Logam', BESI, 18, sudut=40)
    for z in (0.44, 1.66):
        b.cincin((0, 0, z), 0.125, 0.016, 'Logam', EMAS, (0, 0, 0), 22, 6)
    for s in (-1, 1):
        b.tabung([(0.07 * s, 0, 1.70), (0.26 * s, 0, 1.74), (0.34 * s, 0, 1.90), (0.26 * s, 0, 2.0), (0.20 * s, 0, 1.92)], [0.024, 0.022, 0.018, 0.012], 'Logam', BESI, 7, 18)


# -- senjata pemain: titik genggam di (0, 0, 0), ujungnya ke atas ------------------------
BIRU = '#8fe6ff'


@R('Pedang')
def _(b):
    """Pedang Detik: bilahnya berbentuk jarum menit, pelindung tangannya setengah roda gigi."""
    bilah = [(-0.045, 0.13), (0.045, 0.13), (0.040, 0.58), (0.072, 0.70), (0.0, 1.05), (-0.072, 0.70), (-0.040, 0.58)]
    b.lempeng(bilah, 0.026, 'Logam', '#dfe9f6', (0, -0.013, 0), bevel=0.011)
    for y in (-0.0155, 0.0115):
        b.lempeng([(-0.012, 0.16), (0.012, 0.16), (0.010, 0.60), (0.024, 0.70), (0.0, 0.90), (-0.024, 0.70), (-0.010, 0.60)], 0.004, 'Pijar', BIRU, (0, y, 0), bevel=0)
    b.gir((0, 0, 0.105), 0.088, 12, 0.05, 'Logam', EMAS, jari=4, tinggi_gigi=0.018, dalam=0.70)
    b.silinder((0, 0.034, 0.105), 0.050, 0.050, 0.068, 'Halus', GADING, 22, (90, 0, 0), bevel=0.006)
    for y in (-0.035, 0.035):
        b.cincin((0, y, 0.105), 0.050, 0.008, 'Logam', EMAS2, (90, 0, 0), 22, 6)
    for s in (-1, 1):
        b.balok((0, 0.037 * s, 0.105), (0.0, 0.037 * s, 0.140), 0.006, 'Logam', '#2f3f78', bevel=0)
        b.balok((0, 0.037 * s, 0.105), (0.022, 0.037 * s, 0.095), 0.006, 'Logam', '#2f3f78', bevel=0)
        b.tabung([(0.07 * s, 0, 0.10), (0.13 * s, 0, 0.105), (0.165 * s, 0, 0.145)], [0.020, 0.016, 0.006], 'Logam', EMAS, 8, 9)
    b.silinder((0, 0, -0.095), 0.018, 0.020, 0.165, 'Kayu', '#3a4f9a', 12, bevel=0.003)
    for i in range(5):
        b.cincin((0, 0, -0.075 + i * 0.032), 0.020, 0.0045, 'Logam', EMAS2, (10, 0, 0), 14, 5)
    b.bubut((0, 0, -0.095), [(0, -0.052), (0.020, -0.040), (0.030, -0.018), (0.020, 0.0), (0, 0.004)], 'Logam', EMAS, 14)
    b.bola((0, 0, -0.150), 0.012, 'Pijar', BIRU, 10, 6)


@R('TongkatJam')
def _(b):
    """Tongkat sihir berkepala jam; jarumnya bercahaya."""
    b.tabung([(0, 0, -0.62), (0.006, 0, -0.2), (-0.004, 0, 0.3), (0, 0, 0.70)], [0.017, 0.021, 0.021, 0.024], 'Kayu', '#6b4330', 10, 16)
    b.bubut((0, 0, -0.62), [(0, -0.07), (0.016, -0.045), (0.026, -0.01), (0.026, 0.05), (0.020, 0.06), (0, 0.06)], 'Logam', EMAS, 12)
    for z in (-0.12, 0.13, 0.52):
        b.cincin((0, 0, z), 0.024, 0.008, 'Logam', EMAS, (0, 0, 0), 14, 6)
    for i in range(6):
        b.cincin((0, 0, -0.085 + i * 0.035), 0.0225, 0.005, 'Kain', '#3a4f9a', (8, 0, 0), 12, 5)
    b.bubut((0, 0, 0.66), [(0, 0), (0.030, 0.0), (0.046, 0.035), (0.030, 0.07), (0, 0.075)], 'Logam', EMAS, 14)
    for s in (-1, 1):
        b.tabung([(0.02 * s, 0, 0.70), (0.15 * s, 0, 0.72), (0.225 * s, 0, 0.86), (0.215 * s, 0, 1.01), (0.15 * s, 0, 1.11)], [0.016, 0.019, 0.017, 0.012, 0.004], 'Logam', EMAS, 8, 18)
    r, z = 0.150, 0.90
    b.silinder((0, 0.022, z), r, r, 0.044, 'Halus', GADING, 32, (90, 0, 0), bevel=0.008)
    b.gir((0, 0, z), r * 1.15, 16, 0.034, 'Logam', EMAS2, jari=0, tinggi_gigi=0.022, dalam=0.86)
    for y in (-0.024, 0.024):
        b.cincin((0, y, z), r, 0.013, 'Logam', EMAS, (90, 0, 0), 32, 7)
    for s in (-1, 1):
        for i in range(12):
            a = math.radians(30 * i)
            k = 0.030 if i % 3 == 0 else 0.018
            b.balok((math.sin(a) * r * 0.86, 0.025 * s, z + math.cos(a) * r * 0.86), (math.sin(a) * (r * 0.86 - k), 0.025 * s, z + math.cos(a) * (r * 0.86 - k)), 0.007, 'Logam', '#3a2c30', bevel=0)
        b.balok((0, 0.029 * s, z), (0, 0.029 * s, z + r * 0.70), 0.012, 'Pijar', BIRU, bevel=0)
        b.balok((0, 0.029 * s, z), (r * 0.42, 0.029 * s, z - r * 0.18), 0.014, 'Pijar', BIRU, bevel=0)
        b.bola((0, 0.029 * s, z), 0.016, 'Logam', EMAS, 10, 6)
    b.bubut((0, 0, z + r * 1.12), [(0, 0), (0.026, 0.045), (0.032, 0.08), (0.022, 0.12), (0, 0.19)], 'Pijar', BIRU, 6, segi=True)


# -- benda serangan boss -----------------------------------------------------------------
@R('Drone')
def _(b):
    """Pesawat jaga kecil dari Future; matanya di depan (-Y)."""
    b.bola((0, 0, 0), (0.30, 0.28, 0.23), 'Halus', '#e9f2fb', 24, 14)
    b.cincin((0, 0, 0), 0.315, 0.030, 'Logam', '#42587a', (0, 0, 0), 30, 8)
    b.silinder((0, -0.21, 0.01), 0.135, 0.125, 0.09, 'Logam', '#26344e', 24, (90, 0, 0), bevel=0.02)
    b.silinder((0, -0.29, 0.01), 0.085, 0.080, 0.02, 'Pijar', '#ff5a7a', 22, (90, 0, 0), bevel=0.006)
    for i in range(3):
        a = math.radians(90 + 120 * i)
        x, y = math.cos(a) * 0.46, math.sin(a) * 0.46
        b.balok((math.cos(a) * 0.27, math.sin(a) * 0.27, 0.03), (x, y, 0.08), 0.05, 'Logam', '#42587a', bevel=0.012)
        b.silinder((x, y, 0.04), 0.115, 0.115, 0.05, 'Logam', '#26344e', 18, bevel=0.012)
        b.silinder((x, y, 0.030), 0.085, 0.085, 0.012, 'Pijar', '#58e6ff', 18, bevel=0.003)
    b.tabung([(0, 0.02, 0.21), (0, 0.05, 0.36)], [0.012, 0.007], 'Logam', '#42587a', 6)
    b.bola((0, 0.05, 0.37), 0.022, 'Pijar', '#ff5a7a', 10, 6)


@R('Reruntuhan')
def _(b):
    """Bongkahan tembok kuno yang dilempar Malakor."""
    b.kotak((0, 0, 0), (0.62, 0.50, 0.42), 'Batu', '#c9ae88', (8, 12, 5), 0.07, goyang=0.05)
    b.kotak((0.20, 0.04, 0.24), (0.36, 0.40, 0.24), 'Batu', '#b89a72', (-10, 18, 30), 0.06, goyang=0.04)
    b.kotak((-0.24, -0.06, -0.14), (0.30, 0.36, 0.28), 'Batu', '#d4bd98', (14, -8, 22), 0.05, goyang=0.04)
    b.kotak((0.02, -0.26, 0.04), (0.26, 0.03, 0.20), 'Pijar', '#ffb14a', (8, 12, 5), 0.01)


@R('Serpihan')
def _(b):
    """Pecahan kristal runcing dari Lost Timeline."""
    b.bubut((0, 0, 0), [(0, -0.22), (0.10, -0.06), (0.12, 0.10), (0.07, 0.34), (0, 0.72)], 'Kristal', '#e9d8ff', 6, segi=True)
    b.bubut((0.10, 0.02, -0.04), [(0, -0.12), (0.05, -0.02), (0.05, 0.08), (0, 0.30)], 'Kristal', '#d6b8ff', 5, (0, 24, 0), segi=True)
