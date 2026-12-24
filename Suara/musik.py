# Musik Tense Quest: digubah dengan kode, dimainkan memakai rekaman instrumen asli (VSCO 2 CE, CC0).
# Pakai: TQ_BAHAN=<folder bahan> python musik.py <folder Resources/Audio> [nama lagu ...]
#
# Melodi ditulis dengan derajat nada: "5 1' 7:2 -:1" = nada ke-5, nada 1 satu oktaf di atas, nada 7 dua ketukan, istirahat.
# Koma di belakang angka menurunkan satu oktaf; # dan b menaikkan atau menurunkan setengah nada.
import sys, os
from concurrent.futures import ProcessPoolExecutor
import numpy as np
from alat import *

SKALA = {'mayor': [0, 2, 4, 5, 7, 9, 11], 'minor': [0, 2, 3, 5, 7, 8, 10], 'dorian': [0, 2, 3, 5, 7, 9, 10],
         'lydian': [0, 2, 4, 6, 7, 9, 11], 'harmonik': [0, 2, 3, 5, 7, 8, 11], 'frigia': [0, 1, 3, 5, 7, 8, 10]}
PAN = {'biola': -0.35, 'biola_getar': -0.3, 'biola_pendek': -0.35, 'biola_petik': -0.3, 'biola_alto': 0.15, 'selo': 0.35, 'selo_pendek': 0.35,
       'bas': 0.25, 'bas_petik': 0.2, 'harpa': -0.5, 'suling': -0.1, 'obo': 0.1, 'klarinet': 0.2, 'horn': 0.45, 'trompet': 0.3, 'trombon': 0.4,
       'piano': -0.15, 'glock': 0.35, 'marimba': -0.4, 'organ': 0.0}
PERKUSI = {'gong': ('VSCO 1 Percussion/drums/bass/bdrum_f_1', 1.0), 'gong_besar': ('VSCO 1 Percussion/drums/bass/bdrum_fff_1', 1.0), 'gong_redam': ('VSCO 1 Percussion/drums/bass/bdrum_muted_mf_1', 0.9),
           'tom': ('VSCO 1 Percussion/drums/tenor/tenor_lower/tenor_ff_1', 0.6), 'tom2': ('VSCO 1 Percussion/drums/tenor/tenor_lower/tenor_mf_1', 0.5),
           'simbal': ('VSCO 1 Percussion/varMetal/Cymbals/susp/susp_hit_softmall_f', 0.35), 'simbal_naik': ('VSCO 1 Percussion/varMetal/Cymbals/susp/susp_hit_softmall_roll2_cresc', 0.3),
           'segitiga': ('VSCO 1 Percussion/varMetal/triangle/1/triangle1_hit_pp', 0.12), 'klik': ('VSCO 1 Percussion/varWood/wood_click_mp', 0.28), 'klik2': ('VSCO 1 Percussion/varWood/wood_click3', 0.28),
           'marakas': ('VSCO 1 Percussion/varWood/maraca1', 0.16), 'rebana': ('VSCO 1 Percussion/varWood/tambourine_down_2', 0.2), 'claves': ('VSCO 1 Percussion/varWood/claves_mf', 0.2),
           'besi': ('Percussion/Anvil_Hit1_v2_Sum', 0.3), 'lonceng': ('Percussion/BellTree_Stroke1_v1_Sum', 0.2)}


class Lagu:
    def __init__(s, nada, skala, tempo, bar, akor, ekor=4.0, ayun=0.006):
        s.nada, s.skala, s.tempo, s.bar = nada, SKALA[skala], tempo, bar
        s.akor = akor.split()
        s.panjang = len(s.akor) * bar
        s.ketuk = 60 / tempo
        s.n = int(s.panjang * s.ketuk * SR)
        s.y = np.zeros((s.n + int(ekor * SR), 2))
        s.acak = np.random.default_rng(len(akor) + tempo)
        s.ayun = ayun
        s.giliran = 0

    # ---------- dasar ----------
    def taruh(s, x, ketuk, keras, pan):
        i = int((ketuk * s.ketuk + s.acak.normal(0, s.ayun)) * SR)
        i = max(0, i)
        x = x[:max(0, len(s.y) - i)]
        a = (pan + 1) * np.pi / 4
        s.y[i:i + len(x), 0] += x * keras * np.cos(a)
        s.y[i:i + len(x), 1] += x * keras * np.sin(a)

    def main(s, ins, midi, ketuk, lama, keras=1.0):
        s.giliran += 1
        s.taruh(bunyi(ins, midi, lama * s.ketuk, s.giliran), ketuk, keras * s.acak.uniform(0.9, 1.06), PAN.get(ins, 0))

    def derajat(s, d, oktaf=0):
        geser = 0
        while d and d[-1] in "',#b":
            c, d = d[-1], d[:-1]
            geser += {"'": 12, ',': -12, '#': 1, 'b': -1}[c]
        k = int(d) - 1
        return s.nada + 12 * oktaf + s.skala[k % 7] + 12 * (k // 7) + geser

    def nada_akor(s, bar):
        """'1', '5/7' (bas di 7), '4+' (tambah nada ke-7), '1s' (sus4), '5M' (mayor)."""
        a = s.akor[bar % len(s.akor)]
        a, _, bas = a.partition('/')
        mayor, sus, tujuh = 'M' in a, 's' in a, '+' in a
        k = int(a[0]) - 1
        sk = lambda i: s.skala[i % 7] + 12 * (i // 7)
        t = [sk(k), sk(k + 3 if sus else k + 2), sk(k + 4)]
        if mayor: t[1] = t[0] + 4
        if tujuh: t.append(sk(k + 6))
        b = sk(int(bas) - 1) if bas else t[0]
        return [s.nada + x for x in t], s.nada + b

    def rapat(s, bar, bawah, atas):
        """Semua nada akor di dalam rentang."""
        t, _ = s.nada_akor(bar)
        return sorted({m for x in t for m in range(x % 12, 128, 12) if bawah <= m <= atas})

    # ---------- pola ----------
    def lagukan(s, ins, teks, mulai_bar=0, oktaf=0, keras=1.0, sambung=1.0):
        t = mulai_bar * s.bar
        for tok in teks.split():
            if tok == '|': continue
            d, _, l = tok.partition(':')
            l = float(l) if l else 1.0
            if d != '-': s.main(ins, s.derajat(d, oktaf), t, l * sambung, keras)
            t += l

    def hampar(s, ins, bars, bawah, atas, suara=3, keras=0.5, tiap=1):
        """Akor panjang; suara berpindah ke nada terdekat supaya alirannya halus."""
        lalu = None
        for b in bars:
            if (b - bars[0]) % tiap: continue
            calon = s.rapat(b, bawah, atas)
            if lalu is None: pilih = calon[-suara:] if len(calon) >= suara else calon
            else:
                pilih = []
                for v in lalu:
                    c = min((x for x in calon if x not in pilih), key=lambda x: abs(x - v), default=None)
                    if c is not None: pilih.append(c)
            lalu = pilih
            for m in pilih: s.main(ins, m, b * s.bar, s.bar * tiap * 1.04, keras)

    def petikan(s, ins, bars, bawah, atas, pola, langkah=0.5, keras=0.8, lama=None):
        """pola: angka = nomor nada akor dari bawah, titik = diam."""
        for b in bars:
            c = s.rapat(b, bawah, atas)
            i = 0
            t = 0.0
            while t < s.bar - 1e-6:
                p = pola[i % len(pola)]
                if p != '.':
                    k = int(p, 16)
                    m = c[k % len(c)] + 12 * (k // len(c)) if k >= len(c) else c[k]
                    s.main(ins, m, b * s.bar + t, lama or langkah, keras * (1.12 if t % 1 == 0 else 0.92))
                i += 1
                t += langkah

    def bas(s, ins, bars, irama, bawah=36, keras=1.0):
        """irama: 'ketukan:lama:derajat' dipisah spasi; derajat 1, 5, atau 8."""
        pola = [tuple(float(x) for x in p.split(':')) for p in irama.split()]
        for b in bars:
            _, r = s.nada_akor(b)
            m = bawah + (r - bawah) % 12
            for t, l, d in pola: s.main(ins, m + {1: 0, 5: 7, 8: 12}[int(d)], b * s.bar + t, l, keras)

    def pukul(s, nama, bars, pola, langkah=0.5, keras=1.0, geser=0, pan=0.0):
        """pola: X keras, x biasa, o pelan, titik diam."""
        path, v = PERKUSI[nama]
        x = potong(muat('vsco/' + path + '.wav'), 5.0, 1.0) * v
        if geser: x = nada(x, geser)
        for b in bars:
            for i in range(int(round(s.bar / langkah))):
                c = pola[i % len(pola)]
                if c != '.': s.taruh(x, b * s.bar + i * langkah, keras * {'X': 1.0, 'x': 0.65, 'o': 0.35}[c] * s.acak.uniform(0.92, 1.05), pan)

    def sintetis(s, bars, pola, langkah, bawah, keras=0.3, terang=1400):
        """Bas denyut elektronik untuk dunia masa depan."""
        for b in bars:
            _, r = s.nada_akor(b)
            m = bawah + (r - bawah) % 12
            for i in range(int(round(s.bar / langkah))):
                c = pola[i % len(pola)]
                if c == '.': continue
                f = 440 * 2 ** ((m + (12 if c == '8' else 7 if c == '5' else 0) - 69) / 12)
                n = int(langkah * s.ketuk * 0.92 * SR)
                t = np.arange(n) / SR
                x = signal.sawtooth(2 * np.pi * f * t) + signal.sawtooth(2 * np.pi * f * 1.006 * t)
                x = saring(x, None, terang * (1.3 if i % 4 == 0 else 1)) * np.exp(-t / 0.18) * 0.18
                s.taruh(pudar(x, 0.003, 0.02), b * s.bar + i * langkah, keras, 0.1 * (-1) ** i)

    # ---------- hasil ----------
    def selesai(s, rms=0.10, basah=0.33, ruang=2.2, ulang=True):
        y = s.y
        h = gema_stereo(saring(y, 160), ruang) * basah
        n = max(len(y), len(h))
        z = np.zeros((n, 2))
        z[:len(y)] += y * 0.85
        z[:len(h)] += h
        if ulang:
            # Ekor gema dilipat ke awal: putaran lagu tidak punya jahitan.
            w = z[:s.n].copy()
            sisa = z[s.n:]
            while len(sisa):
                k = min(len(sisa), s.n)
                w[:k] += sisa[:k]
                sisa = sisa[k:]
            z = w
        z = saring(z, 32)
        if rms is None: return z
        return ratakan(z / np.abs(z).max() * 0.6, rms, 0.88)


# Tema utama Tense Quest (8 bar, 4/4): muncul di menu, kemenangan, duel, dan penutup dengan warna berbeda.
TEMA = "5:1 1':1.5 2':.5 3':1 | 2':1 1':1 6:2 | 4:1 6:1.5 1':.5 6:1 | 5:4 | 5:1 1':1.5 2':.5 3':1 | 5':1 3':1 1':2 | 2':1 1':1 7:1 2':1 | 1':4"


def R(a, b): return range(a, b)


def menu():
    l = Lagu(62, 'mayor', 80, 4, "1 6 4 5 1 1/3 5 1 1 6 4 5 1 1/3 5 1 6 4 1 5 6 4 2+ 5s 1 6 4 5 1 1/3 5 1")
    l.petikan('harpa', R(0, 32), 50, 86, '0246354a', 0.5, 0.75, 1.6)
    l.hampar('biola_alto', R(0, 32), 52, 72, 3, 0.34)
    l.bas('bas', R(4, 32), "0:4:1", 36, 0.55)
    l.lagukan('suling', TEMA, 0, 0, 0.62)
    l.lagukan('glock', TEMA, 8, 1, 0.34)
    l.lagukan('biola', TEMA, 8, 0, 0.55)
    l.lagukan('obo', "6:3 5:1 | 4:2 6:2 | 5:3 3:1 | 2:4 | 6:3 1':1 | 1':2 6:2 | 4:2 6:2 | 5:4", 16, 0, 0.6)
    l.hampar('horn', R(16, 24), 50, 67, 2, 0.3)
    l.lagukan('biola', TEMA, 24, 0, 0.62)
    l.lagukan('selo', TEMA, 24, -1, 0.42)
    l.lagukan('suling', TEMA, 24, 1, 0.3)
    l.pukul('segitiga', R(0, 32), 'x.......', 0.5, 0.8, pan=0.5)
    l.pukul('simbal_naik', [23], 'x', 4, 0.5)
    l.pukul('klik', R(8, 24), 'o.o.o.o.', 0.5, 0.5, pan=-0.3)
    return l.selesai(0.095, 0.38, 2.6)


A_PRESENT = "1 4 1 5 6 4 2 5 1 4 1 5 6 4 5 1 4 5 3 6 4 5 1 1 4 5 3 6 2 4 5 5"


def present():
    l = Lagu(67, 'mayor', 104, 4, A_PRESENT)
    l.petikan('biola_petik', R(0, 32), 55, 79, '0.2.1.3.', 0.5, 0.75)
    l.bas('bas_petik', R(0, 32), "0:1:1 2:1:5", 36, 0.95)
    l.pukul('klik', R(0, 32), 'x.o.', 0.5, 0.75, pan=-0.4)
    l.pukul('klik2', R(0, 32), '.o.x', 0.5, 0.6, pan=0.4)
    a = "3:1 5:1 1':1 5:1 | 6:1.5 5:.5 4:2 | 3:1 5:1 1':1 3':1 | 2':3 -:1 | 1':1 7:1 6:1 3:1 | 6:1.5 5:.5 4:1 6:1 | 5:1 4:1 2:1 4:1 | 5:3 -:1"
    b = "3:1 5:1 1':1 5:1 | 6:1.5 5:.5 4:2 | 3:1 5:1 1':1 3':1 | 2':3 -:1 | 1':1 7:1 6:1 3:1 | 6:1.5 5:.5 4:1 6:1 | 7:1 6:1 5:1 7:1 | 1':3 -:1"
    l.lagukan('klarinet', a, 0, 0, 0.6, 0.94)
    l.lagukan('suling', b, 8, 0, 0.55, 0.94)
    l.lagukan('marimba', b, 8, 0, 0.5)
    c = "6:2 1':2 | 2':1.5 1':.5 7:2 | 5:1 7:1 3':2 | 1':3 7:1 | 6:2 1':1 4':1 | 3':1 2':1 7:2 | 1':3 5:1 | 5:4 | 6:2 1':2 | 2':1.5 3':.5 2':2 | 7:1 3':1 5':2 | 3':3 1':1 | 4':1 3':1 2':1 1':1 | 6:2 1':2 | 7:4 | 2':3 -:1"
    l.lagukan('biola', c, 16, 0, 0.5)
    l.lagukan('glock', c, 16, 1, 0.2)
    l.hampar('biola_alto', R(8, 32), 55, 72, 3, 0.3)
    l.hampar('selo', R(16, 32), 43, 60, 2, 0.32)
    l.petikan('harpa', R(16, 32), 55, 86, '02463542', 0.5, 0.42, 1)
    l.pukul('marakas', R(16, 32), 'x.o.x.oo', 0.5, 0.7, pan=0.5)
    return l.selesai(0.09, 0.28, 1.7)


def present_tempur():
    l = Lagu(67, 'mayor', 104, 4, A_PRESENT)
    b = R(0, 32)
    l.petikan('selo_pendek', b, 43, 60, '0010021001002313', 0.25, 0.85)
    l.petikan('biola_pendek', b, 62, 79, '..2...2...1...3.', 0.25, 0.7)
    l.pukul('tom', b, 'X..x..x.X..x.xx.', 0.25, 0.9, pan=-0.2)
    l.pukul('gong', b, 'X.......x.......', 0.25, 0.8)
    l.pukul('rebana', b, '....x.......x...', 0.25, 0.9, pan=0.4)
    l.hampar('horn', b, 50, 67, 2, 0.4)
    return l.selesai(0.10, 0.25, 1.7)


A_PAST = "1 1 7 7 4 4 1 1 1 1 7 7 4 5 1 1 3 7 4 1 3 7 4 5 6 7 1 1 6 7 5 5"


def past():
    l = Lagu(62, 'dorian', 66, 3, A_PAST)
    b = R(0, 32)
    l.petikan('harpa', b, 45, 79, '024354', 0.5, 0.8, 1.5)
    l.hampar('selo', b, 38, 57, 2, 0.42)
    l.hampar('biola_alto', R(8, 32), 53, 70, 2, 0.32)
    m = "5:1.5 6:.5 5:1 | 4:1 3:1 2:1 | 4:1.5 3:.5 2:1 | 7,:2 -:1 | 1:1 4:1 6:1 | 5:1.5 4:.5 2:1 | 3:1 2:.5 1:.5 7,:1 | 1:2 -:1"
    l.lagukan('obo', m, 0, 0, 0.62)
    l.lagukan('suling', m, 8, 1, 0.42)
    l.lagukan('klarinet', m, 8, 0, 0.4)
    c = "5:1 7:1 1':1 | 2':1.5 1':.5 7:1 | 6:1 4:1 6:1 | 5:3 | 5:1 7:1 3':1 | 2':1.5 1':.5 7:1 | 6:1 1':1 2':1 | 7:3 | 1':1.5 7:.5 6:1 | 7:1.5 6:.5 4:1 | 5:1 3:1 5:1 | 1:3 | 1':1.5 2':.5 3':1 | 2':1 7:1 4:1 | 5:3 | 5:2 -:1"
    l.lagukan('biola', c, 16, 0, 0.52)
    l.lagukan('horn', c, 24 - 8, -1, 0.26)
    l.pukul('tom2', R(8, 32), 'x...o.', 0.5, 0.55, pan=-0.2)
    l.pukul('gong_redam', R(16, 32), 'x.....', 0.5, 0.6)
    l.pukul('segitiga', b, '...x..', 0.5, 0.6, pan=0.5)
    return l.selesai(0.09, 0.4, 3.0)


def past_tempur():
    l = Lagu(62, 'dorian', 66, 3, A_PAST)
    b = R(0, 32)
    l.petikan('selo_pendek', b, 38, 57, '010201010203', 0.25, 0.9)
    l.petikan('biola_pendek', b, 62, 77, '2.12.12.1231', 0.25, 0.65)
    l.pukul('tom', b, 'X..X..x.xx.x', 0.25, 0.95, pan=-0.2)
    l.pukul('gong', b, 'X.....x.....', 0.25, 0.9)
    l.pukul('besi', b, '......x.....', 0.25, 0.4, pan=0.4)
    l.hampar('trombon', b, 38, 55, 2, 0.42)
    return l.selesai(0.10, 0.3, 2.4)


A_FUTURE = "6 6 5 2 1 1 5 5 6 6 5 2 1 1 5 5 4 5 6 6 4 5 1 1 4 5 6 3 4 4 5 5"


def future():
    l = Lagu(64, 'lydian', 112, 4, A_FUTURE)
    b = R(0, 32)
    l.petikan('piano', b, 59, 88, '0213243546352413', 0.25, 0.42, 0.4)
    l.sintetis(b, '1...1.5.1...8.5.', 0.25, 33, 0.8, 900)
    l.hampar('biola_getar', b, 59, 76, 2, 0.24, 2)
    m = "3:3 5:1 | 2':3 1':1 | 7:2 5:2 | 6:4 | 3:3 5:1 | 3':3 2':1 | 2':2 7:2 | 5:4"
    l.lagukan('glock', m, 0, 1, 0.42)
    l.lagukan('suling', m, 8, 0, 0.46)
    l.lagukan('glock', m, 8, 1, 0.26)
    c = "6:1.5 1':.5 4':2 | 3':1.5 2':.5 7:2 | 1':1.5 2':.5 3':2 | 5':4 | 6:1.5 1':.5 4':2 | 5':1.5 4':.5 2':2 | 3':4 | 1':4 | 6:2 1':2 | 7:2 2':2 | 1':2 3':2 | 7:3 5:1 | 1':4 | 6:4 | 5:4 | 7:3 -:1"
    l.lagukan('biola', c, 16, 0, 0.5)
    l.hampar('biola_alto', R(16, 32), 55, 72, 3, 0.28)
    l.hampar('horn', R(16, 32), 50, 66, 2, 0.24)
    l.pukul('marakas', R(4, 32), 'o.x.o.xo', 0.25, 0.7, pan=0.45)
    l.pukul('klik', R(8, 32), '....x.......x..o', 0.25, 0.6, pan=-0.4)
    l.pukul('gong_redam', R(8, 32), 'x.........x.....', 0.25, 0.7)
    return l.selesai(0.09, 0.34, 2.4)


def future_tempur():
    l = Lagu(64, 'lydian', 112, 4, A_FUTURE)
    b = R(0, 32)
    l.sintetis(b, '1.1.8.1.1.5.8.5.', 0.25, 33, 1.1, 1900)
    l.petikan('biola_pendek', b, 64, 81, '0120312001203123', 0.25, 0.7)
    l.pukul('gong_redam', b, 'X...X...X...X.x.', 0.25, 1.0)
    l.pukul('tom', b, '....X.......X..x', 0.25, 0.8, pan=0.2)
    l.pukul('rebana', b, '..x...x...x...xx', 0.25, 0.7, pan=-0.4)
    l.hampar('trombon', b, 40, 57, 2, 0.36)
    return l.selesai(0.10, 0.24, 1.8)


A_LOST = "1 1 6 1/5 4 4 5M 5M 1 1 6 1/5 2 2 5M 5M 1 1 4 1 4 5M 5M 5M 1 1 1 6 4 5M 1 1"


def lost():
    l = Lagu(61, 'harmonik', 72, 4, A_LOST)
    b = R(0, 32)
    l.petikan('piano', b, 49, 85, '0.2.4.3.1.5.', 0.5, 0.5, 2)
    l.hampar('organ', b, 49, 68, 3, 0.26, 2)
    l.hampar('biola_getar', R(8, 32), 61, 80, 2, 0.24, 2)
    l.bas('bas', b, "0:4:1", 30, 0.55)
    m = "5:3 4:1 | 3:3 1:1 | 6:2 1':1 6:1 | 5:4 | 4:3 6:1 | 1':2 6:2 | 7:3 5:1 | 5:4"
    l.lagukan('klarinet', m, 0, 0, 0.45)
    l.lagukan('glock', m, 8, 1, 0.3)
    l.lagukan('obo', m, 8, 0, 0.42)
    # Tema utama yang diingat setengah: nadanya sama, tetapi jatuh di minor dan tertinggal.
    t = "-:1 5:1 1':1.5 2':.5 | 3':4 | 2':1 1':1 6:2 | 5:4 | -:1 4:1 6:2 | -:1 7:3 | 5:4 | -:4 | -:1 5:1 1':1.5 2':.5 | 3':4 | 5':2 3':2 | 1':4 | 2':2 1':2 | 7:4 | 1':4 | -:4"
    l.lagukan('biola', t, 16, 0, 0.45)
    l.lagukan('selo', t, 16, -1, 0.35)
    l.pukul('lonceng', [0, 8, 16, 24], 'x...', 1, 0.7, pan=-0.3)
    l.pukul('segitiga', b, '.....x..', 0.5, 0.7, pan=0.5)
    return l.selesai(0.085, 0.5, 3.4)


def lost_tempur():
    l = Lagu(61, 'harmonik', 72, 4, A_LOST.replace('7', '3'))
    b = R(0, 32)
    l.petikan('selo_pendek', b, 37, 56, '0010010200100123', 0.25, 0.95)
    l.petikan('biola_pendek', b, 61, 80, '..3..2..3..2.1.2', 0.25, 0.7)
    l.pukul('gong', b, 'X.....x...X.....', 0.25, 0.95)
    l.pukul('tom', b, 'x.xX..x.x.xX.xxx', 0.25, 0.7, pan=-0.2)
    l.pukul('besi', b, '........x.......', 0.25, 0.4, pan=0.4)
    l.hampar('trombon', b, 37, 54, 2, 0.45)
    return l.selesai(0.10, 0.32, 2.6)


def duel():
    l = Lagu(64, 'minor', 144, 4, "1 7 6 3 1 3 4 5M 1 7 6 3 4 5M 1 1 6 7 1 3 6 7 5M 5M 6 7 1 3 4 5M 1 1")
    b = R(0, 32)
    l.petikan('selo_pendek', b, 40, 59, '01020102', 0.5, 0.95)
    l.petikan('biola_pendek', b, 59, 76, '0212031202120312', 0.25, 0.55)
    l.bas('bas', b, "0:1.5:1 1.5:.5:1 2:1:5 3:1:1", 28, 0.6)
    l.pukul('gong', b, 'X..x..x.', 0.5, 0.95)
    l.pukul('tom', b, 'X.xxX.xxX.xxXxxx', 0.25, 0.55, pan=-0.25)
    l.pukul('rebana', b, '..X...X.', 0.5, 0.7, pan=0.35)
    l.pukul('simbal', [0, 8, 16, 24], 'X...', 1, 0.8)
    l.lagukan('horn', "5:1 1':1.5 2':.5 3':1 | 2':1 1':1 7:2 | 1':1 3':1 6:2 | 7:3 5:1 | 5:1 1':1.5 2':.5 3':1 | 5':2 3':2 | 4':1 3':1 2':1 1':1 | 7#:4", 0, -1, 0.6)
    l.lagukan('biola', "5:1 1':1.5 2':.5 3':1 | 2':1 1':1 7:2 | 1':1 3':1 6:2 | 7:3 5:1 | 4':1 3':1 2':1 1':1 | 7#:2 2':2 | 1':4 | -:4", 8, 0, 0.55)
    l.lagukan('trompet', "1':3 6:1 | 2':3 7:1 | 3':2 1':2 | 5':4 | 1':3 6:1 | 2':2 4':2 | 7#:4 | 5:4 | 1':3 6:1 | 2':3 7:1 | 3':2 5':2 | 7':4 | 6':2 4':2 | 5':2 7#:2 | 1':4 | -:4", 16, 0, 0.42)
    l.petikan('glock', R(16, 32), 76, 100, '3.2.1.2.', 0.5, 0.25)
    l.hampar('horn', R(16, 32), 47, 64, 2, 0.32)
    return l.selesai(0.105, 0.26, 1.8)


def malakor(cepat=False):
    l = Lagu(62 if cepat else 60, 'harmonik', 160 if cepat else 128, 4, "1 6 4 5M 1 1 4 5M 6 4 1 5M 6 4 5M 5M 1 5M 4 5M 1 4 5M 1 1 1 6 5M 4 5M 1 1")
    b = R(0, 32)
    l.hampar('organ', b, 48, 72, 4, 0.42)
    l.bas('trombon', b, "0:1.5:1 2:1:1 3:.9:5", 34, 0.75)
    l.petikan('selo_pendek', b, 36, 55, '0001000200010003' if cepat else '0.01.002', 0.25 if cepat else 0.5, 1.0)
    l.pukul('gong_besar', b, 'X...x...' if not cepat else 'X..xX.x.', 0.5, 0.7)
    l.pukul('tom', b, 'x..x..x.' if not cepat else 'X.xxX.xxX.xxXxXx', 0.5 if not cepat else 0.25, 0.75, pan=-0.2)
    l.pukul('besi', b, '..x...x.', 0.5, 0.5, pan=0.4)
    l.lagukan('horn', "1:2 3:1 5:1 | 6:3 5:1 | 4:2 1':2 | 7:4 | 1:2 3:1 5:1 | 1':3 7:1 | 6:2 4:2 | 5:4", 0, 0, 0.55)
    l.lagukan('trompet', "1':3 6:1 | 4':3 1':1 | 3':2 5':2 | 2':4 | 1':3 6:1 | 4':2 6':2 | 5':4 | 7:4", 8, 0, 0.42)
    l.lagukan('biola', "5:1 1':1.5 2':.5 3':1 | 2':1 1':1 5:2 | 6:1 1':1 4':2 | 7:4 | 3':1.5 2':.5 1':2 | 4':2 6':2 | 5':2 7:2 | 1':4", 16, 0, 0.6)
    l.lagukan('horn', "1':2 5:2 | 3':2 1':2 | 6:2 4':2 | 7:4 | 4':1 3':1 2':1 1':1 | 7:2 2':2 | 1':4 | 1':3 -:1", 24, -1, 0.6)
    l.petikan('biola_pendek', R(16, 32), 60, 79, '3210321032103210' if cepat else '3.2.1.2.', 0.25 if cepat else 0.5, 0.6)
    l.pukul('simbal', [0, 8, 16, 24], 'X...', 1, 0.8)
    return l.selesai(0.105, 0.36, 2.8)


def vega():
    l = Lagu(66, 'minor', 138, 4, "1 5 6 6 3 3 7 7 1 5 6 6 4 4 5 5M 6 7 1 1 6 7 3 3 6 7 1 5 6 6 5M 5M")
    b = R(0, 32)
    l.sintetis(b, '1.118.115.118.58', 0.25, 30, 1.25, 1700)
    l.petikan('piano', b, 54, 85, '0314253614253647', 0.25, 0.42, 0.3)
    l.petikan('biola_pendek', R(8, 32), 66, 83, '2..2..2.2..2..3.', 0.25, 0.75)
    l.pukul('gong_redam', b, 'X...X...X...X..x', 0.25, 1.1)
    l.pukul('claves', b, '..x..x....x..x..', 0.25, 0.7, pan=0.4)
    l.pukul('marakas', b, 'x.xxx.xx', 0.25, 0.7, pan=-0.4)
    l.pukul('tom', R(16, 32), '....X..x....X.xx', 0.25, 0.8)
    l.lagukan('glock', "5:1 1':1.5 2':.5 3':1 | 2':1 1':1 5:2 | 6:1 1':1.5 2':.5 3':1 | 1':4 | 5:1 7:1.5 1':.5 2':1 | 3':2 5':2 | 4':1 2':1 7:2 | 2':4", 0, 1, 0.42)
    l.lagukan('trompet', "5:1 1':1.5 2':.5 3':1 | 2':1 1':1 5:2 | 6:1 1':1.5 2':.5 3':1 | 1':4 | 4':1 3':1 1':2 | 6:2 1':2 | 7:2 2':2 | 7#:4", 8, 0, 0.45)
    l.lagukan('biola', "1':3 3':1 | 2':3 4':1 | 5':2 3':2 | 1':4 | 1':3 3':1 | 2':2 4':2 | 5':4 | 7':4 | 6':3 5':1 | 4':3 2':1 | 3':4 | 2':4 | 1':2 3':2 | 6':2 4':2 | 5':4 | 7#:4", 16, 0, 0.55)
    l.hampar('horn', R(16, 32), 49, 66, 3, 0.32)
    return l.selesai(0.10, 0.24, 1.6)


def paradox():
    l = Lagu(59, 'harmonik', 152, 7, "1 6 4 5M 1 6 2 5M 6 3 4 5M 1 4 5M 1")
    b = R(0, 16)
    l.petikan('selo_pendek', b, 35, 54, '01020130102123', 0.5, 1.0)
    l.petikan('biola_pendek', b, 59, 78, '2.13.2.13.2313', 0.5, 0.7)
    l.bas('bas', b, "0:2:1 2:2:5 4:1.5:1 5.5:1.5:1", 28, 0.7)
    l.hampar('organ', b, 47, 71, 3, 0.36)
    l.pukul('gong_besar', b, 'X...x...X..x..', 0.5, 0.7)
    l.pukul('tom', b, '..x.X.x.x.X.xx', 0.5, 0.75, pan=-0.25)
    l.pukul('besi', b, '....x.......x.', 0.5, 0.45, pan=0.4)
    l.pukul('simbal', [0, 4, 8, 12], 'X......', 1, 0.8)
    l.lagukan('horn', "5:2 1':4 2':1 | 3':4 1':3 | 2':2 1':2 6:3 | 5:4 7:3 | 5:2 1':4 2':1 | 3':4 6':3 | 4':2 2':2 1':3 | 7:7", 0, 0, 0.5)
    l.lagukan('trompet', "6:2 1':2 3':3 | 5':4 3':3 | 4':2 3':2 1':3 | 2':4 7:3 | 1':4 5':3 | 4':2 6':2 4':3 | 5':4 7:3 | 1':7", 8, 0, 0.45)
    l.lagukan('biola', "6':2 1'':2 6':3 | 5':4 3':3 | 6':2 4':2 1':3 | 2':4 7:3 | 1':4 5':3 | 4':2 6':2 4':3 | 5':4 7:3 | 1':7", 8, 0, 0.42)
    l.petikan('glock', R(8, 16), 71, 100, '3.2.1.0.1.2.3.', 0.5, 0.28)
    l.petikan('piano', b, 47, 83, '0.4.2.5.1.4.3.', 0.5, 0.45, 0.4)
    return l.selesai(0.105, 0.36, 2.6)


def kemenangan():
    l = Lagu(60, 'mayor', 116, 4, "1 4 5 1 4 1", ekor=5)
    for ins, o, k in (('trompet', 0, 0.55), ('horn', -1, 0.5), ('biola', 1, 0.4)):
        l.lagukan(ins, "5:.5 5:.5 1':1.5 2':.5 3':1 | 4':1 3':1 6:2 | 7:1 2':1 5':2 | 5':4 | 6':1.5 5':.5 4':2 | 5':4", 0, o, k)
    l.hampar('horn', R(0, 6), 48, 64, 3, 0.36)
    l.hampar('trombon', R(0, 6), 36, 52, 2, 0.36)
    l.petikan('harpa', R(0, 6), 48, 91, '0246899a', 0.5, 0.8, 1.2)
    l.petikan('biola_pendek', R(0, 6), 60, 76, '0123', 0.25, 0.45)
    l.pukul('gong', R(0, 6), 'X...x.x.', 0.5, 0.9)
    l.pukul('tom', R(0, 6), 'x.xxX.xx', 0.5, 0.5)
    l.pukul('simbal', [0, 3, 5], 'X...', 1, 0.9)
    l.lagukan('glock', "-:16 5:.5 1':.5 3':.5 5':.5 1'':2 | -:4", 0, 1, 0.4)
    return l.selesai(0.10, 0.35, 2.4, ulang=False)


def peta_waktu():
    l = Lagu(65, 'lydian', 72, 4, "1 2M 1 2M 6 3 4 5 1 2M 1 2M 6 3 4 1")
    b = R(0, 16)
    l.petikan('harpa', b, 53, 89, '02468643', 0.5, 0.75, 1.8)
    l.hampar('biola', b, 60, 77, 2, 0.3)
    l.hampar('selo', b, 41, 58, 2, 0.34)
    l.lagukan('glock', "5:1 1':1.5 2':.5 3':1 | 2':4 | 5:1 1':1 5':2 | 4':4 | 3':2 1':2 | 7:2 5:2 | 6:2 1':2 | 7:4", 0, 1, 0.34)
    l.lagukan('klarinet', "5:1 1':1.5 2':.5 3':1 | 2':4 | 5:1 1':1 5':2 | 4':4 | 3':2 1':2 | 7:2 5:2 | 6:1 5:1 3:2 | 1:4", 8, 0, 0.45)
    l.pukul('klik', b, 'x.x.x.x.', 0.5, 0.55, pan=-0.35)
    l.pukul('klik2', b, '.x.x.x.x', 0.5, 0.4, pan=0.35)
    l.pukul('lonceng', [0, 8], 'x...', 1, 0.5)
    return l.selesai(0.085, 0.45, 3.0)


def ending():
    l = Lagu(62, 'mayor', 72, 4, "1 6 4 5 1 1/3 5 1 1 6 4 5 1 1/3 5 1 4 5 3 6 4 5 1 1 1 6 4 5 1 1/3 5 1")
    l.petikan('piano', R(0, 32), 50, 81, '02413524', 0.5, 0.6, 1.4)
    l.lagukan('piano', TEMA, 0, 0, 0.8)
    l.lagukan('selo', TEMA, 8, -1, 0.6)
    l.hampar('biola_alto', R(8, 32), 54, 72, 3, 0.32)
    l.lagukan('biola', "6:2 1':1 4':1 | 3':2 2':2 | 7:2 5':2 | 3':4 | 6:2 1':1 4':1 | 2':2 5':2 | 5':4 | 3':4", 16, 0, 0.58)
    l.hampar('horn', R(16, 32), 50, 67, 3, 0.32)
    l.bas('bas', R(8, 32), "0:4:1", 36, 0.6)
    for ins, o, k in (('biola', 0, 0.62), ('suling', 1, 0.4), ('trompet', 0, 0.3), ('glock', 1, 0.24)):
        l.lagukan(ins, TEMA, 24, o, k)
    l.petikan('harpa', R(16, 32), 50, 91, '02468a86', 0.5, 0.6, 1.5)
    l.pukul('simbal_naik', [15, 23], 'x', 4, 0.6)
    l.pukul('gong', [16, 24], 'X...', 1, 0.6)
    return l.selesai(0.095, 0.4, 2.8)


LAGU = {'MenuUtama': menu, 'Eksplorasi': present, 'EksplorasiPast': past, 'EksplorasiFuture': future, 'EksplorasiLost': lost,
        'Eksplorasi_Tempur': present_tempur, 'EksplorasiPast_Tempur': past_tempur, 'EksplorasiFuture_Tempur': future_tempur, 'EksplorasiLost_Tempur': lost_tempur,
        'Duel': duel, 'DuelMalakor': malakor, 'DuelMalakorFase2': lambda: malakor(True), 'DuelVega': vega, 'DuelParadox': paradox,
        'Kemenangan': kemenangan, 'PetaWaktu': peta_waktu, 'Ending': ending}


def garap(nama):
    x = LAGU[nama]()
    tulis_ogg(os.path.join(sys.argv[1], 'Musik', nama + '.ogg'), x, mutu=0.4)
    a = np.abs(x) > 0.01
    return f'{nama}: {len(x) / SR:.1f} detik, keras {np.sqrt((x[a] ** 2).mean()):.3f}, puncak {np.abs(x).max():.2f}'


if __name__ == '__main__':
    pilih = sys.argv[2:] or list(LAGU)
    with ProcessPoolExecutor(5) as ex:
        for s in ex.map(garap, pilih): print(s, flush=True)
