"""Menggambar ubin tanah 4 dunia, elemen UI, logo, dan font judul Tense Quest langsung pada grid piksel 32 px/tile.

Pakai: python alat/aset32/ubin_ui_font.py
Susunan atlas ubin (lebar 8 tile), dibaca AtlasUbin.cs:
  baris 0        : 8 varian tanah dasar
  baris 1-8      : jalan   (sambungan 0-15) x (posisi 2x2)
  baris 9-32     : air     (sambungan 0-15) x (posisi 2x2) x 3 bingkai
  baris 33-40    : lantai  (sambungan 0-15) x (posisi 2x2)
Sambungan: bit 1=atas, 2=kanan, 4=bawah, 8=kiri bernilai 1 bila tetangganya jenis yang sama.
"""
from pathlib import Path

import numpy as np
from PIL import Image

AKAR = Path(__file__).resolve().parents[2] / "UnityProject/Assets"
KELUAR = AKAR / "Resources/Art32"
P = 32


def hexa(s):
    return np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)], float)


def ramp(*w):
    return np.array([hexa(x) for x in w])


def derau(rng, n, sel):
    """Derau halus periodik 0..1 berukuran n x n."""
    g = rng.random((n // sel, n // sel))
    y, x = np.mgrid[0:n, 0:n] / sel
    x0, y0 = x.astype(int), y.astype(int)
    fx, fy = x - x0, y - y0
    m = n // sel
    a = g[y0 % m, x0 % m] * (1 - fx) + g[y0 % m, (x0 + 1) % m] * fx
    b = g[(y0 + 1) % m, x0 % m] * (1 - fx) + g[(y0 + 1) % m, (x0 + 1) % m] * fx
    return a * (1 - fy) + b * fy


def batu(rng, n, jumlah, w, celah, goyang=0.8):
    """Batu voronoi periodik dengan cahaya dari kiri atas. w: ramp gelap -> terang."""
    k = int(round(jumlah ** 0.5))
    s = n / k
    biji = np.array([((i + .5 + goyang * (rng.random() - .5)) * s, (j + .5 + goyang * (rng.random() - .5)) * s) for i in range(k) for j in range(k)])
    y, x = np.mgrid[0:n, 0:n]
    d = []
    for bx, by in biji:
        dx = (x - bx + n / 2) % n - n / 2
        dy = (y - by + n / 2) % n - n / 2
        d.append((dx * dx + dy * dy * 1.25) ** .5)
    d = np.array(d)
    urut = np.argsort(d, 0)
    d1, d2 = np.take_along_axis(d, urut[:1], 0)[0], np.take_along_axis(d, urut[1:2], 0)[0]
    id1 = urut[0]
    dx = (x - biji[id1, 0] + n / 2) % n - n / 2
    dy = (y - biji[id1, 1] + n / 2) % n - n / 2
    nada = rng.random(len(biji))[id1] * 1.3
    lvl = 1.2 + nada - (dx + dy) / s * 1.7 + derau(rng, n, 4) * .6
    tepi = d2 - d1
    lvl = np.where(tepi < 3.0, lvl - 1.0, lvl)
    idx = np.clip(np.round(lvl), 0, len(w) - 1).astype(int)
    out = w[idx]
    out[tepi < 1.5] = celah
    return out


def rumput(rng, n, w, aksen, padat=.02, bunga=.0012):
    v = derau(rng, n, 16) * 1.5 + derau(rng, n, 8) * .7
    v = (v - v.min()) / (v.max() - v.min())
    out = w[np.clip((v * 2.2 + .4).astype(int), 0, 2)]
    m = rng.random((n, n))
    for yy, xx in zip(*np.where(m < padat)):
        for dx, dy, c in ((0, 0, 3), (0, -1, 3), (-1, -2, 4), (1, -1, 4), (1, 0, 0)):
            out[(yy + dy) % n, (xx + dx) % n] = w[c]
    for yy, xx in zip(*np.where(m > 1 - bunga)):
        c = aksen[rng.integers(len(aksen))]
        for dx, dy in ((0, 0), (1, 0), (0, 1), (1, 1)):
            out[(yy + dy) % n, (xx + dx) % n] = c * (1 if dx + dy < 2 else .75)
    return out


def bata(rng, n, w, celah, tinggi=16, lebar=(14, 26)):
    out = np.zeros((n, n, 3)) + celah
    for r in range(n // tinggi):
        x, mulai = int(rng.integers(0, 12)), None
        awal = x
        while x < awal + n - 1:
            l = int(rng.integers(*lebar))
            if awal + n - (x + l) < lebar[0]:
                l = awal + n - x
            nada = rng.random() * 1.6
            for yy in range(tinggi - 1):
                for xx in range(l - 1):
                    lv = 1 + nada + (1 if yy < 2 or xx < 1 else 0) - (1.2 if yy > tinggi - 4 or xx > l - 4 else 0) + rng.random() * .7
                    out[r * tinggi + yy, (x + xx) % n] = w[int(np.clip(lv, 0, len(w) - 1))]
            x += l
    return out


def panel(rng, n, w, neon, celah):
    out = np.zeros((n, n, 3))
    for j in range(n // 32):
        for i in range(n // 32):
            for yy in range(32):
                for xx in range(32):
                    b = min(yy, xx, 31 - yy, 31 - xx)
                    lv = 2 + (1 if yy == 1 or xx == 1 else 0) - (1 if yy >= 30 or xx >= 30 else 0) + ((xx + yy) % 16 == 0) * .0
                    c = w[int(np.clip(lv, 0, 3))]
                    if b == 0:
                        c = celah
                    if (xx in (4, 5, 26, 27)) and (yy in (4, 5, 26, 27)):
                        c = w[0] if xx in (5, 27) and yy in (5, 27) else w[1]
                    out[j * 32 + yy, i * 32 + xx] = c
    out[30:32, :] = neon * .55
    out[31, :] = neon
    out[::2, :][15] = out[::2, :][15]
    return out


def marmer(rng, n, w, celah):
    out = batu(rng, n, 9, w, celah, .9)
    v = derau(rng, n, 8) + derau(rng, n, 16)
    urat = np.abs(v - np.median(v)) < .025
    out[urat] = out[urat] * .8
    return out


def heksa(rng, n, w, celah):
    y, x = np.mgrid[0:n, 0:n]
    out = np.zeros((n, n, 3))
    q = 16
    r = y // q
    xx = (x + (r % 2) * 8) % 16
    yy = y % q
    b = np.minimum(np.minimum(xx, 15 - xx), np.minimum(yy, 15 - yy))
    lv = np.where(b == 0, 0, np.where((xx == 1) | (yy == 1), 3, 2))
    out = w[lv]
    out[b == 0] = celah
    return out


def air(rng, n, w, kilau, fase, benda=None):
    if benda is None:
        rng2 = np.random.default_rng(5)
        v = derau(rng2, n, 16) + .6 * np.roll(derau(rng2, n, 8), fase * 3, 1)
        v = (v - v.min()) / (v.max() - v.min())
        out = w[np.clip((v * 3).astype(int), 0, 2)]
        for _ in range(16):
            yy, xx, l = rng2.integers(0, n), rng2.integers(0, n), rng2.integers(3, 9)
            for i in range(l):
                out[(yy + (1 if 0 < i < l - 1 else 0)) % n, (xx + i + fase * 2) % n] = kilau
        return out
    rng2 = np.random.default_rng(9)
    v = derau(rng2, n, 32) + .5 * derau(rng2, n, 16)
    v = (v - v.min()) / (v.max() - v.min())
    out = w[np.clip((v * 3).astype(int), 0, 2)]
    for i in range(26):
        yy, xx = rng2.integers(0, n, 2)
        t = (i + fase) % 3
        if t < 2:
            out[yy, xx] = kilau * (1 if t == 0 else .6)
            if i % 6 == 0 and t == 0:
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    out[(yy + dy) % n, (xx + dx) % n] = kilau * .55
    return out


PROFIL = np.array([4, 4, 5, 5, 6, 6, 5, 4, 4, 3, 3, 4, 5, 6, 6, 5, 5, 4, 3, 3, 4, 4, 5, 6, 6, 5, 4, 4, 3, 3, 3, 4])


def topeng(sambung):
    """Jarak (px) ke tepi terbuka; <=0 berarti di luar bentuk."""
    y, x = np.mgrid[0:P, 0:P]
    d = np.full((P, P), 99.)
    sisi = {1: (y, x), 2: (P - 1 - x, y), 4: (P - 1 - y, x), 8: (x, y)}
    for bit, (jarak, t) in sisi.items():
        if not sambung & bit:
            d = np.minimum(d, jarak - PROFIL[t] + 1)
    r = 13
    for a, b, cy, cx in ((1, 2, r, P - 1 - r), (2, 4, P - 1 - r, P - 1 - r), (4, 8, P - 1 - r, r), (8, 1, r, r)):
        if not sambung & a and not sambung & b:
            dy, dx = (y - cy) * (1 if cy > 16 else -1), (x - cx) * (1 if cx > 16 else -1)
            sudut = (dy > 0) & (dx > 0)
            d[sudut] = np.minimum(d, r - 4 - (dy * dy + dx * dx) ** .5)[sudut]
    return d


def blok(tekstur, tepi1, tepi2):
    """64 tile: 16 sambungan x posisi 2x2 -> 8 baris x 8 kolom. Di luar bentuk transparan."""
    out = np.zeros((8 * P, 8 * P, 4))
    for s in range(16):
        d = topeng(s)
        for q in range(4):
            i, j = q % 2, q // 2
            t = tekstur[j * P:(j + 1) * P, i * P:(i + 1) * P].copy()
            t[(d > 0) & (d <= 1)] = tepi1
            t[(d > 1) & (d <= 2.5)] = t[(d > 1) & (d <= 2.5)] * .45 + tepi2 * .55
            t = np.dstack([t, np.where(d <= 0, 0, 255)])
            k = s * 4 + q
            out[(k // 8) * P:(k // 8 + 1) * P, (k % 8) * P:(k % 8 + 1) * P] = t
    return out


def dunia(nama, seed):
    r = np.random.default_rng(seed)
    n = 64
    if nama == "PRESENT":
        g = lambda: rumput(r, n, ramp("#3c6b34", "#477a3b", "#528843", "#2f5a2e", "#6da34f"), [hexa("#f2d774"), hexa("#f4efe0"), hexa("#e98a7a")])
        jalan = batu(r, n, 36, ramp("#a06a38", "#bb8344", "#d09a54", "#e2b26a", "#efc987"), hexa("#6e4527"))
        lantai = batu(r, n, 16, ramp("#a98a64", "#c2a47a", "#d6bb90", "#e6cfa8", "#f2e2c4"), hexa("#7a5c3e"), .5)
        a = lambda f: air(r, n, ramp("#2b7ea6", "#3592b8", "#43a6c8"), hexa("#a9e6ee"), f)
        tj, ta = (hexa("#4a3a20"), hexa("#7d5a30")), (hexa("#6b4a2c"), hexa("#1f5f86"))
    elif nama == "PAST":
        g = lambda: rumput(r, n, ramp("#7a6a35", "#86753c", "#928244", "#5e5229", "#aa9850"), [hexa("#b5482f"), hexa("#d08a3a")], .026)
        jalan = bata(r, n, ramp("#7c5c40", "#93704e", "#a9855f", "#bd9a72", "#cfae86"), hexa("#4d3626"))
        lantai = bata(r, n, ramp("#7a3a2c", "#8e4735", "#a05540", "#b3664c", "#c27a5c"), hexa("#4a231c"), 8, (12, 18))
        a = lambda f: air(r, n, ramp("#3c5a4c", "#466a58", "#527a66"), hexa("#a8c49a"), f)
        tj, ta = (hexa("#443220"), hexa("#6b4d33")), (hexa("#4a3826"), hexa("#2a4338"))
    elif nama == "FUTURE":
        g = lambda: rumput(r, n, ramp("#1d5560", "#22626b", "#286f76", "#17454f", "#3f9c98"), [hexa("#ff7ad9"), hexa("#8ef6ff")], .016)
        jalan = panel(r, n, ramp("#5f7596", "#8499b5", "#aebfd2", "#d6e2ec"), hexa("#38e6f2"), hexa("#3b4a68"))
        lantai = heksa(r, n, ramp("#8ea3c0", "#a7b9d0", "#c3d2e2", "#e4edf4"), hexa("#4c6088"))
        a = lambda f: air(r, n, ramp("#0f2f63", "#12407d", "#155296"), hexa("#4df0ff"), f)
        tj, ta = (hexa("#1b2a48"), hexa("#38e6f2")), (hexa("#d6e2ec"), hexa("#22c4e0"))
    else:
        g = lambda: rumput(r, n, ramp("#3b2f5c", "#443768", "#4e4076", "#2e2449", "#7463a8"), [hexa("#6fe6d8"), hexa("#c9a4ff")], .018, .002)
        jalan = marmer(r, n, ramp("#8f84ad", "#a79cc2", "#bfb6d4", "#d5cfe4", "#e8e4f1"), hexa("#4b3d72"))
        lantai = heksa(r, n, ramp("#51427f", "#5f4f91", "#6f5ea5", "#8f7fc4"), hexa("#33285a"))
        a = lambda f: air(r, n, ramp("#0d0820", "#150d30", "#1f1442"), hexa("#cdb8ff"), f, "bintang")
        tj, ta = (hexa("#251a42"), hexa("#6b5a9a")), (hexa("#a99bd0"), hexa("#5a3fa0"))
    dasar = [g(), g()]
    baris0 = np.concatenate([np.concatenate([d[:P, :P], d[:P, P:], d[P:, :P], d[P:, P:]], 1) for d in dasar], 1)
    bagian = [np.dstack([baris0, np.full(baris0.shape[:2], 255.)]), blok(jalan, *tj)]
    bagian += [blok(a(f), *ta) for f in range(3)]
    bagian.append(blok(lantai, *tj))
    simpan(np.concatenate(bagian, 0), f"Ubin/{nama}")


def simpan(a, nama):
    p = KELUAR / f"{nama}.png"
    p.parent.mkdir(parents=True, exist_ok=True)
    (a if isinstance(a, Image.Image) else Image.fromarray(a.clip(0, 255).astype(np.uint8))).save(p, optimize=True)


# ---------- UI ----------
def kosong(w, h):
    return np.zeros((h, w, 4))


def rgba(c, a=255):
    return np.append(hexa(c), a)


def kotak9(w, h, isi, garis, sudut=3):
    """Kotak bersudut pangkas; garis: daftar warna dari luar ke dalam."""
    o = kosong(w, h)
    y, x = np.mgrid[0:h, 0:w]
    dx, dy = np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y)
    d = np.minimum(np.minimum(dx, dy), dx + dy - sudut)
    o[d >= 0] = rgba(isi)
    for i, g in enumerate(garis):
        o[d == i] = rgba(g)
    return o, d


def ui():
    def roda(o, cx, cy):
        for yy in range(-4, 5):
            for xx in range(-4, 5):
                r = (xx * xx + yy * yy) ** .5
                gigi = r <= 4.6 and (xx == 0 or yy == 0 or abs(xx) == abs(yy))
                if r <= 3.4 or gigi:
                    o[cy + yy, cx + xx] = rgba("#f0c860" if xx + yy < 0 else "#c08a34")
                if r <= 1.2:
                    o[cy + yy, cx + xx] = rgba("#3a2616")
                elif 3.4 < r <= 4.6 and gigi:
                    o[cy + yy, cx + xx] = rgba("#8a5a22")

    for nama, isi in (("Panel", "#1b1f2b"), ("PanelSihir", "#231a3c"), ("PanelKertas", "#eadbb8")):
        o, d = kotak9(48, 48, isi, ["#140e0c", "#c08a34", "#f0c860", "#8a5a22", "#140e0c" if nama != "PanelKertas" else "#b89a66"], 6)
        y, x = np.mgrid[0:48, 0:48]
        o[(d >= 5) & ((x + y) % 4 == 0) & (y % 2 == 0)] *= np.array([1.09, 1.09, 1.09, 1]) if nama != "PanelKertas" else np.array([.97, .97, .96, 1])
        for cx, cy in ((6, 6), (41, 6), (6, 41), (41, 41)):
            roda(o, cx, cy)
        simpan(o, f"UI/{nama}")
    o, _ = kotak9(24, 24, "#161a26", ["#0b0d14", "#3a425a", "#232a3d"], 3)
    simpan(o, "UI/PanelTipis")
    for nama, a, b, c, t in (("Tombol", "#33508c", "#5f86cf", "#1e315c", 0), ("TombolSorot", "#4668ad", "#a8d8ff", "#2a4480", 0),
                             ("TombolTekan", "#27407a", "#1e315c", "#1e315c", 1), ("TombolEmas", "#c9822e", "#ffd888", "#7c4a18", 0),
                             ("TombolHijau", "#3a8a54", "#9be8a0", "#1f5633", 0), ("TombolMerah", "#a3423c", "#f0a08c", "#602420", 0),
                             ("TombolMati", "#4a4f5e", "#6c7284", "#30343f", 0), ("Rune", "#5a3fa0", "#b79cff", "#33225f", 0),
                             ("RunePakai", "#2c2740", "#443c62", "#1d192c", 1), ("Slot", "#11131c", "#0b0d14", "#3a425a", 1)):
        o, d = kotak9(24, 24, a, ["#0d0a12", a], 3)
        y, x = np.mgrid[0:24, 0:24]
        o[(d >= 1) & (y == 1 + t)] = rgba(b)
        o[(d >= 1) & (y >= 20) & (y < 23)] = rgba(c)
        simpan(o, f"UI/{nama}")
    o, _ = kotak9(24, 12, "#11131c", ["#0b0d14", "#c08a34"], 2)
    simpan(o, "UI/BilahBingkai")
    o = np.zeros((6, 6, 4))
    for i, c in enumerate(("#ffffff", "#eaeaea", "#d8d8d8", "#d0d0d0", "#b4b4b4", "#9a9a9a")):
        o[i, :] = rgba(c)
    simpan(o, "UI/BilahIsi")
    simpan(np.zeros((4, 4, 4)) + 255, "UI/Putih")
    o, _ = kotak9(17, 17, "#f4f1e8", ["#0b0d14", "#c9c2b0"], 3)
    o[13:15, 2:15] = rgba("#a39a84")
    simpan(o, "UI/TombolKunci")

    ikon = {
        "Gembok": ("..dddd..|.dssssd.|.ds..sd.|.ds..sd.|dggggggd|dgyggogd|dggddogd|dgoddogd|dgooooод|dddddddd".replace("о", "o").replace("д", "d"), {}),
        "Bintang": ("....d....|...dyd...|...dyd...|ddddyddddd".replace("ddddyddddd", "ddddyddddd"[:9]) + "|dyyyyyyyd|.dyyyyyd.|..dyyyd..|.dyyyyyd.|.dyydyyd.|.ddd.ddd.", {}),
        "Panah": ("....d....|...dyd...|..dyyyd..|.dyyyyyd.|dyyyyyyyd|dddyyoddd|..dyyod..|..dyyod..|..ddddd..", {}),
        "Tanda": (".dddd.|dyyyyd|dyyyod|dyyyod|dyyyod|.dyod.|.dyod.|..dd..|.dyod.|.dyod.|..dd..", {}),
        "Tanya": (".ddddd.|dcccccd|dcdddcd|ddd.dcd|..dcccd|..dcdd.|..ddd..|..dcd..|..ddd..", {}),
        "Centang": ("........dd|.......dnd|......dnnd|dd...dnnd.|dnd.dnnd..|dnndnnd...|.dnnnd....|..dnd.....|...d......", {}),
        "Silang": ("dd....dd|drd..drd|.drddrd.|..drrd..|..drrd..|.drddrd.|drd..drd|dd....dd", {}),
        "Kursor": ("dd......|dwd.....|dwwd....|dwwwd...|dwwwwd..|dwwwwwd.|dwwwdddd|dwdwwd..|dd.dwwd.|....dwd.|.....d..", {}),
        "Titik": (".dddd.|dwwwwd|dwwwwd|dwwwwd|dwwwwd|.dddd.", {}),
        "Suara": ("...dd...|..dwd.d.|dddwd..d|dwwwd.dd|dwwwd.dd|dddwd..d|..dwd.d.|...dd...", {}),
    }
    pal = {"d": "#17121c", "s": "#b8c0cc", "g": "#8b93a3", "y": "#ffd76a", "o": "#c98a30", "c": "#7fe3ff", "n": "#7be08a", "r": "#ff7a6a", "w": "#ffffff"}
    for nama, (peta, _) in ikon.items():
        b = peta.split("|")
        w = max(map(len, b))
        o = kosong(w, len(b))
        for yy, r in enumerate(b):
            for xx, ch in enumerate(r):
                if ch in pal:
                    o[yy, xx] = rgba(pal[ch])
        simpan(o, f"UI/Ikon_{nama}")
    # Kristal 4 dunia 20x28 dan versi kosong
    for nama, w in (("PRESENT", "#35d6f0"), ("PAST", "#f08a3c"), ("FUTURE", "#5af0b4"), ("LOST", "#a86cff"), ("KOSONG", "#3a4058")):
        o = kosong(20, 28)
        c = hexa(w)
        for yy in range(28):
            for xx in range(20):
                u, v = abs(xx - 9.5) / 9.5, (yy - 9) / (18.0 if yy > 9 else 9.0)
                if u + abs(v) * (1.0 if yy > 9 else .62) <= 1.0:
                    f = .75 + (.45 if xx < 7 and yy < 12 else 0) + (.25 if 7 <= xx < 12 else 0) - (.25 if yy > 16 else 0)
                    o[yy, xx] = np.append((c * f + (40 if f > 1 else 0)).clip(0, 255), 255)
        a = o[..., 3] > 0
        t = np.pad(a, 1)
        dalam = t[:-2, 1:-1] & t[2:, 1:-1] & t[1:-1, :-2] & t[1:-1, 2:]
        o[a & ~dalam] = rgba("#17121c")
        simpan(o, f"UI/Kristal_{nama}")
    # Partikel, bayangan, cincin
    o = kosong(28, 12)
    y, x = np.mgrid[0:12, 0:28]
    o[((x - 13.5) / 14) ** 2 + ((y - 5.5) / 6) ** 2 <= 1] = [10, 8, 20, 90]
    simpan(o, "Efek/Bayangan")
    for nama, s, c in (("Kotak1", 1, "#ffffff"), ("Kotak2", 2, "#ffffff"), ("Kotak3", 3, "#ffffff")):
        simpan(np.zeros((s, s, 4)) + rgba(c), f"Efek/{nama}")
    o = kosong(5, 7)
    for yy, r in enumerate(("..w..", "..w..", ".wcw.", ".wcc.", "wcccb", "wccbb", ".bbb.")):
        for xx, ch in enumerate(r):
            if ch != ".":
                o[yy, xx] = rgba({"w": "#dffaff", "c": "#63c8ec", "b": "#2f8fc0"}[ch])
    simpan(o, "Efek/Tetes")
    for nama, R, tebal in (("Cincin", 47, 2), ("CincinKecil", 15, 2)):
        n = R * 2 + 2
        o = kosong(n, n)
        y, x = np.mgrid[0:n, 0:n]
        r = ((x - n / 2 + .5) ** 2 + (y - n / 2 + .5) ** 2) ** .5
        o[(r <= R) & (r > R - tebal)] = [255, 255, 255, 255]
        simpan(o, f"Efek/{nama}")
    n = 64
    y, x = np.mgrid[0:n, 0:n]
    r = ((x - 31.5) ** 2 + (y - 31.5) ** 2) ** .5
    o = kosong(n, n)
    for R, a in ((31, 26), (24, 34), (17, 44), (10, 60)):
        m = r <= R
        o[m] = np.append([255, 255, 255], np.minimum(255, o[m][:, 3].max(initial=0) + a))
    simpan(o, "Efek/Pendar")
    # Bola sihir boss
    o = kosong(18, 18)
    y, x = np.mgrid[0:18, 0:18]
    r = ((x - 8.5) ** 2 + (y - 8.5) ** 2) ** .5
    o[r <= 9] = [255, 255, 255, 110]
    o[r <= 7] = [255, 255, 255, 200]
    o[r <= 4.5] = [255, 255, 255, 255]
    simpan(o, "Efek/BolaSihir")
    # Jarum jam (tegak, poros di bawah)
    for nama, w, h in (("JarumMenit", 5, 34), ("JarumJam", 7, 24)):
        o = kosong(w, h)
        for yy in range(h):
            l = min(w // 2, yy // 3)
            o[yy, w // 2 - l:w // 2 + l + 1] = rgba("#2a1c16")
        simpan(o, f"Objek/{nama}")


# ---------- Font judul ----------
HURUF = {
    "A": "01110 10001 10001 11111 10001 10001 10001", "B": "11110 10001 10001 11110 10001 10001 11110", "C": "01111 10000 10000 10000 10000 10000 01111",
    "D": "11110 10001 10001 10001 10001 10001 11110", "E": "11111 10000 10000 11110 10000 10000 11111", "F": "11111 10000 10000 11110 10000 10000 10000",
    "G": "01111 10000 10000 10011 10001 10001 01111", "H": "10001 10001 10001 11111 10001 10001 10001", "I": "111 010 010 010 010 010 111",
    "J": "00111 00010 00010 00010 00010 10010 01100", "K": "10001 10010 10100 11000 10100 10010 10001", "L": "10000 10000 10000 10000 10000 10000 11111",
    "M": "10001 11011 10101 10101 10001 10001 10001", "N": "10001 11001 11001 10101 10011 10011 10001", "O": "01110 10001 10001 10001 10001 10001 01110",
    "P": "11110 10001 10001 11110 10000 10000 10000", "Q": "01110 10001 10001 10001 10101 10010 01101", "R": "11110 10001 10001 11110 10100 10010 10001",
    "S": "01111 10000 10000 01110 00001 00001 11110", "T": "11111 00100 00100 00100 00100 00100 00100", "U": "10001 10001 10001 10001 10001 10001 01110",
    "V": "10001 10001 10001 10001 10001 01010 00100", "W": "10001 10001 10001 10101 10101 11011 10001", "X": "10001 10001 01010 00100 01010 10001 10001",
    "Y": "10001 10001 01010 00100 00100 00100 00100", "Z": "11111 00001 00010 00100 01000 10000 11111",
    "0": "01110 10001 10011 10101 11001 10001 01110", "1": "010 110 010 010 010 010 111", "2": "01110 10001 00001 00110 01000 10000 11111",
    "3": "11110 00001 00001 01110 00001 00001 11110", "4": "10010 10010 10010 11111 00010 00010 00010", "5": "11111 10000 11110 00001 00001 10001 01110",
    "6": "01110 10000 10000 11110 10001 10001 01110", "7": "11111 00001 00010 00100 00100 00100 00100", "8": "01110 10001 10001 01110 10001 10001 01110",
    "9": "01110 10001 10001 01111 00001 00001 01110", "!": "1 1 1 1 1 0 1", "?": "01110 10001 00001 00110 00100 00000 00100", ".": "0 0 0 0 0 0 1",
    ",": "00 00 00 00 00 01 10", ":": "0 0 1 0 1 0 0", "-": "000 000 000 111 000 000 000", "+": "00000 00100 00100 11111 00100 00100 00000",
    "/": "00001 00001 00010 00100 01000 10000 10000", "%": "11001 11001 00010 00100 01000 10011 10011", "'": "1 1 0 0 0 0 0", "&": "01100 10010 01100 01101 10010 10010 01101",
    "(": "01 10 10 10 10 10 01", ")": "10 01 01 01 01 01 10",
}


def glif_judul(ch):
    """Huruf 5x7 dibesarkan 3x, sudut luar dibulatkan, ujung batang diberi gigi roda jam."""
    m = np.array([[int(c) for c in r] for r in HURUF[ch].split()])
    b = np.kron(m, np.ones((3, 3), int))
    h, w = b.shape
    pad = np.pad(b, 1)
    o = b.copy()
    for y in range(h):
        for x in range(w):
            if not b[y, x]:
                continue
            u, d, l, r = pad[y, x + 1], pad[y + 2, x + 1], pad[y + 1, x], pad[y + 1, x + 2]
            if (not u and not l) or (not u and not r) or (not d and not l) or (not d and not r):
                o[y, x] = 0
    o = np.pad(o, 1)
    if ch.isalnum():  # gigi: tonjolan 1 px di kiri & kanan luar pada sepertiga atas dan bawah
        for y in (1 + 5, 1 + h - 6):
            xs = np.where(o[y])[0]
            if len(xs):
                if o[y, xs[0]:xs[0] + 3].all():
                    o[y, xs[0] - 1] = 1
                if o[y, xs[-1] - 2:xs[-1] + 1].all() and xs[-1] + 1 < o.shape[1]:
                    o[y, xs[-1] + 1] = 1
    if ch in "O0":  # jarum jam di dalam huruf bundar
        cy, cx = o.shape[0] // 2, o.shape[1] // 2
        o[cy - 4:cy + 1, cx] = 1
        o[cy, cx:cx + 3] = 1
    return o


SIMBOL = {  # 7 px tinggi, sama dengan huruf kapital Pixelify Sans
    "─": ("0000000", "0000000", "0000000", "1111111", "0000000", "0000000", "0000000"),
    "●": ("0000000", "0011100", "0111110", "0111110", "0111110", "0011100", "0000000"),
    "○": ("0000000", "0011100", "0100010", "0100010", "0100010", "0011100", "0000000"),
    "►": ("0100000", "0110000", "0111000", "0111100", "0111000", "0110000", "0100000"),
    "◄": ("0000010", "0000110", "0001110", "0011110", "0001110", "0000110", "0000010"),
    "→": ("0000000", "0001000", "0000100", "1111110", "0000100", "0001000", "0000000"),
    "←": ("0000000", "0001000", "0010000", "0111111", "0010000", "0001000", "0000000"),
    "✓": ("0000000", "0000001", "0000010", "1000100", "0101000", "0010000", "0000000"),
    "✗": ("0000000", "0100010", "0010100", "0001000", "0010100", "0100010", "0000000"),
    "★": ("0001000", "0001000", "1111111", "0111110", "0011100", "0110110", "0100010"),
    "☆": ("0001000", "0001000", "1110111", "0100010", "0010100", "0101010", "0110110"),
    "◆": ("0001000", "0011100", "0111110", "1111111", "0111110", "0011100", "0001000"),
    "◇": ("0001000", "0010100", "0100010", "1000001", "0100010", "0010100", "0001000"),
    "×": ("0000000", "0000000", "0100010", "0010100", "0001000", "0010100", "0100010"),
    "√": ("0000111", "0000100", "0000100", "1000100", "0101000", "0011000", "0010000"),
    "≥": ("0100000", "0011000", "0000110", "0011000", "0100000", "0000000", "0111110"),
    "═": ("0000000", "0000000", "1111111", "0000000", "1111111", "0000000", "0000000"),
    "▲": ("0000000", "0001000", "0011100", "0011100", "0111110", "0111110", "0000000"),
    "▼": ("0000000", "0111110", "0111110", "0011100", "0011100", "0001000", "0000000"),
}


def buat_font(berkas, nama, glif, em, naik, turun, spasi):
    """glif: {karakter: (bitmap, lebar_maju, dasar)}; 1 piksel = 100 unit."""
    from fontTools.fontBuilder import FontBuilder
    from fontTools.pens.ttGlyphPen import TTGlyphPen
    U = 100
    fb = FontBuilder(em * U, isTTF=True)
    urut = [".notdef", "space"] + [f"g{ord(c):04X}" for c in glif]
    fb.setupGlyphOrder(urut)
    fb.setupCharacterMap({32: "space", **{ord(c): f"g{ord(c):04X}" for c in glif}, **{ord(c.lower()): f"g{ord(c):04X}" for c in glif if c.isalpha() and c.lower() not in glif}})
    tabel, metrik = {}, {}
    pena = TTGlyphPen(None)
    tabel[".notdef"] = tabel["space"] = pena.glyph()
    metrik[".notdef"] = metrik["space"] = (spasi * U, 0)
    for c, (b, maju, dasar) in glif.items():
        pena = TTGlyphPen(None)
        h, w = b.shape
        for y in range(h):
            x = 0
            while x < w:
                if b[y, x]:
                    x2 = x
                    while x2 < w and b[y, x2]:
                        x2 += 1
                    a, t = (h - y - 1 - dasar) * U, (h - y - dasar) * U
                    pena.moveTo((x * U, a)); pena.lineTo((x * U, t)); pena.lineTo((x2 * U, t)); pena.lineTo((x2 * U, a)); pena.closePath()
                    x = x2
                x += 1
        tabel[f"g{ord(c):04X}"] = pena.glyph()
        metrik[f"g{ord(c):04X}"] = (maju * U, 0)
    fb.setupGlyf(tabel)
    fb.setupHorizontalMetrics(metrik)
    fb.setupHorizontalHeader(ascent=naik * U, descent=-turun * U)
    fb.setupNameTable({"familyName": nama, "styleName": "Regular", "copyright": "Tim Tense Quest", "licenseDescription": "Dibuat untuk Tense Quest"})
    fb.setupOS2(sTypoAscender=naik * U, sTypoDescender=-turun * U, usWinAscent=naik * U, usWinDescent=turun * U)
    fb.setupPost()
    berkas.parent.mkdir(parents=True, exist_ok=True)
    fb.save(str(berkas))


def logo():
    baris = ["TENSE", "QUEST"]
    gambar = []
    for t in baris:
        gambar.append(np.concatenate(sum([[glif_judul(c), np.zeros((23, 2), int)] for c in t], [])[:-1], 1))
    # satu baris: TENSE QUEST, diperbesar 1x saja supaya kerapatannya tetap 1 piksel seni
    b = np.concatenate([gambar[0], np.zeros((23, 9), int), gambar[1]], 1)
    b = np.kron(b, np.ones((2, 2), int))
    # haluskan tangga 2x: isi sudut diagonal
    q = np.pad(b, 1)
    h, w = b.shape
    pad = 6
    o = kosong(w + pad * 2, h + pad * 2 + 4)
    isi = np.zeros(o.shape[:2], bool)
    isi[pad:pad + h, pad:pad + w] = b > 0
    from scipy import ndimage
    luar = ndimage.binary_dilation(isi, iterations=3)
    bayang = np.roll(luar, 3, 0)
    o[bayang] = rgba("#0b0714", 200)
    o[luar] = rgba("#2a1630")
    o[ndimage.binary_dilation(isi, iterations=1)] = rgba("#6b3a1c")
    naik = ramp("#fff6d0", "#ffe9a0", "#ffd76a", "#f7bd4a", "#e29a34", "#c47a28")
    for y in range(h):
        c = naik[min(5, int(y / h * 6))]
        m = isi[pad + y]
        o[pad + y, m] = np.append(c, 255)
    atas = isi & ~np.roll(isi, 1, 0)
    o[atas] = rgba("#ffffff")
    bawah = isi & ~np.roll(isi, -1, 0)
    o[bawah] = rgba("#9a5a20")
    simpan(o, "UI/Logo")


def main():
    for i, n in enumerate(("PRESENT", "PAST", "FUTURE", "LOST")):
        dunia(n, 11 + i)
    ui()
    F = AKAR / "Art/Font"
    buat_font(F / "TenseQuestJam.ttf", "Tense Quest Jam", {c: (glif_judul(c), glif_judul(c).shape[1] + 1, 1) for c in HURUF}, 26, 22, 4, 9)
    buat_font(F / "TenseQuestSimbol.ttf", "Tense Quest Simbol", {c: (np.array([[int(x) for x in r] for r in b]), 8, 0) for c, b in SIMBOL.items()}, 11, 9, 2, 4)
    from font_baca import glif
    buat_font(F / "TenseQuestBaca.ttf", "Tense Quest Baca", glif(), 11, 9, 2, 3)
    logo()
    print("ubin, UI, font, dan logo selesai")


if __name__ == "__main__":
    main()
