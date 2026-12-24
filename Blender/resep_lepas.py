"""Benda lepas yang bisa didorong, ditendang, dan terkena sihir: tong, peti, labu, bola, guci, kotak neon, bidak catur."""
import math
from bagian import *
from benda import campur

SEMUA = {}


def R(nama):
    def d(f):
        SEMUA['Lepas/' + nama] = f
        return f
    return d


K, L, D, H = PALET['kini'], PALET['lama'], PALET['depan'], PALET['hilang']


@R('Tong')
def _(b):
    tong(b, 0, 0, 0, K, 0.86)


@R('Peti')
def _(b):
    peti(b, 0, 0, 0, K, (0.68, 0.68, 0.68))


@R('Labu')
def _(b):
    n = 9
    for i in range(n if b.rinci else 5):
        a = 2 * math.pi * i / (n if b.rinci else 5)
        b.bola((math.cos(a) * 0.14, math.sin(a) * 0.14, 0.23), (0.17, 0.17, 0.225), 'Halus', b.ragam('#ea8430', 0.06), 12, 9)
    b.tabung([(0, 0, 0.42), (0.01, 0, 0.5), (0.06, 0.02, 0.56)], [0.04, 0.025], 'Kulit', '#6a7a3a', 7, 5)


@R('Bola')
def _(b):
    # Bola kain enam belah, dua warna.
    w = ('#e2504a', '#f7efdc', '#3f8fd0', '#f7efdc', '#f0b53c', '#f7efdc')
    n = 24
    for k in range(6):
        V, N, U, F = [], [], [], []
        m = 5
        for i in range(m):
            a = 2 * math.pi * (k + i / (m - 1)) / 6
            for j in range(11):
                t = math.pi * j / 10
                q = (math.sin(t) * math.cos(a), math.sin(t) * math.sin(a), math.cos(t))
                V.append((q[0] * 0.3, q[1] * 0.3, 0.3 + q[2] * 0.3)); N.append(q); U.append((i * 0.1, j * 0.1))
        for i in range(m - 1):
            for j in range(10):
                p = i * 11 + j
                F.append((p, p + 1, p + 12, p + 11))
        b.tambah('Halus', V, N, F, w[k], U)
    b.bola((0, 0, 0.595), (0.05, 0.05, 0.015), 'Halus', '#ffffff', 10, 5)
    b.bola((0, 0, 0.005), (0.05, 0.05, 0.015), 'Halus', '#ffffff', 10, 5)


@R('Ember')
def _(b):
    b.bubut((0, 0, 0), [(0, 0.01), (0.17, 0), (0.24, 0.36), (0.255, 0.37), (0.225, 0.36), (0.16, 0.05), (0, 0.05)], 'Kayu', K['kayu2'], 14)
    for z, r in ((0.07, 0.187), (0.28, 0.228)):
        b.bubut((0, 0, z), [(r, 0), (r + 0.012, 0), (r + 0.016, 0.035), (r, 0.035)], 'Logam', K['besi'], 14)
    b.tabung([(math.cos(a) * 0.24, 0, 0.34 + math.sin(a) * 0.2) for a in [math.pi * i / 8 for i in range(9)]], 0.011, 'Logam', K['besi'], 5, 16)


@R('Guci')
def _(b):
    b.bubut((0, 0, 0), [(0, 0), (0.13, 0), (0.24, 0.16), (0.27, 0.3), (0.21, 0.46), (0.11, 0.54), (0.1, 0.6), (0.15, 0.65), (0.12, 0.655), (0.075, 0.6), (0, 0.56)], 'Halus', '#b8643c', 18, sudut=70)
    b.bubut((0, 0, 0.27), [(0.268, -0.03), (0.276, 0), (0.268, 0.03)], 'Halus', '#efd9a8', 18)
    for s in (-1, 1):
        b.tabung([(s * 0.11, 0, 0.57), (s * 0.22, 0, 0.55), (s * 0.235, 0, 0.42)], 0.022, 'Halus', '#9a4e2e', 6, 7)


@R('PetiTua')
def _(b):
    peti(b, 0, 0, 0, L, (0.72, 0.6, 0.6))


@R('KotakNeon')
def _(b):
    s = 0.64
    b.kotak((0, 0, s / 2), (s, s, s), 'Logam', D['kayu2'], bevel=0.06)
    for nama, w in sisi(b, s, s):
        b.kotak((0, -0.004, s / 2), (s * 0.62, 0.03, s * 0.62), 'Logam', D['besi'], bevel=0.02)
        b.kotak((0, -0.02, s / 2), (s * 0.4, 0.02, 0.05), 'Pijar', D['pijar'], bevel=0.01)
        for x in (-1, 1):
            b.kotak((x * s * 0.4, -0.01, s / 2), (0.035, 0.03, s * 0.7), 'Pijar', D['pijar'], bevel=0.008)


@R('Kapsul')
def _(b):
    b.bubut((0, 0, 0), [(0, 0), (0.2, 0), (0.25, 0.05), (0.25, 0.18), (0.21, 0.2)], 'Logam', D['kayu2'], 16)
    b.bubut((0, 0, 0.2), [(0.2, 0), (0.2, 0.36)], 'Pijar', '#7ff0d0', 16)
    b.bubut((0, 0, 0.56), [(0.21, 0), (0.25, 0.02), (0.25, 0.14), (0.18, 0.2), (0, 0.21)], 'Logam', D['kayu2'], 16)
    for i in range(4):
        a = math.pi / 2 * i + 0.4
        b.balok((math.cos(a) * 0.215, math.sin(a) * 0.215, 0.18), (math.cos(a) * 0.215, math.sin(a) * 0.215, 0.6), 0.03, 'Logam', D['besi'], bevel=0)


@R('Bidak')
def _(b):
    b.bubut((0, 0, 0), [(0, 0), (0.26, 0), (0.27, 0.07), (0.21, 0.13), (0.2, 0.17), (0.13, 0.24), (0.09, 0.42), (0.1, 0.5), (0.17, 0.54), (0.17, 0.57), (0.1, 0.6)], 'Halus', '#f1e7ff', 18, sudut=50)
    b.bola((0, 0, 0.72), 0.155, 'Halus', '#f1e7ff', 16, 10)
    b.bubut((0, 0, 0.13), [(0.205, 0), (0.218, 0.02), (0.205, 0.04)], 'Logam', H['logam'], 18)


@R('Buku')
def _(b):
    w, d, h = 0.6, 0.78, 0.2
    b.kotak((0.01, 0, h / 2), (w - 0.05, d - 0.06, h - 0.05), 'Kain', '#f4ead2', bevel=0.01)
    for z in (0.015, h - 0.015):
        b.kotak((0, 0, z), (w, d, 0.03), 'Kain', H['kain'], bevel=0.012)
    b.kotak((-w / 2 + 0.01, 0, h / 2), (0.035, d, h), 'Kain', campur(H['kain'], '#000000', 0.2), bevel=0.015)
    for x in (-1, 1):
        for y in (-1, 1):
            b.kotak((x * (w / 2 - 0.05), y * (d / 2 - 0.05), h), (0.1, 0.1, 0.012), 'Logam', H['logam'], bevel=0.004)
    b.cincin((0.02, 0, h + 0.004), 0.13, 0.012, 'Logam', H['logam'], n=20, m=5)
