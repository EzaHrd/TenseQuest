"""Past World: kota batu tua, genteng tanah liat, musim gugur."""
import math
import numpy as np
from bagian import *
from benda import campur, hexa, satuan
from resep_kini import gugus_kristal, tiang_batu, panji

P = PALET['lama']
SEMUA = {}


def R(nama):
    def d(f):
        SEMUA[nama] = f
        return f
    return d


def bata(b, L, z0, z1, p, n, lubang=(), lompat=0.0):
    """Bata menonjol acak di muka dinding."""
    if not b.rinci:
        return
    for i in range(n):
        x, z = b.ac(-L / 2 + 0.3, L / 2 - 0.3), z0 + round(b.ac(0.1, z1 - z0 - 0.15) / 0.24) * 0.24
        if any(a - 0.3 < x < c + 0.3 for a, c in lubang):
            continue
        b.kotak((x, 0.0, z), (b.ac(0.34, 0.6), 0.08, 0.21), 'Batu', p['batu'], bevel=0.03, ragam=0.16)


def benteng(b, L, z, p, n=None, t=0.42, tebal=0.4):
    """Gerigi menara di tepi atas dinding."""
    n = n or max(2, int(L / 0.8))
    for i in range(n):
        b.kotak((-L / 2 + L * (i + 0.5) / n, tebal / 2 - 0.05, z + t / 2), (L / n * 0.58, tebal, t), 'Batu', p['batu'], bevel=0.04, ragam=0.1)


def menara(b, w, h, p, atap=2.6, bertingkat=2, gerigi=False, bh='Batu', warna=None, pintu_=True):
    pondasi(b, w, w, p, 0.55)
    wd = warna or p['batu']
    b.kotak((0, 0, 0.4 + h / 2), (w, w, h), bh, wd, bevel=0.03, bagi=0.8, runcing=(0.93, 0.93), ragam=0.02)
    for nama, L in sisi(b, w, w):
        with b.di((0, 0, 0), (math.degrees(math.atan2(w * 0.035, h)) * -1, 0, 0)):
            bata(b, L * 0.9, 0.5, h + 0.2, p, int(h * 2.4))
            for s in (-1, 1):
                for i in range(int(h / 0.5)):
                    b.kotak((s * (L * (1 - 0.035 * i / (h / 0.5)) / 2 - 0.12), 0.0, 0.66 + i * 0.5), (0.36 if i % 2 else 0.24, 0.12, 0.46), 'Batu', campur(p['batu'], '#ffffff', 0.1), bevel=0.04, ragam=0.1)
            for t in range(bertingkat):
                z = 0.4 + h * (t + 0.55) / bertingkat
                jendela(b, 0, z, 0.62, 1.15, p, busur=True, palang=(1, 2), kayu=p['kayu'])
        if nama == 'depan' and pintu_:
            pintu(b, 0, 0.42, 1.0, 2.0, p, tangga=1)
    z = 0.4 + h
    b.kotak((0, 0, z + 0.1), (w + 0.35, w + 0.35, 0.28), 'Batu', campur(p['batu'], '#ffffff', 0.08), bevel=0.05)
    if b.rinci:
        for nama, L in sisi(b, w * 0.95, w * 0.95):
            for i in range(5):
                b.kotak((-L / 2 + L * (i + 0.5) / 5, -0.08, z - 0.12), (0.2, 0.3, 0.26), 'Batu', p['batu2'], bevel=0.04)
    if gerigi:
        for nama, L in sisi(b, w + 0.35, w + 0.35):
            benteng(b, L, z + 0.22, p)
    if atap:
        b.atap_limas(w * (0.86 if gerigi else 1.0), w * (0.86 if gerigi else 1.0), z + (0.35 if gerigi else 0.2), atap, p['atap'], warna2=p['atap2'], kayu=p['kayu'], tepi=0.15 if gerigi else 0.4)
        zz = z + atap + (0.35 if gerigi else 0.2)
        b.bubut((0, 0, zz - 0.05), [(0.13, 0), (0.05, 0.12), (0.11, 0.24), (0.02, 0.36), (0.015, 0.8), (0, 0.8)], 'Logam', p['logam'], 10)
    return z


@R('Bangunan/Past_Rumah')
def _(b):
    rumah(b, 4.7, 4.2, 1, P, atap=2.4, bahan_bawah='Batu', cer=(-0.27, 0.12), kelebihan=0, daun='#7a5a34', pola='x')


@R('Bangunan/Past_Runtuh')
def _(b):
    b.kotak((0, 0, -0.02), (5.4, 4.6, 0.34), 'Batu', P['batu2'], bevel=0.05, bagi=0.8)
    if b.rinci:
        for i in range(5):
            for k in range(4):
                b.kotak((-2.05 + i * 1.02, -1.55 + k * 1.02, 0.15), (0.97, 0.97, 0.1), 'Batu', P['batu'], bevel=0.03, ragam=0.12, r=(b.ac(-1.5, 1.5), b.ac(-1.5, 1.5), 0))

    def tembok(x, y, L, putar, tinggi):
        with b.di((x, y, 0.12), (0, 0, putar)):
            n = max(2, int(L / 0.55))
            for i in range(n):
                h = tinggi(i / (n - 1))
                m = max(1, int(h / 0.42))
                for k in range(m):
                    off = 0.14 if k % 2 else 0
                    b.kotak((-L / 2 + L * (i + 0.5) / n + off * (0 if i == n - 1 else 1), b.ac(-0.015, 0.015), 0.21 + k * 0.42), (L / n - 0.02, 0.42, 0.4), 'Batu', P['batu'], (0, b.ac(-1, 1), 0), 0.045, ragam=0.13)
    tembok(0, 1.95, 4.6, 0, lambda t: 3.0 - 1.9 * abs(math.sin(t * 5)))
    tembok(-2.2, 0.1, 3.6, 90, lambda t: 0.9 + 2.0 * t * t)
    tembok(2.2, 0.9, 2.0, 90, lambda t: 0.6 + 1.6 * t)
    tembok(-1.6, -1.85, 1.2, 0, lambda t: 1.6 - 1.0 * t)
    with b.di((0.45, 1.7, 0.1)):
        b.lempeng([(q[0] * 1.0, q[1]) for q in b.busur(1.3, 2.1)], 0.02, 'Halus', '#2c2620', (0, 0.02, 0))
    for i, (x, y, s) in enumerate(((1.3, -1.3, 0.8), (0.5, -0.2, 0.5), (-0.7, -1.0, 0.42), (1.8, -0.4, 0.5))):
        b.batu((x, y, 0.2 + s * 0.2), (s, s * 0.85, s * 0.7), P['batu'], P['lumut'], benih=20 + i)
    b.balok((-1.9, 0.6, 2.2), (1.2, -0.9, 0.35), 0.2, 'Kayu', P['kayu'])
    b.balok((-0.4, 1.8, 2.2), (0.9, -0.2, 0.3), 0.17, 'Kayu', P['kayu'])
    sulur(b, [(-1.9, 1.7, 0.2), (-1.7, 1.68, 1.4), (-1.2, 1.68, 2.4)], P, banyak=40, ukuran=0.4)
    semak(b, 2.1, -1.7, 0, 0.42, P, 22)


@R('Bangunan/Past_Lapak')
def _(b):
    def isi(b):
        for i in range(4):
            x = -1.05 + i * 0.7
            if i % 2 == 0:
                b.bubut((x, -0.5, 0.9), [(0, 0), (0.13, 0), (0.2, 0.18), (0.17, 0.36), (0.08, 0.44), (0.1, 0.52), (0, 0.5)], 'Genteng', ('#b5633c', '#8a5a3a')[i // 2], 14)
            else:
                for k, c in enumerate(('#7a3b30', '#4f6a58', '#b98a3f')):
                    b.kotak((x, -0.5, 0.95 + k * 0.1), (0.42 - k * 0.05, 0.3, 0.09), 'Halus', c, (0, 0, k * 14), 0.015)
        peti(b, -1.0, 0.45, 0, P, (0.7, 0.7, 0.7), 8)
        tong(b, 1.0, 0.45, 0, P, 0.85)
    lapak(b, P, '#a85a38', '#e6d3a8', isi)


@R('Bangunan/Past_Menara')
def _(b):
    menara(b, 3.4, 6.0, P, 2.7, 2)
    b.lampu(1.0, -2.3, 2.2)
    sulur(b, [(1.5, -1.85, 0.2), (1.35, -1.8, 1.8), (1.5, -1.75, 3.2)], P, banyak=44, ukuran=0.4)


@R('Bangunan/Past_Mercusuar')
def _(b):
    b.batu((0.3, 0.2, 0.1), (4.7, 4.5, 1.3), P['batu2'], P['lumut'], benih=31)
    b.bubut((0, 0, 0.4), [(2.05, 0), (2.05, 0.35), (1.9, 0.45)], 'Batu', P['batu'], 20)
    n = 13 if b.rinci else 5
    H, z0 = 9.6, 0.85
    for i in range(n):  # cincin batu bertumpuk, berselang warna
        t0, t1 = i / n, (i + 1) / n
        r0, r1 = 1.85 - 0.65 * t0 ** 0.8, 1.85 - 0.65 * t1 ** 0.8
        merah = int(t0 * 6) % 2 == 1
        b.bubut((0, 0, z0 + H * t0), [(r0 - 0.03, 0), (r0, 0.03), (r1, H / n - 0.03), (r1 - 0.03, H / n)], 'Batu', '#a8503c' if merah else '#e2d3b4', 22, ragam=0.05)
    b.bubut((0, 0, z0 + H - 0.05), [(1.2, 0), (1.5, 0.2), (1.8, 0.35), (1.8, 0.55), (0, 0.55)], 'Batu', P['batu'], 22)
    z = z0 + H + 0.5
    for i in range(12):
        a = math.pi / 6 * i
        b.balok((math.cos(a) * 1.7, math.sin(a) * 1.7, z), (math.cos(a) * 1.7, math.sin(a) * 1.7, z + 0.75), 0.05, 'Logam', P['besi'], bevel=0.01)
    for q in (0.4, 0.76):
        b.cincin((0, 0, z + q), 1.7, 0.03, 'Logam', P['besi'], n=28, m=6)
    b.bubut((0, 0, z), [(1.0, 0), (1.0, 0.3)], 'Batu', P['batu'], 10)
    b.bubut((0, 0, z + 0.3), [(0.95, 0), (0.95, 1.5)], 'Kaca', '#ffe9b8', 10, segi=True)
    for i in range(10):
        a = math.pi / 5 * i
        b.balok((math.cos(a) * 0.95, math.sin(a) * 0.95, z + 0.3), (math.cos(a) * 0.95, math.sin(a) * 0.95, z + 1.8), 0.06, 'Logam', P['besi'], bevel=0.01)
    with b.bagian('Suar', (0, 0, z + 1.0), 'z', 40):
        b.bola((0, 0, 0), 0.34, 'Pijar', '#ffd98a', 14, 9)
        for s in (-1, 1):
            b.bubut((s * 0.25, 0, 0), [(0.3, 0), (0.42, 0.3), (0.36, 0.3), (0.26, 0.05)], 'Logam', P['logam'], 14, (0, 90 * s, 0))
    b.bubut((0, 0, z + 1.8), [(0, 0), (1.25, 0), (1.25, 0.1), (0.95, 0.5), (0.5, 0.95), (0.16, 1.25), (0.2, 1.4), (0.05, 1.55), (0.02, 2.0), (0, 2.0)], 'Logam', '#8a3f34', 18)
    with b.di((0, -1.84, 0)):
        pintu(b, 0, 0.75, 0.95, 1.8, P, tangga=1)
    for z1, a in ((3.6, 25), (6.0, -30), (8.0, 10)):
        rr = 1.85 - 0.65 * ((z1 - z0) / H) ** 0.8
        with b.di((0, 0, 0), (0, 0, a)):
            with b.di((0, -rr, 0)):
                jendela(b, 0, z1, 0.5, 0.85, P, busur=True, palang=(1, 1))
    b.lampu(0, -1.4, z + 1.0)


@R('Bangunan/Past_Gerbang')
def _(b):
    for s in (-1, 1):
        with b.di((s * 4.0, 0, 0)):
            menara(b, 2.7, 5.6, P, 2.2, 2, gerigi=True, pintu_=False)
    w = 5.4
    b.lempeng([(-w / 2, 0)] + [(-w / 2, 5.4), (w / 2, 5.4), (w / 2, 0)] + [(math.cos(t) * 1.9, max(0.0, 2.3 + math.sin(t) * 1.9) if 0 < t < math.pi else 0) for t in np.linspace(0, math.pi, 13)], 1.7, 'Batu', P['batu'], (0, -0.85, 0), bevel=0.03)
    for muka in (0, 180):
        with b.di((0, 0, 0), (0, 0, muka)):
            with b.di((0, -0.85, 0)):
                for i in range(13):
                    a = math.pi * (i + 0.5) / 13
                    k = i == 6
                    b.kotak((math.cos(a) * 2.12, -0.05, 2.3 + math.sin(a) * 2.12), (0.5 if not k else 0.7, 0.2 if not k else 0.32, 0.48), 'Batu', campur(P['batu'], '#ffffff', 0.12), (0, -math.degrees(a), 0), 0.04, ragam=0.12)
                b.kotak((0, -0.05, 5.45), (w, 0.25, 0.25), 'Batu', campur(P['batu'], '#ffffff', 0.08), bevel=0.04)
                bata(b, w, 4.2, 5.3, P, 10)
                benteng(b, w, 5.55, P, 6)
    for i in range(7):  # jeruji terangkat
        x = -1.5 + i * 0.5
        b.balok((x, 0, 3.0 + 0.0), (x, 0, 4.0), 0.09, 'Logam', P['besi'], bevel=0.01)
        b.bubut((x, 0, 2.75), [(0, 0), (0.07, 0.25)], 'Logam', P['besi'], 4, segi=True)
    b.balok((-1.7, 0, 3.4), (1.7, 0, 3.4), 0.09, 'Logam', P['besi'], bevel=0.01)
    for s in (-1, 1):
        panji(b, s * 4.0, -1.62, 5.2, P, 0.9, 2.3)
    jam(b, 0, -0.98, 4.98, 0.4, P)
    for s in (-1, 1):
        lentera(b, s * 1.55, -1.05, 2.3, P, 1.2)
    b.lampu(0, -1.6, 2.8)


@R('Bangunan/Past_Arsip')
def _(b):
    """Gedung arsip: serambi bertiang, atap tanah liat, jendela tinggi."""
    w, d, h = 7.6, 5.0, 4.6
    pondasi(b, w + 0.4, d + 1.5, P, 0.7)
    with b.di((0, 0.6, 0.6)):
        b.kotak((0, 0, h / 2), (w, d, h), 'Batu', '#d9c6a2', bevel=0.03, bagi=0.8, ragam=0.02)
        for nama, L in sisi(b, w, d):
            m = 4 if nama in ('depan', 'belakang') else 3
            for i in range(m + 1):
                xx = -L / 2 + 0.2 + (L - 0.4) * i / m
                b.kotak((xx, -0.06, h / 2), (0.36, 0.22, h), 'Batu', P['batu'], bevel=0.03)
            for i in range(m):
                xx = -L / 2 + 0.2 + (L - 0.4) * (i + 0.5) / m
                if nama == 'depan' and i in (1, 2):
                    continue
                jendela(b, xx, 1.0, 0.85, 2.4, P, busur=True, palang=(1, 4))
            b.kotak((0, -0.03, h - 0.42), (L + 0.2, 0.2, 0.3), 'Batu', campur(P['batu'], '#ffffff', 0.1), bevel=0.05)
            if nama == 'depan':
                pintu(b, 0, 0.0, 1.5, 2.6, P, warna='#6a3f2c', tangga=0)
        b.atap_pelana(w, d, h, 2.3, P['atap'], warna2=P['atap2'], kayu=P['kayu'])
        with b.di((0, 0, 0), (0, 0, 90)):
            for bl in (False, True):
                gunungan(b, d, h, 2.3, w / 2, P, balik=bl, bahan='Batu', warna='#d9c6a2', kayu=False)
    # serambi
    for x in (-2.4, -0.95, 0.95, 2.4):
        with b.di((x, -2.55, 0.55)):
            tiang_batu(b, P, 3.5, r=0.24)
    b.kotak((0, -2.45, 4.2), (6.0, 1.0, 0.38), 'Batu', P['batu'], bevel=0.05)
    b.lempeng([(-3.1, 0), (3.1, 0), (0, 1.35)], 1.0, 'Batu', '#d9c6a2', (0, -2.95, 4.38), bevel=0.04)
    for s in (-1, 1):
        b.balok((s * 3.25, -2.45, 4.4), (0, -2.45, 5.85), 0.2, 'Batu', campur(P['batu'], '#ffffff', 0.1), lebar=1.2, bevel=0.04)
    jam(b, 0, -3.0, 4.88, 0.36, P)
    for i in range(3):
        b.kotak((0, -3.35 - i * 0.3, 0.5 - i * 0.2), (4.4 + i * 0.3, 0.7, 0.24), 'Batu', P['batu'], bevel=0.04, bagi=1.0)
    for i, c in enumerate(('#8a3b30', '#4f6a58', '#b98a3f', '#5a4a6a')):
        b.kotak((2.95, -3.1, 0.75 + i * 0.12), (0.5 - i * 0.03, 0.36, 0.11), 'Halus', c, (0, 0, i * 23), 0.02)
    b.lampu(0, -3.6, 3.0)


@R('Prop/Past_Pohon')
def _(b):
    pohon(b, P, 6.2, 2.0, batang='#5d4535', warna='#b5652a', warna2='#f0b445', banyak=420, daun=0.9)


@R('Prop/Past_PohonMati')
def _(b):
    pohon_mati(b, 5.6, '#6a5848', '#8a7560', 0.26, ('#a8562a', '#dc9a3c'), 26)


@R('Prop/Past_Semak')
def _(b):
    semak(b, 0, 0, 0, 0.8, P, 60, '#8a6a2c', '#dcae48')


@R('Prop/Past_Tong')
def _(b):
    tong(b, -0.4, 0.05, 0, P)
    with b.di((0.5, -0.05, 0.36), (90, 0, 24)):
        tong(b, 0, 0, -0.4, P, 0.92)


@R('Prop/Past_Peti')
def _(b):
    peti(b, -0.25, 0.05, 0, P, (0.95, 0.95, 0.9), 8)
    peti(b, -0.2, 0.08, 0.91, P, (0.66, 0.66, 0.62), -16)
    karung(b, 0.55, -0.25, 0, 0.85, '#b89a6a')


@R('Prop/Past_Gerobak')
def _(b):
    def m(b):
        peti(b, -0.1, 0.45, 0.69, P, (0.55, 0.5, 0.5), 12)
        peti(b, 0.15, 1.1, 0.69, P, (0.6, 0.6, 0.42), -8)
        for k, c in enumerate(('#7a3b30', '#4f6a58', '#b98a3f')):
            b.kotak((0.15, 1.1, 1.17 + k * 0.1), (0.4 - k * 0.04, 0.3, 0.09), 'Halus', c, (0, 0, k * 20), 0.015)
    gerobak(b, P, m)


@R('Prop/Past_Sumur')
def _(b):
    for k in range(4):
        n = 12
        for i in range(n if b.rinci else 0):
            a = 360 * (i + 0.5 * (k % 2)) / n
            with b.di((0, 0, 0), (0, 0, a)):
                b.kotak((0.86, 0, 0.14 + k * 0.24), (0.28, 0.43, 0.22), 'Batu', P['batu'], bevel=0.045, ragam=0.14)
    if not b.rinci:
        b.bubut((0, 0, 0), [(1.0, 0), (1.0, 0.95), (0.72, 0.95), (0.72, 0.3), (0, 0.3)], 'Batu', P['batu'], 14)
    b.bubut((0, 0, 0.94), [(0.7, 0), (1.03, 0), (1.06, 0.05), (1.03, 0.12), (0.7, 0.12)], 'Batu', campur(P['batu'], '#ffffff', 0.12), 20)
    b.bubut((0, 0, 0.55), [(0, 0), (0.76, 0)], 'Air', '#6f9a94', 16)
    for s in (-1, 1):
        b.kotak((s * 0.92, 0, 1.35), (0.14, 0.16, 2.1), 'Kayu', P['kayu'], bevel=0.025)
    b.silinder((-0.86, 0, 1.75), 0.085, 0.085, 1.72, 'Kayu', P['kayu2'], 10, (0, 90, 0))
    b.tabung([(0.98, 0, 1.75), (1.18, 0, 1.75), (1.18, 0, 1.5), (1.36, 0, 1.5)], 0.025, 'Logam', P['besi'], 6)
    b.balok((0.1, 0, 1.68), (0.1, 0, 1.32), 0.03, 'Kain', '#b89a6a', bevel=0)
    b.bubut((0.1, 0, 1.0), [(0, 0), (0.15, 0), (0.19, 0.28), (0.16, 0.28), (0, 0.2)], 'Kayu', P['kayu2'], 12)
    b.atap_pelana(1.7, 1.5, 2.3, 0.6, P['atap'], tepi=0.18, samping=0.12, lekuk=0.05, warna2=P['atap2'], ubin=(0.24, 0.26), kayu=P['kayu'])


def patung(b, p, t=1.9, batu='#cfc0a4', pecah=False):
    """Patung penjaga waktu berjubah memegang jam pasir."""
    b.kotak((0, 0, 0.12), (1.35, 1.35, 0.34), 'Batu', p['batu2'], bevel=0.05)
    b.kotak((0, 0, 0.62), (0.98, 0.98, 0.76), 'Batu', p['batu'], bevel=0.05)
    b.kotak((0, 0, 1.04), (1.16, 1.16, 0.16), 'Batu', campur(p['batu'], '#ffffff', 0.1), bevel=0.04)
    b.kotak((0, -0.5, 0.62), (0.6, 0.05, 0.36), 'Logam', p['logam'], bevel=0.012)
    with b.di((0, 0, 1.12), s=t / 2.0):
        n = 20
        baris = [(0.42, 0), (0.44, 0.06), (0.36, 0.5), (0.27, 0.95), (0.24, 1.12), (0.3, 1.36), (0.25, 1.5), (0.09, 1.58), (0.08, 1.66)]
        L = 11 if not b.rinci else n * 2
        V, N, F, U = [], [], [], []
        for k, (r, z) in enumerate(baris):
            for i in range(L + 1):
                a = 2 * math.pi * i / L
                lip = 1 + (0.09 * max(0, 1 - z / 1.2)) * math.cos(a * 9)
                V.append((math.cos(a) * r * lip, math.sin(a) * r * lip * 0.72, z))
                N.append((math.cos(a) - 0.5 * math.sin(a) * math.sin(a * 9) * max(0, 1 - z / 1.2) * -1, math.sin(a) / 0.72, 0.15))
                U.append((a * 0.3, z))
        F = [(k * (L + 1) + i, k * (L + 1) + i + 1, (k + 1) * (L + 1) + i + 1, (k + 1) * (L + 1) + i) for k in range(len(baris) - 1) for i in range(L)]
        b.tambah('Batu', V, N, F, batu, U)
        if not pecah:
            b.bola((0, -0.01, 1.8), (0.13, 0.145, 0.17), 'Batu', batu, 14, 9)
            b.bubut((0, 0.03, 1.62), [(0.17, 0), (0.2, 0.12), (0.19, 0.24), (0.12, 0.36), (0, 0.42)], 'Batu', campur(batu, '#000000', 0.08), 14, (-8, 0, 0))
        for s in (-1, 1):
            b.tabung([(s * 0.27, 0, 1.4), (s * 0.36, -0.12, 1.14), (s * 0.14, -0.36, 1.1)], [0.085, 0.08, 0.055], 'Batu', batu, 9, 9)
            b.tabung([(s * 0.36, -0.1, 1.12), (s * 0.33, -0.12, 0.85), (s * 0.3, -0.05, 0.68)], [0.09, 0.07, 0.02], 'Batu', batu, 7, 6)
        for z0, a in ((1.0, 0), (1.42, 180)):
            b.bubut((0, -0.4, z0), [(0.11, 0), (0.12, 0.03), (0.1, 0.05), (0.015, 0.21)], 'Logam', p['logam'], 12, (a, 0, 0))


@R('Prop/Past_Patung')
def _(b):
    patung(b, P)


@R('Prop/Past_Lengkung')
def _(b):
    for s in (-1, 1):
        for k in range(5 if s < 0 else 5):
            b.kotak((s * 1.62, b.ac(-0.02, 0.02), 0.3 + k * 0.5), (0.9 + (0.14 if k == 0 else 0), 0.95 + (0.14 if k == 0 else 0), 0.48), 'Batu', P['batu'], bevel=0.05, ragam=0.12)
    n = 11
    for i in range(n):
        if i == 8:
            continue
        a = math.pi * (i + 0.5) / n
        b.kotak((math.cos(a) * 1.45, 0, 2.55 + math.sin(a) * 1.25), (0.62, 0.9, 0.42), 'Batu', campur(P['batu'], '#ffffff', 0.08), (0, -math.degrees(a), b.ac(-2, 2)), 0.05, ragam=0.13)
    b.batu((-1.3, -0.75, 0.2), (0.7, 0.5, 0.5), P['batu'], P['lumut'], benih=41)
    sulur(b, [(1.7, -0.52, 0.1), (1.6, -0.55, 1.5), (1.4, -0.52, 2.7), (0.7, -0.5, 3.6)], P, banyak=60, ukuran=0.42)
    sulur(b, [(-1.5, 0.5, 0.1), (-1.6, 0.55, 1.6), (-1.35, 0.5, 2.8)], P, banyak=36, ukuran=0.4)


@R('Prop/Past_Panji')
def _(b):
    b.bubut((0, 0, 0), [(0.32, -0.1), (0.32, 0.1), (0.2, 0.2), (0.07, 0.26), (0.055, 3.75)], 'Kayu', P['kayu'], 10)
    b.bubut((0, 0, 3.72), [(0.09, 0), (0.05, 0.08), (0.1, 0.18), (0, 0.4)], 'Logam', P['logam'], 8)
    panji(b, 0.0, -0.1, 3.5, P, 0.95, 2.3)


@R('Prop/Past_Obor')
def _(b):
    obor(b, P)


def obor(b, p, t=1.7, api='#ff9a35'):
    b.bubut((0, 0, 0), [(0.26, -0.1), (0.26, 0.08), (0.15, 0.18), (0.07, 0.3), (0.06, t)], 'Kayu', p['kayu'], 9)
    b.bubut((0, 0, t - 0.05), [(0.05, 0), (0.2, 0.16), (0.24, 0.36), (0.2, 0.36), (0.12, 0.2), (0, 0.18)], 'Logam', p['besi'], 10)
    for i in range(5):
        a = 2 * math.pi * i / 5
        b.balok((math.cos(a) * 0.2, math.sin(a) * 0.2, t + 0.1), (math.cos(a) * 0.25, math.sin(a) * 0.25, t + 0.45), 0.03, 'Logam', p['besi'], bevel=0.006)
    b.tanda('Api', (0, 0, t + 0.22))
    b.bubut((0, 0, t + 0.12), [(0.12, 0), (0.17, 0.14), (0.1, 0.36), (0, 0.6)], 'Api', api, 8, goyang=0.03)
    b.lampu(0, -0.2, t + 0.6)


@R('Prop/Past_Rak')
def _(b):
    k = P['kayu']
    w, h, d = 1.5, 2.4, 0.5
    b.kotak((0, d / 2 - 0.03, h / 2), (w, 0.05, h), 'Kayu', campur(k, '#000000', 0.2), bevel=0.01)
    for s in (-1, 1):
        b.kotak((s * (w / 2 - 0.04), 0, h / 2), (0.08, d, h), 'Kayu', k, bevel=0.015)
    b.kotak((0, 0, h + 0.03), (w + 0.16, d + 0.12, 0.1), 'Kayu', P['kayu2'], bevel=0.025)
    c = ('#8a3b30', '#4f6a58', '#b98a3f', '#3f5a7a', '#6a4a6a', '#d9c9a0')
    for i in range(5):
        z = 0.08 + i * 0.56
        b.kotak((0, 0, z), (w - 0.12, d - 0.04, 0.06), 'Kayu', P['kayu2'], bevel=0.012)
        if i == 4:
            break
        x = -w / 2 + 0.12
        while x < w / 2 - 0.2:
            t = b.ac(0.05, 0.1) if b.rinci else 0.3
            if b.acak.random() < 0.12:
                x += 0.12
                continue
            hh = b.ac(0.28, 0.42)
            b.kotak((x + t / 2, -0.02, z + 0.03 + hh / 2), (t - 0.008, 0.3, hh), 'Halus', b.ragam(c[b.acak.integers(6)], 0.1), (0, b.ac(-3, 3), 0), 0.01)
            x += t


@R('Prop/Past_Kolom')
def _(b):
    tiang_batu(b, P, 3.3, patah=True)
    b.batu((0.62, -0.45, 0.14), (0.5, 0.42, 0.38), P['batu'], P['lumut'], benih=52)
    sulur(b, [(0.42, -0.2, 0.2), (0.4, -0.3, 1.2), (0.1, -0.44, 2.0)], P, banyak=26, ukuran=0.32)


@R('Prop/Past_Batu')
def _(b):
    batu_tumpuk(b, dict(P, batu='#b89a78', batu2='#a58562'), 1.05, benih=61)


@R('Prop/Past_Pagar')
def _(b):
    L, h = 3.8, 0.9
    for s in (-1, 0, 1):
        b.kotak((s * (L / 2 - 0.2), 0, 0.42), (0.4, 0.4, 1.0), 'Batu', P['batu'], bevel=0.05, ragam=0.1)
        b.kotak((s * (L / 2 - 0.2), 0, 0.95), (0.5, 0.5, 0.12), 'Batu', campur(P['batu'], '#ffffff', 0.1), bevel=0.04)
    for s in (-1, 1):
        for k in range(2):
            n = 3
            for i in range(n):
                b.kotak((s * 0.95 + (i - 1) * 0.46 + (0.1 if k else -0.05), 0, 0.12 + k * 0.29), (0.45, 0.28, 0.28), 'Batu', P['batu2'], bevel=0.045, ragam=0.14)
        b.kotak((s * 0.95, 0, 0.6), (1.5, 0.34, 0.1), 'Batu', P['batu'], bevel=0.03)
