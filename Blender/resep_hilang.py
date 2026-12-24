"""Lost Timeline: reruntuhan mimpi berwarna ungu, kristal, cermin, dan pulau melayang."""
import math
import numpy as np
from bagian import *
from benda import campur, hexa, satuan
from resep_kini import gugus_kristal, tiang_batu, panji
from resep_lama import patung

P = PALET['hilang']
SEMUA = {}
UN, MU = '#b98cff', '#ff9de0'


def R(nama):
    def d(f):
        SEMUA[nama] = f
        return f
    return d


def pulau(b, r, t, x=0, y=0, z=0, benih=0, p=P):
    """Bongkah tanah melayang: rumput di atas, batu meruncing di bawah."""
    m = 18 if b.rinci else 10
    n = 6 if b.rinci else 4
    rng = np.random.default_rng(benih + 5)
    tepi = 1 + 0.13 * np.sin(np.arange(m) * 2 * math.pi / m * 3 + benih) + rng.uniform(-0.07, 0.07, m)
    baris = []
    for k in range(n + 1):
        f = k / n
        rr = r * (1 - f) ** 0.62 * tepi * (1 + rng.uniform(-0.1, 0.1, m) * (0 < k < n))
        a = np.arange(m) * 2 * math.pi / m
        baris.append(np.stack([x + np.cos(a) * rr, y + np.sin(a) * rr, np.full(m, z - 0.18 - t * f) + rng.uniform(-0.12, 0.12, m) * (k > 0) * t * 0.5], 1))
    V = np.concatenate(baris)
    F = []
    for k in range(n):
        for i in range(m):
            j = (i + 1) % m
            F += [(k * m + i, (k + 1) * m + i, (k + 1) * m + j), (k * m + i, (k + 1) * m + j, k * m + j)]
    b.sudutan(V, F, 'Batu', p['batu2'], batas=24)
    a = np.arange(m) * 2 * math.pi / m
    A = np.stack([x + np.cos(a) * r * tepi * 1.04, y + np.sin(a) * r * tepi * 1.04, np.full(m, z - 0.05)], 1)
    B = A * (1, 1, 1) + np.stack([np.cos(a) * 0.02, np.sin(a) * 0.02, np.full(m, -0.3 + 0.0)], 1) + np.stack([0 * a, 0 * a, rng.uniform(-0.18, 0.06, m)], 1)
    I = np.stack([x + np.cos(a) * r * tepi * 0.8, y + np.sin(a) * r * tepi * 0.8, np.full(m, z)], 1)
    V = np.concatenate([B, A, I, [[x, y, z]]])
    nr = np.stack([np.cos(a), np.sin(a), 0 * a], 1)
    N = np.concatenate([nr, satuan(nr + (0, 0, 1)), np.tile((0, 0, 1.0), (m + 1, 1))])
    F = []
    for i in range(m):
        j = (i + 1) % m
        F += [(i, j, m + j, m + i), (m + i, m + j, 2 * m + j, 2 * m + i), (2 * m + i, 2 * m + j, 3 * m)]
    b.tambah('Halus', V, N, F, p['lumut'], V[:, :2])


@R('Bangunan/Lost_Pondok')
def _(b):
    """Pondok miring dengan atap mengerucut dan jendela bercahaya."""
    with b.di((0, 0, 0), (0, 2.2, 0)):
        rumah(b, 4.2, 4.0, 1, P, atap=3.0, arah='y', cer=(0.28, 0.18), kelebihan=0, daun='#7a56b5', pola='x', jamg=True)
    for x, y, t, r in ((-2.5, -2.1, 1.3, 14), (2.5, -1.9, 0.9, -18), (2.6, 1.5, 1.5, -10)):
        b.kristal((x, y, -0.1), 0.2, t, (0, r, 20 * x), UN, warna2='#f3e4ff')
    b.lampu(0, -2.9, 2.2)


@R('Bangunan/Lost_Cermin')
def _(b):
    """Cermin raksasa berbingkai emas di atas undakan retak."""
    b.kotak((0, 0, 0.1), (3.3, 1.35, 0.34), 'Batu', P['batu2'], bevel=0.05, bagi=0.8)
    b.kotak((0, 0, 0.4), (2.8, 1.0, 0.3), 'Batu', P['batu'], bevel=0.05, bagi=0.8)
    L = b.busur(2.5, 3.9)
    D = b.busur(1.96, 3.62)
    b.lempeng(L, 0.34, 'Logam', P['logam'], (0, -0.17, 0.52), lubang=[(q[0], q[1] + 0.12 if q[1] < 0.01 else q[1]) for q in D], bevel=0.04)
    b.lempeng([(q[0], q[1] + 0.1 if q[1] < 0.01 else q[1]) for q in b.busur(2.0, 3.64)], 0.06, 'Cermin', '#cfd8ff', (0, -0.03, 0.52))
    for i in range(9):
        a = math.pi * (i + 0.5) / 9
        b.bola((math.cos(a) * 1.14, -0.2, 0.52 + 2.65 + math.sin(a) * 1.12), 0.085, 'Kristal', UN if i % 2 else MU, 9, 6)
    b.gir((0, 0, 4.62), 0.42, 12, 0.16, 'Logam', P['logam'])
    b.kristal((0, 0, 4.4), 0.14, 0.62, (0, 0, 0), MU)
    for s in (-1, 1):
        b.tabung([(s * 1.25, -0.05, 0.6), (s * 1.62, -0.05, 1.3), (s * 1.3, -0.05, 2.0), (s * 1.6, -0.05, 2.7), (s * 1.38, -0.05, 3.2)], [0.1, 0.08, 0.07, 0.05, 0.02], 'Logam', P['logam'], 8, 17)
        b.kristal((s * 1.45, -0.35, 0.2), 0.15, 0.85, (10, s * 14, 0), UN)
    b.lampu(0, -1.0, 2.4)


@R('Bangunan/Lost_Kapel')
def _(b):
    """Kapel lonceng dengan jendela mawar dan dua menara runcing."""
    w, d, h = 4.4, 5.2, 4.0
    pondasi(b, 6.2, 6.2, P, 0.5)
    with b.di((0, 0.3, 0.4)):
        b.kotak((0, 0, h / 2), (w, d, h), 'Batu', P['dinding'], bevel=0.03, bagi=0.8)
        for nama, L in sisi(b, w, d):
            if nama in ('kanan', 'kiri'):
                for x in (-1.6, 0, 1.6):
                    jendela(b, x, 0.9, 0.78, 2.3, P, busur=True, palang=(1, 3), kayu=P['kayu'], pijar=True)
                for x in (-2.45, -0.8, 0.8, 2.45):
                    b.kotak((x, -0.16, 1.5), (0.32, 0.4, 3.2), 'Batu', P['batu'], bevel=0.05, runcing=(1, 0.5))
        b.atap_pelana(w, d, h, 3.6, P['atap'], warna2=P['atap2'], kayu=P['kayu'], arah='y')
        for bl in (False, True):
            gunungan(b, w, h, 3.6, d / 2, P, balik=bl, bahan='Batu', warna=P['dinding'], kayu=False, jendela_=False)
        with b.di((0, -d / 2 - 0.02, 0)):
            pintu(b, 0, 0.0, 1.5, 2.4, P, warna='#7a56b5', tangga=2)
            b.cincin((0, -0.06, 4.35), 0.95, 0.12, 'Batu', P['batu'], (90, 0, 0), 26, 8)
            b.silinder((0, 0.0, 4.35), 0.9, 0.9, 0.05, 'Jendela', '#ffb3ea', 24, (90, 0, 0))
            for i in range(8):
                a = math.pi / 4 * i
                b.balok((0, -0.05, 4.35), (math.cos(a) * 0.9, -0.05, 4.35 + math.sin(a) * 0.9), 0.07, 'Batu', P['batu'], atas=(0, 1, 0), bevel=0.01)
                b.bola((math.cos(a + 0.39) * 0.6, -0.06, 4.35 + math.sin(a + 0.39) * 0.6), (0.13, 0.03, 0.13), 'Pijar', (MU, UN)[i % 2], 10, 6)
    for s in (-1, 1):
        with b.di((s * 2.5, -2.1, 0)):
            b.kotak((0, 0, 3.3), (1.2, 1.2, 6.4), 'Batu', P['batu'], bevel=0.05, bagi=0.8)
            for z in (0.5, 3.4, 6.4):
                b.kotak((0, 0, z), (1.42, 1.42, 0.24), 'Batu', campur(P['batu'], '#ffffff', 0.15), bevel=0.05)
            for nama, L in sisi(b, 1.2, 1.2):
                if nama != ('kanan' if s < 0 else 'kiri'):
                    jendela(b, 0, 4.2, 0.46, 1.5, P, busur=True, palang=(1, 2), ambang=False, pijar=True)
            b.atap_kerucut(0.78, 6.5, 3.4, P['atap'], warna2=P['atap2'], tepi=0.18, ubin=(0.28, 0.34))
            b.kristal((0, 0, 9.8), 0.14, 0.7, (0, 0, 0), UN)
    with b.di((0, 0.3, 8.0)):
        for x in (-0.5, 0.5):
            b.kotak((x, 0, 0.7), (0.16, 0.7, 1.7), 'Batu', P['batu'], bevel=0.03)
        b.atap_kerucut(0.66, 1.5, 1.7, P['atap'], warna2=P['atap2'], tepi=0.12, ubin=(0.28, 0.3))
        b.bubut((0, 0, 0.5), [(0.36, 0), (0.33, 0.08), (0.22, 0.3), (0.18, 0.52), (0.06, 0.62), (0, 0.62)], 'Logam', P['logam'], 16)
    b.lampu(0, -3.6, 2.4)


@R('Bangunan/Lost_MenaraJam')
def _(b):
    """Menara jam yang terpotong; bagian atasnya melayang dan berputar pelan."""
    w = 3.0
    pondasi(b, w + 0.5, w + 0.5, P, 0.5)
    b.kotak((0, 0, 3.0), (w, w, 5.4), 'Batu', P['dinding'], bevel=0.04, bagi=0.8, runcing=(0.92, 0.92))
    for sx in (-1, 1):
        for sy in (-1, 1):
            b.kotak((sx * w / 2 * 0.97, sy * w / 2 * 0.97, 3.0), (0.42, 0.42, 5.4), 'Batu', P['batu'], bevel=0.05, runcing=(0.9, 0.9))
    for nama, L in sisi(b, w, w):
        jendela(b, 0, 3.3, 0.7, 1.5, P, busur=True, palang=(1, 2), pijar=True)
        if nama == 'depan':
            pintu(b, 0, 0.4, 1.1, 2.1, P, warna='#7a56b5', tangga=2)
    b.kotak((0, 0, 5.75), (w + 0.2, w + 0.2, 0.28), 'Batu', P['batu'], bevel=0.05)
    for i in range(7):
        a = 0.9 * i
        b.batu((math.cos(a) * 1.0, math.sin(a) * 1.0, 6.0 + 0.1 * (i % 3)), (0.7, 0.6, 0.6), P['batu'], benih=70 + i)
    b.kristal((0, 0, 5.8), 0.34, 1.9, (0, 0, 0), UN, warna2='#f3e4ff')
    with b.bagian('Kepala', (0, 0, 8.6), 'z', 6):
        b.kotak((0, 0, 0), (2.7, 2.7, 2.5), 'Batu', P['dinding'], bevel=0.05)
        for z in (-1.25, 1.25):
            b.kotak((0, 0, z), (3.0, 3.0, 0.24), 'Batu', P['batu'], bevel=0.05)
        for nama, L in sisi(b, 2.7, 2.7):
            jam(b, 0, -0.04, 0, 1.0, P, laju=0)
        b.atap_limas(2.7, 2.7, 1.35, 2.4, P['atap'], warna2=P['atap2'], kayu=P['kayu'], tepi=0.25)
        b.kristal((0, 0, 3.7), 0.13, 0.7, (0, 0, 0), MU)
        for i in range(5):
            a = 1.3 * i
            b.batu((math.cos(a) * 0.8, math.sin(a) * 0.8, -1.6 - 0.12 * (i % 3)), (0.6, 0.5, 0.6), P['batu2'], benih=80 + i)
    b.lampu(0, -2.4, 2.4)


@R('Bangunan/Lost_Panggung')
def _(b):
    """Panggung opera terbuka dengan tirai."""
    b.kotak((0, 0.1, 0.3), (8.8, 4.6, 0.75), 'Kayu', P['kayu2'], bevel=0.05, bagi=1.0)
    b.kotak((0, 0.1, 0.7), (9.0, 4.8, 0.1), 'Kayu', '#8a6fae', bevel=0.03)
    if b.rinci:
        for i in range(15):
            b.kotak((-4.2 + i * 0.6, 0.1, 0.755), (0.57, 4.7, 0.03), 'Kayu', '#8a6fae', bevel=0.008, ragam=0.12)
    for i in range(9):
        b.bola((-3.8 + i * 0.95, -2.34, 0.42), 0.12, 'Pijar', '#ffe0a0', 9, 6)
    for s in (-1, 1):
        with b.di((s * 3.95, 0.4, 0.7)):
            tiang_batu(b, P, 3.7, r=0.28)
        b.bola((s * 3.95, 0.4, 4.65), 0.24, 'Kristal', UN, 12, 8)
    b.lempeng([(-4.3, 0), (4.3, 0), (4.3, 0.55), (2.2, 0.75), (0, 1.25), (-2.2, 0.75), (-4.3, 0.55)], 0.5, 'Kayu', P['kayu'], (0, 0.15, 4.0), bevel=0.05)
    b.gir((0, 0.05, 4.62), 0.4, 12, 0.14, 'Logam', P['logam'])
    for s in (-1, 1):  # topeng tawa dan sedih
        with b.di((s * 1.6, 0.1, 4.45)):
            b.bola((0, 0, 0), (0.26, 0.09, 0.3), 'Halus', '#fff3e2', 14, 9)
            for q in (-0.09, 0.09):
                b.bola((q, -0.08, 0.06), (0.05, 0.02, 0.035), 'Halus', '#3a2a55', 8, 5)
            b.tabung([(-0.11, -0.08, -0.1 + 0.04 * s), (0, -0.09, -0.1 - 0.04 * s), (0.11, -0.08, -0.1 + 0.04 * s)], 0.018, 'Halus', '#3a2a55', 5, 7)

    def tirai(x0, x1, z1, simpul):
        def S(u, v):
            tarik = simpul * math.sin(math.pi * min(1, v * 1.25)) if simpul else 0
            x = x0 + (x1 - x0) * (u * (1 - tarik))
            return (x, 1.6 + 0.13 * math.sin(u * 22), z1 - (z1 - 0.76) * v)
        b.kain(S, 26 if b.rinci else 8, 8 if b.rinci else 3, '#9a3f86', lambda u, v: 0.05 * v, tepi=P['logam'], lebar_tepi=0.05)
    tirai(-3.8, -1.6, 4.1, 0.45)
    tirai(3.8, 1.6, 4.1, 0.45)

    def lat(u, v):
        return (-3.7 + 7.4 * u, 2.2, 4.1 - 3.35 * v)
    b.kain(lat, 6, 4, '#4a3a78', lambda u, v: 0.0)
    b.cincin((0.4, 2.1, 2.7), 0.75, 0.07, 'Pijar', '#ffe6a8', (90, 0, 0), 26, 6, 250) if b.rinci else None

    def valan(u, v):
        return (-3.9 + 7.8 * u, 0.55 + 0.05 * math.sin(u * 40), 4.05 - (0.35 + 0.35 * abs(math.sin(u * math.pi * 5))) * v)
    b.kain(valan, 50 if b.rinci else 16, 3, '#b5519c', lambda u, v: 0.05 * v, tepi=P['logam'], lebar_tepi=0.12)
    for i in range(2):
        b.kotak((0, -2.55 - i * 0.28, 0.42 - i * 0.24), (2.2, 0.36, 0.24), 'Kayu', P['kayu'], bevel=0.03)
    b.lampu(0, -1.2, 3.4)


@R('Bangunan/Lost_Pulau')
def _(b):
    """Pulau melayang dengan pohon, puing, dan air terjun kecil."""
    pulau(b, 2.9, 2.6, 0, 0, 3.2, 3)
    pulau(b, 0.8, 0.9, -2.7, -1.6, 2.2, 9)
    pulau(b, 0.6, 0.7, 2.7, -1.7, 4.0, 12)
    with b.di((-0.8, 0.5, 3.15), s=0.62):
        pohon(b, P, 5.2, 1.7, batang='#6a5488', warna='#a65cc0', warna2='#f7b6e6', banyak=260, daun=0.95)
    with b.di((1.3, 0.8, 3.1)):
        tiang_batu(b, P, 2.0, patah=True, r=0.24)
    with b.di((1.9, -0.2, 3.1)):
        tiang_batu(b, P, 1.4, patah=True, r=0.24)
    gugus = ((0.6, -1.2, 0.17, 0.9, 12), (0.9, -1.0, 0.12, 0.6, 28), (0.35, -1.35, 0.1, 0.5, -18))
    for x, y, r, t, m in gugus:
        b.kristal((x, y, 3.1), r, t, (0, m, 0), UN, warna2='#f3e4ff')
    semak(b, -1.9, -0.6, 3.15, 0.42, P, 22)
    semak(b, 0.2, 1.8, 3.15, 0.45, P, 22)
    b.tabung([(-0.6, -1.5, 3.2), (-0.7, -2.5, 3.15), (-0.75, -2.95, 2.5), (-0.78, -3.0, 0.9)], [0.2, 0.22, 0.2, 0.05], 'Air', '#cdb8ff', 7, 12)
    for i in range(6):
        a = 1.05 * i
        b.kristal((math.cos(a) * 1.4, math.sin(a) * 1.4, 1.4 - 0.2 * (i % 2)), 0.12, 0.7, (180, 0, 0), MU)
    b.lampu(0.6, -1.6, 4.2)


@R('Prop/Lost_Pohon')
def _(b):
    pohon(b, P, 6.2, 2.0, batang='#6a5488', warna='#9a50bd', warna2='#f5a8df', banyak=420, daun=0.9)


@R('Prop/Lost_PohonMati')
def _(b):
    pohon_mati(b, 5.6, '#5f5080', '#8a78b0', 0.26)
    for i in range(5):
        a = 1.3 * i
        b.kristal((math.cos(a) * 0.55, math.sin(a) * 0.55, -0.05), 0.09, 0.4 + 0.1 * (i % 3), (math.sin(a) * -20, math.cos(a) * 20, 0), UN)


@R('Prop/Lost_Jamur')
def _(b):
    for x, y, t, r, w in ((0, 0.1, 1.75, 0.72, '#b45ad0'), (0.6, -0.28, 0.95, 0.42, '#7f6cf0'), (-0.6, -0.25, 0.7, 0.36, '#e070c0')):
        b.tabung([(x, y, -0.1), (x + 0.05, y, t * 0.5), (x, y, t * 0.82)], [r * 0.3, r * 0.2, r * 0.22], 'Halus', '#efe2ff', 10, 7, goyang=lambda q: 0.004 * q[2])
        b.bubut((x, y, t * 0.72), [(r * 0.25, 0.02), (r * 0.95, -0.02), (r, 0.03), (r * 0.93, r * 0.28), (r * 0.66, r * 0.55), (r * 0.3, r * 0.68), (0, r * 0.71)], 'Halus', w, 20, sudut=60, goyang=0.007)
        b.cincin((x, y, t * 0.72 + 0.0), r * 0.62, 0.022, 'Pijar', '#f7d0ff', n=20, m=4)
        for i in range(8 if b.rinci else 3):
            a = 2.4 * i
            q = 0.25 + 0.55 * ((i * 0.37) % 1)
            zz = t * 0.72 + r * 0.71 * math.sqrt(max(0, 1 - q * q)) * 0.97
            b.bola((x + math.cos(a) * r * q, y + math.sin(a) * r * q, zz), (r * 0.12, r * 0.12, r * 0.05), 'Pijar', '#ffe6ff', 8, 5)
    b.lampu(0, -0.6, 0.9)


@R('Prop/Lost_Kristal')
def _(b):
    gugus_kristal(b, P, '#b07cff', '#f6e8ff')


@R('Prop/Lost_Jam')
def _(b):
    """Jam meleleh yang tersangkut di batang."""
    b.tabung([(-0.75, 0.1, -0.1), (-0.65, 0.1, 0.9), (-0.45, 0.1, 1.5), (0.2, 0.1, 1.68), (0.85, 0.1, 1.6)], [0.16, 0.12, 0.1, 0.08, 0.04], 'Kulit', '#6a5488', 8, 15)
    m = 36 if b.rinci else 18

    def titik(r, f, naik):
        q, a = r * f, naik
        x, z = math.sin(a) * q, math.cos(a) * q
        leleh = max(0, -z) ** 1.6 * (0.7 + 0.35 * math.sin(a * 5))
        return (0.15 + x, z * 0.9 - leleh * 0.75)
    A = [2 * math.pi * i / m for i in range(m)]
    luar = [titik(0.68, 1, -a) for a in A]
    muka = [titik(0.68, 0.86, -a) for a in A]
    b.lempeng(luar, 0.14, 'Logam', P['logam'], (0, -0.1, 1.42), bevel=0.03)
    b.lempeng(muka, 0.03, 'Halus', '#fff6e4', (0, -0.115, 1.42))
    for i in range(12):
        a = math.radians(30 * i)
        q = titik(0.68, 0.7, a)
        b.kotak((q[0], -0.12, 1.42 + q[1]), (0.035, 0.02, 0.1), 'Halus', '#4a3570', (0, math.degrees(a), 0), 0.004)
    b.balok((0.15, -0.135, 1.42), (0.34, -0.135, 1.72), 0.045, 'Halus', '#4a3570', atas=(0, 1, 0), bevel=0.008)
    b.balok((0.15, -0.135, 1.42), (-0.16, -0.135, 1.6), 0.035, 'Halus', '#4a3570', atas=(0, 1, 0), bevel=0.008)


@R('Prop/Lost_Pilar')
def _(b):
    tiang_batu(b, P, 2.5, patah=True)
    with b.bagian('Pecahan', (0, 0, 3.15), 'z', 14):
        b.batu((0, 0, 0), (0.95, 0.9, 0.7), P['batu'], benih=91)
        b.batu((0.32, 0.2, 0.62), (0.45, 0.4, 0.36), P['batu2'], benih=92)
        b.batu((-0.3, -0.2, -0.5), (0.34, 0.3, 0.3), P['batu2'], benih=93)
    b.kristal((0, 0, 2.3), 0.13, 0.55, (0, 0, 0), UN)


@R('Prop/Lost_Surat')
def _(b):
    """Tumpukan surat yang tak pernah terkirim dan kotak pos tua."""
    b.kotak((0.3, 0.12, 0.45), (0.12, 0.12, 1.1), 'Kayu', P['kayu'], bevel=0.02)
    b.kotak((0.3, 0.0, 1.08), (0.44, 0.62, 0.3), 'Logam', '#8a5ac0', bevel=0.03)
    b.bubut((0.3, 0.31, 1.22), [(0.0, 0), (0.22, 0), (0.22, 0.62), (0, 0.62)], 'Logam', '#8a5ac0', 14, (90, 0, 0))
    b.kotak((0.56, 0.05, 1.3), (0.03, 0.05, 0.3), 'Logam', '#ff8a9a', bevel=0.008)
    for i in range(16 if b.rinci else 6):
        x, y = b.ac(-0.6, 0.35), b.ac(-0.4, 0.15)
        with b.di((x, y, 0.03 + 0.026 * i * (0.5 if x > 0 else 1)), (b.ac(-9, 9), b.ac(-9, 9), b.ac(0, 180))):
            b.kotak((0, 0, 0), (0.36, 0.24, 0.018), 'Halus', ('#fff4e0', '#f3e2ff', '#ffe4ee')[i % 3], bevel=0.004)
            b.bola((0, 0, 0.011), (0.03, 0.03, 0.008), 'Halus', '#c8406a', 8, 4)
    with b.bagian('Terbang', (-0.2, -0.1, 1.2), 'z', 24):
        for i in range(3):
            with b.di((math.cos(2.1 * i) * 0.4, math.sin(2.1 * i) * 0.3, 0.2 * i - 0.2), (20 * i, 16, 50 * i)):
                b.kotak((0, 0, 0), (0.3, 0.2, 0.016), 'Halus', '#fff4e0', bevel=0.004)
                b.bola((0, 0, 0.011), (0.026, 0.026, 0.008), 'Halus', '#c8406a', 8, 4)


@R('Prop/Lost_Patung')
def _(b):
    patung(b, P, batu='#cbbfe6', pecah=True)
    with b.bagian('Kepala', (0, 0, 3.02), 'z', 10):
        b.bola((0, -0.01, 0), (0.14, 0.155, 0.18), 'Batu', '#cbbfe6', 14, 9)
        b.cincin((0, 0, 0.0), 0.3, 0.02, 'Pijar', UN, (14, 0, 0), 24, 5)


@R('Prop/Lost_Lampu')
def _(b):
    """Lentera kristal di tiang melengkung."""
    b.tabung([(0, 0, -0.1), (-0.12, 0, 1.0), (0.05, 0, 2.2), (0.32, 0, 2.75), (0.55, 0, 2.6)], [0.11, 0.075, 0.06, 0.045, 0.03], 'Logam', P['besi'], 9, 17)
    b.bubut((0, 0, 0), [(0.24, -0.1), (0.24, 0.08), (0.12, 0.22)], 'Logam', P['besi'], 10)
    b.balok((0.55, 0, 2.6), (0.55, 0, 2.42), 0.02, 'Logam', P['besi'], bevel=0)
    b.kristal((0.55, 0, 1.92), 0.14, 0.5, (0, 0, 0), '#d6a8ff')
    b.kristal((0.55, 0, 2.02), 0.14, 0.24, (180, 0, 0), '#d6a8ff')
    b.cincin((0.55, 0, 2.08), 0.2, 0.018, 'Logam', P['logam'], n=18, m=5)
    b.lampu(0.55, -0.1, 2.1)


@R('Prop/Lost_Bangku')
def _(b):
    for s in (-1, 1):
        b.lempeng([(-0.24, 0), (0.24, 0), (0.17, 0.4), (-0.17, 0.4)], 0.2, 'Batu', P['batu'], (s * 0.65 - 0.1, 0, 0), (0, 0, 90), bevel=0.03)
    b.kotak((0, 0, 0.45), (1.9, 0.58, 0.12), 'Batu', campur(P['batu'], '#ffffff', 0.1), bevel=0.035)
    b.lempeng([(-0.85, 0), (0.45, 0), (0.62, 0.22), (0.3, 0.42), (-0.2, 0.34), (-0.6, 0.46), (-0.85, 0.3)], 0.12, 'Batu', P['batu'], (0, 0.2, 0.5), bevel=0.03)
    b.kristal((0.8, 0.2, 0.45), 0.08, 0.36, (0, 16, 0), UN)


@R('Prop/Lost_Batu')
def _(b):
    batu_tumpuk(b, P, 1.05, benih=95)
    b.kristal((0.75, -0.45, 0.1), 0.12, 0.6, (14, 24, 0), UN)
    b.kristal((0.55, -0.6, 0.05), 0.09, 0.42, (30, 4, 0), MU)


@R('Prop/Lost_Jembatan')
def _(b):
    """Papan batu melayang untuk menyeberang."""
    for i, (x, y, r) in enumerate(((0, -0.8, 3), (0.05, 0, -4), (-0.04, 0.8, 5))):
        b.kotak((x, y, 0.0), (1.9, 0.74, 0.16), 'Batu', P['batu'], (0, 0, r), 0.05, ragam=0.1)
        b.batu((x, y, -0.2), (1.3, 0.5, 0.45), P['batu2'], benih=100 + i)
        b.kristal((x, y, -0.3), 0.08, 0.3, (180, 0, 0), UN)


# Pulau melayang untuk gambar judul, dipakai studio foto di Editor (tidak ikut ke dalam permainan).
for _nama, _palet in PALET.items():
    def _(b, p=_palet, i=len(_nama)):
        pulau(b, 9.0, 8.0, 0, 0, 0, i, p)
        pulau(b, 1.7, 2.0, -11.0, -1.5, -2.6, i + 3, p)
        pulau(b, 1.1, 1.4, 10.6, -2.0, -1.4, i + 5, p)
        for k in range(16):
            a = k * 2 * math.pi / 16
            semak(b, math.cos(a) * 7.9, math.sin(a) * 7.9, 0, 0.55 + 0.25 * (k % 3), p, 26)
    R('Studio/Pulau_' + _nama)(_)


@R('Studio/Tebing')
def _(b):
    p = PALET['kini']
    pulau(b, 3.0, 3.2, 0, 0, 0, 4, p)
    pulau(b, 0.9, 1.1, -3.7, 0.5, -1.0, 6, p)
    for x, y, r in ((1.9, 1.2, 0.34), (2.3, 0.3, 0.26), (-1.5, 1.7, 0.3), (-2.1, -0.4, 0.22)):
        semak(b, x, y, 0, r, p, 26)
    batu_tumpuk(b, p, 0.5)
