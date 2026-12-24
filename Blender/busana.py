"""Pakaian dan perlengkapan tiap tokoh."""
import math
import numpy as np
from rakit import *


def pemain(t):
    biru, emas = '#2f57b8', '#e6b650'
    t.lengan(hexa(biru, 1), 'tangan', 0.0085, manset=(0.052, hexa(emas), 0.004), longgar=0.004)
    t.kaki('#3b3a4a', 0.20, 0.005, sepatu=dict(warna='#7b4a2b', sol='#33211a', tinggi=0.300, lipatan='#9a6338', tali='#5b3420'))
    t.baju('#fbf4e6', 0.004, 0.79)
    t.rompi('#6b4a35', 15, 0.0085, tepi='#a67a4a', kancing='#e6b650')
    t.kerah_kemeja('#fffaf0')
    t.dasi('#b8343a', 0.075)
    t.sabuk(0.806, '#5a3520', 0.026, 0.0125, '#e6b650')
    t.mantel(biru, emas, 0.285, (34, 27, 22, 25, 34), 0.085, True, 0.0145, 1.0, 8, '#8f2f36', 0.0085)
    t.kerah(hexa_str(biru), 0.046, 30, 0.012, 0.016, emas)
    for s in (-1, 1):   # kerah lipat dan kancing mantel
        P = []
        for k, z in zip(np.linspace(0, 1, 7), np.linspace(1.150, 0.985, 7)):
            r = t.torso(np.array([t.zt(z)]))[0]
            az = math.radians((24 + 16 * math.sin(k * math.pi)) * s)
            P.append(((r[0] + 0.019) * math.sin(az), r[2] - (r[1] + 0.019) * math.cos(az), t.zt(z)))
        t.tabung(P, [(0.010, 0.003), (0.022, 0.004), (0.026, 0.004), (0.022, 0.004), (0.014, 0.004), (0.008, 0.003), (0.002, 0.002)], hexa('#3f6ad0', 1), KAIN, t.bobot_badan, 8, (0, -1, 0), 14)
        for z in (0.955, 0.905, 0.855):
            t.kancing(z, 40 * s, 0.017, emas, 0.0072)
    # Jam saku berantai di pinggang.
    q = t.torso(np.array([t.zt(0.80)]))[0]
    a = math.radians(38)
    j = np.array([(q[0] + 0.024) * math.sin(a), q[2] - (q[1] + 0.024) * math.cos(a), t.zt(0.752)])
    r = t.rantai('Jam', [j + [0, 0, 0.046], j + [0, 0, 0.012], j - [0, 0, 0.024]], 'Hips')
    b = t.bobot_rantai([r], None, 0.01)
    t.tabung([j + [-0.050, -0.004, 0.056], j + [-0.030, -0.010, 0.026], j + [-0.006, -0.004, 0.032], j + [0, 0, 0.020]], 0.0028, hexa(emas), LOGAM, b, 6, sampel=12)
    t.bola(j, (0.023, 0.0085, 0.023), hexa(emas), LOGAM, b, 16, 8, rot(0, 0, 38))
    n = np.array([math.sin(a), -math.cos(a), 0])
    t.bola(j + n * 0.0052, (0.0175, 0.0048, 0.0175), hexa('#fff8e6'), KAIN, b, 14, 6, rot(0, 0, 38))


def hexa_str(h):
    return h


BUSANA = {'Pemain': pemain}
