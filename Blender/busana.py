"""Pakaian dan perlengkapan tiap tokoh."""
import math
import numpy as np
from rakit import *
from alat import *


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


def _kemeja_kerja(t, warna='#f3e6cc', sampai='tiga', longgar=0.010):
    t.lengan(hexa(warna), sampai, 0.0095, manset=(0.030, hexa(warna) * [.93, .92, .90, 1], 0.005), longgar=longgar)
    t.baju(warna, 0.0055, 0.79)
    t.kerah_kemeja(warna)


def oliver(t):
    biru = '#27427a'
    t.lengan(hexa(biru, 1), 'tangan', 0.010, manset=(0.060, hexa('#1c3262'), 0.006), longgar=0.008)
    for s in (-1, 1):
        gelang(t, ((t.x_tangan - 0.060) * s, 0, t.z_bahu), 0.043, 0.003, EMAS, LOGAM, t.bobot_lengan, (1, 0, 0), 16, 6)
    t.kaki('#33323e', 0.085, 0.006, longgar=0.006, sepatu=dict(warna='#5a3322', sol='#2a1a14'))
    t.baju('#f7f1e4', 0.004, 0.79)
    t.rompi('#c98f34', 14, 0.0085, tepi='#8a5a1e', kancing='#f4d68a')
    t.kerah_kemeja('#fffaf0')
    t.dasi('#2f57a8', 0.085)
    t.mantel(biru, EMAS, 0.20, (36, 27, 22, 25, 32), 0.120, True, 0.0155, 1.0, 8, '#8a6a34', 0.011, 0.055)
    t.kerah(biru, 0.040, 32, 0.013, 0.020, EMAS)
    for s in (-1, 1):       # kerah lebar dan roda jam bersulam
        P = [permukaan(t, (25 + 18 * math.sin(k * math.pi)) * s, 1.150 - 0.175 * k, 0.020)[0] for k in np.linspace(0, 1, 7)]
        t.tabung(P, [(0.010, 0.003), (0.024, 0.004), (0.029, 0.004), (0.024, 0.004), (0.014, 0.004), (0.002, 0.002)], hexa('#1c3262'), KAIN, t.bobot_badan, 8, (0, -1, 0), 14)
        for z in (0.93, 0.87):
            t.kancing(z, 42 * s, 0.0185, EMAS, 0.0075)
    kacamata(t, '#c0913a', 0.112)
    janggut(t, '#e8e6e8', '#ffffff', 0.082, 1.15, True, 9, 76)
    b, p, u = tongkat(t, '#6b4128', bawah=0.84, atas=0.045, r=0.009)
    t.bola(p + Z * 0.058, (0.017, 0.017, 0.015), hexa(EMAS), LOGAM, b, 12, 8)
    gelang(t, p + Z * 0.030, 0.011, 0.003, EMAS, LOGAM, b, n=12, m=6)


def selin(t):
    merah = '#8c2a2e'
    t.lengan(hexa('#f4e9d6'), 'tangan', 0.011, manset=(0.030, hexa('#e8dabf'), 0.005), longgar=0.012)
    t.kaki('#4a2024', 0.16, 0.004, sepatu=dict(warna='#5a2a24', sol='#2a1614', tinggi=0.16))
    t.baju('#f6ecda', 0.0055, 0.79)
    t.kerah('#fff6e6', 0.030, 6, 0.006, 0.004, '#e2cda2')
    for i, z in enumerate((1.120, 1.085, 1.050, 1.015)):       # renda dada
        p, n = permukaan(t, 0, z, 0.013)
        t.bola(p, (0.034 - 0.004 * i, 0.007, 0.018), hexa('#fffaf0') * ([1, 1, 1, 1] if i % 2 else [.95, .93, .90, 1]), KAIN, t.bobot_badan, 12, 6)
    p, n = permukaan(t, 0, 1.150, 0.016)
    t.bola(p + [0, -0.004, 0], (0.016, 0.007, 0.018), hexa(EMAS), LOGAM, t.bobot_badan, 12, 7)
    t.bola(p + [0, -0.009, 0], (0.011, 0.006, 0.013), hexa('#e0402c'), NYALA, t.bobot_badan, 10, 6)
    t.selubung(t.baris_torso(np.linspace(0.925, 0.795, 5), 0.013), -180, 180, hexa('#6e1f26'), KAIN, t.bobot_badan, 28, 6, 0.005, hexa(EMAS), 0.006, 't', penuh=True)
    t.rok(merah, 0.085, 0.150, '#c9893a', 0.055, 13, 0.82, 0.014, n_rantai=10, lebar_tepi=0.026, bentuk=0.75, dalam='#5a1a20')
    # Selendang rajut di bahu.
    selongsong(t, '#b8402c', -0.045, 0.135, 0.022, '#e8a04a')
    q = t.baris_torso([1.150, 1.110, 1.050, 0.985, 0.925], [0.020, 0.034, 0.044, 0.050, 0.056])
    q[:, 1] += [0.012, 0.030, 0.040, 0.036, 0.030]
    t.selubung(q, [34, 40, 48, 58, 72], [326, 320, 312, 302, 288], hexa('#b8402c'), KAIN, t.bobot_badan, 40, 16, 0.007, hexa('#e8a04a'), 0.010, 'blr', 0.03, 12)
    for i in range(23):
        az = 74 + 212 * i / 22
        a = math.radians(az)
        b = np.array([q[-1, 1] * math.sin(a), q[-1, 3] - q[-1, 2] * math.cos(a), q[-1, 0]])
        t.tabung([b, b - Z * 0.030], [0.005, 0.0035], hexa('#e8a04a'), KAIN, t.bobot_badan, 5)
    for s in (-1, 1):
        e = t.kepala(math.radians(92 * s), 0.30, 0.016)[0]
        t.bola(e, (0.006, 0.006, 0.010), hexa(EMAS), LOGAM, 'Head', 8, 6)


def doran(t):
    t.lengan(hexa('#4a4450'), 'tangan', 0.008, sarung='#3a3034')
    t.kaki('#3e3a46', 0.16, 0.006, sepatu=dict(warna='#8d95a4', sol='#3a3a44', tinggi=0.12, logam=True, besar=1.08))
    t.baju('#4a4450', 0.006, 0.66)
    pelat_dada(t, '#b4bccb', EMAS, 0.022)
    pelat_kaki(t, '#b4bccb')
    pelat_lengan(t, '#b4bccb')
    pundak(t, '#b4bccb', EMAS, 1.12, 3)
    lempeng_pinggul(t, '#a8b0c0', EMAS, 0.58, 6, 20)
    t.sabuk(0.815, '#5a3020', 0.030, 0.027)
    for s in (-1, 1):    # lambang di dada
        P = [permukaan(t, a * s, z, 0.034)[0] for a, z in ((0, 0.955), (9, 0.985), (15, 1.030), (10, 1.070), (4, 1.050))]
        t.tabung(P, 0.0042, hexa(EMAS), LOGAM, t.bobot_badan, 6, sampel=14)
    t.kerah('#8e97a8', 0.034, 8, 0.012, 0.012, EMAS, LOGAM)
    t.syal('#8c2430', 0, 0.030)
    t.jubah('#8c2430', EMAS, 0.13, 0.150, dalam='#5a141e', buka=80, lebar_tepi=0.010)
    # Kain depan
    p0 = t.baris_torso([0.80], 0.030)[0]
    u = np.linspace(0, 1, 6)
    B = np.stack([p0[0] - 0.36 * u, p0[1] + 0.02 * u, p0[2] + 0.03 * u, np.full(6, p0[3])], 1)
    r = t.rantai('Depan', [(0, q[3] - q[2], q[0]) for q in B[[0, 2, 5]]], 'Hips')
    t.selubung(B, -26, 26, hexa('#8c2430'), KAIN, t.bobot_rantai([r], t.bobot_badan, 0.04), 9, 10, 0.005, hexa(EMAS), 0.008, 'lrb')
    b, p, u = tongkat(t, '#6b4128', bawah=0.98, atas=0.66, r=0.0115)
    putaran(t, u, [(0.012, -0.040), (0.017, -0.030), (0.017, -0.010), (0.010, 0.0)], EMAS, LOGAM, b, 10)
    putaran(t, u + Z * 0.075, [(0.008, -0.080), (0.032, -0.036), (0.022, 0.010), (0.0, 0.090)], ['#8d95a4', '#c8d0dc', '#dfe6ee', '#ffffff'], LOGAM, b, 4, pipih=0.35)


def isolde(t):
    hitam = '#3b3438'
    t.lengan(hexa(hitam, 0), 'tangan', 0.010, manset=(0.052, hexa('#5a4a44'), 0.006), longgar=0.006, sarung='#5a3a2a')
    t.kaki('#33282a', 0.20, 0.005, sepatu=dict(warna='#6b4128', sol='#2a1a14', tinggi=0.26, tali='#8a5a38'))
    t.baju('#4a3b3a', 0.004, 0.79)
    t.mantel(hitam, '#8a6236', 0.27, (3, 3, 4, 14, 24), 0.120, False, 0.0145, 0.0, 9, '#241d20', 0.009, 0.05)
    t.sabuk(0.815, '#6b4128', 0.028, 0.019)
    for z in (1.02, 0.965, 0.91):
        for s in (-1, 1):
            t.kancing(z, 17 * s, 0.0165, '#c08a3c', 0.007)
    tudung(t, '#443a3e', '#8a6236', '#241d20', 0.050)
    t.syal('#b83a30', 0.0, 0.024)
    b, p = tegak(t, 'Right')
    t.tabung([p - Z * 0.20, p + Z * 0.13], [0.0095, 0.015], hexa('#6b4128'), KAIN, b, 9)
    putaran(t, p + Z * 0.135, [(0.016, -0.030), (0.025, -0.016), (0.030, 0.020), (0.022, 0.024), (0.0, 0.010)], '#5a4a44', LOGAM, b, 12)
    api(t, p + Z * 0.165, b, 1.10)
    lentera(t, 'Left', False, tangkai=0.03)


def corvin(t):
    coklat = '#5e3a26'
    t.lengan(hexa(coklat), 'tangan', 0.011, manset=(0.030, hexa('#43281a'), 0.004), longgar=0.012)
    t.kaki('#40312a', 0.10, 0.006, sepatu=dict(warna='#4a2f20', sol='#241710', tinggi=0.12))
    t.baju('#4a3a30', 0.005, 0.79)
    t.mantel(coklat, None, 0.12, (5, 5, 6, 16, 24), 0.130, False, 0.016, 0.0, 9, '#3a2418', lipat=0.05)
    t.sabuk(0.812, '#c8a874', 0.012, 0.022, None)
    for s in (0, 1):
        q, n = permukaan(t, 12 + 6 * s, 0.80, 0.032)
        r = t.rantai(f'Tali{s}', [q, q - Z * (0.09 + .02 * s) + n * 0.02, q - Z * (0.18 + .04 * s) + n * 0.03], 'Hips')
        t.tabung(r[1], [(0.006, 0.004)] * 2 + [(0.008, 0.004)], hexa('#c8a874'), KAIN, t.bobot_rantai([r], None, 0.02), 6, (0, -1, 0), 8)
    # Tudung turun di bahu dan punggung.
    q = t.baris_torso([1.168, 1.130, 1.080, 1.030], [0.020, 0.036, 0.040, 0.040])
    q[:, 1] += [0.0, 0.020, 0.034, 0.028]
    t.selubung(q, [22, 14, 9, 6], [338, 346, 351, 354], hexa('#6b442e'), KAIN, t.bobot_badan, 38, 12, 0.008, hexa('#43281a'), 0.007, 'b', 0.03, 8)
    t.bola((0, 0.098, t.zt(1.135)), (0.074, 0.040, 0.052), hexa('#6b442e'), KAIN, 'UpperChest', 16, 9)
    t.syal('#6b442e', 0, 0.026)
    tali_silang(t, '#7a4c2c', 1)
    tas(t, '#7a4c2c', -1)
    for i, (x, r, h) in enumerate(((-0.066, 20, 0.02), (-0.010, 6, 0.05), (0.052, -12, 0.0))):      # gulungan di punggung
        gulungan(t, (x, 0.128, t.zt(1.030) + h), (math.sin(math.radians(-r)), 0.05, 1), 0.30, 0.022, 'UpperChest', '#b8402c')
    t.kotak((0, 0.116, t.zt(0.965)), (0.17, 0.060, 0.115), hexa('#5a3520'), KAIN, 'UpperChest', 0.4)
    kacamata(t, '#4a3426', 0.115)
    b, p = tegak(t, 'Left')
    gulungan(t, p + [0, -0.01, 0.03], (0.25, -0.1, 1), 0.21, 0.020, b, '#b8402c')


def thessaly(t):
    _kemeja_kerja(t, '#f1e2c6')
    t.kaki('#565443', 0.20, 0.010, longgar=0.016, sepatu=dict(warna='#5a3826', sol='#2a1a14', tinggi=0.22, tali='#3a2418'))
    t.celemek('#74482c', 1.07, 0.36, 66, '#4e2e1c', tali='#4e2e1c')
    t.sabuk(0.812, '#4e2e1c', 0.028, 0.024)
    for s in (-1, 1):
        p, n = permukaan(t, 30 * s, 0.73, 0.056)
        t.kotak(p, (0.052, 0.012, 0.054), hexa('#5e3822'), KAIN, 'Hips', 0.4, rot(0, 0, 30 * s))
    a, b = cincin(t, 0.895, 0.034), cincin(t, 0.80, 0.036)
    t.selubung([a, b], -180, 180, hexa('#c23a30'), KAIN, 'Head', 34, 5, 0.007, penuh=True)
    pita_ikat(t, t.kepala(math.pi, 0.62, 0.044)[0], '#c23a30', 1.1)
    palu(t, 'Right')
    a0 = t.n
    t.tabung([(t.x_tangan - 0.045, 0, t.z_bahu), (t.x_tangan - 0.040, 0, t.z_bahu), (t.x_tangan + 0.006, 0, t.z_bahu)], [0.030, 0.034, 0.028], hexa('#6b4128'), KAIN, t.bobot_lengan, 12, tumpul=(False, False))
    t.cermin(a0)


def kondektur(t):
    hijau = '#1f5f64'
    t.lengan(hexa(hijau, 0), 'tangan', 0.0095, manset=(0.040, hexa('#17484e'), 0.004), longgar=0.004)
    for s in (-1, 1):
        for k in (0.050, 0.060):
            gelang(t, ((t.x_tangan - k) * s, 0, t.z_bahu), 0.036, 0.0022, EMAS, LOGAM, t.bobot_lengan, (1, 0, 0), 14, 5)
    t.kaki('#22384a', 0.075, 0.007, longgar=0.008, kerut=0.012, sepatu=dict(warna='#24242c', sol='#121218'))
    t.baju('#f6f0e4', 0.004, 0.79)
    t.kerah_kemeja('#fffaf0')
    t.dasi('#1c2a3a', 0.07)
    t.mantel(hijau, EMAS, 0.60, (22, 11, 6, 10, 22), 0.040, False, 0.0145, 0.0, 7, '#17484e', 0.006, 0.03, segmen=2)
    t.sabuk(0.815, '#17484e', 0.024, 0.019)
    for s in (-1, 1):
        P = [permukaan(t, (21 + 14 * math.sin(k * math.pi)) * s, 1.150 - 0.13 * k, 0.018)[0] for k in np.linspace(0, 1, 6)]
        t.tabung(P, [(0.010, 0.003), (0.021, 0.004), (0.022, 0.004), (0.014, 0.004), (0.002, 0.002)], hexa('#2a767c'), KAIN, t.bobot_badan, 8, (0, -1, 0), 12)
        for z in (0.985, 0.93, 0.875):
            t.kancing(z, 20 * s, 0.0165, EMAS, 0.0068)
    topi_pet(t, hijau, EMAS, '#1a2a34')
    tali_silang(t, '#6b4128', 1)
    tas(t, '#6b4128', -1)


def insinyur(t):
    _kemeja_kerja(t, '#efe2c8')
    t.kaki('#5a4a34', 0.16, 0.010, longgar=0.014, sepatu=dict(warna='#6b4128', sol='#2a1a14', tinggi=0.20, tali='#43281a', besar=1.06))
    t.rompi('#5a5034', 12, 0.013, 0.80, 1.10, '#3e3622', '#c08a3c')
    t.selubung(t.baris_torso(np.linspace(0.86, 0.70, 7), 0.013), -180, 180, hexa('#5a4a34'), KAIN, t.bobot_pinggul, 28, 8, 0.005, penuh=True)
    t.sabuk(0.812, '#6b4128', 0.030, 0.022)
    t.kerah('#2f5a5e', 0.050, 34, 0.012, 0.018)
    for s in (-1, 1):       # tali ransel
        P = [permukaan(t, a * s, z, 0.024)[0] for a, z in ((36, 0.90), (34, 0.98), (33, 1.06), (32, 1.13))] + [np.array([0.074 * s, 0.012, t.zt(1.176)]), np.array([0.070 * s, 0.080, t.zt(1.12)])]
        t.tabung(P, (0.015, 0.0045), hexa('#6b4128'), KAIN, t.bobot_badan, 7, (0, -1, 0), 18)
        t.kancing(1.0, 34 * s, 0.030, '#c08a3c', 0.011)
        p, n = permukaan(t, 72 * s, 0.765, 0.040)
        t.kotak(p, (0.062, 0.030, 0.066), hexa('#74482c'), KAIN, 'Hips', 0.4, rot(0, 0, 72 * s))
    # Ransel tabung bercahaya
    c = np.array([0, 0.150, t.zt(1.02)])
    t.kotak(c - [0, 0.030, 0.02], (0.150, 0.050, 0.20), hexa('#6b4128'), KAIN, 'UpperChest', 0.4)
    putaran(t, c, [(0.0, -0.130), (0.050, -0.126), (0.056, -0.110), (0.056, -0.086), (0.046, -0.082)], '#c08a3c', LOGAM, 'UpperChest', 18)
    putaran(t, c, [(0.040, -0.086), (0.045, -0.060), (0.045, 0.060), (0.040, 0.090)], '#4fe6e8', NYALA, 'UpperChest', 18)
    putaran(t, c, [(0.046, 0.084), (0.056, 0.088), (0.056, 0.110), (0.040, 0.126), (0.016, 0.132), (0.014, 0.160), (0.0, 0.162)], '#c08a3c', LOGAM, 'UpperChest', 18)
    for a in (0.6, 2.5, 4.7):
        t.tabung([c + [0.050 * math.cos(a), 0.050 * math.sin(a), -0.09], c + [0.050 * math.cos(a), 0.050 * math.sin(a), 0.09]], 0.0048, hexa('#c08a3c'), LOGAM, 'UpperChest', 6)
    goggle(t, '#5a3520', '#c08a3c', '#f0963a', 0.83, 0.050)
    kunci_inggris(t, 'Right', '#c08a3c')


def penjaga_surya(t):
    putih, emas = '#fbf4e4', '#e6b445'
    t.lengan(hexa('#3a3844'), 'tangan', 0.006, kerut=False, sarung='#4a4048')
    t.kaki('#39404e', 0.24, 0.0045, sepatu=dict(warna='#5e3a2a', sol='#2a1a14', tinggi=0.32, lipatan='#e6b445'))
    t.baju('#3a3844', 0.004, 0.79)
    t.mantel(putih, emas, 0.20, (24, 17, 14, 26, 44), 0.160, True, 0.0175, 0.0, 8, '#f0c868', 0.016, 0.045)
    t.sabuk(0.822, '#7a4c2c', 0.034, 0.019, emas)
    t.kerah(putih, 0.046, 20, 0.010, 0.010, emas)
    q = t.baris_torso([1.160, 1.115, 1.050, 0.970], [0.022, 0.036, 0.046, 0.052])     # jubah bahu
    q[:, 1] += [0.0, 0.030, 0.052, 0.062]
    t.selubung(q, [20, 27, 40, 60], [340, 333, 320, 300], hexa(putih), KAIN, t.bobot_badan, 40, 14, 0.006, hexa(emas), 0.013, 'blr', 0.03, 9)
    for i in range(4):
        p, n = permukaan(t, 0, 1.085 - 0.058 * i, 0.012)
        t.bola(p, (0.010, 0.005, 0.013), hexa(emas), LOGAM, t.bobot_badan, 8, 6)
    # Hiasan matahari di rambut
    p, n = t.kepala(math.radians(66), 0.80, 0.040)
    e = satuan([0.72, -0.66, 0.20])
    cakram(t, p, 0.027, 0.006, emas, LOGAM, 'Head', e, 18)
    t.bola(p + e * 0.006, (0.014, 0.014, 0.014), hexa('#ffb43c'), NYALA, 'Head', 10, 8)
    a = satuan(np.cross(e, Z))
    b = np.cross(a, e)
    for i in range(10):
        s = 2 * math.pi * i / 10
        d = a * math.cos(s) + b * math.sin(s)
        t.tabung([p + d * 0.026, p + d * (0.050 if i % 2 else 0.040)], [0.0068, 0.0008], hexa(emas), LOGAM, 'Head', 6)
    b, p, u = tongkat(t, '#e6dcc4', bawah=0.98, atas=0.52, r=0.0105)
    cakram(t, u + Z * 0.05, 0.050, 0.008, emas, LOGAM, b, (0, -1, 0), 22)
    t.bola(u + Z * 0.05, (0.028, 0.016, 0.028), hexa('#ffb43c'), NYALA, b, 14, 9)
    for i in range(12):
        s = 2 * math.pi * i / 12
        d = np.array([math.cos(s), 0, math.sin(s)])
        t.tabung([u + Z * 0.05 + d * 0.050, u + Z * 0.05 + d * (0.092 if i % 2 else 0.074)], [0.010, 0.001], hexa(emas), LOGAM, b, 6)


def kesatria(t):
    baja = '#8f8b98'
    t.lengan(hexa('#3c3844'), 'tangan', 0.008, sarung='#403a42')
    t.kaki('#383440', 0.16, 0.006, sepatu=dict(warna='#7c7886', sol='#2e2c34', tinggi=0.12, logam=True))
    t.baju('#443e4c', 0.006, 0.66)
    pelat_dada(t, baja, '#6a4a3a', 0.020)
    pelat_kaki(t, baja, '#6a4a3a')
    pelat_lengan(t, baja, '#6a4a3a')
    pundak(t, baja, '#6a4a3a', 1.12, 3, sisi=(1,))
    pundak(t, baja, '#6a4a3a', 0.92, 1, sisi=(-1,))
    lempeng_pinggul(t, '#7c7886', '#6a4a3a', 0.54, 6, 14)
    t.sabuk(0.815, '#5a3c2e', 0.026, 0.026)
    t.sabuk(0.775, '#5a3c2e', 0.018, 0.034, None)
    for a, z in ((-14, 1.06), (22, 0.99), (-30, 0.93), (34, 1.08), (8, 0.89)):       # karat
        p, n = permukaan(t, a, z, 0.030)
        t.bola(p, (0.016, 0.004, 0.012), hexa('#8a5438'), KAIN, t.bobot_badan, 9, 5, rot(0, a * 3, a))
    t.syal('#5c4a86', 0.0, 0.030)
    t.jubah('#5c4a86', None, 0.16, 0.140, dalam='#3a2e58', buka=78, robek=True)
    # Pedang di pinggang
    p, n = permukaan(t, 80, 0.80, 0.050)
    d = satuan([0.10, 0.62, -1.0])
    t.tabung([p, p + d * 0.46], [(0.016, 0.007), (0.010, 0.005)], hexa('#4a3a42'), KAIN, 'Hips', 8, (1, 0, 0), 5)
    t.tabung([p - satuan(np.cross(d, (1, 0, 0))) * 0.042, p + satuan(np.cross(d, (1, 0, 0))) * 0.042], 0.0075, hexa('#a89a70'), LOGAM, 'Hips', 7)
    t.tabung([p, p - d * 0.095], 0.0082, hexa('#5a3c2e'), KAIN, 'Hips', 8)
    t.bola(p - d * 0.104, 0.013, hexa('#a89a70'), LOGAM, 'Hips', 9, 7)


def pertapa(t):
    ungu = '#5c3f78'
    t.lengan(hexa(ungu), 'tiga', 0.010)
    lengan_lebar(t, ungu, '#8a6a9c', '#38244c', 0.105, panjang=0.170, robek=0.010)
    t.kaki('#3e3440', 0.10, 0.006, sepatu=dict(warna='#5a3a28', sol='#2a1a14', tinggi=0.13))
    t.baju('#5a4a52', 0.005, 0.79)
    t.mantel(ungu, '#8a6a9c', 0.075, (4, 4, 5, 13, 20), 0.140, False, 0.016, 0.0, 9, '#38244c', 0.008, 0.07)
    t.sabuk(0.812, '#8a6440', 0.018, 0.023, None)
    t.sabuk(0.790, '#8a6440', 0.012, 0.026, None)
    for az, z, w in ((38, 0.45, '#a8443e'), (-52, 0.30, '#7a5a94'), (120, 0.52, '#7a5a94')):       # tambalan
        a = math.radians(az)
        r = 0.150 + (0.80 - z) * 0.17
        f = t.bobot_rantai(t.rk, t.bobot_badan, 0.06)
        t.kotak((r * math.sin(a), 0.006 - r * math.cos(a), t.zt(z)), (0.062, 0.006, 0.060), hexa(w), KAIN, f, 0.4, rot(-8, 6, az))
    tudung(t, ungu, '#8a6a9c', '#38244c', 0.070)
    q = t.baris_torso([1.160, 1.110, 1.050], [0.026, 0.044, 0.050])
    q[:, 1] += [0.0, 0.026, 0.040]
    t.selubung(q, [8, 10, 16], [352, 350, 344], hexa(ungu), KAIN, t.bobot_badan, 36, 10, 0.007, hexa('#8a6a9c'), 0.008, 'b', 0.04, 8)
    janggut(t, '#dedae0', '#ffffff', 0.215, 1.12, True, 9, 72, fisika=True, gelombang=0.006)
    tas(t, '#7a5a3c', -1)
    b, p, u = tongkat(t, '#6b4630', bawah=0.94, atas=0.46, r=0.0135, bengkok=0.008)
    J = [u + np.array([x, y, z]) for x, y, z in ((0, 0, 0), (0.012, -0.010, 0.050), (-0.012, -0.034, 0.095), (-0.026, -0.074, 0.090), (-0.018, -0.086, 0.050), (0.0, -0.062, 0.035))]
    t.tabung(J, [0.013, 0.016, 0.016, 0.013, 0.010, 0.006], hexa('#6b4630'), KAIN, b, 9, (1, 0, 0), 18)
    lentera(t, 'Left', False, '#6a5a4a', tangkai=0.03, besar=0.95)


def pemimpi(t):
    _kemeja_kerja(t, '#fbf2de')
    t.kaki('#8a6a40', 0.34, 0.012, longgar=0.016, sepatu=dict(warna='#7a4a2c', sol='#33211a', tinggi=0.15, tali='#c8a06a'))
    a0 = t.n
    t.kaki_kiri = True
    k = t.p['kaki']
    zz = np.linspace(0.215, 0.10, 6) * k
    rr = t.r_kaki(zz) + 0.006
    t.tabung([(t.x_kaki(z), t.y_kaki(z), z) for z in zz], rr, hexa('#fbf7ee'), KAIN, t.bobot_kaki, 14, (0, -1, 0), 8, (False, False))
    t.cermin(a0)
    t.kaki_kiri = False
    t.rompi('#8a5230', 13, 0.012, 0.80, 1.145, '#5e3520', '#e0b04a')
    t.sabuk(0.812, '#4e2e1c', 0.022, 0.017)
    t.syal('#2f66b4', 0.34, 0.027, -1, '#5a94dc')
    tali_silang(t, '#6b4128', 1, 0.009, 0.026)
    tas(t, '#7a4c2c', -1, 0.74, (0.066, 0.036, 0.062))
    # Pesawat kertas
    b, p = tegak(t, 'Right')
    c = p + np.array([0, -0.030, 0.060])
    V = np.array([[0, -0.115, 0.010], [0, 0.060, 0.014], [0.062, 0.062, 0.026], [-0.062, 0.062, 0.026], [0.006, 0.060, 0.010], [-0.006, 0.060, 0.010], [0, 0.050, -0.030]])
    F = [(0, 2, 4), (0, 5, 3), (0, 4, 6), (0, 6, 5)]
    F += [f[::-1] for f in F]
    n = len(V)
    F = F[:4] + [tuple(i + n for i in f) for f in F[4:]]
    t.tambah(np.vstack([V, V + [0, 0, -0.0012]]) + c, F, np.vstack([np.tile(hexa('#ffffff'), (n, 1)), np.tile(hexa('#d8e2f0'), (n, 1))]), KAIN, b)


def dirigen(t):
    biru, emas = '#26397c', '#e6c468'
    t.lengan(hexa(biru), 'tiga', 0.006, kerut=False)
    lengan_lebar(t, biru, emas, '#4a62b0', 0.110, panjang=0.200, lebar_tepi=0.012)
    t.kaki('#1c2a5c', 0.10, 0.004, sepatu=dict(warna='#1c2a5c', sol='#101838'))
    t.baju(biru, 0.006, 0.79, 1.120)
    t.selubung(t.baris_torso(np.linspace(0.90, 0.78, 6), 0.012), -180, 180, hexa('#31489a'), KAIN, t.bobot_badan, 28, 7, 0.005, hexa(emas), 0.006, 'tb', penuh=True)
    B = t.rok(biru, 0.030, 0.230, emas, 0.045, 11, 0.82, 0.013, n_rantai=11, segmen=4, lebar_tepi=0.018, bentuk=1.05, dalam='#4a62b0')
    f = t.bobot_rantai(t.rk, t.bobot_badan, 0.07)
    rng = np.random.default_rng(4)
    for i in range(70):          # bintang emas di gaun
        u = rng.uniform(0.15, 0.93) ** 0.7
        az = rng.uniform(-math.pi, math.pi)
        q = pchip(np.linspace(0, 1, len(B)), B, u)
        g = 1 + 0.045 * u * math.cos(az * 11)
        r = rng.uniform(0.0025, 0.0055)
        p = np.array([(q[1] * g + 0.002) * math.sin(az), q[3] - (q[2] * g + 0.002) * math.cos(az), q[0]])
        t.bola(p, r, hexa('#ffe9a0'), NYALA, f, 6, 4)
    q = pchip(np.linspace(0, 1, len(B)), B, 0.74)        # bulan sabit
    J = [np.array([(q[1] + 0.008) * math.sin(a), q[3] - (q[2] + 0.008) * math.cos(a), q[0] + z]) for a, z in ((-0.02, 0.046), (-0.13, 0.030), (-0.16, 0.0), (-0.10, -0.030), (0.03, -0.040))]
    t.tabung(J, [(0.002, 0.003), (0.013, 0.005), (0.017, 0.005), (0.012, 0.005), (0.002, 0.003)], hexa(emas), LOGAM, f, 8, (0, -1, 0), 16)
    z = t.baris_torso([1.120, 1.100], 0.010)
    t.selubung(z, -180, 180, hexa(emas), LOGAM, t.bobot_badan, 30, 3, 0.004, penuh=True)
    p, n = permukaan(t, 0, 1.085, 0.014)
    t.bola(p, (0.011, 0.006, 0.014), hexa('#8ab4ff'), NYALA, t.bobot_badan, 10, 7)
    for i, (az, zn) in enumerate(((58, .86), (66, .78), (74, .70))):
        p = t.kepala(math.radians(az), zn, 0.034)[0]
        t.bola(p, 0.0085 - 0.0015 * i, hexa('#fff0b0'), NYALA, 'Head', 8, 6)
    b, p = tegak(t, 'Right')
    t.tabung([p + [0, 0.012, -0.050], p + [0, 0, 0.0], p + [0, -0.030, 0.230]], [0.0085, 0.0062, 0.0020], hexa('#8a5a38'), KAIN, b, 8, (1, 0, 0), 9)


def penyanyi(t):
    c, d = '#a894f0', '#7a66d0'
    t.lengan(hexa(c), 'tiga', 0.008)
    lengan_lebar(t, c, '#e6dcff', d, 0.110, panjang=0.190)
    t.baju(c, 0.008, 0.78, 1.150)
    q = t.baris_torso([1.165, 1.115, 1.060], [0.014, 0.026, 0.030])
    q[:, 1] += [0, 0.014, 0.024]
    t.selubung(q, [3, 5, 11], [357, 355, 349], hexa('#d8ccff'), KAIN, t.bobot_badan, 34, 8, 0.007, hexa('#f4efff'), 0.008, 'b')
    p0 = t.baris_torso([0.83], 0.013)[0]
    u = np.linspace(0, 1, 11)           # jubah meruncing seperti asap
    mek = 0.075 * np.sin(np.clip(u * 1.25, 0, 1) * math.pi) + 0.02 * u
    B = np.stack([p0[0] + (0.10 - p0[0]) * u, (p0[1] + mek) * (1 - 0.86 * halus(0.55, 1, u)), (p0[2] + mek) * (1 - 0.86 * halus(0.55, 1, u)), p0[3] + 0.10 * u ** 2.2], 1)
    P = np.stack([np.zeros(11), B[:, 3], B[:, 0]], 1)
    r = t.rantai('Asap', P[[0, 3, 6, 8, 10]], 'Hips')
    w = np.stack([campur(hexa(c), hexa(d), k) for k in u])
    t.selubung(B, -180, 180, hexa(c), KAIN, t.bobot_rantai([r], t.bobot_badan, 0.08), 34, 22, 0.006, None, lipat=0.10, n_lipat=8, penuh=True)
    buku(t, 'Left', '#5a48a8', True, hal='#f2ecff')
    if t.nama.endswith('2'):
        kacamata(t, '#6a58b8', 0.112)


def petani(t):
    t.lengan(hexa('#f6ecd6'), 'tiga', 0.0095, manset=(0.030, hexa('#e6d8b8'), 0.005), longgar=0.010)
    t.kaki('#4a6fa4', 0.13, 0.010, longgar=0.012, sepatu=dict(warna='#7a4a2c', sol='#33211a', tinggi=0.13))
    t.baju('#f6ecd6', 0.0055, 0.79)
    t.kerah_kemeja('#fffaf0')
    t.selubung(t.baris_torso(np.linspace(0.90, 0.70, 8), 0.013), -180, 180, hexa('#4a6fa4'), KAIN, t.bobot_pinggul, 28, 9, 0.005, penuh=True)
    t.selubung(t.baris_torso(np.linspace(1.070, 0.88, 8), 0.014), -40, 40, hexa('#4a6fa4'), KAIN, t.bobot_badan, 14, 9, 0.006, hexa('#6b90c4'), 0.006, 'tlr')
    p, n = permukaan(t, 0, 0.99, 0.020)
    t.kotak(p, (0.070, 0.008, 0.052), hexa('#5a80b6'), KAIN, t.bobot_badan, 0.4)
    for s in (-1, 1):
        P = [permukaan(t, a * s, z, 0.017)[0] for a, z in ((33, 1.055), (33, 1.10), (32, 1.145))] + [np.array([0.056 * s, 0.012, t.zt(1.176)]), np.array([0.044 * s, 0.076, t.zt(1.09)]), np.array([0.0, 0.084, t.zt(0.98)]), np.array([-0.02 * s, 0.084, t.zt(0.89)])]
        t.tabung(P, (0.0115, 0.004), hexa('#4a6fa4'), KAIN, t.bobot_badan, 7, (0, -1, 0.2), 24)
        t.kancing(1.055, 33 * s, 0.024, '#e0b04a', 0.0088)
    a0 = t.n
    t.kaki_kiri = True
    for z in (0.150, 0.125):
        r = t.r_kaki(z) + 0.021
        gelang(t, (t.x_kaki(z), t.y_kaki(z), z), r, 0.008, '#7a9cd0', KAIN, t.bobot_kaki, (0, 0, 1), 16, 7)
    t.cermin(a0)
    t.kaki_kiri = False
    topi_jerami(t)
    janggut(t, '#5a3826', '#7a5236', 0.012, 0.62, True, 9, 80)
    b, p, u = tongkat(t, '#8a5a34', bawah=0.96, atas=0.40, r=0.0105)
    t.tabung([u + [x, 0, z] for x, z in ((-0.048, 0.140), (-0.048, 0.060), (-0.034, 0.022), (0, 0.010), (0.034, 0.022), (0.048, 0.060), (0.048, 0.140))], [0.0025, 0.007, 0.008, 0.009, 0.008, 0.007, 0.0025], hexa('#8d95a4'), LOGAM, b, 8, (0, -1, 0), 26)
    t.tabung([u - Z * 0.03, u + Z * 0.06, u + Z * 0.145], [0.010, 0.007, 0.0025], hexa('#8d95a4'), LOGAM, b, 8)


def anak(t):
    kuning = '#f8c62c'
    t.lengan(hexa(kuning), 'siku', 0.014, manset=(0.016, hexa('#fff6e0'), 0.002))
    a0 = t.n
    t.bola((t.x_bahu + 0.022, 0.004, t.z_bahu - 0.004), (0.050, 0.047, 0.046), hexa(kuning), KAIN, t.bobot_lengan, 16, 10)
    t.cermin(a0)
    t.kaki('#fff6e6', 0.62, 0.004, sepatu=dict(warna='#8a3a24', sol='#3a1a14', besar=0.92))
    a0 = t.n
    t.kaki_kiri = True
    zz = np.linspace(0.20, 0.06, 6) * t.p['kaki']
    t.tabung([(t.x_kaki(z), t.y_kaki(z), z) for z in zz], t.r_kaki(zz) + 0.004, hexa('#ffffff'), KAIN, t.bobot_kaki, 12, (0, -1, 0), 8, (False, False))
    t.cermin(a0)
    t.kaki_kiri = False
    t.baju(kuning, 0.007, 0.79)
    for s in (-1, 1):
        q = t.baris_torso([1.170, 1.125], [0.012, 0.022])
        t.selubung(q, 4 if s > 0 else -88, 88 if s > 0 else -4, hexa('#fffaf0'), KAIN, t.bobot_badan, 14, 5, 0.006, hexa('#f4e4c4'), 0.005, 'b')
    for z in (1.08, 1.03, 0.98):
        t.kancing(z, 0, 0.010, '#fff6e0', 0.007, KAIN)
    B = t.rok(kuning, 0.40, 0.170, '#fff2c0', 0.06, 12, 0.83, 0.012, n_rantai=9, segmen=2, lebar_tepi=0.018, bentuk=0.72, dalam='#e0a41c')
    t.rok('#fffaf0', 0.36, 0.140, None, 0.06, 14, 0.82, 0.008, nama='Dalam', n_rantai=5, segmen=2, bentuk=0.72)
    t.sabuk(0.838, '#e8912a', 0.030, 0.017, None)
    p, n = permukaan(t, 0, 0.838, 0.026)
    pita_ikat(t, p, '#e8912a', 1.25, 'Spine', (0, -1, 0))


def bram(t):
    merah = '#7c2f3c'
    t.lengan(hexa(merah, 1), 'tangan', 0.010, manset=(0.054, hexa('#5e2230'), 0.005), longgar=0.006)
    t.kaki('#3a3234', 0.080, 0.006, longgar=0.004, sepatu=dict(warna='#6b4128', sol='#2a1a14'))
    t.baju('#fbf6ea', 0.004, 0.79)
    t.rompi('#7a8a4a', 14, 0.0085, tepi='#56622e', kancing='#e0b04a')
    t.kerah_kemeja('#fffaf0')
    t.dasi('#5e2230', 0.075)
    t.mantel(merah, '#5e2230', 0.30, (32, 25, 20, 24, 32), 0.075, True, 0.0145, 1.0, 8, '#4a1a26', 0.007, 0.03)
    for s in (-1, 1):
        P = [permukaan(t, (24 + 17 * math.sin(k * math.pi)) * s, 1.152 - 0.18 * k, 0.019)[0] for k in np.linspace(0, 1, 7)]
        t.tabung(P, [(0.010, 0.003), (0.023, 0.004), (0.028, 0.004), (0.022, 0.004), (0.014, 0.004), (0.002, 0.002)], hexa('#8f3a48'), KAIN, t.bobot_badan, 8, (0, -1, 0), 14)
        t.kancing(0.90, 38 * s, 0.018, EMAS, 0.007)
    t.kerah(merah, 0.030, 36, 0.012, 0.018)
    kacamata(t, '#4a4048', 0.116)
    buku(t, 'Left')


def rina(t):
    merah = '#8a2c3e'
    t.lengan(hexa(merah), 'tiga', 0.010, manset=(0.030, hexa('#fbf4e6'), 0.005), longgar=0.008)
    t.kaki('#5a2030', 0.12, 0.004, sepatu=dict(warna='#5a3424', sol='#2a1a14'))
    t.baju(merah, 0.007, 0.79)
    t.kerah('#fbf4e6', 0.026, 10, 0.012, 0.014)
    t.rok(merah, 0.13, 0.120, '#6a1f2e', 0.05, 12, 0.82, 0.014, n_rantai=9, segmen=3, bentuk=0.70, dalam='#5a1a28')
    kain_depan(t, t.baris_rok, '#fdf8ee', '#f0e2c6', 62, 0.012, 0.84)
    t.celemek('#fdf8ee', 1.07, 0.76, 60, '#f0e2c6', tebal=0.022, mekar=0.0, tali='#f4ead4')
    pita_ikat(t, permukaan(t, 180, 0.812, 0.036)[0], '#fdf8ee', 1.5, 'Hips')
    topi_koki(t)
    keranjang(t, 'Right')


def clara(t):
    _kemeja_kerja(t, '#f3e4c8')
    t.kaki('#5c5a48', 0.19, 0.010, longgar=0.012, sepatu=dict(warna='#6b3f2a', sol='#2e1c16', tinggi=0.22, tali='#43281a'))
    t.celemek('#b8583a', 1.07, 0.40, 64, '#8a3c26', tali='#8a3c26')
    rng = np.random.default_rng(3)
    f = t.bobot_rantai([r for r in t.rk], t.bobot_badan, 0.07)
    for i in range(12):         # noda plester
        az, z = rng.uniform(-30, 30), rng.uniform(0.86, 1.04)
        p, n = permukaan(t, az, z, 0.0168)
        t.bola(p, (rng.uniform(.008, .020), 0.0030, rng.uniform(.006, .014)), hexa('#f4e6d6'), KAIN, t.bobot_badan, 9, 5, rot(0, rng.uniform(-60, 60), az))
    baret(t)
    palu(t, 'Right', kayu=True, besar=0.86)
    p = t.titik_tangan('Left')
    t.tabung([p + [0, 0.050, 0], p + [0, -0.020, 0]], 0.0095, hexa('#a8743f'), KAIN, 'LeftHand', 9)
    t.tabung([p + [0, -0.020, 0], p + [0, -0.090, 0], p + [0, -0.115, 0]], [(0.007, 0.007), (0.010, 0.004), (0.013, 0.002)], hexa('#a8b0bc'), LOGAM, 'LeftHand', 8, (0, 0, 1), 5)


def bima(t):
    navy = '#24344e'
    t.lengan(hexa('#fbf6ec'), 'tangan', 0.011, manset=(0.030, hexa('#e8e0d0'), 0.004), longgar=0.012)
    t.kaki('#2a2a34', 0.10, 0.008, longgar=0.006, sepatu=dict(warna='#3a2a24', sol='#161214', tinggi=0.15, besar=1.06))
    t.baju('#fbf6ec', 0.005, 0.79)
    t.kerah_kemeja('#fffaf0')
    t.rompi('#4a3226', 9, 0.013, 0.79, 1.150, EMAS)
    for s in (-1, 1):
        for z in (1.02, 0.955, 0.89):
            t.kancing(z, 13 * s, 0.018, EMAS, 0.0078)
        t.selubung(t.baris_torso([1.145, 1.02, 0.90, 0.80], 0.0145), *((52, 96) if s > 0 else (-96, -52)), hexa(navy), KAIN, t.bobot_badan, 10, 10, 0.004)
    t.sabuk(0.806, '#2a1a14', 0.028, 0.018)
    topi_pet(t, navy, EMAS, '#141c28')
    kumis_(t, '#241a18', 1.35, 0.045, 0.015)
    lentera(t, 'Right', True, '#c8923e', besar=1.15)


def maya(t):
    _kemeja_kerja(t, '#fbf2de')
    t.kaki('#8a6e4a', 0.15, 0.010, longgar=0.010, sepatu=dict(warna='#8a5a34', sol='#3a241a', tinggi=0.18, tali='#5a3822'))
    t.celemek('#4a8a48', 1.07, 0.40, 64, '#2f6a34', tali='#2f6a34')
    for s in (-1, 1):
        p, n = permukaan(t, 30 * s, 0.70, 0.062)
        t.kotak(p, (0.056, 0.012, 0.060), hexa('#5a9c56'), KAIN, 'Hips', 0.4, rot(0, 0, 30 * s))
        t.tabung([p + Z * 0.01, p + Z * 0.062], 0.006, hexa('#a8743f' if s > 0 else '#8d95a4'), KAIN, 'Hips', 7)
    p, n = permukaan(t, 14, 1.02, 0.022)
    t.kotak(p, (0.034, 0.008, 0.036), hexa('#5a9c56'), KAIN, t.bobot_badan, 0.4, rot(0, 0, 14))
    topi_jerami(t, '#ecc878', '#4a8a48', 0.115, True)
    gembor(t, 'Right')


def hendra(t):
    _kemeja_kerja(t, '#f6ecd8')
    t.kaki('#3e4250', 0.10, 0.009, longgar=0.008, sepatu=dict(warna='#4a3228', sol='#1e1614', tinggi=0.13, besar=1.08))
    t.celemek('#8a5a34', 1.07, 0.34, 66, '#5e3a20', tebal=0.018, tali='#5e3a20')
    p, n = permukaan(t, 0, 0.98, 0.026)
    t.kotak(p, (0.080, 0.008, 0.052), hexa('#9a6a40'), KAIN, t.bobot_badan, 0.4)
    t.kotak(permukaan(t, 0, 0.68, 0.085)[0], (0.130, 0.010, 0.070), hexa('#9a6a40'), KAIN, 'Hips', 0.4)
    goggle(t, '#5a3520', '#b8923e', '#a8c070', 0.86, 0.012)
    janggut(t, '#e2dedc', '#ffffff', 0.060, 1.25, True, 9, 78)
    kunci_inggris(t)


# -- robot --------------------------------------------------------------------------------
def robo(t):
    putih, emas, gelap, cy = '#f4efe2', '#d8a23c', '#2c3440', '#46eef4'
    zb, H = t.z_bahu, t.H
    B = t.bobot_badan
    q = t.zt
    putaran(t, (0, 0, q(1.02)), [(0.0, -0.140), (0.052, -0.138), (0.074, -0.110), (0.104, -0.020), (0.116, 0.060), (0.100, 0.116), (0.056, 0.140), (0.0, 0.142)], putih, LOGAM, 'UpperChest', 26, pipih=0.82)
    gelang(t, (0, 0, q(1.02) - 0.020), 0.1045, 0.0055, emas, LOGAM, 'UpperChest', (0, 0, 1), 26, 7, 0.82)
    c = np.array([0, -0.094, q(1.05)])
    cakram(t, c, 0.036, 0.010, emas, LOGAM, 'UpperChest', (0, -1, 0.12), 22)
    cakram(t, c + [0, -0.008, 0], 0.026, 0.008, cy, NYALA, 'UpperChest', (0, -1, 0.12), 22)
    for k in range(4):
        gelang(t, (0, 0, q(0.88) - 0.020 * k), 0.046, 0.011, gelap, LOGAM, {'Spine': 1 - k * 0.25, 'Hips': k * 0.25 + 1e-3}, (0, 0, 1), 18, 7)
    putaran(t, (0, 0, q(0.765)), [(0.0, 0.056), (0.060, 0.050), (0.094, 0.020), (0.092, -0.016), (0.056, -0.052), (0.0, -0.060)], putih, LOGAM, 'Hips', 22, pipih=0.80)
    t.tabung([(0, 0.004, q(1.15)), (0, 0.004, t.z_dagu + 0.04)], 0.032, hexa(gelap), LOGAM, 'Neck', 14)
    # Kepala membulat dengan layar
    zc = t.z_dagu + 0.50 * H
    n, m = 40, 23

    def kotak_bulat(p, r, warna, kelas, pk=3.6, depan=None):
        th, ph = np.linspace(0, 2 * math.pi, n, endpoint=False), np.linspace(-math.pi / 2, math.pi / 2, m)
        f = lambda x: np.sign(x) * np.abs(x) ** (2 / pk)
        V = np.stack([r[0] * f(np.cos(ph))[:, None] * f(np.cos(th)), r[1] * f(np.cos(ph))[:, None] * f(np.sin(th)), r[2] * np.repeat(f(np.sin(ph))[:, None], n, 1)], -1).reshape(-1, 3)
        t.tambah(V + p, t.kisi((m, n), True), hexa(warna), kelas, 'Head')
    kotak_bulat(np.array([0, 0.004, zc]), (0.176, 0.142, 0.132), putih, LOGAM)
    kotak_bulat(np.array([0, -0.108, zc - 0.004]), (0.140, 0.042, 0.096), emas, LOGAM, 4.4)
    kotak_bulat(np.array([0, -0.114, zc - 0.004]), (0.130, 0.042, 0.087), '#101826', LOGAM, 4.4)
    for s in (-1, 1):
        J = [(x * s, -0.1585, z + zc) for x, z in ((0.030, 0.010), (0.040, 0.034), (0.056, 0.040), (0.072, 0.034), (0.082, 0.010))]
        t.tabung(J, 0.0062, hexa(cy), NYALA, 'Head', 8, (0, -1, 0), 14)
        putaran(t, (0.180 * s, 0.004, zc), [(0.050, -0.010), (0.056, 0.0), (0.052, 0.022), (0.036, 0.034), (0.0, 0.036)], emas, LOGAM, 'Head', 20, rot(0, 90 * s, 0))
        gelang(t, (0.206 * s, 0.004, zc), 0.024, 0.005, cy, NYALA, 'Head', (1, 0, 0), 16, 6)
    t.tabung([(x, -0.1585, zc + z) for x, z in ((-0.030, -0.026), (-0.016, -0.040), (0, -0.044), (0.016, -0.040), (0.030, -0.026))], 0.0052, hexa(cy), NYALA, 'Head', 8, (0, -1, 0), 14)
    r = t.rantai('Antena', [(0, 0.004, zc + 0.128), (0, 0.004, zc + 0.160), (0, 0.004, zc + 0.195)], 'Head')
    b = t.bobot_rantai([r], None, 0.01)
    t.tabung([(0, 0.004, zc + 0.126), (0, 0.004, zc + 0.190)], 0.006, hexa(emas), LOGAM, b, 8, sampel=6)
    t.bola((0, 0.004, zc + 0.206), 0.021, hexa(cy), NYALA, b, 14, 10)
    # Lengan dan kaki
    a0 = t.n
    xb, xs, xt = t.x_bahu, t.x_siku, t.x_tangan
    t.bola((xb - 0.004, 0.004, zb - 0.004), 0.046, hexa(emas), LOGAM, {'LeftUpperArm': 0.6, 'LeftShoulder': 0.4}, 16, 11)
    t.tabung([(xb + 0.030, 0.004, zb), (xs - 0.024, 0.004, zb)], 0.020, hexa(gelap), LOGAM, 'LeftUpperArm', 12)
    t.tabung([(xb + 0.050, 0.004, zb), (xb + 0.064, 0.004, zb), (xs - 0.050, 0.004, zb), (xs - 0.036, 0.004, zb)], [0.026, 0.034, 0.033, 0.025], hexa(putih), LOGAM, 'LeftUpperArm', 14)
    t.bola((xs, 0.006, zb), 0.030, hexa(emas), LOGAM, {'LeftUpperArm': 0.5, 'LeftLowerArm': 0.5}, 14, 9)
    t.tabung([(xs + 0.024, 0.0, zb), (xs + 0.044, 0, zb), (xt - 0.040, 0, zb), (xt - 0.012, 0, zb)], [0.030, 0.042, 0.052, 0.046], hexa(putih), LOGAM, 'LeftLowerArm', 16, sampel=9)
    gelang(t, (xt - 0.012, 0, zb), 0.045, 0.006, emas, LOGAM, 'LeftLowerArm', (1, 0, 0), 18, 7)
    t.bola((xt + 0.026, 0, zb), (0.036, 0.032, 0.020), hexa(gelap), LOGAM, 'LeftHand', 14, 9)
    for y, g in ((-0.020, 'Index'), (0.0, 'Middle'), (0.020, 'Middle')):
        t.tabung([(xt + 0.050, y, zb), (xt + 0.078, y * 1.1, zb)], 0.0100, hexa(gelap), LOGAM, f'Left{g}Proximal', 9)
        t.tabung([(xt + 0.082, y * 1.1, zb), (xt + 0.106, y * 1.1, zb - 0.003)], [0.0095, 0.0075], hexa(putih), LOGAM, f'Left{g}Intermediate', 9)
    t.tabung([(xt + 0.016, -0.026, zb), (xt + 0.050, -0.052, zb - 0.004)], [0.0105, 0.0080], hexa(gelap), LOGAM, 'LeftThumbProximal', 9)
    x, zl, zp, zm = t.x_paha, t.z_lutut, t.z_paha, t.z_mata_kaki
    t.bola((x + 0.004, 0, zp - 0.004), 0.044, hexa(emas), LOGAM, {'LeftUpperLeg': 0.7, 'Hips': 0.3}, 14, 10)
    t.tabung([(x, 0, zp - 0.030), (x, -0.002, zl + 0.02)], 0.022, hexa(gelap), LOGAM, 'LeftUpperLeg', 12, (0, -1, 0))
    t.tabung([(x, 0, zp - 0.050), (x, 0, zp - 0.070), (x, -0.002, zl + 0.070), (x, -0.002, zl + 0.050)], [0.034, 0.045, 0.040, 0.030], hexa(putih), LOGAM, 'LeftUpperLeg', 16, (0, -1, 0))
    t.bola((x, -0.008, zl), (0.036, 0.040, 0.040), hexa(emas), LOGAM, {'LeftUpperLeg': 0.5, 'LeftLowerLeg': 0.5}, 14, 10)
    t.tabung([(x, -0.002, zl - 0.030), (x, 0, zl - 0.060), (x, 0.010, zm + 0.040), (x, 0.012, zm + 0.010)], [0.034, 0.046, 0.058, 0.050], hexa(putih), LOGAM, 'LeftLowerLeg', 18, (0, -1, 0), 10)
    gelang(t, (x, 0.012, zm + 0.014), 0.051, 0.006, emas, LOGAM, 'LeftLowerLeg', (0, 0, 1), 18, 7)
    t.tabung([(x, 0.062, 0.030), (x, 0.030, 0.042), (x, -0.020, 0.046), (x, -0.070, 0.036), (x, -0.112, 0.026)], [(0.030, 0.026), (0.050, 0.040), (0.054, 0.044), (0.056, 0.034), (0.044, 0.024)], hexa(emas), LOGAM, t.bobot_kaki, 18, (0, 0, 1), 14, pangkat=2.8)
    t.cermin(a0)
    t.buat_kepala = lambda *a, **k: None


# -- boss ------------------------------------------------------------------------------------
def _jubah_boss(t, warna, tepi, dalam, bawah=0.05, mekar=0.20, buka=(8, 7, 9, 22, 34), lipat=0.06, n=10, lebar_tepi=0.016):
    t.mantel(warna, tepi, bawah, buka, mekar, False, 0.018, 0.0, n, dalam, lebar_tepi, lipat, segmen=4)


def _panel(t, warna, tepi, lebar=24, bawah=0.16, tebal=0.030, nama='Panel', mekar=0.06, segmen=4, dari=0.80):
    """Kain panjang di depan."""
    p0 = t.baris_torso([dari], tebal)[0]
    z1 = bawah * t.p['kaki']
    u = np.linspace(0, 1, 9)
    B = np.stack([p0[0] + (z1 - p0[0]) * u, p0[1] + mekar * u, p0[2] + mekar * u, np.full(9, p0[3])], 1)
    r = t.rantai(nama, [(0, q[3] - q[2], q[0]) for q in pchip(u, B, np.linspace(0, 1, segmen + 1))], 'Hips')
    t.selubung(B, -np.full(9, lebar) * (1 - 0.25 * u), np.full(9, lebar) * (1 - 0.25 * u), hexa(warna), KAIN, t.bobot_rantai([r], t.bobot_badan, 0.04), 11, 18, 0.005, hexa(tepi), 0.009, 'lrb')


def lyra(t):
    hijau, emas = '#17694a', '#e8b840'
    t.lengan(hexa(hijau), 'tiga', 0.007, kerut=False)
    lengan_lebar(t, hijau, emas, '#2f9a6c', 0.125, panjang=0.250, lebar_tepi=0.015)
    t.kaki('#f4ead6', 0.12, 0.004, sepatu=dict(warna='#1f8a5c', sol='#0f4a34'))
    t.baju(hijau, 0.007, 0.79, 1.125)
    t.selubung(t.baris_torso(np.linspace(1.045, 0.80, 9), 0.013), -26, 26, hexa(emas), LOGAM, t.bobot_badan, 12, 12, 0.005)
    for z in (1.0, 0.93, 0.86):
        p, n = permukaan(t, 0, z, 0.020)
        t.bola(p, (0.012, 0.006, 0.015), hexa('#3fe0a0'), NYALA, t.bobot_badan, 8, 6)
    t.rok('#f6eeda', 0.040, 0.150, '#e8d8b0', 0.06, 12, 0.82, 0.006, nama='Dalam', n_rantai=8, segmen=3, bentuk=1.1, gembung=0.008)
    p0 = 0.24
    t.mantel(hijau, emas, 0.030, (24, 20, 16, 34, 58), 0.250, False, 0.018, 0.0, 11, '#2f9a6c', 0.018, 0.06, ke=1.10, segmen=5)
    t.sabuk(0.822, emas, 0.030, 0.024, None, LOGAM)
    p, n = permukaan(t, 0, 0.822, 0.032)
    t.bola(p, (0.020, 0.009, 0.020), hexa('#3fe0a0'), NYALA, t.bobot_badan, 12, 8)
    pundak(t, emas, '#fff0b8', 1.05, 2)
    t.kerah(hijau, 0.062, 40, 0.012, 0.034, emas)
    mahkota(t, emas, '#39e098', 7, 0.066)
    b, p, u = tongkat(t, '#c8963a', bawah=1.16, atas=0.62, r=0.0115, kelas=LOGAM)
    c = u + Z * 0.085
    cakram(t, c, 0.086, 0.017, emas, LOGAM, b, (0, -1, 0), 30)
    cakram(t, c + [0, -0.010, 0], 0.070, 0.010, '#fff4d8', NYALA, b, (0, -1, 0), 28)
    cakram(t, c + [0, 0.010, 0], 0.070, 0.010, '#fff4d8', NYALA, b, (0, 1, 0), 28)
    for s in (-1, 1):
        for i in range(12):
            a = 2 * math.pi * i / 12
            t.kotak(c + [0.058 * math.sin(a), 0.0205 * s, 0.058 * math.cos(a)], (0.005, 0.003, 0.013), hexa('#4a3418'), KAIN, b, 0.2, rot(0, math.degrees(a), 0))
        t.tabung([c + [0, 0.0215 * s, 0], c + [0.022, 0.0215 * s, 0.030]], 0.0036, hexa('#4a3418'), KAIN, b, 6)
        t.tabung([c + [0, 0.0215 * s, 0], c + [-0.012, 0.0215 * s, 0.050]], 0.0028, hexa('#4a3418'), KAIN, b, 6)
        t.tabung([u + [0.004 * s, 0, 0], u + [0.060 * s, 0, 0.0], u + [0.104 * s, 0, 0.040], u + [0.092 * s, 0, 0.080]], [0.009, 0.010, 0.007, 0.002], hexa(emas), LOGAM, b, 8, (0, -1, 0), 14)
    for i in range(8):
        a = 2 * math.pi * i / 8 + math.pi / 8
        d = np.array([math.cos(a), 0, math.sin(a)])
        t.tabung([c + d * 0.084, c + d * 0.108], [0.010, 0.002], hexa(emas), LOGAM, b, 6)


def malakor(t):
    merah, emas, gelap = '#7e1a20', '#c8923c', '#3a0e14'
    t.lengan(hexa(merah), 'tiga', 0.010)
    lengan_lebar(t, merah, emas, gelap, 0.130, panjang=0.240, robek=0.012, lebar_tepi=0.015)
    t.kaki('#2e1418', 0.10, 0.006, sepatu=dict(warna='#3a1a1c', sol='#160a0c', tinggi=0.14))
    t.baju('#4a1418', 0.006, 0.79)
    _jubah_boss(t, merah, emas, gelap, 0.03, 0.210)
    _panel(t, '#5a1218', emas, 26, 0.12, 0.036, mekar=0.13)
    t.sabuk(0.822, '#4a2418', 0.036, 0.032, emas)
    pundak(t, '#5a1418', emas, 1.38, 3, duri=3)
    tudung(t, '#6e161c', emas, gelap, 0.040, 58, 0.034)
    q = t.baris_torso([1.165, 1.110, 1.030], [0.030, 0.050, 0.056])
    q[:, 1] += [0.0, 0.026, 0.050]
    t.selubung(q, [10, 13, 22], [350, 347, 338], hexa('#6e161c'), KAIN, t.bobot_badan, 38, 10, 0.009, hexa(emas), 0.013, 'blr', 0.05, 9)
    janggut(t, '#e6e0de', '#ffffff', 0.260, 1.15, True, 9, 72, fisika=True, gelombang=0.008)
    for s in (-1, 1):          # tanduk
        p = t.kepala(math.radians(74 * s), 0.86, 0.030)[0]
        J = [p, p + [0.055 * s, 0.006, 0.020], p + [0.100 * s, 0.004, 0.070], p + [0.092 * s, -0.012, 0.130], p + [0.052 * s, -0.030, 0.165]]
        t.tabung(J, [0.030, 0.027, 0.021, 0.013, 0.001], [hexa('#5a3a30'), hexa('#3e2622'), hexa('#2a1a1a'), hexa('#7a4a34')], LOGAM, 'Head', 12, sampel=20)
        for k in range(4):
            gelang(t, catmull(J, 20)[2 + 3 * k], 0.029 - 0.0035 * k, 0.0034, '#8a5a40', LOGAM, 'Head', catmull(J, 20)[3 + 3 * k] - catmull(J, 20)[2 + 3 * k], 14, 5)
    p, n = permukaan(t, 0, 1.02, 0.052)
    b, p, u = tongkat(t, '#4a2a22', bawah=1.14, atas=0.56, r=0.0125, bengkok=0.004)
    c = u + Z * 0.076
    for z in (-0.066, 0.066):
        putaran(t, c + Z * z, [(0.0, -0.012), (0.046, -0.010), (0.050, 0.0), (0.046, 0.010), (0.0, 0.012)], '#5a3226', LOGAM, b, 16)
    putaran(t, c, [(0.036, -0.056), (0.036, -0.036), (0.006, 0.0), (0.036, 0.036), (0.036, 0.056)], ['#ff5a3a', '#ff3a24', '#ffb08a', '#8a1c1c', '#5a1414'], NYALA, b, 16)
    for i in range(4):
        a = math.pi / 4 + i * math.pi / 2
        e = np.array([math.cos(a), math.sin(a), 0]) * 0.044
        t.tabung([c + e - Z * 0.066, c + e * 1.12, c + e + Z * 0.066], 0.0050, hexa('#5a3226'), LOGAM, b, 7, sampel=9)
    for s in (-1, 1):
        t.tabung([c + [0.030 * s, 0, 0.074], c + [0.064 * s, 0, 0.100], c + [0.050 * s, 0, 0.150]], [0.012, 0.010, 0.001], hexa('#5a3226'), LOGAM, b, 8, (0, -1, 0), 10)
    t.tabung([c + Z * 0.076, c + Z * 0.160], [0.012, 0.001], hexa('#5a3226'), LOGAM, b, 8)


def paradox(t):
    ungu, terang, gelap = '#33205c', '#8a5ad8', '#160c2c'
    t.lengan(hexa(ungu), 'tiga', 0.010)
    lengan_lebar(t, ungu, terang, gelap, 0.130, panjang=0.260, robek=0.026)
    t.lengan(hexa(ungu), 'siku', 0.004, sarung='#241640')
    t.baju(ungu, 0.008, 0.79)
    # Jubah compang-camping tanpa kaki
    a0 = t.n
    _jubah_boss(t, ungu, None, gelap, 0.10, 0.170, (6, 5, 5, 9, 14), 0.09, 11)
    V = np.concatenate(t.V)
    s = V[a0:]
    az = np.arctan2(s[:, 0], -s[:, 1])
    z1 = 0.10 * t.p['kaki']
    m = halus(0.62, z1, s[:, 2])
    s[:, 2] += m * (0.10 + 0.13 * np.sin(az * 9 + 0.6) + 0.06 * np.sin(az * 21))
    V[a0:] = s
    t.V = [V]
    p0 = t.baris_torso([0.80], 0.0)[0]
    u = np.linspace(0, 1, 9)
    B = np.stack([p0[0] + (0.02 - p0[0]) * u, p0[1] * (1 - 0.92 * u) + 0.03 * np.sin(u * 3.1), p0[2] * (1 - 0.92 * u) + 0.03 * np.sin(u * 3.1), p0[3] + 0.10 * u ** 2], 1)
    r = t.rantai('Asap', [(0, q[3], q[0]) for q in B[[0, 2, 4, 6, 8]]], 'Hips')
    t.selubung(B, -180, 180, hexa(gelap), KAIN, t.bobot_rantai([r], t.bobot_badan, 0.08), 26, 18, 0.006, None, lipat=0.16, n_lipat=7, penuh=True)
    pundak(t, '#2a1a4c', terang, 1.24, 2, duri=2)
    t.sabuk(0.822, '#241640', 0.030, 0.030, None)
    tudung(t, ungu, terang, gelap, 0.080, 60, 0.034)
    q = t.baris_torso([1.165, 1.105, 1.035], [0.030, 0.050, 0.056])
    q[:, 1] += [0.0, 0.026, 0.044]
    t.selubung(q, [9, 12, 20], [351, 348, 340], hexa('#3e2870'), KAIN, t.bobot_badan, 38, 10, 0.009, hexa(terang), 0.009, 'blr', 0.05, 9)
    for z, h in ((1.060, 0.070), (0.950, 0.050), (0.822, 0.056)):
        p, n = permukaan(t, 0, z, 0.062 if z > 1 else 0.036)
        kristal(t, p, h, h * 0.34, '#b46aff', t.bobot_badan, 6)
    # Wajah kristal retak
    c = np.array([0, -0.058, t.z_dagu + 0.44 * t.H])
    kristal(t, c, 0.270, 0.086, '#4a2a86', 'Head', 7, kelas=LOGAM)
    for P in (((-0.004, 0.110), (0.012, 0.060), (-0.014, 0.024), (0.008, -0.030), (-0.004, -0.100)), ((0.012, 0.060), (0.044, 0.030)), ((-0.014, 0.024), (-0.050, 0.044)), ((0.008, -0.030), (0.036, -0.054))):
        t.tabung([c + [x, -0.092 + 0.50 * abs(z) + 0.30 * abs(x), z] for x, z in P], 0.0036, hexa('#e6b8ff'), NYALA, 'Head', 6, sampel=len(P) * 4)
    for s in (-1, 1):
        t.bola(c + [0.034 * s, -0.074, 0.010], (0.021, 0.010, 0.0085), hexa('#f4d8ff'), NYALA, 'Head', 10, 6, rot(0, 16 * s, 0))
    t.buat_kepala = lambda *a, **k: None
    # Kristal melayang di sekitar badan, tiap kristal punya tulang sendiri
    for i in range(8):
        a = 2 * math.pi * (i + 0.5) / 8
        z = 1.06 + 0.26 * math.sin(i * 2.4)
        p = np.array([0.50 * math.sin(a), 0.10 - 0.34 * math.cos(a), t.zt(z)])
        n = f'Orbit_{i}'
        t.tulang[n] = ('UpperChest', tuple(p), tuple(p + Z * 0.08))
        kristal(t, p, 0.15 + 0.05 * (i % 3), 0.030 + 0.008 * (i % 2), '#a45cf4', n, 6, rot(0, 12 * (-1) ** i, 0))


def vega(t):
    putih, biru, perak = '#f0f5ff', '#3fa8ec', '#b4c8e4'
    t.lengan(hexa(putih), 'tiga', 0.006, kerut=False)
    lengan_lebar(t, putih, biru, '#9ad4fa', 0.125, panjang=0.260, lebar_tepi=0.020)
    t.kaki('#dce8fa', 0.12, 0.004, sepatu=dict(warna='#8ab8e8', sol='#4a78b0'))
    t.baju(putih, 0.007, 0.79, 1.110)
    t.selubung(t.baris_torso(np.linspace(1.100, 0.80, 10), 0.012), -30, 30, hexa('#d6e4fa'), KAIN, t.bobot_badan, 14, 12, 0.005, hexa(perak), 0.008, 'lrt')
    for z in (1.055, 0.975, 0.895):
        p, n = permukaan(t, 0, z, 0.022)
        kristal(t, p, 0.050, 0.014, '#5cc8ff', t.bobot_badan, 6)
    t.rok('#7cc4f6', 0.035, 0.170, '#3f98e0', 0.07, 12, 0.82, 0.006, nama='Dalam', n_rantai=9, segmen=4, bentuk=1.1, gembung=0.008, dalam='#3f98e0')
    kain_depan(t, t.baris_rok, putih, perak, 19, 0.016, 0.80, 0.0, 0.07, 12, 0.7)
    t.mantel(putih, biru, 0.030, (26, 22, 18, 30, 46), 0.250, False, 0.018, 0.0, 11, '#8accfa', 0.022, 0.07, ke=1.09, segmen=5)
    t.sabuk(0.822, perak, 0.026, 0.026, None, LOGAM)
    p, n = permukaan(t, 0, 0.822, 0.036)
    kristal(t, p, 0.056, 0.018, '#5cc8ff', t.bobot_badan, 6)
    pundak(t, perak, '#ffffff', 0.92, 2)
    mahkota(t, perak, '#5cc8ff', 5, 0.078)
    b, p, u = tongkat(t, '#7c98c8', bawah=1.16, atas=0.60, r=0.0110, kelas=LOGAM)
    for i in range(3):
        a = 2 * math.pi * i / 3 + 0.5
        d = np.array([math.cos(a), math.sin(a), 0])
        t.tabung([u - Z * 0.05, u + d * 0.040 - Z * 0.01, u + d * 0.062 + Z * 0.050, u + d * 0.044 + Z * 0.090], [0.009, 0.009, 0.007, 0.001], hexa(perak), LOGAM, b, 8, sampel=12)
    c = u + Z * 0.110
    t.bola(c, 0.062, hexa('#58c4ff'), NYALA, b, 22, 14)
    gelang(t, c, 0.098, 0.0044, '#c8ecff', NYALA, b, (0.30, 0.25, 1), 34, 6)
    gelang(t, c, 0.084, 0.0030, '#8ad8ff', NYALA, b, (-0.5, 0.2, 1), 32, 6)


BUSANA = {'Pemain': pemain, 'Oliver': oliver, 'Selin': selin, 'Doran': doran, 'Isolde': isolde, 'Corvin': corvin, 'Thessaly': thessaly, 'Kondektur': kondektur, 'Insinyur': insinyur, 'PenjagaSurya': penjaga_surya,
          'Kesatria': kesatria, 'Pertapa': pertapa, 'Pemimpi': pemimpi, 'Dirigen': dirigen, 'penyanyi': penyanyi, 'Petani': petani, 'Anak': anak, 'ArchivistBram': bram, 'BakerRina': rina, 'Clara': clara,
          'ConductorBima': bima, 'GardenerMaya': maya, 'MasterHendra': hendra, 'Robo': robo, 'Lyra': lyra, 'Malakor': malakor, 'Paradox': paradox, 'Vega': vega}
