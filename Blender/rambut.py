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


GAYA = {'jabrik': jabrik}
