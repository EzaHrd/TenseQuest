"""Gaya rambut. Tiap fungsi menerima objek Tokoh dan menambah gumpal rambut beserta tulang fisikanya."""
import math
import numpy as np
from rakit import *


def _acak(t, a):
    return t.rng.uniform(-a, a)


def rantai_kepala(t, nama, jalur):
    P, _ = t.permukaan_rambut(np.radians([j[0] for j in jalur]), np.array([j[1] for j in jalur]), np.array([j[2] for j in jalur]))
    return t.rantai(nama, P, 'Head')


def poni(t, n=7, lebar=0.052, ujung=0.56, sebar=50, belah=0.0, off=0.026, ayun=6, fisika=True, akar=0.93, tebal=0.013):
    """Poni depan. belah != 0 menyibak poni ke dua sisi mulai az tersebut."""
    r = [rantai_kepala(t, 'Poni', [(0, 0.80, off), (0, ujung, off)])] if fisika else None
    b = t.bobot_rantai(r, lambda p: {'Head': 1.0}, 0.05) if fisika else 'Head'
    for i, az in enumerate(np.linspace(-sebar, sebar, n)):
        d = np.sign(az - belah) if belah is not None else 0
        u = ujung + _acak(t, 0.025) + (0.05 if i % 2 else 0) - 0.10 * (abs(az) / sebar) ** 2
        s = ayun * d
        t.helai([(az * 0.30 + (belah or 0) * 0.5, akar + 0.04, 0.010), (az * 0.62, 0.86, off * 1.05), (az * 0.92, 0.73, off * 1.05), (az * 1.02 + s, u, off * 0.62)], lebar * (1 + _acak(t, 0.12)), tebal, bobot=b, n=13, bentuk=(0.5, 0.9, 1.0, 0.62, 0.0))


def samping(t, az=70, ujung=0.10, lebar=0.040, off=0.016, nama='Samping', n=2, akar=0.86, kibas=0.012):
    for s in (-1, 1):
        r = [rantai_kepala(t, f'{nama}{"L" if s > 0 else "R"}', [(az * s, 0.55, off), (az * s, max(ujung, 0) * 0.5 + 0.275, off), (az * s * 0.98, ujung, off + kibas)])]
        b = t.bobot_rantai(r, lambda p: {'Head': 1.0}, 0.05)
        for i in range(n):
            a = az * s + (i - (n - 1) / 2) * 13 * s
            t.helai([(a * 0.55, akar + 0.08, 0.012), (a * 0.88, akar - 0.10, off * 1.4), (a, 0.52, off * 1.1), (a * 0.99, ujung + 0.12 + 0.05 * i, off), (a * 0.95, ujung + 0.06 * i, off + kibas)], lebar, 0.009, bobot=b, n=15, bentuk=(0.6, 1.0, 1.0, 0.60, 0.0))


def belakang(t, ujung=0.10, lapis=2, n=11, lebar=0.066, dari=70, kibas=0.030, fisika=3, off=0.020, acak=0.03, segmen=2, menyempit=1.0, bergelombang=0.0, tebal=0.015):
    """Rambut belakang dari ubun-ubun ke bawah. ujung boleh negatif untuk rambut panjang (satuan tinggi kepala)."""
    rs = []
    for i in range(fisika):
        az = 180 if fisika == 1 else dari + 25 + (360 - 2 * dari - 50) * i / (fisika - 1)
        zs = np.linspace(0.34 if ujung > -0.2 else 0.22, ujung, segmen + 1)
        q = np.linspace(0, 1, segmen + 1)
        rs.append(rantai_kepala(t, f'Rambut{i}', [(180 + (az - 180) * (1 - (1 - menyempit) * k), z, off + kibas * k) for z, k in zip(zs, q)]))
    b = t.bobot_rantai(rs, lambda p: {'Head': 1.0}, 0.05) if rs else 'Head'
    for l in range(lapis):
        m = n - l
        for i in range(m):
            az = dari + (360 - 2 * dari) * (i + 0.5 * (l % 2)) / (m - 1 + (l % 2) * 0.0 + 1e-6) if m > 1 else 180
            az = min(az, 360 - dari)
            pd = 1 - 0.0 * l
            u = ujung + l * (0.16 if ujung > -0.2 else 0.30) + _acak(t, acak) + (0.10 * (abs(az - 180) / 110) ** 2 if ujung > -0.2 else 0.0)
            o = off + l * 0.007
            sm = lambda k: 180 + (az - 180) * (1 - (1 - menyempit) * k)
            g = bergelombang
            J = [(180 + (az - 180) * 0.55, 0.985, 0.012), (az, 0.86, o * 0.95), (az, 0.62, o * 1.10), (sm(0.3), 0.36 if ujung > -0.2 else 0.25, o)]
            if ujung < -0.2:
                for k in np.linspace(0.3, 0.9, 4 if g else 3):
                    J.append((sm(k), 0.25 + (u - 0.25) * k, o + kibas * k * 0.8 + g * math.sin(k * 11 + i)))
            J.append((sm(1), u, o + kibas))
            t.helai(J, lebar * (1 + _acak(t, 0.10)), tebal, bobot=b, n=16 if ujung > -0.2 else 26, bentuk=(0.55, 1.0, 1.0, 0.70, 0.0) if ujung < -0.2 else (0.6, 1.0, 0.95, 0.55, 0.0))


def tancap(t, daftar, lebar=0.082, tebal=0.010):
    """Gumpal runcing yang mencuat: (az, zn ujung, off ujung)."""
    for az, z, o in daftar:
        t.helai([(az * 0.55 if abs(az) < 120 else az, 0.985, 0.010), (az * 0.86 if abs(az) < 120 else az, min(z + 0.24, 0.95), 0.030), (az, z + 0.09, 0.036 + (o - 0.036) * 0.35), (az * 1.02, z, o)],
                lebar * (1 + _acak(t, 0.12)), tebal, n=14, bentuk=(0.5, 0.95, 1.0, 0.62, 0.0))


def jabrik(t):
    """Pendek berantakan: tokoh utama."""
    t.tudung_rambut(t.d['rambut']['warna'])
    belakang(t, ujung=-0.02, lapis=2, n=8, lebar=0.096, dari=84, kibas=0.012, off=0.018, acak=0.05, tebal=0.010)
    tancap(t, [(180, .20, .078), (150, .26, .076), (-148, .24, .076), (118, .34, .066), (-116, .32, .068)], 0.092)
    tancap(t, [(164, .50, .088), (-162, .48, .086), (134, .58, .078), (-132, .56, .080), (104, .56, .060), (-102, .54, .062)], 0.090)
    tancap(t, [(180, .76, .078), (112, .76, .064), (-112, .78, .062)], 0.080)
    samping(t, 72, 0.16, 0.046, 0.014, kibas=0.003)
    poni(t, 6, 0.088, 0.535, 52, belah=-16, off=0.027, ayun=9, tebal=0.011)
    tancap(t, [(44, .74, .050), (-56, .72, .048)], 0.066, 0.010)
    for s in (0.6, -1):
        t.helai([(150 * s, 0.985, 0.006), (60 * s, 0.995, 0.030), (40 * s, 0.93, 0.058)], 0.026, 0.006, n=10, bentuk=(0.8, 1, 0.7, 0.0))


def arah_ke(t, P):
    """(az derajat, zn) di kepala yang searah titik P dari pusat kepala."""
    c = np.array([0, 0.004, t.z_dagu + 0.52 * t.H])
    d = np.asarray(P, float) - c
    az = math.atan2(d[0], -d[1])
    zn = np.linspace(0.02, 0.998, 160)
    Q, _ = t.kepala(np.full(160, az), zn)
    e = Q - c
    s = np.arctan2(e[:, 2], np.hypot(e[:, 0], e[:, 1]))
    return math.degrees(az), float(np.interp(math.atan2(d[2], math.hypot(d[0], d[1])), s, zn))


def tarik(t, ke, sumber, lebar=0.055, off=0.012, tebal=0.009, lengkung=0.25):
    """Rambut disisir dari garis rambut (az, zn) menuju satu titik ikat."""
    c = np.array([0, 0.004, t.z_dagu + 0.52 * t.H])
    B = t.kepala(math.radians(ke[0]), ke[1])[0]
    for az, zn in sumber:
        A = t.kepala(math.radians(az), zn)[0]
        a, b = satuan(A - c), satuan(B - c)
        w = math.acos(float(np.clip(a @ b, -1, 1)))
        P = []
        for k in np.linspace(0, 1, 9):
            d = (a * math.sin((1 - k) * w) + b * math.sin(k * w)) / max(math.sin(w), 1e-3)
            d = satuan(d + [0, 0, lengkung * math.sin(k * math.pi) * (1 if abs(az) < 100 else 0)])
            q, z = arah_ke(t, c + d)
            o = off * (0.35 + 0.65 * math.sin(min(1, k * 1.6) * math.pi / 2)) + _acak(t, 0.001)
            P.append(t.kepala(math.radians(q), z, o)[0])
        t.helai(P, lebar * (1 + _acak(t, 0.08)), tebal, n=15, bentuk=(0.45, 1.0, 0.9, 0.42), ruang='dunia')


def garis_rambut(n=22, batas=((0, 0.80), (40, 0.75), (75, 0.54), (110, 0.32), (180, 0.16))):
    B = np.array(batas)
    return [(a, float(np.interp(abs(a), B[:, 0], B[:, 1]))) for a in np.linspace(-172, 180, n)]


def konde(t, P, r, lilit=3):
    """Sanggul dari helai melingkar."""
    P = np.asarray(P, float)
    n = satuan(P - [0, 0.004, t.z_dagu + 0.52 * t.H])
    c = hexa(t.d['rambut']['warna'])
    t.bola(P, r * 0.86, c * [.8, .78, .8, 1], RAMBUT, 'Head', 14, 10)
    a = satuan(np.cross(n, (1, 0.2, 0.1)))
    b = np.cross(n, a)
    for k in range(lilit * 3):
        s = 2 * math.pi * k / (lilit * 3)
        J = []
        for u in np.linspace(0, 1, 8):
            f = s + u * 2.5
            q = 0.25 + 0.95 * math.sin(u * math.pi)
            J.append(P + (a * math.cos(f) + b * math.sin(f)) * r * q * 0.92 + n * r * (0.78 - 1.25 * u))
        t.helai(J, r * 0.72, r * 0.26, n=14, bentuk=(0.5, 1.0, 1.0, 0.4), ruang='dunia')


def ekor(t, nama, titik, r, bobot_induk='Head', n=5, segmen=None, warna=None, gelombang=0.0):
    """Seikat rambut menggantung pada rantai fisika."""
    T = catmull(titik, (segmen or 3) + 1)
    k = t.rantai(nama, T, bobot_induk)
    b = t.bobot_rantai([k], lambda p: {bobot_induk: 1.0}, 0.03)
    J = catmull(titik, 9)
    d = satuan(J[-1] - J[0])
    a = satuan(np.cross(d, (0.2, 1, 0.1)))
    e = np.cross(d, a)
    for i in range(n):
        f = 2 * math.pi * i / n
        q = np.sin(np.linspace(0.12, 1, 9) * math.pi) ** 0.8 * r
        L = J + a[None] * (np.cos(f + np.linspace(0, 1.2, 9)) * q)[:, None] + e[None] * (np.sin(f + np.linspace(0, 1.2, 9)) * q)[:, None]
        L += a[None] * (gelombang * np.sin(np.linspace(0, 9, 9) + f))[:, None]
        t.helai(L, r * 1.35, r * 0.50, warna, b, 16, (0.5, 1.0, 0.9, 0.0), 'dunia', normal=None)
    return b


# -- gaya tiap tokoh -------------------------------------------------------------------
def _sanggul(t, pusat, r, poni_=True, ke=None, helai_samping=True):
    t.tudung_rambut(t.d['rambut']['warna'])
    P, N = t.kepala(math.radians(180), pusat[0], pusat[1])
    ke = ke or (180, pusat[0])
    tarik(t, ke, garis_rambut(24))
    konde(t, P, r)
    if poni_:
        poni(t, 5, 0.070, 0.60, 46, belah=-14, off=0.022, ayun=13, tebal=0.010, akar=0.90)
    if helai_samping:
        samping(t, 74, 0.05, 0.026, 0.014, n=2, kibas=0.006)


def sanggul(t):
    _sanggul(t, (0.70, 0.052), 0.072)


def sanggul_atas(t):
    _sanggul(t, (0.86, 0.050), 0.066)


def sanggul_topi(t):
    """Sanggul rendah, rambut atas rata supaya muat di bawah topi."""
    t.tudung_rambut(t.d['rambut']['warna'])
    tarik(t, (180, 0.30), garis_rambut(22), lengkung=0.0, off=0.010)
    konde(t, t.kepala(math.pi, 0.30, 0.040)[0], 0.056)
    poni(t, 5, 0.060, 0.60, 46, belah=10, off=0.018, ayun=14, tebal=0.008, akar=0.84)
    samping(t, 76, 0.08, 0.026, 0.012, n=2, kibas=0.004)


def cepak(t):
    t.tudung_rambut(t.d['rambut']['warna'], ((0, 0.82), (40, 0.80), (70, 0.60), (100, 0.40), (180, 0.22)), 0.012)
    for l, (zn, o) in enumerate(((0.80, 0.030), (0.90, 0.036), (0.97, 0.038))):
        for az in np.linspace(-62, 62, 7 - l):
            a = az + _acak(t, 5)
            t.helai([(a * 0.9, zn - 0.02, 0.006), (a * 0.82, min(zn + 0.03, .99), o * 0.7), (a * 0.7, min(zn + 0.05, .995), o + 0.016), (a * 0.55 + 6, min(zn + 0.06, .998), o + 0.030)], 0.056, 0.012, n=11, bentuk=(0.7, 1.0, 0.8, 0.0))
    belakang(t, ujung=0.20, lapis=2, n=9, lebar=0.070, dari=92, kibas=0.004, off=0.012, fisika=0, tebal=0.009)
    for s in (-1, 1):
        t.helai([(66 * s, 0.74, 0.008), (76 * s, 0.58, 0.012), (82 * s, 0.40, 0.006)], 0.050, 0.008, n=9, bentuk=(0.6, 1, .8, 0.2))


def acak(t):
    """Ikal pendek berantakan."""
    t.tudung_rambut(t.d['rambut']['warna'], off=0.012)
    belakang(t, ujung=0.10, lapis=2, n=9, lebar=0.074, dari=86, kibas=0.014, off=0.018, acak=0.05, fisika=2)
    for az, z, o in [(a + _acak(t, 8), z + _acak(t, .04), 0.034 + _acak(t, .008)) for z, m in ((.62, 8), (.80, 7), (.93, 5)) for a in np.linspace(70, 290, m)]:
        t.helai([(az, z + 0.06 if z < .9 else .985, 0.012), (az + 9, z, o), (az + 2, z - 0.09, o * 1.05), (az - 10, z - 0.13, o * 0.6)], 0.056, 0.014, n=12, bentuk=(0.5, 1.0, 0.8, 0.0))
    poni(t, 7, 0.062, 0.58, 56, belah=22, off=0.030, ayun=16, tebal=0.014)
    samping(t, 74, 0.22, 0.040, 0.016, kibas=0.006)


def keriting(t):
    t.tudung_rambut(t.d['rambut']['warna'], ((0, 0.80), (40, 0.76), (75, 0.58), (110, 0.36), (180, 0.22)), 0.022)
    c, w = hexa(t.d['rambut']['warna']), hexa(t.d['rambut']['terang'])
    for i in range(150):
        z = 1 - (i + 0.5) / 150 * 0.80
        a = (i * 137.5) % 360 - 180
        if z < np.interp(abs(a), [0, 40, 75, 110, 180], [.82, .78, .60, .38, .24]):
            continue
        q = t.kepala(math.radians(a), min(z, .99), 0.026)[0]
        t.bola(q, 0.021 + t.rng.uniform(0, 0.007), campur(c, w, t.rng.uniform(0, 0.7)), RAMBUT, 'Head', 8, 6)


def uban(t):
    """Rambut putih bergelombang disisir ke belakang."""
    t.tudung_rambut(t.d['rambut']['warna'], ((0, 0.86), (30, 0.88), (55, 0.72), (80, 0.54), (110, 0.30), (180, 0.14)), 0.010)
    for s in (-1, 1):
        for i, (a, z) in enumerate(((6, .87), (22, .89), (38, .84), (52, .74), (64, .64))):
            t.helai([(a * s, z, 0.004), (a * 1.15 * s, min(z + .08, .99), 0.036), (a * 1.7 * s + 20 * s, min(z + .07, .985), 0.040), (a * 1.7 * s + 62 * s, z - .10, 0.030), (a * 1.5 * s + 84 * s, z - .32, 0.036)], 0.062, 0.016, n=16, bentuk=(0.5, 1.0, 1.0, 0.7, 0.0))
    belakang(t, ujung=0.02, lapis=2, n=10, lebar=0.070, dari=84, kibas=0.024, off=0.022, acak=0.03, fisika=3, bergelombang=0.01)
    for s in (-1, 1):
        for i in range(3):
            t.helai([((80 + 9 * i) * s, 0.66, 0.014), ((84 + 10 * i) * s, 0.50, 0.036), ((82 + 10 * i) * s, 0.34, 0.034), ((92 + 10 * i) * s, 0.20 - .02 * i, 0.050)], 0.046, 0.015, n=13, bentuk=(0.5, 1.0, 0.9, 0.0))


def klimis(t):
    t.tudung_rambut(t.d['rambut']['warna'], ((0, 0.85), (30, 0.86), (55, 0.72), (80, 0.52), (110, 0.32), (180, 0.18)), 0.008)
    for i, a in enumerate(np.linspace(-58, 58, 10)):
        z = float(np.interp(abs(a), [0, 30, 55, 80], [.86, .87, .74, .56]))
        k = 1 if a > -22 else -1
        t.helai([(a, z, 0.004), (a + 8 * k, min(z + .07, .985), 0.026), (a * 1.3 + 40 * k, min(z + .05, .97), 0.024), (a * 1.2 + 86 * k, z - .16, 0.016), (a * 1.1 + 104 * k, z - .36, 0.012)], 0.060, 0.010, n=16, bentuk=(0.5, 1.0, 1.0, 0.8, 0.2))
    belakang(t, ujung=0.16, lapis=2, n=9, lebar=0.070, dari=86, kibas=0.002, off=0.012, fisika=0, tebal=0.009)


def botak(t):
    """Hanya rambut di sisi dan belakang."""
    for l in range(2):
        for a in np.linspace(84, 276, 15 - l):
            z = 0.56 - 0.10 * l
            t.helai([(a, z, 0.002), (a + 3, z - .08, 0.022), (a, z - .20, 0.022), (a + _acak(t, 7), z - .34 + _acak(t, .02), 0.018)], 0.048, 0.013, n=11, bentuk=(0.6, 1.0, 0.9, 0.0))


def tudung(t):
    t.tudung_rambut(t.d['rambut']['warna'], off=0.004)
    poni(t, 6, 0.066, 0.55, 48, belah=-12, off=0.016, ayun=10, tebal=0.009, akar=0.86)
    samping(t, 66, -0.02, 0.034, 0.010, n=2, kibas=0.012, akar=0.80)


def tudung_tua(t):
    t.tudung_rambut(t.d['rambut']['warna'], off=0.004)
    for s in (-1, 1):
        for i in range(4):
            a = (30 + 12 * i) * s
            t.helai([(a * 0.5, 0.93, 0.006), (a * 0.95, 0.80, 0.018), (a * 1.14, 0.60, 0.015), (a * 1.10, 0.36 - .05 * i, 0.012)], 0.040, 0.010, n=13, bentuk=(0.6, 1.0, 0.9, 0.0))


def topi(t):
    """Rambut pendek yang menyembul di bawah topi."""
    t.tudung_rambut(t.d['rambut']['warna'], off=0.006)
    belakang(t, ujung=0.12, lapis=2, n=9, lebar=0.066, dari=84, kibas=0.010, off=0.014, acak=0.04, fisika=0, tebal=0.010)
    poni(t, 6, 0.060, 0.60, 48, belah=10, off=0.018, ayun=14, tebal=0.010, akar=0.84, fisika=False)
    samping(t, 74, 0.24, 0.038, 0.012, kibas=0.002)


def bob(t):
    t.tudung_rambut(t.d['rambut']['warna'], off=0.008)
    belakang(t, ujung=-0.04, lapis=2, n=10, lebar=0.076, dari=74, kibas=0.012, off=0.018, acak=0.02, tebal=0.013)
    samping(t, 66, -0.02, 0.042, 0.018, n=3, kibas=0.004)
    poni(t, 6, 0.066, 0.56, 50, belah=-20, off=0.020, ayun=12, tebal=0.010, akar=0.88)


def jabrik_goggle(t):
    jabrik(t)


def panjang_sedang(t):
    t.tudung_rambut(t.d['rambut']['warna'])
    belakang(t, ujung=-0.12, lapis=2, n=10, lebar=0.080, dari=80, kibas=0.030, off=0.020, acak=0.06, tebal=0.011)
    tancap(t, [(180, .40, .070), (140, .46, .072), (-142, .44, .070), (104, .50, .056), (-104, .52, .058), (180, .72, .064), (110, .74, .054), (-114, .74, .054)], 0.086)
    samping(t, 70, 0.02, 0.044, 0.015, kibas=0.008)
    poni(t, 6, 0.082, 0.48, 50, belah=12, off=0.027, ayun=11, tebal=0.011)


def _panjang(t, ujung, gelombang, n=12, segmen=4):
    t.tudung_rambut(t.d['rambut']['warna'])
    belakang(t, ujung=ujung, lapis=2, n=n, lebar=0.078, dari=74, kibas=0.075, off=0.022, acak=0.10, fisika=5, segmen=segmen, bergelombang=gelombang, tebal=0.015, menyempit=0.86)


def terurai(t):
    _panjang(t, -1.75, 0.016)
    samping(t, 66, -0.70, 0.036, 0.018, n=2, kibas=0.020)
    poni(t, 6, 0.074, 0.55, 52, belah=-18, off=0.026, ayun=13, tebal=0.011)


def ratu(t):
    _panjang(t, -2.05, 0.022, 13, 5)
    samping(t, 64, -0.95, 0.042, 0.020, n=3, kibas=0.030)
    poni(t, 7, 0.066, 0.60, 52, belah=0.01, off=0.024, ayun=15, tebal=0.010)


def ekor_dua(t):
    t.tudung_rambut(t.d['rambut']['warna'])
    G = garis_rambut(26)
    for s in (-1, 1):
        ke = (104 * s, 0.70)
        tarik(t, ke, [g for g in G if g[0] * s > 0] + [(0.5 * s, 0.86), (0.5 * s, 0.95), (179 * s, 0.97), (179 * s, 0.88), (179 * s, 0.76), (179 * s, 0.62), (179 * s, 0.48), (179 * s, 0.34)], lengkung=0.05)
        P, N = t.kepala(math.radians(ke[0]), ke[1], 0.030)
        Q = [P, P + [0.055 * s, 0.006, 0.010], P + [0.085 * s, 0.014, -0.050], P + [0.088 * s, 0.018, -0.110], P + [0.070 * s, 0.016, -0.165]]
        ekor(t, 'Ekor' + 'RL'[s > 0], Q, 0.036, n=7, gelombang=0.003)
        import alat
        alat.pita_ikat(t, P + N * 0.010 + [0, -0.006, 0.014], '#f4b91f', 1.05, 'Head', (0, 1, 0))
    poni(t, 7, 0.064, 0.54, 52, belah=None, off=0.024, ayun=6, tebal=0.011)
    samping(t, 70, 0.14, 0.030, 0.014, n=1, kibas=0.004)


def kepang(t):
    """Kepang samping panjang di bahu kiri."""
    t.tudung_rambut(t.d['rambut']['warna'])
    belakang(t, ujung=0.12, lapis=2, n=11, lebar=0.070, dari=78, kibas=0.006, off=0.018, acak=0.02, fisika=0, tebal=0.011)
    P = t.kepala(math.radians(150), 0.20, 0.022)[0]
    J = catmull([P, t.kepala(math.radians(112), 0.12, 0.036)[0] - [0, 0, 0.010], [0.092, -0.050, t.zt(1.120)], [0.088, -0.112, t.zt(1.030)], [0.080, -0.118, t.zt(0.880)]], 15)
    r = t.rantai('Kepang', J[[0, 4, 7, 10, 14]], 'Head')
    b = t.bobot_rantai([r], lambda p: {'Head': 1.0}, 0.03)
    for i in range(13):
        s = 1 if i % 2 else -1
        k = 1 - 0.42 * (i / 12) ** 1.5
        d = satuan(J[i + 1] - J[i])
        w = campur(hexa(t.d['rambut']['warna']), hexa(t.d['rambut']['terang']), 0.25 + 0.25 * (i % 2))
        t.bola(J[i] + np.array([0.011 * s * k, 0, 0]), np.array([0.021, 0.018, 0.024]) * k, w, RAMBUT, b, 10, 7, rot(0, 30 * s, 0))
    t.bola(J[13], (0.013, 0.013, 0.010), hexa('#e0b04a'), LOGAM, b, 10, 6)
    t.helai([J[13], J[14], J[14] + [0, 0, -0.040]], 0.030, 0.012, bobot=b, n=8, bentuk=(0.7, 1.0, 0.0), ruang='dunia')
    poni(t, 6, 0.070, 0.54, 50, belah=-16, off=0.024, ayun=12, tebal=0.011)
    samping(t, 70, -0.06, 0.030, 0.014, n=2, kibas=0.008)


GAYA = {f.__name__: f for f in (jabrik, sanggul, sanggul_atas, sanggul_topi, cepak, acak, keriting, uban, klimis, botak, tudung, tudung_tua, topi, bob, jabrik_goggle, panjang_sedang, terurai, ratu, ekor_dua, kepang)}
