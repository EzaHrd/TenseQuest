"""Menggambar kartu daun (4 petak) untuk pohon: tekstur/Daun.png dan tekstur/Pinus.png. Putih keabuan; warnanya dari titik model."""
import math
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'tekstur')
rg = np.random.default_rng(4)
S = 4


def daun(d, x, y, a, p, l, t):
    pts = []
    for s in (1, -1):
        for f in (np.linspace(0, 1, 9) if s == 1 else np.linspace(1, 0, 9)):
            w = math.sin(math.pi * f ** 0.8) * l * s
            pts.append((x + math.cos(a) * p * f - math.sin(a) * w, y + math.sin(a) * p * f + math.cos(a) * w))
    c = int(255 * t)
    d.polygon(pts, fill=(c, c, c, 255))
    g = int(c * 0.86)
    d.line([(x, y), (x + math.cos(a) * p * 0.92, y + math.sin(a) * p * 0.92)], fill=(g, g, g, 255), width=3)


def petak_daun(n):
    q = 256 * S
    im = Image.new('RGBA', (q, q), (150, 150, 150, 0))
    d = ImageDraw.Draw(im)
    for lapis, (jari, bnyk, t0) in enumerate(((0.40, 34, 0.55), (0.36, 34, 0.72), (0.28, 30, 0.88))):
        for i in range(bnyk):
            a = 2 * math.pi * rg.random()
            r = jari * q * math.sqrt(rg.random()) * 0.72
            x, y = q / 2 + math.cos(a) * r, q / 2 + math.sin(a) * r
            daun(d, x, y, a + (rg.random() - 0.5) * 2.2, q * (0.13 + 0.05 * rg.random()), q * 0.036 * (0.9 + rg.random() * 0.4), min(1, t0 + rg.random() * 0.12))
    return im.resize((256, 256), Image.LANCZOS)


def petak_pinus(n):
    q = 256 * S
    im = Image.new('RGBA', (q, q), (150, 150, 150, 0))
    d = ImageDraw.Draw(im)
    for j, t in ((0, 0.65), (1, 0.85)):
        for b in range(5):
            a0 = -math.pi / 2 + (b - 2) * 0.42 + (rg.random() - 0.5) * 0.15
            L = q * (0.92 - abs(b - 2) * 0.13 - j * 0.12)
            for f in np.linspace(0.06, 1, 26) + rg.random() * 0.02:
                x, y = q / 2 + math.cos(a0) * L * f, q * 0.98 + math.sin(a0) * L * f
                for s in (-1, 1):
                    a = a0 + s * (0.75 - 0.25 * f + (rg.random() - 0.5) * 0.3)
                    p = q * 0.13 * (1.1 - f * 0.65)
                    c = int(255 * min(1, t + 0.1 * rg.random()))
                    d.line([(x, y), (x + math.cos(a) * p, y + math.sin(a) * p)], fill=(c, c, c, 255), width=9 if j == 0 else 7)
    return im.resize((256, 256), Image.LANCZOS)


for nama, f in (('Daun', petak_daun), ('Pinus', petak_pinus)):
    A = Image.new('RGBA', (512, 512))
    for i in range(4):
        A.paste(f(i), ((i % 2) * 256, (i // 2) * 256))
    a = np.array(A).astype(float)
    # Warna meluber ke daerah tembus supaya tidak ada tepi gelap saat gambar mengecil.
    al = a[..., 3:] / 255
    rgb = a[..., :3] * al
    bl = np.stack([np.array(Image.fromarray(np.uint8(np.clip(rgb[..., k], 0, 255))).filter(ImageFilter.GaussianBlur(8))) for k in range(3)], -1)
    wb = np.array(Image.fromarray(np.uint8(al[..., 0] * 255)).filter(ImageFilter.GaussianBlur(8))) / 255
    isi = np.where(wb[..., None] > 0.01, bl / np.maximum(wb[..., None], 0.01), 190)
    a[..., :3] = a[..., :3] * al + np.clip(isi, 0, 255) * (1 - al)
    Image.fromarray(np.uint8(np.clip(a, 0, 255))).save(os.path.join(D, nama + '.png'))
