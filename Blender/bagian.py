"""Bagian bangunan yang dipakai berulang: jendela, pintu, dinding berangka kayu, lentera, cerobong, jam, tanaman."""
import contextlib
import math
import numpy as np
from benda import campur, hexa, satuan

PALET = {
    'kini': dict(dinding='#f3e4c6', kayu='#7a5238', kayu2='#96693f', batu='#b9ad9c', batu2='#9f9384', atap='#4a6ea6', atap2='#6d8fc0', logam='#d3a044', besi='#3d434f', daun='#4f8a35', daun2='#a4cf55', pijar='#ffcf7a', kaca='#33506a', kain='#c9503f', kain2='#f4e9d2', lumut='#7f9c4a'),
    'lama': dict(dinding='#d9bf95', kayu='#6b4a35', kayu2='#83603f', batu='#bda98a', batu2='#a18c6f', atap='#a5583a', atap2='#c27a4e', logam='#b98a45', besi='#4a433d', daun='#a5752a', daun2='#e0a83f', pijar='#ffb057', kaca='#4a4a42', kain='#8f3b34', kain2='#e2cfa5', lumut='#94904a'),
    'depan': dict(dinding='#eef3f8', kayu='#8d9aac', kayu2='#b4c0cf', batu='#c3cedb', batu2='#93a3b8', atap='#39688f', atap2='#4f86ad', logam='#aebccd', besi='#39455a', daun='#2c9c86', daun2='#83e3b9', pijar='#6be9ff', kaca='#1f4a68', kain='#2f7fc4', kain2='#e8f6ff', lumut='#4fae98'),
    'hilang': dict(dinding='#ddd0ee', kayu='#5d4a7c', kayu2='#7a649c', batu='#aa9ccb', batu2='#8c7fb2', atap='#6a4fa8', atap2='#9276cc', logam='#d8b36a', besi='#443a5e', daun='#a65cc0', daun2='#f0a8dd', pijar='#d9a6ff', kaca='#4a3a70', kain='#7d4fb5', kain2='#f1e3ff', lumut='#8f7fd0'),
}


def sisi(b, w, d):
    """Empat muka bangunan: (nama, lebar). Di dalamnya, y = 0 adalah permukaan dinding dan -Y mengarah ke luar."""
    for nama, putar, lebar, jauh in (('depan', 0, w, d / 2), ('kanan', 90, d, w / 2), ('belakang', 180, w, d / 2), ('kiri', 270, d, w / 2)):
        with b.di((0, 0, 0), (0, 0, putar)):
            with b.di((0, -jauh, 0)):
                yield nama, lebar


def pondasi(b, w, d, p, t=0.5, lebih=0.14):
    """Alas batu: susunan bongkah besar bersudut halus."""
    b.kotak((0, 0, t / 2 - 0.2), (w + lebih, d + lebih, t + 0.3), 'Batu', campur(p['batu2'], '#000000', 0.15), bevel=0.03)
    if not b.rinci:
        return
    for nama, L in sisi(b, w + lebih * 2, d + lebih * 2):
        n = max(3, int(L / 0.62))
        x = -L / 2
        for i in range(n):
            wb = L / n * b.ac(0.85, 1.12) if i < n - 1 else L / 2 - x
            b.kotak((x + wb / 2, 0.05, t / 2 - 0.02 + b.ac(-0.02, 0.02)), (wb - 0.025, 0.18, t + 0.02), 'Batu', p['batu'], bevel=0.045, ragam=0.1)
            x += wb


def jendela(b, x, z, w, h, p, busur=False, daun_jendela=False, bunga=False, palang=(1, 2), kayu=None, ambang=True, warna_daun=None, pijar=False):
    """Jendela di muka dinding (y = 0). z = alas jendela."""
    kayu = kayu or p['kayu']
    with b.di((x, 0, z)):
        if busur:
            B = b.busur(w, h, 10 if b.rinci else 5)
            b.lempeng(B, 0.05, 'Jendela', p['kaca'], (0, -0.03, 0))
            L = b.busur(w + 0.2, h + 0.1, 10 if b.rinci else 5)
            L = [(q[0], q[1] - (0.1 if i < 2 else 0)) for i, q in enumerate(L)]
            b.lempeng(L, 0.12, 'Kayu', kayu, (0, -0.1, 0), lubang=B, bevel=0.015)
        else:
            b.kotak((0, -0.005, h / 2), (w, 0.05, h), 'Jendela', p['kaca'], bevel=0)
            for s in (-1, 1):
                b.kotak((s * (w / 2 + 0.03), -0.05, h / 2), (0.1, 0.13, h + 0.1), 'Kayu', kayu, bevel=0.015)
            b.kotak((0, -0.06, h + 0.05), (w + 0.26, 0.17, 0.12), 'Kayu', kayu, bevel=0.02)
        if b.rinci:
            for i in range(1, palang[0] + 1):
                b.kotak((-w / 2 + w * i / (palang[0] + 1), -0.045, h / 2), (0.045, 0.05, h * (0.98 if not busur else 0.97)), 'Kayu', kayu, bevel=0.008)
            for i in range(1, palang[1] + 1):
                b.kotak((0, -0.043, h * i / (palang[1] + 1)), (w, 0.045, 0.04), 'Kayu', kayu, bevel=0.008)
        if ambang:
            b.kotak((0, -0.12, -0.04), (w + 0.34, 0.26, 0.09), 'Kayu', kayu, bevel=0.02)
        if daun_jendela:
            for s in (-1, 1):
                with b.di((s * (w / 2 + 0.09), -0.06, 0), (0, 0, -s * 14)):
                    dw = w * 0.5
                    b.kotak((s * dw / 2, 0, h / 2), (dw, 0.05, h), 'Kayu', warna_daun or p['atap'], bevel=0.012)
                    if b.rinci:
                        for q in (0.16, 0.5, 0.84):
                            b.kotak((s * dw / 2, -0.035, h * q), (dw * 0.92, 0.03, 0.07), 'Kayu', campur(warna_daun or p['atap'], '#ffffff', 0.18), bevel=0.008)
                        b.kotak((s * dw / 2, -0.035, h * 0.67), (dw * 0.62, 0.02, h * 0.22), 'Kayu', campur(warna_daun or p['atap'], '#000000', 0.12), bevel=0.006)
        if bunga:
            kotak_bunga(b, 0, -0.3, -0.12, w + 0.16, p)


def kotak_bunga(b, x, y, z, w, p, warna=('#e8574f', '#ffd35c', '#f7f1e3')):
    b.kotak((x, y, z), (w, 0.26, 0.22), 'Kayu', p['kayu2'], bevel=0.02)
    n = max(2, int(w / 0.26))
    b.tajuk([(x - w / 2 + w * (i + 0.5) / n, y, z + 0.17, 0.2, 0.17, 0.15) for i in range(n)], n * 9, 0.24, campur(p['daun'], '#000000', 0.1), p['daun2'], goyang=lambda q: 0.03, dasar=z)
    if b.rinci:
        for i in range(n * 3):
            c = warna[i % len(warna)]
            b.bola((x + b.ac(-w / 2, w / 2) * 0.95, y - b.ac(0.02, 0.17), z + b.ac(0.12, 0.34)), 0.045, 'Halus', c, 6, 5)


def pintu(b, x, z, w, h, p, busur=True, warna=None, kanopi=False, tangga=1, bingkai='batu'):
    warna = warna or p['kayu2']
    with b.di((x, 0, z)):
        B = b.busur(w, h, 12 if b.rinci else 6) if busur else [(-w / 2, 0), (w / 2, 0), (w / 2, h), (-w / 2, h)]
        b.lempeng(B, 0.08, 'Kayu', campur(warna, '#000000', 0.25), (0, -0.05, 0))
        t = 0.2
        L = b.busur(w + 2 * t, h + t, 12 if b.rinci else 6) if busur else [(-w / 2 - t, 0), (w / 2 + t, 0), (w / 2 + t, h + t), (-w / 2 - t, h + t)]
        if b.rinci and busur and bingkai == 'batu':
            # batu lengkung satu per satu
            r = w / 2 + t / 2 + 0.01
            hb = h - w / 2
            n = 9
            for i in range(n):
                a = math.pi * (i + 0.5) / n
                kunci = i == n // 2
                b.kotak((math.cos(a) * r, -0.06, hb + math.sin(a) * r), (t + (0.1 if kunci else 0), 0.24 if kunci else 0.2, math.pi * r / n - 0.02), 'Batu', p['batu'], (0, -math.degrees(a), 0), 0.03, ragam=0.1)
            m = max(2, int(hb / 0.4))
            for s in (-1, 1):
                for i in range(m):
                    b.kotak((s * (w / 2 + t / 2 + 0.01), -0.06, hb * (i + 0.5) / m), (t + (0.05 if i % 2 else 0), 0.2, hb / m - 0.02), 'Batu', p['batu'], bevel=0.03, ragam=0.1)
        else:
            b.lempeng(L, 0.18, 'Batu' if bingkai == 'batu' else 'Kayu', p['batu'] if bingkai == 'batu' else p['kayu'], (0, -0.14, 0), lubang=None if not busur and False else B, bevel=0.02)
        if b.rinci:
            n = max(3, int(w / 0.22))
            for i in range(n):
                xx = -w / 2 + w * (i + 0.5) / n
                hh = h if not busur else h - w / 2 + math.sqrt(max(0, (w / 2) ** 2 - xx ** 2)) - 0.03
                b.kotak((xx, -0.075, hh / 2), (w / n - 0.012, 0.05, hh - 0.02), 'Kayu', warna, bevel=0.012, ragam=0.09)
            for q in (0.22, 0.62):
                b.kotak((0, -0.11, h * q), (w * 0.94, 0.03, 0.09), 'Logam', p['besi'], bevel=0.01)
            b.cincin((w * 0.3, -0.14, h * 0.44), 0.065, 0.014, 'Logam', p['logam'], (90, 0, 0), 14, 6)
            b.bola((w * 0.3, -0.12, h * 0.44 + 0.065), 0.03, 'Logam', p['logam'], 8, 5)
        for i in range(tangga):
            b.kotak((0, -0.28 - i * 0.28, -z - 0.0 + max(0.06, z - (i + 0.5) * (z / max(1, tangga)) - 0.02) / 2 - 0.05), (w + 0.7 + i * 0.2, 0.62, max(0.06, z - (i + 0.5) * (z / max(1, tangga)) - 0.02) + 0.1), 'Batu', p['batu'], bevel=0.035)
        if kanopi:
            W = w / 2 + 0.55
            for s in (-1, 1):
                b.balok((s * (W - 0.12), -0.02, h - 0.12), (s * (W - 0.12), -0.62, h + 0.33), 0.09, 'Kayu', p['kayu'])
            S, lb, pj = b.lereng((-W, -0.95, h + 0.28), (W, -0.95, h + 0.28), (W, 0.02, h + 0.78), (-W, 0.02, h + 0.78), 0.03)
            b.genteng(S, lb, pj, p['atap'], ubin=(0.26, 0.28), warna2=p['atap2'])
            b.kotak((0, -0.86, h + 0.27), (2 * W, 0.1, 0.1), 'Kayu', p['kayu'])
            b.lempeng([(-0.95 * W, 0), (0.95 * W, 0), (0.95 * W, 0.04), (-0.95 * W, 0.04)], 0.9, 'Kayu', campur(p['kayu'], '#000000', .2), (0, -0.88, h + 0.3), (27, 0, 0))


def lentera(b, x, y, z, p, s=1.0, gantung=True, menyala=True):
    """Lentera besi berkaca; menyala saat malam."""
    with b.di((x, y, z), s=s):
        b.silinder((0, 0, -0.02), 0.11, 0.13, 0.05, 'Logam', p['besi'], 6)
        b.bubut((0, 0, 0.03), [(0.075, 0), (0.1, 0.06), (0.1, 0.24), (0.075, 0.28)], 'Pijar', p['pijar'], 6, segi=True)
        if b.rinci:
            for i in range(6):
                a = math.pi / 3 * i
                b.balok((math.cos(a) * 0.105, math.sin(a) * 0.105, 0.02), (math.cos(a) * 0.115, math.sin(a) * 0.115, 0.31), 0.018, 'Logam', p['besi'], bevel=0.004)
        b.bubut((0, 0, 0.3), [(0, 0), (0.17, 0), (0.17, 0.02), (0.07, 0.13), (0.03, 0.15), (0.03, 0.19), (0, 0.19)], 'Logam', p['besi'], 6, segi=True)
        if gantung:
            b.cincin((0, 0, 0.23), 0.035, 0.01, 'Logam', p['besi'], (90, 0, 0), 10, 5)


def lentera_dinding(b, x, z, p, s=1.0):
    with b.di((x, 0, z)):
        b.tabung([(0, 0, 0.1), (0, -0.12, 0.3), (0, -0.3, 0.3), (0, -0.34, 0.2)], 0.018, 'Logam', p['besi'], 6, 8)
        b.kotak((0, -0.01, 0.12), (0.09, 0.04, 0.3), 'Logam', p['besi'], bevel=0.01)
        lentera(b, 0, -0.34, -0.24, p, s)


def cerobong(b, x, y, z0, z1, p, w=0.6, asap=True):
    b.kotak((x, y, (z0 + z1) / 2), (w * 0.86, w * 0.86, z1 - z0), 'Batu', campur(p['batu2'], '#000000', 0.12), bevel=0.02)
    if b.rinci:
        n = int((z1 - z0) / 0.24)
        for i in range(n):
            for s in range(4):
                a = 90 * s
                with b.di((x, y, z0 + (i + 0.5) * (z1 - z0) / n), (0, 0, a)):
                    off = 0.25 * w if i % 2 else 0
                    for q in ((-0.25, 0.25) if i % 2 == 0 else (-0.36, 0.0, 0.36)):
                        lw = 0.46 if i % 2 == 0 else (0.24 if q else 0.44)
                        b.kotak((q * w, -w * 0.44, 0), (lw * w, 0.09, (z1 - z0) / n - 0.02), 'Batu', p['batu'], bevel=0.02, ragam=0.13)
    b.kotak((x, y, z1 + 0.06), (w + 0.2, w + 0.2, 0.16), 'Batu', p['batu'], bevel=0.03)
    for s in (-1, 1):
        b.bubut((x + s * w * 0.22, y, z1 + 0.13), [(0.0, 0.0), (0.12, 0), (0.1, 0.26), (0.125, 0.3), (0.09, 0.3), (0.08, 0.1), (0, 0.1)], 'Genteng', '#b5694a', 10)
    if asap:
        b.tanda('Asap', (x - w * 0.22, y, z1 + 0.5))


def rangka(b, L, z0, z1, p, pola='x', tiang=1.35, tebal=0.16, lubang=()):
    """Rangka kayu di muka dinding plester: tiang, palang, dan silang. lubang: rentang x yang dibiarkan kosong dari silang."""
    h = z1 - z0
    b.kotak((0, -0.03, z0 + tebal / 2), (L + 0.1, 0.12, tebal), 'Kayu', p['kayu'], bevel=0.02)
    b.kotak((0, -0.03, z1 - tebal / 2), (L + 0.1, 0.12, tebal), 'Kayu', p['kayu'], bevel=0.02)
    n = max(1, int(round(L / tiang)))
    X = [-L / 2 + tebal / 2 + (L - tebal) * i / n for i in range(n + 1)]
    for i, x in enumerate(X):
        if 0 < i < n and any(a - 0.02 < x < c + 0.02 for a, c in lubang):
            continue
        b.kotak((x, -0.03, (z0 + z1) / 2), (tebal, 0.13 if i in (0, n) else 0.1, h - tebal), 'Kayu', p['kayu'], bevel=0.02)
    if not b.rinci:
        return
    for i in range(n):
        a, c = X[i] + tebal / 2, X[i + 1] - tebal / 2
        if any(not (c < l0 or a > l1) for l0, l1 in lubang):
            continue
        za, zc = z0 + tebal, z1 - tebal
        t = 0.11
        q = pola if pola != 'campur' else 'x/v\\'[(i + int(L * 7)) % 4]
        if q in 'x/':
            b.balok((a, -0.02, za), (c, -0.02, zc), t, 'Kayu', p['kayu'], atas=(0, -1, 0), bevel=0.015)
        if q in 'x\\':
            b.balok((c, -0.025, za), (a, -0.025, zc), t, 'Kayu', p['kayu'], atas=(0, -1, 0), bevel=0.015)
        if q == 'v':
            m = (a + c) / 2
            b.balok((m, -0.02, za), (a, -0.02, zc), t, 'Kayu', p['kayu'], atas=(0, -1, 0), bevel=0.015)
            b.balok((m, -0.02, za), (c, -0.02, zc), t, 'Kayu', p['kayu'], atas=(0, -1, 0), bevel=0.015)


def gunungan(b, w, z, t, y, p, jendela_=True, bahan='Plester', warna=None, kayu=True, balik=False, jam_=False):
    """Segitiga dinding di bawah atap pelana; menghadap -Y pada y."""
    with b.di((0, 0, 0), (0, 0, 180 if balik else 0)):
        with b.di((0, -y, 0)):
            # sisi miring ikut melentik bersama atap supaya dinding tidak menembus genteng
            nx, nz = t / math.hypot(t, w / 2), w / 2 / math.hypot(t, w / 2)
            K = []
            for f in (0.0, 0.2, 0.4, 0.6, 0.8, 0.96):
                v = 0.14 + 0.86 * f
                g = 0.56 * v * (1 - v) + 0.05
                K.append((max(0.01, w / 2 * (1 - f) - nx * g), z + t * f - nz * g))
            b.lempeng([(-w / 2, z - 0.3), (w / 2, z - 0.3)] + K + [(-x, zz) for x, zz in reversed(K)], 0.12, bahan, warna or p['dinding'])
            if kayu:
                b.kotak((0, -0.03, z + 0.06), (w + 0.1, 0.14, 0.16), 'Kayu', p['kayu'])
                if b.rinci:
                    b.kotak((0, -0.02, z + t * 0.79), (0.13, 0.1, t * 0.42), 'Kayu', p['kayu'], bevel=0.015)
                    zz = z + t * 0.58
                    hw = w / 2 * (1 - 0.58)
                    b.kotak((0, -0.025, zz), (hw * 2, 0.1, 0.12), 'Kayu', p['kayu'], bevel=0.015)
                    for s in (-1, 1):
                        b.balok((s * w * 0.29, -0.02, z + 0.1), (s * w * 0.13, -0.02, zz), 0.1, 'Kayu', p['kayu'], atas=(0, -1, 0), bevel=0.012)
            if jam_:
                jam(b, 0, -0.06, z + t * 0.33, min(w * 0.17, t * 0.3), p)
            elif jendela_:
                h = min(t * 0.4, 0.8)
                jendela(b, 0, z + t * 0.13, h * 0.7, h, p, busur=True, palang=(1, 1), ambang=False)


def jam(b, x, y, z, r, p, jarum=True, laju=6.0, pinggir=None):
    """Muka jam menghadap -Y; jarumnya berputar pelan."""
    with b.di((x, y, z)):
        b.silinder((0, 0.02, 0), r, r, 0.07, 'Halus', '#fbf3df', 28, (90, 0, 0))
        b.cincin((0, -0.05, 0), r, r * 0.09, 'Logam', pinggir or p['logam'], (90, 0, 0), 32)
        if b.rinci:
            b.cincin((0, -0.055, 0), r * 0.62, r * 0.018, 'Logam', p['logam'], (90, 0, 0), 28, 6)
            for i in range(12):
                a = math.radians(30 * i)
                k = 1 if i % 3 == 0 else 0.62
                b.kotak((math.sin(a) * r * 0.78, -0.06, math.cos(a) * r * 0.78), (r * 0.06 * (1.4 if i % 3 == 0 else 1), 0.03, r * 0.2 * k), 'Logam', p['besi'], (0, math.degrees(a), 0), 0.006)
        if jarum:
            for nama, pj, lb, lj, yy in (('Menit', 0.72, 0.055, laju, -0.09), ('Jam', 0.46, 0.08, laju / 12, -0.075)):
                with b.bagian(nama, (0, yy, 0), 'y', lj):
                    b.lempeng([(-r * lb, -r * 0.14), (r * lb, -r * 0.14), (r * lb * 0.9, r * pj * 0.7), (r * lb * 1.7, r * pj * 0.72), (0, r * pj), (-r * lb * 1.7, r * pj * 0.72), (-r * lb * 0.9, r * pj * 0.7)], 0.02, 'Logam', p['besi'])
            b.silinder((0, -0.05, 0), r * 0.09, r * 0.09, 0.08, 'Logam', p['logam'], 12, (90, 0, 0))


def tong(b, x, y, z, p, s=1.0, r=(0, 0, 0), isi=None):
    with b.di((x, y, z), r, s):
        n = 12
        prof = [(0.3, 0), (0.37, 0.22), (0.39, 0.45), (0.37, 0.68), (0.3, 0.9)]
        if b.rinci:
            for i in range(n):
                a = 2 * math.pi * i / n
                with b.di((0, 0, 0), (0, 0, math.degrees(a))):
                    w = 2 * math.pi / n * 0.94
                    V, N, U = [], [], []
                    for k, (rr, zz) in enumerate(prof):
                        for q in (-0.5, 0.5):
                            V.append((math.cos(q * w) * rr, math.sin(q * w) * rr, zz)); N.append((1, q * 0.4, (0.45 - zz) * -0.3)); U.append((zz, q * 0.2))
                    b.tambah('Kayu', V, N, [(2 * k, 2 * k + 1, 2 * k + 3, 2 * k + 2) for k in range(4)], b.ragam(p['kayu2'], 0.12), U)
            b.bubut((0, 0, 0), [(0.29, 0.02), (0.355, 0.22), (0.375, 0.45), (0.355, 0.68), (0.29, 0.88)], 'Kayu', campur(p['kayu2'], '#000000', 0.5), n)
        else:
            b.bubut((0, 0, 0), prof, 'Kayu', p['kayu2'], 8)
        for z0, rr in ((0.12, 0.35), (0.3, 0.388), (0.6, 0.388), (0.78, 0.35)):
            b.bubut((0, 0, z0 - 0.03), [(rr - 0.01, 0), (rr + 0.012, 0), (rr + 0.012, 0.06), (rr - 0.01, 0.06)], 'Logam', p['besi'], 14)
        b.silinder((0, 0, 0.8), 0.3, 0.3, 0.05, 'Kayu', campur(p['kayu2'], '#ffffff', 0.1), 12)
        if isi:
            b.bola((0, 0, 0.84), (0.29, 0.29, 0.14), 'Halus', isi, 10, 5, (0.5, 1))


def peti(b, x, y, z, p, u=(0.8, 0.8, 0.8), putar=0, warna=None):
    w, d, h = u
    k = warna or p['kayu2']
    with b.di((x, y, z), (0, 0, putar)):
        b.kotak((0, 0, h / 2), (w * 0.92, d * 0.92, h * 0.92), 'Kayu', campur(k, '#000000', 0.22), bevel=0.01)
        if not b.rinci:
            return
        for nama, L in sisi(b, w * 0.92, d * 0.92):
            n = 4
            for i in range(n):
                b.kotak((0, -0.01, h * 0.08 + h * 0.84 * (i + 0.5) / n), (L, 0.03, h * 0.84 / n - 0.012), 'Kayu', k, bevel=0.008, ragam=0.1)
            for s in (-1, 1):
                b.kotak((s * (L / 2), -0.03, h / 2), (0.1, 0.07, h), 'Kayu', campur(k, '#ffffff', 0.08), bevel=0.012)
            for q in (0.05, h - 0.05):
                b.kotak((0, -0.03, q), (L, 0.07, 0.1), 'Kayu', campur(k, '#ffffff', 0.08), bevel=0.012)
            b.balok((-L / 2 + 0.08, -0.035, 0.1), (L / 2 - 0.08, -0.035, h - 0.1), 0.08, 'Kayu', campur(k, '#ffffff', 0.05), atas=(0, -1, 0), bevel=0.01)
        for i in range(4):
            b.kotak((-w / 2 + w * (i + 0.5) / 4, 0, h - 0.01), (w / 4 - 0.012, d, 0.04), 'Kayu', k, bevel=0.01, ragam=0.1)


def karung(b, x, y, z, s=1.0, warna='#c8ab7c', putar=0):
    with b.di((x, y, z), (0, 0, putar), s):
        b.bubut((0, 0, 0), [(0, 0), (0.26, 0.0), (0.33, 0.1), (0.34, 0.28), (0.27, 0.46), (0.12, 0.56), (0.1, 0.6), (0.17, 0.7), (0.1, 0.71), (0, 0.66)], 'Kain', warna, 14, sudut=80)
        b.cincin((0, 0, 0.58), 0.11, 0.02, 'Kain', '#8a6a42', n=12, m=6)


def sulur(b, titik, p, r=0.03, banyak=26, ukuran=0.3, warna=None, warna2=None, bunga=None):
    """Tanaman rambat mengikuti jalur di permukaan dinding."""
    b.tabung(titik, [r, r * 0.4], 'Kulit', '#5d4a33', 5, max(4, len(titik) * 3))
    from benda import catmull
    Q = catmull(titik, max(3, banyak // 5))
    b.tajuk([(q[0], q[1], q[2], ukuran * 0.8, ukuran * 0.35, ukuran * 0.8) for q in Q], banyak, ukuran, warna or p['daun'], warna2 or p['daun2'], goyang=lambda q: 0.015, dasar=0)
    if bunga and b.rinci:
        for i in range(banyak // 3):
            q = Q[b.acak.integers(len(Q))]
            b.bola((q[0] + b.ac(-0.25, 0.25), q[1] - 0.1, q[2] + b.ac(-0.25, 0.25)), 0.05, 'Halus', bunga, 6, 5)


def semak(b, x, y, z, r, p, banyak=60, warna=None, warna2=None, ukuran=None):
    w1, w2 = warna or campur(p['daun'], '#000000', 0.12), warna2 or p['daun2']
    g = [(x, y, z + r * 0.62, r * 0.8, r * 0.72, r * 0.66), (x - r * 0.55, y + r * 0.1, z + r * 0.42, r * 0.5, r * 0.5, r * 0.46), (x + r * 0.55, y - r * 0.12, z + r * 0.45, r * 0.52, r * 0.5, r * 0.48)]
    b.bola((x, y, z + r * 0.46), (r * 0.5, r * 0.45, r * 0.42), 'Halus', campur(w1, '#000000', 0.22), 10, 7)
    b.tajuk(g, banyak, ukuran or r * 0.72, w1, w2, goyang=lambda q: 0.05 * max(0, q[2] - z) + 0.01, dasar=z)


def papan_nama(b, x, y, z, p, lambang=None, w=0.8, h=0.55):
    """Papan toko yang menggantung di besi lengkung, menghadap ke samping jalan."""
    with b.di((x, y, z)):
        b.tabung([(0, 0, 0.05), (0, -0.35, 0.16), (0, -0.95, 0.12)], 0.022, 'Logam', p['besi'], 6, 8)
        b.tabung([(0, 0, -0.25), (0, -0.2, -0.05), (0, -0.5, 0.14)], 0.016, 'Logam', p['besi'], 6, 8)
        with b.di((0, -0.52, 0.1), (0, 0, 90)):
            for s in (-1, 1):
                b.balok((s * w * 0.32, 0, 0), (s * w * 0.32, 0, -0.14), 0.014, 'Logam', p['besi'], bevel=0.002)
            r = 0.1
            L = [(-w / 2 + r, -h), (w / 2 - r, -h), (w / 2, -h + r), (w / 2, -r), (w / 2 - r, 0), (-w / 2 + r, 0), (-w / 2, -r), (-w / 2, -h + r)]
            b.lempeng(L, 0.07, 'Kayu', p['kayu2'], (0, -0.035, -0.12), bevel=0.012)
            for muka in (0, 180):
                with b.di((0, 0, -0.12 - h / 2), (0, 0, muka)):
                    b.lempeng([(q[0] * 0.86, (q[1] + h / 2) * 0.82) for q in L], 0.02, 'Halus', '#f2e3c4', (0, -0.05, 0))
                    if lambang and b.rinci:
                        lambang(b)


def lambang_roti(b):
    b.bola((0, -0.06, 0), (0.22, 0.04, 0.1), 'Halus', '#c98b45', 14, 7)
    for i in (-1, 0, 1):
        b.kotak((i * 0.1, -0.1, 0.03), (0.02, 0.02, 0.09), 'Halus', '#f0cf95', (0, 25, 0), 0.004)


def lambang_gir(b):
    b.gir((0, -0.06, 0), 0.17, 10, 0.03, 'Logam', '#c9963f')


def lambang_buku(b):
    for s in (-1, 1):
        b.kotak((s * 0.1, -0.06, 0), (0.19, 0.03, 0.22), 'Halus', '#7a3b46' if s < 0 else '#efe3c8', (0, 0, -s * 8), 0.008)


def tenda(b, w, d, z, t, warna, warna2, belah=8, y=0.0, juntai=0.24):
    """Tenda lapak bergaris dengan juntaian bergelombang."""
    n = belah
    for i in range(n):
        x0, x1 = -w / 2 + w * i / n, -w / 2 + w * (i + 1) / n
        c = warna if i % 2 == 0 else warna2

        def S(u, v, x0=x0, x1=x1):
            x = x0 + (x1 - x0) * u
            return (x, y + d / 2 - d * v, z + t * (1 - v) - 0.16 * math.sin(math.pi * v) + 0.03 * math.sin(math.pi * u))
        b.kain(S, 2, 6, c, lambda u, v: 0.0)

        def J(u, v, x0=x0, x1=x1):
            return (x0 + (x1 - x0) * u, y - d / 2 - 0.02, z - v * juntai * (0.55 + 0.45 * math.sin(math.pi * u)))
        b.kain(J, 4, 2, c, lambda u, v: 0.05 * v)
        b.tambah('Kain', [S(0, 1), S(1, 1), S(1, 0), S(0, 0)], [(0, 0, -1)] * 4, [(0, 1, 2, 3)], hexa(c) * 0.55, [(0, 0), (1, 0), (1, 1), (0, 1)])


def buah(b, x, y, z, w, d, warna, n=14, r=0.07):
    b.kotak((x, y, z + 0.05), (w, d, 0.14), 'Kayu', '#a87c4b', bevel=0.012)
    b.kotak((x, y, z + 0.115), (w * 0.88, d * 0.85, 0.03), 'Halus', campur(warna, '#000000', 0.45), bevel=0)
    if b.rinci:
        for i in range(n):
            b.bola((x + b.ac(-0.4, 0.4) * w, y + b.ac(-0.36, 0.36) * d, z + 0.14 + b.ac(0, 0.05)), r * b.ac(0.85, 1.1), 'Halus', b.ragam(warna, 0.1), 8, 6)
    else:
        b.kotak((x, y, z + 0.16), (w * 0.84, d * 0.8, 0.1), 'Halus', warna, bevel=0)


def pohon(b, p, t=5.4, r=1.7, gaya='rindang', batang='#6b4f3a', warna=None, warna2=None, banyak=380, daun=0.85, tebal=0.24):
    """Pohon daun lebar: batang melengkung, dahan, dan tajuk bergumpal."""
    ac = b.ac
    cond = (ac(-0.35, 0.35), ac(-0.35, 0.35))
    zt = t * 0.5

    def g(q):
        return 0.012 * max(0, q[2] - 0.3) ** 1.35
    pusat = np.array([cond[0], cond[1], zt])
    b.tabung([(0, 0, -0.3), (0.03, 0, 0.35), (cond[0] * 0.3 - 0.1, cond[1] * 0.2, zt * 0.5), pusat, pusat + (0.05, 0, t * 0.2)], [tebal * 1.5, tebal * 1.02, tebal * 0.82, tebal * 0.62, tebal * 0.3], 'Kulit', batang, 10, 11, goyang=g, warna2=campur(batang, '#ffffff', 0.08))
    if b.rinci:
        for i in range(5):  # akar
            a = 2 * math.pi * i / 5 + ac(-0.3, 0.3)
            b.tabung([(math.cos(a) * tebal * 0.5, math.sin(a) * tebal * 0.5, 0.38), (math.cos(a) * tebal * 1.5, math.sin(a) * tebal * 1.5, 0.1), (math.cos(a) * tebal * 2.6, math.sin(a) * tebal * 2.6, -0.1)], [tebal * 0.42, tebal * 0.34, tebal * 0.12], 'Kulit', batang, 6, 5)
    G = [(pusat[0], pusat[1], t - r * 0.72, r * 0.86, r * 0.86, r * 0.72), (pusat[0], pusat[1], t * 0.6, r * 0.8, r * 0.8, r * 0.5)]
    n = 5
    for i in range(n):
        a = 2 * math.pi * i / n + ac(-0.25, 0.25)
        q = np.array([pusat[0] + math.cos(a) * r * 0.58, pusat[1] + math.sin(a) * r * 0.58, t * 0.63 + ac(-0.3, 0.55)])
        s = r * ac(0.44, 0.56)
        G.append((q[0], q[1], q[2], s, s, s * 0.76))
        b.tabung([pusat * (1, 1, 0.82), (pusat + q) / 2 + (0, 0, -0.15), q], [tebal * 0.45, tebal * 0.3, tebal * 0.12], 'Kulit', batang, 6, 6, goyang=g)
    w1, w2 = warna or p['daun'], warna2 or p['daun2']
    for q in G:  # inti gelap supaya tajuk tidak tembus pandang
        b.bola(q[:3], (q[3] * 0.72, q[4] * 0.72, q[5] * 0.7), 'Halus', campur(w1, '#000000', 0.4), 10, 7, goyang=g(q))
    b.tajuk(G, banyak, daun, w1, w2, goyang=g)


def pinus(b, p, t=6.4, r=1.6, warna=None, warna2=None, batang='#5d4433'):
    def g(q):
        return 0.008 * max(0, q[2] - 0.3) ** 1.35
    b.tabung([(0, 0, -0.3), (0, 0, 0.4), (0.05, 0, t * 0.6), (0.02, 0, t * 0.96)], [0.3, 0.2, 0.12, 0.03], 'Kulit', batang, 8, 8, goyang=g)
    w1, w2 = hexa(warna or '#3f8a52'), hexa(warna2 or '#a6d36a')
    tingkat = 8 if b.rinci else 5
    V, N, U, C, F, G = [], [], [], [], [], []
    for i in range(tingkat):
        f = i / (tingkat - 1)
        z = t * (0.38 + 0.56 * f)  # cabang terbawah di atas kepala pemain
        R = r * (1 - f) ** 0.85 + 0.24
        n = int(12 - 5 * f) if b.rinci else 6
        for j in range(n):
            a = 2 * math.pi * (j + 0.5 * (i % 2)) / n + b.ac(-0.12, 0.12)
            d = np.array([math.cos(a), math.sin(a), 0])
            s = np.array([-math.sin(a), math.cos(a), 0])
            L, w = R * b.ac(0.92, 1.1), R * (1.05 if b.rinci else 1.7) * (0.75 + 0.3 * f)
            P0, P1 = np.array([0, 0, z + 0.26 * R]) + d * 0.04, np.array([0, 0, z - 0.24 * R]) + d * L
            for lap in range(2 if b.rinci else 1):
                k = len(V)
                o = np.array([0, 0, 0.09 * lap])
                V += [P0 - s * w / 2 + o, P0 + s * w / 2 + o, P1 + s * w / 2 + o * 0.2, P1 - s * w / 2 + o * 0.2]
                nn = satuan(d * 0.55 + (0, 0, 0.85))
                N += [satuan(nn - s * 0.4), satuan(nn + s * 0.4), satuan(nn + s * 0.4 + d * 0.3), satuan(nn - s * 0.4 + d * 0.3)]
                q = b.acak.integers(4)
                ox, oy = (q % 2) * 0.5, (q // 2) * 0.5
                U += [(ox, oy), (ox + 0.5, oy), (ox + 0.5, oy + 0.5), (ox, oy + 0.5)]
                w0 = (w1 * (1 - f * 0.6) + w2 * f * 0.6) * b.ac(0.85, 1.1)
                C += [w0 * 0.62, w0 * 0.62, campur(w0, w2, 0.35), campur(w0, w2, 0.35)]
                G += [g(P0), g(P0), g(P1) + 0.05, g(P1) + 0.05]
                F.append((k, k + 1, k + 2, k + 3))
        b.bubut((0, 0, z - 0.1 * R), [(R * 0.5, 0), (0.05, R * 0.55)], 'Halus', campur(w1, '#000000', 0.5), 8, goyang=g((0, 0, z)))
    b.tambah2sisi('Pinus', V, N, F, np.clip(C, 0, 1), U, G)


def pohon_mati(b, t=6.0, warna='#6e6256', warna2='#8d8072', tebal=0.26, daun=None, banyak=40):
    ujung = []

    def g(q):
        return 0.006 * max(0, q[2] - 0.5) ** 1.3

    def dahan(p, d, L, r, tk):
        d = satuan(np.asarray(d, float))
        q1 = p + d * L * 0.5 + b.acak.normal(size=3) * L * 0.06
        q2 = p + d * L + b.acak.normal(size=3) * L * 0.1
        b.tabung([p, q1, q2], [r, r * 0.8, r * 0.52], 'Kulit', warna, max(5, 9 - 2 * tk), 6 if tk < 2 else 4, goyang=g, warna2=warna2)
        if tk >= (3 if b.rinci else 1):
            ujung.append(q2)
            return
        for i in range(3 if tk == 0 else 2):
            a = 2 * math.pi * (i / (3 if tk == 0 else 2) + b.ac(0, 0.25))
            s = satuan(np.cross(d, (math.cos(a), math.sin(a), 0.3)))
            dahan(q2, d * 0.75 + s * b.ac(0.55, 0.85) + np.array([0, 0, 0.18]), L * b.ac(0.62, 0.78), r * 0.52, tk + 1)
    dahan(np.array([0, 0, -0.25]), (0.06, 0.03, 1), t * 0.38, tebal, 0)
    if b.rinci:
        for i in range(5):
            a = 2 * math.pi * i / 5
            b.tabung([(math.cos(a) * tebal * 0.4, math.sin(a) * tebal * 0.4, 0.3), (math.cos(a) * tebal * 1.6, math.sin(a) * tebal * 1.6, 0.06), (math.cos(a) * tebal * 2.6, math.sin(a) * tebal * 2.6, -0.12)], [tebal * 0.45, tebal * 0.3, 0.02], 'Kulit', warna, 6, 5)
    if daun:
        b.tajuk([(q[0], q[1], q[2], 0.4, 0.4, 0.3) for q in ujung], banyak, 0.5, daun[0], daun[1], goyang=g)


def batu_tumpuk(b, p, besar=1.0, lumut=True, benih=1):
    k = p['lumut'] if lumut else None
    b.batu((-0.25, 0.1, 0.5 * besar), (1.7 * besar, 1.4 * besar, 1.5 * besar), p['batu2'], k, benih=benih)
    b.batu((0.72 * besar, -0.15, 0.28 * besar), (1.0 * besar, 0.95 * besar, 0.85 * besar), p['batu'], k, benih=benih + 5)
    b.batu((-0.75 * besar, -0.45 * besar, 0.16 * besar), (0.6 * besar, 0.55 * besar, 0.5 * besar), p['batu'], None, benih=benih + 9)


def rumah(b, w, d, tingkat, p, atap=2.2, arah='x', bahan_bawah='Plester', kelebihan=0.25, warna=None, bunga=True, kanopi=True, cer=(0.28, 0.2), jamg=False, pola='campur', tebal_lantai=2.7, daun=None, pintu_x=0.0, papan=None, sulur_=True, menonjol=True):
    """Rumah berangka kayu: lantai bawah batu/plester, lantai atas menjorok, atap genteng satu per satu."""
    warna = warna or p['dinding']
    pondasi(b, w, d, p, 0.42)
    z = 0.36
    W, D = w, d
    for t in range(tingkat):
        atasnya = t > 0
        if atasnya and kelebihan:
            W, D = W + kelebihan * 2 * (arah != 'y' or True), D + kelebihan * 2
            b.kotak((0, 0, z + 0.02), (W + 0.06, D + 0.06, 0.2), 'Kayu', p['kayu'], bevel=0.03)
            if b.rinci:
                n = int(W / 0.55)
                for i in range(n + 1):  # ujung balok lantai
                    for s in (-1, 1):
                        b.kotak((-W / 2 + W * i / n, s * (D / 2 - 0.04), z - 0.13), (0.16, 0.42, 0.16), 'Kayu', campur(p['kayu'], '#ffffff', 0.08), bevel=0.02)
            z += 0.1
        h = tebal_lantai
        bh = bahan_bawah if not atasnya else 'Plester'
        wd = warna if bh == 'Plester' else p['batu']
        b.kotak((0, 0, z + h / 2), (W, D, h), bh, wd, bevel=0.02, bagi=0.7, ragam=0.02)
        for nama, L in sisi(b, W, D):
            n = max(1, int(L // 2.3))
            jx = [(-L / 2 + L * (i + 0.5) / n) for i in range(n)]
            lub = []
            jw, jh = 0.86, 1.15
            if nama == 'depan' and not atasnya:
                jx = [x for x in jx if abs(x - pintu_x) > 1.25] or ([pintu_x + 1.6] if L / 2 - pintu_x > 2.2 else []) + ([pintu_x - 1.6] if L / 2 + pintu_x > 2.2 else [])
                lub.append((pintu_x - 0.85, pintu_x + 0.85))
            for x in jx:
                lub.append((x - jw / 2 - 0.12, x + jw / 2 + 0.12))
            if bh == 'Batu' and b.rinci:
                for i in range(int(L * h * 0.55)):
                    b.kotak((b.ac(-L / 2 + 0.3, L / 2 - 0.3), 0.0, z + b.ac(0.15, h - 0.2)), (b.ac(0.35, 0.62), 0.07, b.ac(0.18, 0.28)), 'Batu', p['batu'], bevel=0.03, ragam=0.14)
            if bh == 'Plester' or bh == 'Batu' and False:
                rangka(b, L, z, z + h, p, pola, lubang=lub)
            else:
                for s in (-1, 1):
                    b.kotak((s * (L / 2 - 0.1), -0.03, z + h / 2), (0.2, 0.14, h), 'Kayu', p['kayu'], bevel=0.02)
                b.kotak((0, -0.02, z + h - 0.09), (L, 0.12, 0.18), 'Kayu', p['kayu'], bevel=0.02)
            for x in jx:
                jendela(b, x, z + 0.85, jw, jh, p, daun_jendela=nama in ('depan',) and L / n > 1.95, bunga=bunga and nama == 'depan', warna_daun=daun)
            if nama == 'depan' and not atasnya:
                pintu(b, pintu_x, z - 0.02, 1.05, 2.1, p, kanopi=kanopi, warna=daun)
                lentera_dinding(b, pintu_x + 0.95, z + 1.6, p, 0.9)
                if papan:
                    papan_nama(b, pintu_x - 1.0, 0, z + 2.4, p, papan)
        z += h
    D2, W2 = D, W
    b.atap_pelana(W2, D2, z, atap, p['atap'], arah=arah, kayu=p['kayu'], warna2=p['atap2'])
    g = (W2, D2) if arah == 'y' else (D2, W2)
    for balik in (False, True):
        if arah == 'y':
            gunungan(b, W2, z, atap, D2 / 2, p, balik=balik, jam_=jamg and not balik, warna=warna)
        else:
            with b.di((0, 0, 0), (0, 0, 90)):
                gunungan(b, D2, z, atap, W2 / 2, p, balik=balik, warna=warna)
    if arah == 'x' and menonjol and W2 > 3.5:
        dormer(b, W2 * 0.0, -D2 / 2 + 0.55, z + 0.15, p, jam_=jamg, warna=warna)
    if cer:
        cx, cy = cer[0] * W2, cer[1] * D2
        zz = z + atap * (1 - abs(cy if arah == 'x' else cx) / ((D2 if arah == 'x' else W2) / 2))
        cerobong(b, cx, cy, zz - 0.5, z + atap + 0.45, p)
    if sulur_:
        x = -w / 2 + 0.25
        sulur(b, [(x, -d / 2 - 0.12, 0.2), (x + 0.15, -d / 2 - 0.14, 1.4), (x - 0.05, -d / 2 - 0.14, 2.6), (x + 0.5, -D / 2 - 0.16, 3.0)], p, banyak=44, ukuran=0.34)
    b.lampu(pintu_x + 0.95, -d / 2 - 0.9, 2.0)
    return z


def dormer(b, x, y, z, p, w=1.35, h=0.95, jam_=False, warna=None):
    """Jendela atap kecil."""
    with b.di((x, y, z)):
        b.kotak((0, 0.75, h / 2), (w, 1.5, h), 'Plester', warna or p['dinding'], bevel=0.02)
        with b.di((0, 0, 0)):
            rangka(b, w, 0, h, p, 'n', tebal=0.12, lubang=[(-0.45, 0.45)])
            if jam_:
                jam(b, 0, -0.06, h * 0.62, 0.42, p)
            else:
                jendela(b, 0, 0.16, 0.62, 0.68, p, palang=(1, 1), ambang=False)
        with b.di((0, 0.75, 0)):
            b.atap_pelana(w, 1.7, h, 0.62, p['atap'], tepi=0.2, samping=0.12, lekuk=0.05, arah='y', kayu=p['kayu'], warna2=p['atap2'], ubin=(0.26, 0.3))
        b.lempeng([(-w / 2, h), (w / 2, h), (0, h + 0.6)], 0.1, 'Plester', warna or p['dinding'])


def pagar_kayu(b, L, h, p, tiang=3):
    for i in range(tiang):
        x = -L / 2 + 0.08 + (L - 0.16) * i / (tiang - 1)
        b.kotak((x, 0, h / 2 - 0.1), (0.14, 0.14, h + 0.2), 'Kayu', p['kayu2'], bevel=0.025)
        b.kotak((x, 0, h + 0.02), (0.19, 0.19, 0.07), 'Kayu', p['kayu'], bevel=0.025)
    for z in (h * 0.36, h * 0.74):
        b.kotak((0, b.ac(-0.02, 0.02), z), (L, 0.055, 0.13), 'Kayu', p['kayu2'], (0, b.ac(-0.8, 0.8), 0), 0.02, ragam=0.1)
    if b.rinci:
        n = int(L / 0.34)
        for i in range(n):
            x = -L / 2 + 0.25 + (L - 0.5) * i / max(1, n - 1)
            hh = h * b.ac(0.86, 0.98)
            b.lempeng([(-0.06, 0), (0.06, 0), (0.06, hh - 0.09), (0, hh), (-0.06, hh - 0.09)], 0.035, 'Kayu', b.ragam(p['kayu2'], 0.14), (x, -0.07, 0.06), (0, b.ac(-1.5, 1.5), 0), bevel=0.008)


def bangku(b, p, w=2.0, besi=True):
    for s in (-1, 1):
        x = s * (w / 2 - 0.22)
        b.tabung([(x, 0.28, 0), (x, 0.24, 0.42), (x, 0.3, 0.9)], 0.028, 'Logam', p['besi'], 6, 6)
        b.tabung([(x, -0.3, 0), (x, -0.27, 0.25), (x, -0.25, 0.42), (x, 0.24, 0.42)], 0.028, 'Logam', p['besi'], 6, 8)
        b.tabung([(x, -0.25, 0.42), (x, -0.3, 0.62), (x, -0.1, 0.66), (x, 0.27, 0.64)], 0.022, 'Logam', p['besi'], 6, 8)
    for i in range(4):
        b.kotak((0, -0.22 + i * 0.145, 0.45), (w, 0.12, 0.045), 'Kayu', p['kayu2'], bevel=0.014, ragam=0.1)
    for i in range(3):
        b.kotak((0, 0.255 + i * 0.018, 0.6 + i * 0.13), (w, 0.04, 0.11), 'Kayu', p['kayu2'], (-6, 0, 0), 0.014, ragam=0.1)


def tiang_lampu(b, p, t=3.4, cabang=1):
    b.bubut((0, 0, 0), [(0, -0.1), (0.24, -0.1), (0.24, 0.12), (0.17, 0.2), (0.13, 0.5), (0.15, 0.56), (0.07, 0.72), (0.055, t * 0.55), (0.085, t * 0.56), (0.085, t * 0.59), (0.05, t * 0.6), (0.045, t - 0.35)], 'Logam', p['besi'], 10)
    for i in range(cabang):
        s = 1 if i == 0 else -1
        b.tabung([(0, 0, t - 0.6), (s * 0.05, 0, t - 0.15), (s * 0.3, 0, t), (s * 0.5, 0, t - 0.12)], 0.028, 'Logam', p['besi'], 6, 10)
        if b.rinci:
            b.tabung([(0, 0, t - 0.75), (s * 0.2, 0, t - 0.55), (s * 0.26, 0, t - 0.3), (s * 0.16, 0, t - 0.28)], 0.016, 'Logam', p['besi'], 5, 8)
        lentera(b, s * 0.5, 0, t - 0.68, p, 1.25)
        b.lampu(s * 0.5, -0.1, t - 0.5)
    b.bola((0, 0, t - 0.3), 0.07, 'Logam', p['logam'], 10, 7)


def gerobak(b, p, muatan=None):
    k = p['kayu2']
    for s in (-1, 1):
        for y in (0.15, 1.35) if False else (0.75,):
            with b.di((s * 0.68, y, 0.52)):
                b.cincin((0, 0, 0), 0.47, 0.05, 'Kayu', p['kayu'], (0, 90, 0), 24, 6)
                b.bubut((-0.045, 0, 0), [(0.5, 0), (0.53, 0), (0.53, 0.09), (0.5, 0.09)], 'Logam', p['besi'], 24, (0, 90, 0))
                for i in range(8):
                    a = math.pi / 4 * i
                    b.balok((0, 0, 0), (0, math.cos(a) * 0.45, math.sin(a) * 0.45), 0.05, 'Kayu', k, bevel=0.01, atas=(1, 0, 0))
                b.silinder((-0.1, 0, 0), 0.1, 0.1, 0.2, 'Kayu', p['kayu'], 10, (0, 90, 0))
    b.balok((-0.7, 0.75, 0.52), (0.7, 0.75, 0.52), 0.08, 'Logam', p['besi'])
    for i in range(5):
        b.kotak((-0.44 + i * 0.22, 0.75, 0.66), (0.21, 1.7, 0.05), 'Kayu', k, bevel=0.012, ragam=0.1)
    for s in (-1, 1):
        for i in range(2):
            b.kotak((s * 0.56, 0.75, 0.77 + i * 0.17), (0.04, 1.74, 0.15), 'Kayu', k, (0, s * 8, 0), 0.012, ragam=0.1)
        b.kotak((0, 0.75 + s * 0.87, 0.85), (1.1, 0.04, 0.33), 'Kayu', k, (-s * 6, 0, 0), 0.012, ragam=0.1)
        b.balok((s * 0.36, 0.2, 0.6), (s * 0.3, -1.25, 0.42), 0.07, 'Kayu', p['kayu'])
    b.balok((-0.34, -1.2, 0.43), (0.34, -1.2, 0.43), 0.05, 'Kayu', p['kayu'])
    b.balok((0, -0.2, 0.55), (0, -0.3, 0.0), 0.06, 'Kayu', p['kayu'])
    if muatan:
        muatan(b)


def lapak(b, p, warna, warna2, dagangan):
    w = 3.2
    for x in (-1, 1):
        b.kotak((x * (w / 2 - 0.08), -0.85, 1.1), (0.11, 0.11, 2.3), 'Kayu', p['kayu'], bevel=0.02)
        b.kotak((x * (w / 2 - 0.08), 0.85, 1.35), (0.11, 0.11, 2.8), 'Kayu', p['kayu'], bevel=0.02)
        b.balok((x * (w / 2 - 0.08), -0.85, 2.2), (x * (w / 2 - 0.08), 0.85, 2.7), 0.09, 'Kayu', p['kayu'])
        b.balok((x * (w / 2 - 0.08), -0.85, 1.7), (x * (w / 2 - 0.45), -0.85, 2.18), 0.07, 'Kayu', p['kayu'])
    b.balok((-w / 2, -0.85, 2.2), (w / 2, -0.85, 2.2), 0.09, 'Kayu', p['kayu'])
    b.balok((-w / 2, 0.85, 2.72), (w / 2, 0.85, 2.72), 0.09, 'Kayu', p['kayu'])
    tenda(b, 3.6, 2.3, 2.3, 0.55, warna, warna2, 9 if b.rinci else 5)
    b.kotak((0, -0.5, 0.86), (w - 0.2, 0.95, 0.08), 'Kayu', p['kayu2'], bevel=0.02)
    n = 9
    for i in range(n if b.rinci else 1):
        ww = (w - 0.3) / (n if b.rinci else 1)
        b.kotak((-(w - 0.3) / 2 + ww * (i + 0.5), -0.9, 0.42), (ww - 0.014, 0.05, 0.84), 'Kayu', p['kayu2'], bevel=0.012, ragam=0.1)
    for s in (-1, 1):
        b.kotak((s * (w / 2 - 0.16), -0.5, 0.42), (0.05, 0.85, 0.84), 'Kayu', p['kayu2'], bevel=0.012)
    dagangan(b)
    lentera(b, 0.9, -0.6, 1.85, p, 0.9)
    b.lampu(0.9, -1.1, 2.0)
