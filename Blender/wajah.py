"""Melukis tekstur wajah anime (PIL). Baris 0-2: enam ekspresi mata 512x256; baris 3: delapan bentuk mulut 256x128.

Ukuran memakai satuan tinggi kepala (H). Kotak mata: x -0.33..0.33, y 0.28..0.64. Kotak mulut: x -0.17..0.17, y 0.10..0.28.
Pakai: python wajah.py keluaran_dir
"""
import math
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from daftar import TOKOH

S = 4
MATA = (-0.33, 0.33, 0.28, 0.64, 512, 256)
MULUT = (-0.17, 0.17, 0.10, 0.28, 256, 128)


def rgb(h):
    h = h.lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def camp(a, b, t):
    return tuple(int(x * (1 - t) + y * t) for x, y in zip(a, b))


def kurva(P, n=60, tutup=False):
    P = np.asarray(P, float)
    Q = np.vstack([P[-1], P, P[0], P[1]]) if tutup else np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]])
    m = len(Q) - 3
    s = np.linspace(0, m, n * m // 2)
    i = np.minimum(s.astype(int), m - 1)
    t = (s - i)[:, None]
    a, b, c, d = Q[i], Q[i + 1], Q[i + 2], Q[i + 3]
    return 0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3)


class Kanvas:
    def __init__(self, kotak):
        self.k = kotak
        self.im = Image.new('RGBA', (kotak[4] * S, kotak[5] * S), (0, 0, 0, 0))

    def px(self, P):
        x0, x1, y0, y1, w, h = self.k
        P = np.asarray(P, float)
        return [((x - x0) / (x1 - x0) * w * S, (y1 - y) / (y1 - y0) * h * S) for x, y in P]

    def topeng(self, P):
        m = Image.new('L', self.im.size, 0)
        ImageDraw.Draw(m).polygon(self.px(P), fill=255)
        return m

    def isi(self, topeng, warna, alfa=1.0):
        if isinstance(warna, Image.Image):
            lap = warna.convert('RGBA')
        else:
            lap = Image.new('RGBA', self.im.size, warna + (255,))
        lap.putalpha(topeng.point(lambda v: int(v * alfa)))
        self.im = Image.alpha_composite(self.im, lap)

    def gradasi(self, y_atas, y_bawah, tahap):
        x0, x1, y0, y1, w, h = self.k
        y = y1 - (np.arange(h * S) + 0.5) / (h * S) * (y1 - y0)
        t = np.clip((y_atas - y) / (y_atas - y_bawah), 0, 1)
        T = [a for a, _ in tahap]
        kol = np.stack([np.interp(t, T, [c[i] for _, c in tahap]) for i in range(3)], 1).astype(np.uint8)
        return Image.fromarray(np.repeat(kol[:, None], w * S, 1), 'RGB')

    def sapuan(self, P, tebal, warna, alfa=1.0, n=60, tutup=False):
        """Goresan dengan ketebalan berubah."""
        L = kurva(P, n, tutup)
        T = np.gradient(L, axis=0)
        T /= np.maximum(np.linalg.norm(T, axis=1, keepdims=True), 1e-9)
        N = np.stack([-T[:, 1], T[:, 0]], 1)
        r = np.interp(np.linspace(0, 1, len(L)), np.linspace(0, 1, len(tebal)), tebal)[:, None] / 2
        self.isi(self.topeng(np.vstack([L + N * r, (L - N * r)[::-1]])), warna, alfa)

    def hasil(self):
        a = np.asarray(self.im).astype(np.float32)
        # Warna tepi dilebarkan supaya tidak ada garis gelap saat diperkecil.
        rata = Image.fromarray(np.uint8(np.concatenate([a[..., :3] * a[..., 3:] / 255, a[..., 3:]], -1)), 'RGBA').resize((self.k[4], self.k[5]), Image.BOX)
        b = np.asarray(rata).astype(np.float32)
        kabur = np.asarray(rata.filter(ImageFilter.GaussianBlur(5))).astype(np.float32)
        al = b[..., 3:]
        c = np.where(al > 2, b[..., :3] * 255 / np.maximum(al, 1), kabur[..., :3] * 255 / np.maximum(kabur[..., 3:], 1))
        return Image.fromarray(np.uint8(np.clip(np.concatenate([c, al], -1), 0, 255)), 'RGBA')


def elips(cx, cy, rx, ry, n=64):
    t = np.linspace(0, 2 * math.pi, n, endpoint=False)
    return np.stack([cx + rx * np.cos(t), cy + ry * np.sin(t)], 1)


def kali(a, b):
    return Image.fromarray(np.uint8(np.asarray(a, np.uint16) * np.asarray(b, np.uint16) // 255))


def mata(t, eks):
    k = Kanvas(MATA)
    w = t['wajah']
    jenis = w.get('mata', 'bulat')
    iris = rgb(w['iris'])
    bulu = rgb(w.get('bulu', '#2a1a18'))
    alis = rgb(w.get('alis', t['rambut']['warna']))
    alis = camp(alis, (30, 18, 16), 0.28)
    tua = w.get('tua', 0)
    P = {'bulat': (1.07, 1.09, 0.004, 1.0), 'lembut': (1.09, 1.13, -0.004, 1.15), 'tajam': (1.08, 0.90, 0.014, 0.95), 'tua': (0.86, 0.66, -0.004, 0.75), 'anak': (1.04, 1.10, 0.0, 0.9), 'gagah': (0.98, 0.76, 0.012, 0.72)}[jenis]
    lx, ly, naik, tl = P
    bx = 0.168
    cy = 0.425
    buka = {'biasa': 1.0, 'separuh': 0.5, 'tutup': 0.0, 'senang': -1, 'kaget': 1.12, 'marah': 0.84}[eks]
    for s in (-1, 1):
        def q(L):
            L = np.asarray(L, float)
            return np.stack([s * (bx + L[:, 0] * lx), cy + L[:, 1]], 1)
        hy = ly
        atas = np.array([(-0.080, -0.026), (-0.062, 0.040), (-0.018, 0.083), (0.034, 0.082), (0.074, 0.040), (0.090, 0.004 + naik)])
        bawah = np.array([(0.090, 0.004 + naik), (0.070, -0.052), (0.022, -0.086), (-0.028, -0.084), (-0.064, -0.058), (-0.080, -0.026)])
        atas[:, 1] *= hy
        bawah[:, 1] *= hy
        if eks == 'marah':
            atas[1:3, 1] *= 0.72
        if buka > 0:
            if buka < 1 and eks == 'separuh':
                atas[:, 1] = bawah[::-1, 1] + (atas[:, 1] - bawah[::-1, 1]) * buka
            elif buka > 1:
                atas[1:5, 1] *= buka
            A, B = kurva(q(atas)), kurva(q(bawah))
            sk = k.topeng(np.vstack([A, B]))
            k.isi(sk, k.gradasi(cy + 0.09, cy - 0.09, [(0, (214, 216, 232)), (0.45, (250, 250, 253)), (1, (255, 252, 250))]))
            kecil = 0.82 if eks == 'kaget' else 1
            ix, iy = 0.063 * (1 if jenis != 'tua' else 0.86) * kecil, 0.092 * hy * kecil
            ic = -0.004
            E = elips(s * (bx + ic * lx), cy - 0.003, ix, iy)
            m = kali(k.topeng(E), sk)
            gelap = camp(iris, (22, 14, 44), 0.66)
            terang = camp(iris, (255, 255, 255), 0.42)
            k.isi(m, gelap)
            E2 = elips(s * (bx + ic * lx), cy - 0.003, ix * 0.88, iy * 0.90)
            k.isi(kali(k.topeng(E2), sk), k.gradasi(cy + iy, cy - iy, [(0, camp(gelap, iris, 0.12)), (0.40, camp(gelap, iris, 0.62)), (0.72, iris), (1, terang)]))
            # Pantulan sabit di bagian bawah iris.
            sabit = Image.fromarray(np.uint8(np.clip(np.asarray(k.topeng(elips(s * (bx + ic * lx), cy - 0.008, ix * 0.76, iy * 0.78)), np.int16) - np.asarray(k.topeng(elips(s * (bx + ic * lx), cy + 0.022 * hy, ix * 0.80, iy * 0.76)), np.int16), 0, 255)))
            k.isi(kali(sabit, sk), camp(terang, (255, 255, 255), 0.35), 0.85)
            k.isi(kali(k.topeng(elips(s * (bx + ic * lx), cy + 0.004, ix * 0.40, iy * 0.44)), sk), camp(gelap, (8, 4, 16), 0.72))
            for j in range(16):  # serat iris
                a = math.pi * (1.12 + 0.76 * j / 15)
                p0 = (s * (bx + ic * lx) + math.cos(a) * ix * 0.45, cy - 0.003 + math.sin(a) * iy * 0.48)
                p1 = (s * (bx + ic * lx) + math.cos(a) * ix * 0.80, cy - 0.003 + math.sin(a) * iy * 0.82)
                k.sapuan([p0, p1], [0.0026, 0.0006], terang, 0.30, 20)
            # Bayangan kelopak di atas bola mata.
            tepi = np.vstack([A, (A + [0, -0.032 * hy])[::-1]])
            k.isi(kali(k.topeng(tepi).filter(ImageFilter.GaussianBlur(3 * S)), sk), (46, 30, 78), 0.42)
            k.isi(kali(k.topeng(elips(s * (bx + ic * lx) - 0.021, cy + 0.036 * hy, 0.0165, 0.0225 * hy)), sk), (255, 255, 255))
            k.isi(kali(k.topeng(elips(s * (bx + ic * lx) + 0.024, cy - 0.036 * hy, 0.0085, 0.0105 * hy)), sk), (255, 255, 255), 0.92)
            # Bulu mata atas menebal ke luar.
            k.sapuan(q(atas), [0.006, 0.0125 * tl, 0.0185 * tl, 0.0215 * tl, 0.0205 * tl, 0.011 * tl], bulu)
            k.sapuan(q([(0.064, atas[4][1] + 0.012), (0.088, 0.014 + naik), (0.112 if tl > 0.8 else 0.100, 0.010 + naik * 1.6)]), [0.002, 0.021 * tl, 0.0005], bulu)
            if tl > 1:
                for a, b in (((0.070, 0.044), (0.106, 0.066)), ((0.084, 0.022), (0.118, 0.036))):
                    k.sapuan(q([a, ((a[0] + b[0]) / 2 + 0.004, (a[1] + b[1]) / 2 - 0.003), b]), [0.012, 0.007, 0.0005], bulu)
            k.sapuan(q([(0.086, -0.006 + naik), (0.066, -0.055 * hy), (0.020, -0.089 * hy), (-0.024, -0.088 * hy)]), [0.010 * tl, 0.0055, 0.0035, 0.001], camp(bulu, (150, 80, 70), 0.25))
            if eks != 'separuh':
                g = atas[1:5] + [0, 0.026]
                k.sapuan(q(g), [0.001, 0.0032, 0.0032, 0.001], camp(bulu, (190, 110, 95), 0.45), 0.75)
        else:
            if eks == 'senang':
                L = [(-0.076, -0.030), (-0.040, 0.022), (0.008, 0.038), (0.056, 0.018), (0.092, -0.034)]
            else:
                L = [(-0.076, -0.030), (-0.040, -0.052), (0.008, -0.060), (0.056, -0.048), (0.096, -0.018)]
            k.sapuan(q(L), [0.004, 0.012, 0.0165, 0.017, 0.002], bulu)
            if tl > 1 and eks != 'senang':
                for a, b in (((0.052, -0.050), (0.074, -0.078)), ((0.076, -0.036), (0.104, -0.056))):
                    k.sapuan(q([a, b]), [0.010, 0.0005], bulu)
        # Alis
        ay = {'biasa': 0.0, 'separuh': -0.004, 'tutup': -0.004, 'senang': 0.014, 'kaget': 0.024, 'marah': -0.016}[eks] + w.get('tinggi_alis', 0)
        mi = {'marah': -0.030, 'kaget': 0.010, 'senang': 0.006}.get(eks, 0) + w.get('miring_alis', 0)
        tb = w.get('tebal_alis', 1.0)
        L = [(-0.086, 0.140 + mi), (-0.030, 0.158 + mi * 0.35), (0.036, 0.163), (0.100, 0.136)]
        k.sapuan(q(np.array(L) + [0, ay]), [0.012 * tb, 0.021 * tb, 0.017 * tb, 0.001], alis)
        if tua:
            for j in range(2):
                k.sapuan(q([(-0.070, -0.100 - 0.016 * j), (-0.02, -0.122 - 0.016 * j), (0.046, -0.108 - 0.016 * j)]), [0.0005, 0.004, 0.0005], (150, 84, 66), 0.5)
                k.sapuan(q([(0.108, 0.006 - 0.030 * j), (0.136, 0.012 - 0.042 * j)]), [0.004, 0.0005], (150, 84, 66), 0.45)
    return k.hasil()


def mulut(t, i):
    k = Kanvas(MULUT)
    w = t['wajah']
    g = rgb(w.get('garis_mulut', '#7a3230'))
    bibir = rgb(w['bibir']) if 'bibir' in w else None
    cy = 0.198
    dalam, lidah = (112, 30, 38), (226, 112, 112)

    def terbuka(L, gigi=True, lid=0.5):
        m = k.topeng(kurva(L, 40, True))
        k.isi(m, dalam)
        ys = [p[1] for p in L]
        a, b = max(ys), min(ys)
        k.isi(kali(k.topeng(elips(0, b, 0.05, (a - b) * lid)), m), lidah)
        if gigi:
            k.isi(kali(k.topeng([(-0.2, a + 0.02), (0.2, a + 0.02), (0.2, a - (a - b) * 0.24), (-0.2, a - (a - b) * 0.24)]), m), (255, 252, 248))
        C = kurva(L, 40, True)
        k.sapuan(L, [0.0045, 0.0045], g, 1.0, 40, True)
    if i == 0:
        k.sapuan([(-0.052, cy + 0.007), (-0.022, cy - 0.004), (0, cy - 0.002), (0.022, cy - 0.004), (0.052, cy + 0.007)], [0.001, 0.0062, 0.0055, 0.0062, 0.001], g)
    elif i == 1:
        terbuka([(-0.034, cy + 0.004), (0, cy + 0.007), (0.034, cy + 0.004), (0.018, cy - 0.020), (-0.018, cy - 0.020)], False)
    elif i == 2:
        terbuka([(-0.046, cy + 0.012), (0, cy + 0.015), (0.046, cy + 0.012), (0.028, cy - 0.034), (-0.028, cy - 0.034)])
    elif i == 3:
        terbuka(elips(0, cy - 0.006, 0.021, 0.026, 10), False)
    elif i == 4:
        terbuka([(-0.064, cy + 0.016), (0, cy + 0.008), (0.064, cy + 0.016), (0.040, cy - 0.032), (0, cy - 0.045), (-0.040, cy - 0.032)])
    elif i == 5:
        k.sapuan([(-0.042, cy - 0.010), (-0.014, cy + 0.003), (0.014, cy + 0.003), (0.042, cy - 0.010)], [0.001, 0.0062, 0.0062, 0.001], g)
    elif i == 6:
        L = [(-0.052, cy + 0.010), (0, cy + 0.013), (0.052, cy + 0.010), (0.044, cy - 0.016), (0, cy - 0.020), (-0.044, cy - 0.016)]
        m = k.topeng(kurva(L, 40, True))
        k.isi(m, (255, 252, 248))
        k.isi(kali(k.topeng([(-0.2, cy - 0.001), (0.2, cy - 0.001), (0.2, cy - 0.005), (-0.2, cy - 0.005)]), m), camp(g, (255, 255, 255), 0.35))
        k.sapuan(L, [0.0045, 0.0045], g, 1.0, 40, True)
    else:
        k.sapuan([(-0.036, cy), (0, cy - 0.002), (0.036, cy)], [0.001, 0.006, 0.001], g)
    if bibir and i in (0, 5, 7):
        k.sapuan([(-0.030, cy - 0.013), (0, cy - 0.019), (0.030, cy - 0.013)], [0.001, 0.010, 0.001], bibir, 0.55)
        k.sapuan([(-0.036, cy + 0.006), (-0.010, cy + 0.008), (0, cy + 0.005), (0.010, cy + 0.008), (0.036, cy + 0.006)], [0.001, 0.007, 0.004, 0.007, 0.001], bibir, 0.55)
    k.isi(k.topeng(elips(0, cy - 0.050, 0.020, 0.0035)).filter(ImageFilter.GaussianBlur(2 * S)), (190, 110, 90), 0.45)
    return k.hasil()


def lukis(nama, t):
    im = Image.new('RGBA', (1024, 1024), (0, 0, 0, 0))
    for i, e in enumerate(('biasa', 'separuh', 'tutup', 'senang', 'kaget', 'marah')):
        im.paste(mata(t, e), ((i % 2) * 512, (i // 2) * 256))
    for i in range(8):
        im.paste(mulut(t, i), ((i % 4) * 256, 768 + (i // 4) * 128))
    return im


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    pilih = sys.argv[2:] or [n for n, t in TOKOH.items() if 'wajah' in t]
    from concurrent.futures import ThreadPoolExecutor
    def satu(n):
        lukis(n, TOKOH[n]).save(f'{out}/Wajah_{n}.png')
        return n
    with ThreadPoolExecutor(3) as ex:
        print(' '.join(ex.map(satu, pilih)))
