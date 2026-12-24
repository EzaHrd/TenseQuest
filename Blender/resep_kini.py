"""Present World dan Clockwork Town."""
import math
import numpy as np
from bagian import *
from benda import campur, hexa, satuan

P = PALET['kini']
SEMUA = {}


def R(nama):
    def d(f):
        SEMUA[nama] = f
        return f
    return d


# ---------- rumah desa ----------
@R('Bangunan/Present_Rumah')
def _(b):
    rumah(b, 4.7, 4.2, 1, P, atap=2.5, cer=(0.27, 0.12))


@R('Bangunan/Present_RumahTinggi')
def _(b):
    rumah(b, 3.3, 3.2, 2, P, atap=2.1, arah='y', cer=(0.3, 0.1), warna='#e9cfa6', kelebihan=0.2, tebal_lantai=2.5, daun='#7c9a4d')


@R('Bangunan/Present_Lapak')
def _(b):
    def isi(b):
        for i, c in enumerate(('#d8453a', '#f0a63c', '#8bbf4a', '#7a4a9c')):
            buah(b, -1.05 + i * 0.7, -0.52, 0.9, 0.62, 0.7, c)
        for i in range(3):
            karung(b, -1.0 + i * 0.6, 0.55, 0, 0.8, putar=i * 40)
        tong(b, 1.1, 0.5, 0, P, 0.8, isi='#c9d36a')
    lapak(b, P, '#c8463c', '#f6ead2', isi)


def kubah_kaca(b, r, t, z, p, n=12, m=5, pintu_=False):
    """Kubah rumah kaca: rusuk besi hijau dan panel kaca."""
    a = np.linspace(0, math.pi / 2, m + 1)
    prof = [(math.cos(x) * r, z + math.sin(x) * t) for x in a]
    b.bubut((0, 0, 0), prof, 'Kaca', '#cdeff0', n, segi=True)
    for i in range(n):
        th = 2 * math.pi * i / n
        b.tabung([(math.cos(th) * q[0], math.sin(th) * q[0], q[1]) for q in prof], 0.035, 'Logam', p, 5, len(prof))
    for q in prof[:-1]:
        b.cincin((0, 0, q[1]), q[0], 0.03, 'Logam', p, n=n if n > 14 else n * 2, m=5)


@R('Bangunan/Present_RumahKaca')
def _(b):
    w, d, h = 4.4, 3.4, 2.1
    pondasi(b, w, d, P, 0.5)
    hj = '#3f7a68'
    b.kotak((0, 0, 0.46), (w - 0.1, d - 0.1, 0.1), 'Batu', P['batu'])
    for nama, L in sisi(b, w - 0.2, d - 0.2):
        b.kotak((0, 0, 0.5 + h / 2), (L, 0.02, h), 'Kaca', '#cdeff0', bevel=0)
        n = max(3, int(L / 0.72))
        for i in range(n + 1):
            b.kotak((-L / 2 + L * i / n, 0, 0.5 + h / 2), (0.07, 0.08, h), 'Logam', hj, bevel=0.01)
        for q in (0.02, 0.62, h - 0.02):
            b.kotak((0, 0, 0.5 + q), (L + 0.08, 0.1, 0.09), 'Logam', hj, bevel=0.01)
    zt = 0.5 + h
    for s in (-1, 1):
        V = [(-w / 2, s * d / 2, zt), (w / 2, s * d / 2, zt), (w / 2, 0, zt + 1.05), (-w / 2, 0, zt + 1.05)]
        nn = satuan(np.array([0, s * 1.05, d / 2]))
        b.tambah('Kaca', V, [nn] * 4, [(0, 1, 2, 3)], '#cdeff0', [(0, 0), (1, 0), (1, 1), (0, 1)])
        n = 6
        for i in range(n + 1):
            x = -w / 2 + w * i / n
            b.balok((x, s * d / 2, zt), (x, 0, zt + 1.05), 0.06, 'Logam', hj, bevel=0.01)
        b.balok((-w / 2, s * d / 4, zt + 0.52), (w / 2, s * d / 4, zt + 0.52), 0.05, 'Logam', hj, bevel=0.01)
    b.balok((-w / 2 - 0.1, 0, zt + 1.08), (w / 2 + 0.1, 0, zt + 1.08), 0.09, 'Logam', hj)
    for i in range(7 if b.rinci else 3):
        b.bola((-w / 2 + w * i / (6 if b.rinci else 2), 0, zt + 1.18), (0.05, 0.05, 0.09), 'Logam', P['logam'], 8, 6)
    pintu(b, 0, 0.0, 0.1, 0.1, P, tangga=0) if False else None
    with b.di((0, -d / 2 + 0.06, 0.5)):
        b.lempeng(b.busur(1.2, 1.95), 0.04, 'Kaca', '#cdeff0')
        L = b.busur(1.36, 2.03)
        b.lempeng(L, 0.12, 'Logam', hj, (0, -0.05, 0), lubang=b.busur(1.16, 1.92))
        b.kotak((0, -0.03, 0.96), (0.05, 0.08, 1.9), 'Logam', hj, bevel=0.01)
        b.kotak((0, -0.4, -0.3), (1.6, 0.7, 0.3), 'Batu', P['batu'])
    for i in range(6 if b.rinci else 3):
        x, y = -1.7 + (i % 3) * 1.7, 0.75 if i < 3 else -0.7
        b.bubut((x, y, 0.5), [(0, 0), (0.2, 0), (0.27, 0.34), (0.23, 0.34), (0, 0.3)], 'Genteng', '#b9683f', 10)
        b.tajuk([(x, y, 1.25, 0.42, 0.36, 0.5)], 22, 0.46, campur(P['daun'], '#1c5a3a', 0.3 * (i % 3)), P['daun2'], goyang=lambda q: 0.004)
        if b.rinci:
            for k in range(4):
                b.bola((x + b.ac(-0.35, 0.35), y + b.ac(-0.35, 0.35), b.ac(1.2, 1.75)), 0.07, 'Halus', ('#ff9aa8', '#ffe07a', '#ffffff')[i % 3], 7, 5)
    kotak_bunga(b, -1.5, -d / 2 - 0.32, 0.12, 1.2, P)
    kotak_bunga(b, 1.5, -d / 2 - 0.32, 0.12, 1.2, P)
    b.lampu(0, -d / 2 - 0.8, 2.0)


# ---------- alam ----------
@R('Prop/Present_Pohon')
def _(b):
    pohon(b, P, 5.4, 1.75)


@R('Prop/Present_Pohon2')
def _(b):
    pohon(b, P, 6.0, 1.6, warna='#5f9a3c', warna2='#c3dc62', batang='#7a6552')


@R('Prop/Present_Pinus')
def _(b):
    pinus(b, P, 6.4, 1.7)


@R('Prop/Present_Semak')
def _(b):
    semak(b, 0, 0, 0, 0.82, P, 64)


@R('Prop/Present_Bunga')
def _(b):
    semak(b, 0, 0.1, 0, 0.66, P, 44)
    c = ('#ff8fa6', '#ffd25e', '#ffffff')
    for i in range(20 if b.rinci else 7):
        a = b.ac(0, 6.28)
        r = b.ac(0.1, 0.62)
        q = (math.cos(a) * r, math.sin(a) * r * 0.85, 0.12 + 0.72 * math.sqrt(max(0, 1 - (r / 0.72) ** 2)))
        for k in range(5 if b.rinci else 1):
            g = k * 1.2566
            b.bola((q[0] + math.cos(g) * 0.055, q[1] + math.sin(g) * 0.055, q[2]), (0.05, 0.05, 0.022), 'Halus', c[i % 3], 6, 4, goyang=0.03)
        b.bola(q, 0.03, 'Halus', '#e8a02c', 6, 4, goyang=0.03)


@R('Prop/Present_Batu')
def _(b):
    batu_tumpuk(b, P, 1.05, benih=3)
    semak(b, 0.6, -0.75, 0, 0.26, P, 12)


# ---------- perabot ----------
@R('Prop/Present_Pagar')
def _(b):
    pagar_kayu(b, 3.8, 0.95, P)


@R('Prop/Present_Lampu')
def _(b):
    tiang_lampu(b, P, 3.5)


@R('Prop/Present_Bangku')
def _(b):
    bangku(b, P)


@R('Prop/Present_Penunjuk')
def _(b):
    b.kotak((0, 0, 1.05), (0.15, 0.15, 2.3), 'Kayu', P['kayu'], (0, 1.5, 0), 0.03)
    b.bubut((0.03, 0, 2.18), [(0, 0), (0.13, 0), (0.13, 0.05), (0, 0.2)], 'Genteng', P['atap'], 4, fase=45, segi=True)
    for z, s, c, r in ((1.82, 1, '#b07d4e', 4), (1.46, -1, '#a06c40', -5), (1.1, 1, '#b98a58', -3)):
        L = [(-0.12, -0.13), (0.62, -0.13), (0.8, 0.0), (0.62, 0.13), (-0.12, 0.13)]
        b.lempeng([(q[0] * s, q[1]) for q in L], 0.055, 'Kayu', c, (0, -0.13, z), (0, r, 0), bevel=0.014)
        if b.rinci:
            b.kotak((0.24 * s, -0.135, z), (0.44, 0.01, 0.035), 'Kayu', '#f0dcb4', (0, r, 0), 0)
            for x in (-0.05, 0.05):
                b.bola((x, -0.135, z), 0.018, 'Logam', P['besi'], 6, 4)
    semak(b, 0.12, -0.05, 0, 0.24, P, 14)


@R('Prop/Present_AirMancur')
def _(b, s=1.0):
    air_mancur(b)


def air_mancur(b, R0=1.75):
    b.bubut((0, 0, 0), [(0, -0.2), (R0 + 0.12, -0.2), (R0 + 0.12, 0.1), (R0, 0.16), (R0 - 0.04, 0.46), (R0 + 0.1, 0.52), (R0 + 0.1, 0.62), (R0 - 0.2, 0.62), (R0 - 0.24, 0.2), (0, 0.2)], 'Batu', P['batu'], 24)
    if b.rinci:
        for i in range(12):
            a = math.pi / 6 * i
            b.kotak((math.cos(a) * (R0 + 0.0), math.sin(a) * (R0 + 0.0), 0.32), (0.16, 0.34, 0.34), 'Batu', campur(P['batu'], '#ffffff', 0.15), (0, 0, math.degrees(a)), 0.04)
    b.bubut((0, 0, 0.48), [(0, 0), (R0 - 0.2, 0)], 'Air', '#8fe0ea', 24)
    b.bubut((0, 0, 0.2), [(0.42, 0), (0.3, 0.12), (0.2, 0.5), (0.26, 0.66), (0.16, 0.8), (0.75, 1.02), (0.86, 1.14), (0.8, 1.16), (0.66, 1.06), (0, 1.02)], 'Batu', P['batu'], 16)
    b.bubut((0, 0, 1.33), [(0, 0), (0.76, 0)], 'Air', '#8fe0ea', 16)
    b.bubut((0, 0, 1.2), [(0.2, 0), (0.12, 0.2), (0.1, 0.5), (0.36, 0.68), (0.42, 0.78), (0.3, 0.74), (0, 0.72)], 'Batu', P['batu'], 14)
    b.gir((0, 0, 2.35), 0.34, 10, 0.1, 'Logam', P['logam'])
    b.bola((0, 0, 2.02), 0.1, 'Logam', P['logam'])
    n = 8
    for i in range(n):  # pancaran dari mangkuk atas ke kolam
        a = 2 * math.pi * i / n + 0.2
        c, s = math.cos(a), math.sin(a)
        b.tabung([(c * 0.4, s * 0.4, 1.97), (c * 0.6, s * 0.6, 1.95), (c * 0.72, s * 0.72, 1.4)], [0.02, 0.03, 0.045], 'Air', '#d5f7fb', 5, 7)
        b.tabung([(c * 0.82, s * 0.82, 1.35), (c * 1.02, s * 1.02, 1.28), (c * 1.18, s * 1.18, 0.5)], [0.025, 0.035, 0.06], 'Air', '#d5f7fb', 5, 7)
    b.tanda('Pancur', (0, 0, 2.0))


@R('Prop/Present_Kristal')
def _(b):
    gugus_kristal(b, P, '#58d4f0', '#dcfbff')


def gugus_kristal(b, p, w, w2, s=1.0, dasar=True):
    if dasar:
        b.batu((0, 0, 0.12), (1.6 * s, 1.3 * s, 0.6 * s), p['batu2'], p['lumut'], benih=8)
        b.batu((0.6 * s, -0.3 * s, 0.1), (0.7 * s, 0.6 * s, 0.4 * s), p['batu'], benih=12)
    for x, y, r, t, rx, ry in ((0, 0, 0.3, 2.35, 0, 3), (0.34, 0.06, 0.2, 1.6, 4, 20), (-0.32, 0.02, 0.22, 1.75, 3, -18), (0.1, -0.3, 0.17, 1.15, 24, 6), (-0.2, 0.26, 0.15, 1.3, -20, -8), (0.55, -0.12, 0.12, 0.8, 12, 38), (-0.55, -0.14, 0.12, 0.85, 14, -36)):
        b.kristal((x * s, y * s, 0.1), r * s, t * s, (rx, ry, x * 90), w, warna2=w2)
    b.lampu(0, -0.6, 1.2 * s)


@R('Prop/Present_Gerobak')
def _(b):
    def m(b):
        for x, y, c in ((-0.25, 0.4, '#e0b04a'), (0.25, 0.45, '#d8763a'), (0, 0.95, '#8bbf4a'), (-0.2, 1.3, '#d8453a')):
            karung(b, x, y, 0.68, 0.62, putar=x * 200)
        for i in range(9 if b.rinci else 3):
            b.bola((b.ac(-0.35, 0.35), b.ac(0.8, 1.45), b.ac(0.8, 0.98)), (0.17, 0.17, 0.14), 'Halus', b.ragam('#e8862c', 0.08), 10, 7)
    gerobak(b, P, m)


@R('Prop/Present_Tong')
def _(b):
    tong(b, -0.38, 0.08, 0, P)
    tong(b, 0.46, -0.05, 0, P, 0.88, (0, 0, 30), '#d8453a')
    karung(b, 0.05, -0.36, 0, 0.6)


@R('Prop/Present_Kebun')
def _(b):
    for i in range(3):
        y = (i - 1) * 0.72
        b.bubut((-1.6, y, -0.02), [(0, 0), (0.24, 0.04), (0.27, 0.3), (0.27, 2.9), (0.24, 3.16), (0, 3.2)], 'Halus', '#6b4a33', 8, (0, 90, 0))
        for k in range(6):
            x = -1.35 + k * 0.54
            if i == 0:
                b.bola((x, y, 0.3), (0.17, 0.17, 0.15), 'Halus', b.ragam('#a8cf6a', 0.08), 9, 6)
                b.tajuk([(x, y, 0.3, 0.22, 0.22, 0.14)], 9, 0.26, '#5f9a3f', '#b9dc7a', goyang=lambda q: 0.01)
            elif i == 1:
                b.tajuk([(x, y, 0.42, 0.16, 0.16, 0.26)], 10, 0.3, '#4c8a34', '#8fc44e', goyang=lambda q: 0.03)
                b.bola((x + 0.06, y - 0.08, 0.42), 0.06, 'Halus', '#e2503c', 8, 6)
                b.bola((x - 0.07, y - 0.05, 0.54), 0.05, 'Halus', '#e2503c', 8, 6)
            else:
                b.bola((x, y, 0.24), 0.075, 'Halus', '#e8862c', 8, 6)
                b.tajuk([(x, y, 0.46, 0.12, 0.12, 0.2)], 8, 0.26, '#3f8a3a', '#a4d45e', goyang=lambda q: 0.03)


@R('Prop/Present_Jerami')
def _(b):
    for p, r, a in (((-0.5, 0.05, 0.56), 0.56, 0), ((0.62, 0.15, 0.48), 0.48, 34)):
        with b.di(p, (0, 0, a)):
            b.bubut((0, 0.52, 0), [(0, 0), (r - 0.06, 0), (r, 0.06), (r, 0.98), (r - 0.06, 1.04), (0, 1.04)], 'Jerami', '#e0b853', 18, (90, 0, 0))
            if b.rinci:
                for k in range(1, 5):
                    b.cincin((0, -0.53, 0), r * k / 5, 0.014, 'Jerami', '#b98f35', (90, 0, 0), 18, 4)
                for q in (-0.28, 0.28):
                    b.bubut((0, q + 0.03, 0), [(r, 0), (r + 0.014, 0), (r + 0.014, 0.05), (r, 0.05)], 'Kain', '#9a6a3a', 18, (90, 0, 0))
    if b.rinci:
        for i in range(16):
            a = b.ac(0, 6.28)
            b.balok((math.cos(a) * 0.7, math.sin(a) * 0.5 - 0.1, 0.02), (math.cos(a) * 1.05, math.sin(a) * 0.85 - 0.1, b.ac(0.02, 0.16)), 0.016, 'Jerami', '#e8c868', bevel=0)


@R('Prop/Present_Kereta')
def _(b):
    lokomotif(b)


def lokomotif(b, panjang=4.6):
    """Lokomotif uap menghadap +X."""
    hij, emas, hitam = '#2f6a5a', P['logam'], '#2c3038'
    for s in (-1, 1):
        b.kotak((0, s * 0.72, 0.04), (panjang + 1.4, 0.09, 0.12), 'Logam', '#7a7f88', bevel=0.02)
    for i in range(9):
        b.kotak((-panjang / 2 - 0.4 + i * (panjang + 0.8) / 8, 0, -0.03), (0.22, 2.1, 0.12), 'Kayu', P['kayu'], bevel=0.02)
    b.kotak((0, 0, 0.78), (panjang, 1.25, 0.24), 'Logam', hitam, bevel=0.03)
    b.bubut((-0.55, 0, 1.5), [(0, 0), (0.6, 0), (0.62, 0.04), (0.62, 2.55), (0.58, 2.62), (0.3, 2.66), (0, 2.68)], 'Logam', hij, 22, (0, 90, 0))
    for x in (-0.3, 0.5, 1.3, 2.0):
        b.bubut((x, 0, 1.5), [(0.6, 0), (0.645, 0), (0.645, 0.08), (0.6, 0.08)], 'Logam', emas, 22, (0, 90, 0))
    b.bubut((1.55, 0, 2.05), [(0.22, 0), (0.16, 0.1), (0.15, 0.55), (0.3, 0.8), (0.31, 0.88), (0.22, 0.88), (0.12, 0.6), (0, 0.6)], 'Logam', hitam, 16)
    b.tanda('Asap', (1.55, 0, 2.95))
    b.bubut((0.7, 0, 2.05), [(0.26, 0), (0.26, 0.12), (0.2, 0.3), (0, 0.38)], 'Logam', emas, 16)
    b.bubut((0.0, 0, 2.05), [(0.2, 0), (0.2, 0.1), (0.08, 0.26), (0.05, 0.4), (0, 0.42)], 'Logam', emas, 14)
    # kabin
    for s in (-1, 1):
        b.lempeng([(-0.85, 0), (0.55, 0), (0.55, 1.95), (-0.85, 1.95)], 0.08, 'Logam', hij, (-1.45, s * 0.66 - 0.04, 0.9), lubang=[(-0.45, 1.0), (0.3, 1.0), (0.3, 1.65), (-0.45, 1.65)], bevel=0.015)
        b.kotak((-1.45 - 0.07, s * 0.66, 2.57), (0.86, 0.12, 0.06), 'Logam', emas, bevel=0.01)
        b.kotak((-1.45 - 0.07, s * 0.66, 1.88), (0.86, 0.12, 0.06), 'Logam', emas, bevel=0.01)
        b.kotak((-1.52, s * 0.62, 2.22), (0.72, 0.02, 0.66), 'Jendela', P['kaca'], bevel=0)
    b.kotak((-0.92, 0, 1.85), (0.08, 1.3, 1.9), 'Logam', hij, bevel=0.015)
    b.kotak((-2.3, 0, 1.45), (0.08, 1.3, 1.1), 'Logam', hij, bevel=0.015)
    b.lempeng([(-0.86, 0)] + [(-0.86 * math.cos(math.pi * i / 10), 0.28 * math.sin(math.pi * i / 10)) for i in range(1, 10)] + [(0.86, 0)], 1.9, 'Logam', campur(hij, '#000000', 0.25), (-2.5, 0, 2.85), (0, 0, 90)) if False else None
    b.bubut((-2.5, 0, 2.55), [(0.9, 0), (0.94, 0.02), (0.94, 1.85), (0.9, 1.87)], 'Logam', campur(hij, '#000000', 0.3), 12, (0, 90, 0), busur=0.1) if False else None
    with b.di((-1.52, 0, 2.82)):
        n = 6
        for i in range(n):
            a = -0.62 + 1.24 * (i + 0.5) / n
            b.kotak((0, math.sin(a) * 1.25, (math.cos(a) - 0.84) * 1.25), (1.75, 1.24 / n * 1.3, 0.07), 'Logam', campur(hij, '#000000', 0.35), (-math.degrees(a), 0, 0), 0.015)
    # roda
    for s in (-1, 1):
        for x, r in ((-1.35, 0.52), (-0.1, 0.52), (1.15, 0.52), (2.05, 0.32)):
            with b.di((x, s * 0.72, r + 0.1)):
                b.cincin((0, 0, 0), r - 0.05, 0.055, 'Logam', '#a8323a', (90, 0, 0), 24, 6)
                for i in range(8):
                    a = math.pi / 4 * i
                    b.balok((0, 0, 0), (math.cos(a) * (r - 0.05), 0, math.sin(a) * (r - 0.05)), 0.045, 'Logam', '#a8323a', bevel=0.008, atas=(0, 1, 0))
                b.silinder((0, 0.07, 0), 0.1, 0.1, 0.14, 'Logam', emas, 12, (90, 0, 0))
        b.kotak((-0.1, s * 0.84, 0.5), (2.75, 0.05, 0.1), 'Logam', '#c8ccd4', bevel=0.015)
        b.kotak((1.95, s * 0.62, 0.72), (0.6, 0.3, 0.34), 'Logam', hitam, bevel=0.04)
        b.tabung([(-0.8, s * 0.64, 1.75), (1.9, s * 0.64, 1.75)], 0.025, 'Logam', emas, 6)
    # penghalau dan lampu depan
    for i in range(7):
        y = -0.6 + i * 0.2
        b.balok((2.35, y, 0.72), (2.85 - abs(y) * 0.45, y, 0.12), 0.05, 'Logam', '#a8323a', bevel=0.008)
    b.kotak((2.36, 0, 0.75), (0.12, 1.45, 0.16), 'Logam', '#a8323a', bevel=0.02)
    b.silinder((2.05, 0, 1.95), 0.17, 0.2, 0.24, 'Logam', emas, 14, (0, 90, 0))
    b.silinder((2.28, 0, 1.95), 0.16, 0.16, 0.03, 'Pijar', P['pijar'], 14, (0, 90, 0))
    b.lampu(2.6, -0.4, 1.9)


# ---------- Clockwork Town ----------
@R('Kota/Akademi')
def _(b):
    """Akademi Chronos: aula lebar, dua sayap, dan menara jam di tengah. 22,5 x 8,7 m."""
    ub, ub2 = '#e6dcc6', '#cfc2a8'
    p = dict(P, dinding=ub, atap='#3f5f9e', atap2='#5c80ba')
    pondasi(b, 21.4, 6.6, p, 0.6)

    def badan(w, d, h, x, y, n, lantai=2):
        with b.di((x, y, 0.5)):
            b.kotak((0, 0, h / 2), (w, d, h), 'Batu', ub, bevel=0.03, bagi=0.8, ragam=0.02)
            for nama, L in sisi(b, w, d):
                if nama == 'belakang' and not b.rinci:
                    continue
                m = n if nama in ('depan', 'belakang') else 2
                b.kotak((0, -0.05, h - 0.12), (L + 0.24, 0.26, 0.24), 'Batu', P['batu'], bevel=0.04)
                b.kotak((0, -0.04, h * 0.5), (L + 0.1, 0.16, 0.14), 'Batu', P['batu'], bevel=0.03)
                for i in range(m + 1):  # pilaster
                    xx = -L / 2 + 0.18 + (L - 0.36) * i / m
                    b.kotak((xx, -0.08, h / 2), (0.34, 0.24, h - 0.1), 'Batu', campur(ub2, '#ffffff', 0.12), bevel=0.03)
                    b.kotak((xx, -0.12, 0.2), (0.46, 0.34, 0.4), 'Batu', P['batu'], bevel=0.03)
                    b.kotak((xx, -0.1, h - 0.36), (0.44, 0.3, 0.16), 'Batu', P['batu'], bevel=0.03)
                for i in range(m):
                    xx = -L / 2 + 0.18 + (L - 0.36) * (i + 0.5) / m
                    if nama == 'depan' and x == 0 and abs(xx) < 1.3:
                        continue
                    jw = min(1.0, (L / m) * 0.5)
                    jendela(b, xx, 0.55, jw, h * 0.5 - 0.85, p, busur=True, palang=(1, 2), kayu='#4d5f7a')
                    jendela(b, xx, h * 0.5 + 0.35, jw, h * 0.5 - 1.05, p, busur=True, palang=(1, 1), kayu='#4d5f7a', bunga=nama == 'depan' and i % 2 == 0)
    badan(6.4, 6.4, 5.6, -7.6, 0, 3)
    badan(6.4, 6.4, 5.6, 7.6, 0, 3)
    badan(9.4, 5.6, 5.0, 0, 0.3, 5)
    for x in (-7.6, 7.6):
        with b.di((x, 0, 0)):
            b.atap_limas(6.4, 6.4, 6.1, 2.6, p['atap'], puncak=(0.4, 0.4), warna2=p['atap2'])
            b.bubut((0, 0, 8.6), [(0.16, 0), (0.12, 0.1), (0.05, 0.2), (0.14, 0.34), (0.05, 0.5), (0.02, 1.1), (0, 1.1)], 'Logam', P['logam'], 12)
            with b.di((0, -3.2, 6.1)):
                b.lempeng([(-1.1, 0), (1.1, 0), (1.1, 0.5), (0, 1.35), (-1.1, 0.5)], 0.5, 'Batu', ub, bevel=0.03)
                b.gir((0, -0.06, 0.55), 0.36, 12, 0.08, 'Logam', P['logam'])
    b.atap_pelana(9.4, 5.6, 5.5, 2.0, p['atap'], warna2=p['atap2'], samping=0.0, papan=False)
    # menara jam
    with b.di((0, -1.2, 0)):
        w = 3.4
        b.kotak((0, 0, 4.4), (w, w, 8.0), 'Batu', ub, bevel=0.03, bagi=0.8, ragam=0.02)
        for sx in (-1, 1):
            for sy in (-1, 1):
                b.kotak((sx * w / 2, sy * w / 2, 4.3), (0.5, 0.5, 8.2), 'Batu', ub2, bevel=0.05)
                b.bubut((sx * w / 2, sy * w / 2, 8.4), [(0.3, 0), (0.3, 0.12), (0.2, 0.2), (0.1, 0.7), (0.02, 1.05), (0, 1.05)], 'Logam', P['logam'], 8)
        for z in (3.1, 5.0, 8.3):
            b.kotak((0, 0, z), (w + 0.7, w + 0.7, 0.26), 'Batu', P['batu'], bevel=0.05)
        for nama, L in sisi(b, w, w):
            jam(b, 0, -0.04, 6.65, 1.18, p)
            if nama == 'depan':
                pintu(b, 0, 0.5, 1.7, 2.35, p, warna='#7a4a32', tangga=2)
                b.gir((-1.9, -0.05, 4.1), 0.62, 14, 0.12, 'Logam', P['logam']) if False else None
                for q, rr, lj in ((-0.62, 0.5, 16), (0.33, 0.42, -19)):
                    with b.bagian('Gir', (q, -0.14, 4.05), 'y', lj):
                        b.gir((0, 0, 0), rr, 14 if q < 0 else 12, 0.12, 'Logam', P['logam'] if q < 0 else '#b5713f')
        b.atap_limas(w + 0.3, w + 0.3, 8.45, 2.3, p['atap'], puncak=(0, 0), warna2=p['atap2'], tepi=0.25)
        b.bubut((0, 0, 10.6), [(0.14, 0), (0.05, 0.18), (0.16, 0.34), (0.05, 0.5), (0.015, 1.15), (0, 1.15)], 'Logam', P['logam'], 12)
    for s in (-1, 1):
        with b.di((s * 3.0, -2.6, 0)):
            panji(b, 0, -0.3, 4.9, p, 0.8, 2.0)
    for s in (-1, 1):
        for x in (4.9, 9.9):
            semak(b, s * x, -3.75, 0, 0.5, P, 26)
        lentera_dinding(b, 0, 0, p) if False else None
    b.lampu(0, -4.2, 2.6)
    b.lampu(-7.6, -4.2, 2.6)
    b.lampu(7.6, -4.2, 2.6)


def panji(b, x, y, z, p, w=0.8, t=1.8, lambang=True):
    """Bendera panjang dari tiang mendatar di dinding."""
    b.balok((x - w / 2 - 0.12, y, z), (x + w / 2 + 0.12, y, z), 0.05, 'Logam', p['logam'])

    def S(u, v):
        ujung = 0.14 * abs(u - 0.5) * 2 if v > 0.98 else 0
        return (x - w / 2 + w * u, y - 0.02 - 0.03 * math.sin(v * 5 + u * 2), z - t * v + (0.28 * (1 - abs(u - 0.5) * 2) if v > 0.98 else 0) - ujung * 0)
    b.kain(S, 6, 10, p['kain'], lambda u, v: 0.10 * v * v, tepi=p['logam'], lebar_tepi=0.1)
    if lambang and b.rinci:
        pass


@R('Kota/KincirAngin')
def _(b):
    b.bubut((0, 0, -0.2), [(2.15, 0), (2.15, 0.5), (2.0, 0.6), (1.95, 0.7)], 'Batu', P['batu'], 8, fase=22.5, segi=True)
    b.bubut((0, 0, 0.5), [(1.9, 0), (1.72, 2.0)], 'Batu', P['batu2'], 8, fase=22.5, segi=True)
    b.bubut((0, 0, 2.5), [(1.9, 0), (1.9, 0.16), (1.66, 0.16), (1.2, 3.6)], 'Plester', P['dinding'], 8, fase=22.5, segi=True)
    for i in range(8):
        a = math.radians(22.5 + 45 * i)
        c, s = math.cos(a), math.sin(a)
        b.balok((c * 1.68, s * 1.68, 2.6), (c * 1.21, s * 1.21, 6.1), 0.15, 'Kayu', P['kayu'], atas=(c, s, 0))
        a2 = a + math.pi / 4
        for z, r in ((3.7, 1.53), (4.9, 1.36), (6.02, 1.22)):
            b.balok((c * r, s * r, z), (math.cos(a2) * r, math.sin(a2) * r, z), 0.12, 'Kayu', P['kayu'], atas=(0, 0, 1))
        if b.rinci:
            for k in range(3):
                q = a + math.pi / 8 + (k - 1) * 0.22
                b.kotak((math.cos(q) * 1.74, math.sin(q) * 1.74, 1.0 + 0.45 * k), (0.08, 0.5, 0.26), 'Batu', P['batu'], (0, 0, math.degrees(q)), 0.03, ragam=0.12)
    b.atap_kerucut(1.25, 6.15, 2.0, P['atap'], warna2=P['atap2'], tepi=0.4)
    b.bubut((0, 0, 8.1), [(0.1, 0), (0.12, 0.1), (0.03, 0.2), (0.02, 0.7), (0, 0.7)], 'Logam', P['logam'], 10)
    with b.di((0, -1.62, 0)):
        pintu(b, 0, 0.5, 0.95, 1.85, P, tangga=1)
    with b.di((0, -1.55, 0)):
        jendela(b, 0, 3.0, 0.62, 0.85, P, busur=True, palang=(1, 1))
    b.silinder((0, -1.0, 5.35), 0.17, 0.14, 1.05, 'Kayu', P['kayu'], 12, (90, 0, 0))
    with b.bagian('Baling', (0, -2.05, 5.35), 'y', 14):
        b.silinder((0, 0.12, 0), 0.26, 0.2, 0.3, 'Logam', P['logam'], 14, (90, 0, 0))
        for i in range(4):
            with b.di((0, 0, 0), (0, 45 + 90 * i, 0)):
                b.balok((0, 0, 0), (0, 0, 3.35), 0.11, 'Kayu', P['kayu'], atas=(0, 1, 0))
                for x in (-0.12, 0.62):
                    b.balok((x, -0.02 - x * 0.12, 0.75), (x, -0.02 - x * 0.12, 3.3), 0.05, 'Kayu', P['kayu2'], atas=(0, 1, 0), bevel=0.01)
                for k in range(7 if b.rinci else 3):
                    z = 0.8 + k * 2.45 / (6 if b.rinci else 2)
                    b.balok((-0.14, 0, z), (0.66, -0.09, z), 0.045, 'Kayu', P['kayu2'], atas=(0, 1, 0), bevel=0.01)
                V = [(-0.1, -0.03, 0.85), (0.6, -0.12, 0.85), (0.6, -0.12, 3.2), (-0.1, -0.03, 3.2)]
                b.tambah2sisi('Kain', V, [(0, -1, 0)] * 4, [(0, 1, 2, 3)], P['kain2'], [(0, 0), (1, 0), (1, 2), (0, 2)], 0)
    for q, rr, lj, gg in ((0.55, 0.42, 20, 12), (-0.18, 0.34, -24.7, 10)):
        with b.bagian('Gir', (q, -1.66, 2.42), 'y', lj):
            b.gir((0, 0, 0), rr, gg, 0.1, 'Logam', P['logam'])
    tong(b, 1.75, -1.4, 0, P, 0.8)
    karung(b, 1.3, -1.85, 0, 0.8)
    b.lampu(0.8, -2.4, 2.2)


@R('Kota/Paviliun')
def _(b):
    """Paviliun kaca segi delapan di alun-alun."""
    r, h, z = 2.35, 2.5, 0.42
    hj = '#3f6f78'
    b.bubut((0, 0, -0.2), [(0, 0), (2.85, 0), (2.85, 0.42), (2.7, 0.48), (2.7, 0.62), (0, 0.62)], 'Batu', P['batu'], 8, fase=22.5, segi=True)
    n = 8
    A = [math.radians(22.5 + 45 * i) for i in range(n)]
    for i in range(n):
        a, a2 = A[i], A[(i + 1) % n]
        p0, p1 = np.array([math.cos(a) * r, math.sin(a) * r, z]), np.array([math.cos(a2) * r, math.sin(a2) * r, z])
        b.silinder(p0, 0.09, 0.07, h, 'Logam', hj, 10)
        b.bola(p0 + (0, 0, h + 0.02), 0.12, 'Logam', P['logam'], 10, 7)
        m = (a + a2) / 2 if i < n - 1 else a + math.pi / 8
        nn = (math.cos(m), math.sin(m), 0)
        depan = abs(math.degrees(m) - 270) < 5
        b.balok(p0 + (0, 0, h - 0.08), p1 + (0, 0, h - 0.08), 0.1, 'Logam', hj)
        if not depan:
            b.tambah('Kaca', [p0, p1, p1 + (0, 0, h), p0 + (0, 0, h)], [nn] * 4, [(0, 1, 2, 3)], '#cdeff0', [(0, 0), (1, 0), (1, 1), (0, 1)])
            b.balok(p0 + (0, 0, 0.75), p1 + (0, 0, 0.75), 0.06, 'Logam', hj, bevel=0.01)
            b.balok(p0 + (0, 0, 0.06), p1 + (0, 0, 0.06), 0.12, 'Logam', hj)
            q = (p0 + p1) / 2
            b.balok(q, q + (0, 0, h - 0.1), 0.045, 'Logam', hj, bevel=0.01)
            b.tabung([p0 + (0, 0, h - 0.7), q + (0, 0, h - 0.12), p1 + (0, 0, h - 0.7)], 0.022, 'Logam', P['logam'], 5, 9)
    kub = np.linspace(0, 1, 6)
    prof = [(r * 1.08 * math.cos(x * math.pi / 2 * 0.86), z + h + 1.75 * math.sin(x * math.pi / 2)) for x in kub]
    b.bubut((0, 0, 0), prof, 'Kaca', '#bfe6ee', 8, fase=22.5, segi=True)
    for a in A:
        b.tabung([(math.cos(a) * q[0], math.sin(a) * q[0], q[1]) for q in prof], 0.05, 'Logam', hj, 6, 8)
    b.bubut((0, 0, z + h + 1.68), [(0.45, 0), (0.45, 0.08), (0.24, 0.16), (0.22, 0.42), (0.3, 0.46), (0.08, 0.72), (0.02, 1.2), (0, 1.2)], 'Logam', P['logam'], 12)
    # jam bola dunia di tengah
    b.bubut((0, 0, z), [(0.55, 0), (0.5, 0.14), (0.2, 0.24), (0.14, 0.8), (0.3, 0.95), (0, 0.98)], 'Batu', P['batu'], 14)
    b.bola((0, 0, z + 1.5), 0.36, 'Halus', '#3f7fb5', 18, 11)
    for rr, sm, lj in ((0.52, 'x', 22), (0.62, 'z', -15)):
        with b.bagian('Cincin', (0, 0, z + 1.5), sm, lj):
            b.cincin((0, 0, 0), rr, 0.03, 'Logam', P['logam'], (90 if sm == 'z' else 0, 0, 0), 30, 6)
    for a in (200, 340, 20, 160):
        a = math.radians(a)
        b.bubut((math.cos(a) * 1.75, math.sin(a) * 1.75, z), [(0, 0), (0.24, 0), (0.32, 0.4), (0.27, 0.4), (0, 0.34)], 'Genteng', '#b9683f', 12)
        b.tajuk([(math.cos(a) * 1.75, math.sin(a) * 1.75, z + 0.95, 0.45, 0.45, 0.52)], 34, 0.46, P['daun'], P['daun2'], goyang=lambda q: 0.004)
    b.lampu(0, -1.6, 2.6)


@R('Kota/RumahBotani')
def _(b):
    """Rumah kaca agung: kubah besar di atas alas batu, dua sayap setengah kubah."""
    hj = '#3a7a62'
    b.bubut((0, 0, -0.2), [(0, 0), (3.9, 0), (3.9, 0.35), (3.65, 0.5), (3.55, 1.05), (3.7, 1.15), (3.7, 1.3), (0, 1.3)], 'Batu', P['batu'], 24)
    if b.rinci:
        for i in range(24):
            a = 2 * math.pi * (i + 0.5) / 24
            if abs(math.degrees(a) - 270) > 12:
                b.kotak((math.cos(a) * 3.62, math.sin(a) * 3.62, 0.52), (0.14, 0.78, 0.36), 'Batu', campur(P['batu'], '#ffffff', 0.12), (0, 0, math.degrees(a)), 0.04, ragam=0.1)
    z = 1.1
    r, h = 3.45, 2.3
    n = 16
    b.bubut((0, 0, z), [(r, 0), (r, h)], 'Kaca', '#cdeff0', n, segi=True)
    for i in range(n):
        a = 2 * math.pi * i / n
        c, s = math.cos(a), math.sin(a)
        b.balok((c * r, s * r, z), (c * r, s * r, z + h), 0.09, 'Logam', hj, atas=(c, s, 0))
        a2 = a + 2 * math.pi / n
        b.tabung([(c * r, s * r, z + h - 0.55), (math.cos(a + math.pi / n) * r * 0.99, math.sin(a + math.pi / n) * r * 0.99, z + h - 0.08), (math.cos(a2) * r, math.sin(a2) * r, z + h - 0.55)], 0.025, 'Logam', P['logam'], 5, 7)
    for q in (0.05, 0.85, h):
        b.cincin((0, 0, z + q), r, 0.06 if q in (0.05, h) else 0.035, 'Logam', hj, n=32, m=6)
    with b.di((0, 0, z + h)):
        kubah_kaca(b, r, 2.9, 0, hj, 16, 6)
        b.bubut((0, 0, 2.75), [(0.75, 0), (0.75, 0.1), (0.6, 0.16), (0.6, 0.75), (0.72, 0.8), (0.4, 1.1), (0.08, 1.3), (0.03, 1.9), (0, 1.9)], 'Logam', P['logam'], 12)
    # gapura masuk
    with b.di((0, -3.55, 0)):
        b.kotak((0, 0.15, 1.75), (2.4, 0.9, 3.4), 'Batu', '#e6dcc6', bevel=0.04, bagi=0.8)
        b.lempeng([(-1.4, 0), (1.4, 0), (1.4, 0.18), (0, 1.0), (-1.4, 0.18)], 1.1, 'Batu', P['batu'], (0, -0.4, 3.4), bevel=0.03)
        with b.di((0, -0.3, 0)):
            pintu(b, 0, 0.4, 1.4, 2.3, P, warna=hj, tangga=2)
            b.gir((0, -0.12, 3.72), 0.28, 10, 0.07, 'Logam', P['logam'])
        for s in (-1, 1):
            b.bubut((s * 1.75, -0.35, 0), [(0, 0), (0.3, 0), (0.42, 0.5), (0.34, 0.5), (0, 0.42)], 'Batu', P['batu'], 12)
            semak(b, s * 1.75, -0.35, 0.42, 0.45, P, 30)
    # taman di dalam
    for i in range(7):
        a = math.radians(20 + i * 52)
        rr = 2.1 if i % 2 else 1.3
        x, y = math.cos(a) * rr, math.sin(a) * rr
        b.tabung([(x, y, z), (x + 0.1, y, z + 1.0), (x + 0.25, y + 0.1, z + 1.8 + 0.25 * (i % 3))], [0.09, 0.06, 0.04], 'Kulit', '#8a6a4a', 7, 6)
        b.tajuk([(x + 0.25, y + 0.1, z + 2.0 + 0.25 * (i % 3), 0.8, 0.8, 0.5)], 34, 0.8, ('#2f7a45', '#4f9a3a', '#3a8a66')[i % 3], ('#9ad65a', '#d2e06a', '#8fe0a0')[i % 3], goyang=lambda q: 0.004)
        if b.rinci:
            for k in range(4):
                b.bola((x + b.ac(-0.5, 0.8), y + b.ac(-0.5, 0.6), z + b.ac(1.6, 2.4)), 0.1, 'Halus', ('#ff8fb0', '#ffd25e', '#c9a0ff')[i % 3], 8, 6)
    b.lampu(0, -4.8, 2.6)


@R('Kota/Bengkel')
def _(b):
    """Bengkel pembuat jam: rumah dengan roda gigi besar dan jam di gunungan."""
    z = rumah(b, 5.3, 4.4, 1, P, atap=2.6, arah='y', bahan_bawah='Batu', cer=(0.3, 0.2), jamg=True, papan=lambang_gir, kelebihan=0, daun='#3f6f8a', pintu_x=-0.6)
    with b.di((0, -2.2, 0)):
        for x, zz, r, g, lj in ((1.75, 2.55, 0.62, 16, 12), (2.28, 1.72, 0.4, 10, -19.2)):
            with b.bagian('Gir', (x, -0.12, zz), 'y', lj):
                b.gir((0, 0, 0), r, g, 0.13, 'Logam', P['logam'] if r > 0.5 else '#b5713f')
    peti(b, 2.3, -2.7, 0, P, (0.7, 0.6, 0.6), 12)
    with b.di((2.25, -2.7, 0.62), (0, 0, 20)):
        b.gir((0, 0, 0.06), 0.24, 9, 0.07, 'Logam', P['logam'], (90, 0, 0))
    tong(b, -2.5, -2.55, 0, P, 0.8)


@R('Kota/TokoRoti')
def _(b):
    rumah(b, 5.4, 4.6, 1, dict(P, atap='#b5543c', atap2='#cf7550'), atap=2.6, cer=(0.3, 0.16), warna='#f7e3bd', papan=lambang_roti, daun='#c9723f')
    with b.di((1.75, -2.55, 0)):
        tenda(b, 1.7, 0.95, 1.95, 0.4, '#d8733f', '#fff1d6', 5)
        b.kotak((0, 0, 0.78), (1.5, 0.6, 0.06), 'Kayu', P['kayu2'])
        for s in (-1, 1):
            b.kotak((s * 0.65, 0, 0.38), (0.07, 0.5, 0.76), 'Kayu', P['kayu'])
        for i in range(8 if b.rinci else 3):
            b.bola((-0.6 + (i % 4) * 0.4, -0.12 + (i // 4) * 0.26, 0.87), (0.17, 0.11, 0.09), 'Halus', b.ragam('#c98b45', 0.1), 10, 7)


@R('Kota/Pustaka')
def _(b):
    p = dict(P, atap='#5a4a86', atap2='#7a68a8')
    rumah(b, 5.2, 4.2, 1, p, atap=2.5, bahan_bawah='Batu', cer=None, papan=lambang_buku, kelebihan=0, daun='#5a4a86', tebal_lantai=2.9)
    with b.di((-2.35, -1.75, 0)):
        b.bubut((0, 0, -0.2), [(1.02, 0), (1.02, 0.6), (0.9, 0.7), (0.9, 4.6), (1.05, 4.75), (1.05, 4.95)], 'Batu', P['batu'], 16)
        b.atap_kerucut(0.95, 4.75, 1.75, p['atap'], warna2=p['atap2'], tepi=0.22, ubin=(0.26, 0.3))
        for a in (-100, -55, -145):
            with b.di((0, 0, 0), (0, 0, a + 90)):
                with b.di((0, -0.9, 0)):
                    jendela(b, 0, 2.9, 0.4, 1.0, p, busur=True, palang=(1, 2), ambang=False)
    for i, c in enumerate(('#8a3b46', '#3f6f8a', '#b98a3f')):
        b.kotak((2.4, -2.45, 0.08 + i * 0.13), (0.5 - i * 0.05, 0.36, 0.12), 'Halus', c, (0, 0, i * 17), 0.02)


@R('Kota/Depo')
def _(b):
    """Depo kereta uap: peron beratap dan lokomotif."""
    b.kotak((0, 1.6, 0.18), (9.2, 1.9, 0.5), 'Batu', P['batu'], bevel=0.05, bagi=1.0)
    for x in (-4.0, 0, 4.0):
        b.bubut((x, 1.75, 0.4), [(0.17, 0), (0.17, 0.2), (0.09, 0.3), (0.08, 2.1), (0.16, 2.2)], 'Logam', '#3f6f78', 10)
        for s in (-1, 1):
            b.tabung([(x, 1.75, 1.9), (x + s * 0.3, 1.75, 2.35), (x + s * 0.75, 1.75, 2.55)], 0.035, 'Logam', '#3f6f78', 6, 7)
    with b.di((0, 1.75, 0)):
        b.atap_pelana(8.8, 1.9, 2.65, 0.6, P['atap'], tepi=0.25, samping=0.2, lekuk=0.03, warna2=P['atap2'], ubin=(0.36, 0.34))
    with b.di((0, -0.55, 0), s=0.92):
        lokomotif(b, 4.6)
    with b.di((-3.4, 1.9, 0.43), s=0.8):
        bangku(b, P)
    for x, y, s in ((3.3, 1.8, 0.8), (3.95, 1.5, 0.6), (3.4, 1.75, 0.0)):
        if s:
            peti(b, x, y, 0.43, P, (s, s, s), x * 30)
    with b.di((1.6, 1.05, 2.15)):
        b.balok((0, 0, 0.5), (0, 0, 0.32), 0.03, 'Logam', P['besi'])
        jam(b, 0, -0.04, 0, 0.3, P)
        with b.di((0, 0.0, 0), (0, 0, 180)):
            jam(b, 0, -0.04, 0, 0.3, P)
    b.lampu(-3, 0.4, 2.2)


@R('Kota/Jembatan')
def _(b):
    """Jembatan batu lengkung, membentang sepanjang Y: 5,4 x 6,1 m."""
    n = 9
    L, W = 6.1, 5.4

    def tinggi(y):
        return 0.95 * (1 - (2 * y / L) ** 2)
    for s in (-1, 1):
        x = s * (W / 2 - 0.2)
        for i in range(n):
            y0, y1 = -L / 2 + L * i / n, -L / 2 + L * (i + 1) / n
            y = (y0 + y1) / 2
            a = math.degrees(math.atan2(tinggi(y1) - tinggi(y0), y1 - y0))
            b.kotak((x, y, tinggi(y) + 0.42), (0.34, L / n * 1.04, 0.52), 'Batu', P['batu'], (a, 0, 0), 0.04, ragam=0.1)
            b.kotak((x, y, tinggi(y) + 0.74), (0.46, L / n * 1.04, 0.14), 'Batu', campur(P['batu'], '#ffffff', 0.12), (a, 0, 0), 0.03, ragam=0.06)
        for y in (-L / 2 + 0.1, L / 2 - 0.1):
            b.kotak((x, y, 0.55), (0.58, 0.58, 1.35), 'Batu', P['batu'], bevel=0.05)
            b.bubut((x, y, 1.22), [(0.36, 0), (0.36, 0.08), (0.2, 0.16), (0, 0.32)], 'Batu', campur(P['batu'], '#ffffff', 0.1), 12)
        # lengkung batu di sisi
        m = 11
        for i in range(m):
            a = math.pi * (i + 0.5) / m
            b.kotak((s * W / 2 * 0.985, math.cos(a) * 2.0, -0.95 + math.sin(a) * 1.45), (0.3, 0.42, 0.42), 'Batu', P['batu'], (math.degrees(a), 0, 0), 0.04, ragam=0.12)


for _i, (_a, _a2, _w, _dn, _arah) in enumerate((('#4f79bd', '#6f97d2', '#f3e2bf', '#4f79b5', 'x'), ('#b5583f', '#d07a55', '#f6e6c6', '#5d8a62', 'y'), ('#4d8577', '#6fa694', '#f2dcc0', '#b8653f', 'x'), ('#8a5a86', '#a87aa2', '#f0e2cf', '#7a4f78', 'y'))):
    SEMUA[f'Kota/Rumah{_i + 1}'] = lambda b, a=(_a, _a2, _w, _dn, _arah): rumah(b, 4.8, 4.3, 1, dict(P, atap=a[0], atap2=a[1]), atap=2.4, warna=a[2], daun=a[3], arah=a[4], cer=(0.28, 0.14))


def _lapak_kota(b, w, isi):
    def m(b):
        for i in range(4):
            x = -1.05 + i * 0.7
            if isi == 0:
                buah(b, x, -0.52, 0.9, 0.62, 0.7, ('#e8b04a', '#d8453a', '#8bbf4a', '#e8862c')[i])
            elif isi == 1:  # bunga
                b.bubut((x, -0.5, 0.88), [(0, 0), (0.14, 0), (0.2, 0.28), (0.17, 0.28), (0, 0.22)], 'Genteng', '#b9683f', 10)
                b.tajuk([(x, -0.5, 1.25, 0.2, 0.2, 0.16)], 10, 0.26, P['daun'], P['daun2'], goyang=lambda q: 0.01)
                for k in range(6 if b.rinci else 2):
                    b.bola((x + b.ac(-0.18, 0.18), -0.5 + b.ac(-0.18, 0.18), b.ac(1.3, 1.46)), 0.055, 'Halus', ('#ff8fa6', '#ffd25e', '#ffffff', '#b98cff')[i], 7, 5)
            else:  # jam
                b.kotak((x, -0.45, 1.06), (0.4, 0.2, 0.36), 'Kayu', ('#8a5a3a', '#5d4433')[i % 2], bevel=0.03)
                b.silinder((x, -0.545, 1.08), 0.13, 0.13, 0.03, 'Halus', '#fff6e4', 14, (90, 0, 0))
                b.cincin((x, -0.565, 1.08), 0.135, 0.018, 'Logam', P['logam'], (90, 0, 0), 16, 5)
        tong(b, 1.1, 0.5, 0, P, 0.8)
        peti(b, -1.0, 0.5, 0, P, (0.6, 0.6, 0.6), 10)
    lapak(b, P, w, '#f6ead2', m)


for _i, _w in enumerate(('#c8463c', '#4f8a5a', '#3f6fae')):
    SEMUA[f'Kota/Lapak{_i + 1}'] = lambda b, a=(_w, _i): _lapak_kota(b, *a)


# ---------- umum ----------
@R('Prop/Altar')
def _(b):
    """Altar kristal waktu: undakan bundar, empat pilar lengkung, dan cincin jam di lantai."""
    b.bubut((0, 0, -0.1), [(0, 0), (2.0, 0), (2.0, 0.28), (1.94, 0.34), (1.62, 0.34), (1.62, 0.5), (1.56, 0.56), (1.2, 0.56), (1.2, 0.72), (1.14, 0.78), (0, 0.78)], 'Batu', '#d6cfc4', 28)
    b.cincin((0, 0, 0.255), 1.8, 0.03, 'Pijar', '#7fe8ff', n=36, m=5)
    for i in range(12):
        a = math.radians(30 * i)
        b.kotak((math.sin(a) * 0.95, math.cos(a) * 0.95, 0.69), (0.05, 0.22 if i % 3 == 0 else 0.13, 0.04), 'Logam', P['logam'], (0, 0, -math.degrees(a)), 0.008)
    for i in range(4):
        a = math.radians(45 + 90 * i)
        c, s = math.cos(a), math.sin(a)
        b.tabung([(c * 1.42, s * 1.42, 0.35), (c * 1.62, s * 1.62, 1.1), (c * 1.35, s * 1.35, 1.9), (c * 0.98, s * 0.98, 2.15)], [0.16, 0.12, 0.09, 0.03], 'Logam', P['logam'], 8, 11)
        b.bola((c * 0.98, s * 0.98, 2.2), 0.08, 'Pijar', '#7fe8ff', 8, 6)
    with b.bagian('Gir', (0, 0, 0.78), 'z', 12):
        b.gir((0, 0, 0), 0.72, 16, 0.08, 'Logam', P['logam'], (90, 0, 0), 6)
    b.lampu(0, -1.6, 1.6)


@R('Prop/Oven')
def _(b):
    b.kotak((0, 0, 0.45), (2.2, 1.7, 0.95), 'Batu', P['batu2'], bevel=0.05, bagi=0.6)
    if b.rinci:
        for nama, L in sisi(b, 2.2, 1.7):
            for i in range(4):
                n = 4 if i % 2 else 3
                for k in range(n):
                    b.kotak((-L / 2 + L * (k + 0.5) / n, -0.01, 0.12 + i * 0.22), (L / n - 0.03, 0.07, 0.2), 'Batu', P['batu'], bevel=0.03, ragam=0.13)
    b.kotak((0, 0, 0.95), (2.4, 1.9, 0.12), 'Batu', P['batu'], bevel=0.03)
    b.bola((0, 0.1, 0.98), (0.98, 0.82, 0.85), 'Genteng', '#c9805a', 20, 7, (0.5, 1))
    with b.di((0, -0.68, 1.0)):
        r = 0.42
        for i in range(9):
            a = math.pi * (i + 0.5) / 9
            b.kotak((math.cos(a) * r, 0, math.sin(a) * r), (0.2, 0.3, math.pi * r / 9), 'Batu', P['batu'], (0, -math.degrees(a), 0), 0.03, ragam=0.12)
        b.lempeng(b.busur(0.72, 0.36), 0.05, 'Api', '#ff8a30', (0, 0.02, 0.0))
    b.kotak((0, 0.55, 2.1), (0.5, 0.5, 0.9), 'Batu', P['batu'], bevel=0.04)
    b.kotak((0, 0.55, 2.56), (0.66, 0.66, 0.12), 'Batu', P['batu2'], bevel=0.03)
    b.tanda('Asap', (0, 0.55, 2.7))
    b.lampu(0, -1.0, 1.2)


@R('Prop/Tiang')
def _(b):
    tiang_batu(b, P, 2.6)


def tiang_batu(b, p, t, patah=False, r=0.42, alur=True):
    b.kotak((0, 0, 0.12), (r * 3.0, r * 3.0, 0.36), 'Batu', p['batu'], bevel=0.05)
    b.bubut((0, 0, 0.28), [(r * 1.3, 0), (r * 1.35, 0.08), (r * 1.15, 0.16), (r * 1.08, 0.22)], 'Batu', p['batu'], 18)
    n = max(3, int(t / 0.62))
    h = (t - 0.75) / n
    for i in range(n):
        g = b.ac(-0.02, 0.02) if patah else 0
        rr = r * (1 - 0.1 * i / n)
        if patah and i == n - 1:
            b.batu((g, 0, 0.5 + h * (i + 0.35)), (rr * 1.9, rr * 1.9, h * 1.1), p['batu'], benih=4)
            continue
        if alur and b.rinci:
            m = 14
            L = []
            for k in range(m * 2):
                a = math.pi * k / m
                q = rr * (1.0 if k % 2 == 0 else 0.9)
                L.append((math.cos(a) * q, math.sin(a) * q))
            b.lempeng(L, h - 0.015, 'Batu', p['batu'], (g, 0, 0.5 + h * (i + 1)), (-90, 0, 0), bevel=0.015, ragam=0.08)
        else:
            b.silinder((g, 0, 0.5 + h * i), rr, rr * 0.98, h - 0.01, 'Batu', p['batu'], 14)
    if not patah:
        b.bubut((0, 0, t - 0.25), [(r * 0.9, 0), (r * 1.3, 0.1), (r * 1.35, 0.16)], 'Batu', p['batu'], 18)
        b.kotak((0, 0, t - 0.02), (r * 2.9, r * 2.9, 0.16), 'Batu', p['batu'], bevel=0.04)
