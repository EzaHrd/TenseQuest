# Resep efek suara dan suara alam. Pakai: TQ_BAHAN=<folder rekaman CC0> python efek.py <folder Resources/Audio> [tempur = hanya suara pertarungan]
import os, sys
import numpy as np
from alat import *

O1, O2, O3, O4, O5, O6 = 'oga/100-CC0-SFX_0/**/', 'oga/100-CC0-wood-metal-SFX/**/', 'oga/80-CC0-creature-SFX_0/**/', 'oga/sfx_breaking_and_falling/**/bfh1_', 'oga/sfx_loops/**/', 'oga/water-splash-slime-sfx/**/'
RPG, SCI, AYUN, SIHIR, JEJAK = 'alam/rpg/isi/**/', 'alam/scifi/isi/**/', 'alam/ayun/isi/**/swish-', 'alam/sihir', 'alam/jejak/isi/**/flac/Fantozzi-'
SFX, AMBIEN = {}, {}


def petik(nama, daftar, jarak=0.07, lama=0.9, keras=1.0):
    return campur(*[(bunyi(nama, m, lama), i * jarak, keras * (0.8 + 0.2 * i / max(1, len(daftar) - 1))) for i, m in enumerate(daftar)])


def kilau(detik, benih, dasar=2200, n=14):
    """Serpihan denting kecil yang berjatuhan."""
    r = np.random.default_rng(benih)
    l = []
    for _ in range(n):
        f = dasar * 2 ** (r.choice([0, 2, 4, 7, 9, 12, 14, 16]) / 12)
        t = np.arange(int(0.35 * SR)) / SR
        l.append((np.sin(2 * np.pi * f * t) * np.exp(-t / r.uniform(0.04, 0.12)), r.uniform(0, detik) ** 1.0, r.uniform(0.15, 0.5)))
    return campur(*l)


def dentam(f=70, detik=0.5, tau=0.14):
    return luruh(sapu(f * 2.2, f, detik, lengkung=0.35), tau)


def desau(detik, f0, f1, benih=1):
    """Angin sapuan: desis yang disaring bergerak dari f0 ke f1."""
    x = desis(detik, benih)
    b = 12
    n = len(x)
    y = np.zeros(n)
    w = np.hanning(2 * n // b + 2)
    for i in range(b + 1):
        c = int(i * n / b)
        f = f0 * (f1 / f0) ** (i / b)
        s = saring(x, f * 0.7, min(f * 1.4, 18000))
        lo, hi = max(0, c - len(w) // 2), min(n, c + len(w) // 2)
        y[lo:hi] += s[lo:hi] * w[lo - c + len(w) // 2: hi - c + len(w) // 2]
    return y * np.hanning(n) ** 0.6


def varian(nama, *isi, rms=0.17):
    for i, x in enumerate(isi):
        SFX[nama + ('' if i == 0 else f'_{i + 1}')] = (x, rms)


def buat_sfx():
    m = muat
    # Langkah per permukaan, beberapa varian supaya tidak terdengar seperti mesin.
    varian('Langkah', *[campur((m(JEJAK + f'Stone{s}.flac'), 0, 0.9), (luruh(saring(desis(0.12, i), 90, 900), 0.03), 0, 0.5)) for i, s in enumerate(['L1', 'R1', 'L2', 'R2', 'L3', 'R3'])], rms=0.12)
    varian('LangkahRumput', *[campur((nada(m(f'langkah/isi/leaves0{1 + i % 2}.ogg'), g), 0, 0.55), (nada(m(JEJAK + f'Sand{s}.flac'), g - 1), 0, 0.6)) for i, (g, s) in enumerate([(-3, 'L1'), (-1, 'R1'), (0, 'L2'), (-4, 'R2'), (1, 'L3')])], rms=0.11)
    varian('LangkahPasir', *[campur((m(JEJAK + f'Sand{s}.flac'), 0, 0.9), (nada(m('langkah/isi/mud02.ogg'), g), 0, 0.35)) for g, s in [(-2, 'L1'), (0, 'R1'), (1, 'L2'), (-3, 'R3'), (2, 'L3')]], rms=0.11)
    varian('LangkahKayu', *[nada(m(f'langkah/isi/wood0{i}.ogg'), g) for i, g in [(1, 0), (2, 0), (3, 0), (1, -2), (2, 2)]], rms=0.13)
    varian('LangkahAir', *[campur((nada(m(O6 + f'splash_{i}.ogg'), 2), 0, 0.7), (m('langkah/isi/mud02.ogg'), 0, 0.5)) for i in ('09', '10', '14')], rms=0.12)
    # Benturan benda lepas menurut bahannya.
    varian('Benturan', campur((m(O4 + 'hit_02.ogg'), 0, 1), (dentam(65), 0, 0.7)), campur((m(O4 + 'hit_07.ogg'), 0, 1), (dentam(75), 0, 0.7)), campur((m(O4 + 'hit_06.ogg'), 0, 0.8), (dentam(60), 0, 0.8)), rms=0.19)
    varian('BenturKayu', *[m(O2 + f'wood_hit_0{i}.ogg') for i in (3, 5, 7, 8)], m(O4 + 'wood_hit_01.ogg'), m(O4 + 'wood_hit_03.ogg'), rms=0.16)
    varian('BenturLogam', m(O2 + 'metal_hit_03.ogg'), m(O4 + 'metal_hit_02.ogg'), m(O4 + 'metal_hit_04.ogg'), m(O2 + 'metal_sheet_03.ogg'), rms=0.15)
    varian('BenturBatu', m(O4 + 'rock_falling_02.ogg'), m(O4 + 'rock_falling_08.ogg'), m(RPG + 'stones_04.ogg'), rms=0.16)
    varian('BenturLembut', nada(m(O1 + 'plop_01.ogg'), -3), nada(m(O1 + 'other_07.ogg'), -4), nada(m(O2 + 'wood_hammer_02.ogg'), -2), rms=0.14)
    varian('Air', m(O6 + 'splash_01.ogg'), m(O6 + 'splash_05.ogg'), m(O6 + 'splash_11.ogg'), rms=0.16)
    # Antarmuka: kayu, kertas, dan denting kecil.
    varian('Interaksi', campur((petik('marimba', [72, 79], 0.06, 0.25), 0, 1), (m(RPG + 'item_wood_02.ogg'), 0, 0.25)))
    varian('PanelBuka', campur((m(RPG + 'book_02.ogg'), 0, 0.8), (petik('harpa', [67, 74], 0.08, 0.5), 0.05, 0.8)), rms=0.13)
    varian('PanelTutup', campur((nada(m(O1 + 'paper_02.ogg'), -2), 0, 0.9), (petik('harpa', [74, 67], 0.07, 0.35), 0.0, 0.6)), rms=0.12)
    varian('KlikTombol', campur((nada(m(O1 + 'switch_01.ogg'), 2), 0, 0.8), (potong(bunyi('marimba', 84, 0.1), 0.15), 0, 0.8)), rms=0.13)
    varian('RuneKlik', *[campur((m(RPG + f'item_gem_0{i}.ogg'), 0, 0.6), (potong(bunyi('glock', n, 0.25), 0.4, 0.2), 0, 1.2)) for i, n in ((1, 84), (2, 86), (3, 88), (1, 91))], rms=0.14)
    varian('Bantuan', gema(petik('glock', [79, 83, 86], 0.09, 0.8), 1.2, 0.2), rms=0.14)
    varian('CodexTerbuka', campur((m(RPG + 'book_03.ogg'), 0, 0.7), (gema(petik('harpa', [62, 66, 69, 74, 78, 81], 0.06, 0.9), 1.4, 0.3), 0.25, 0.9)))
    varian('Kosmetik', campur((desau(0.35, 900, 4000, 3), 0, 0.6), (kilau(0.35, 4), 0.12, 0.7), (petik('glock', [84, 88, 91], 0.05, 0.5), 0.12, 0.6)))
    varian('Gembok', campur((m(O2 + 'lock_open_01.ogg'), 0, 0.9), (m(O2 + 'keys_01.ogg'), 0, 0.4), (petik('glock', [79, 86], 0.08, 0.5), 0.5, 0.5)))
    # Jawaban.
    varian('JawabanBenar', gema(campur((petik('marimba', [72, 76, 79, 84], 0.07, 0.5), 0, 1), (petik('glock', [84, 88, 91, 96], 0.07, 0.8), 0.02, 0.7)), 1.0, 0.2))
    varian('JawabanSalah', campur((petik('marimba', [60, 57], 0.14, 0.4), 0, 1.0), (bunyi('bas_petik', 45, 0.4), 0.14, 1.0)))
    # Sihir.
    varian('MantraCast', campur((desau(0.55, 500, 5200, 7), 0, 0.9), (nada(m(SIHIR + '6/a.ogg'), 2), 0.05, 0.8), (kilau(0.4, 9), 0.1, 0.5)),
           campur((desau(0.5, 600, 4600, 8), 0, 0.9), (nada(m(SIHIR + '5/a.ogg'), 3), 0.04, 0.8), (kilau(0.4, 10), 0.1, 0.5)),
           campur((desau(0.5, 450, 5600, 12), 0, 0.9), (nada(m(SIHIR + '2/a.ogg'), 4), 0.04, 0.8), (kilau(0.4, 11), 0.1, 0.5)))
    varian('MantraKena', *[campur((m(RPG + f'spell_fire_0{i}.ogg')[:int(0.7 * SR)], 0, 0.5), (m(O4 + f'glass_hit_0{j}.ogg'), 0, 0.5), (dentam(90, 0.35, 0.08), 0, 0.8)) for i, j in ((6, 1), (7, 2), (1, 1))])
    varian('Mekar', gema(campur((kilau(0.6, 21, 1800, 20), 0, 0.8), (petik('harpa', [72, 76, 79, 83, 86], 0.05, 0.6), 0, 0.8)), 1.2, 0.25))
    varian('Teleport', potong(campur((m('alam/teleport/a.wav'), 0, 0.8), (desau(0.9, 300, 6000, 14), 0, 0.6), (kilau(0.6, 23), 0.5, 0.5)), 2.0, 0.3))
    varian('PecahanWaktu', gema(campur((petik('glock', [88, 93, 100], 0.06, 0.8), 0, 1), (kilau(0.4, 25, 3000), 0.05, 0.5), (m(RPG + 'item_gem_04.ogg'), 0, 0.4)), 1.3, 0.25))
    varian('GlitchAcak', *[campur((np.sign(sapu(a, b, 0.3)) * 0.25 * (np.sin(2 * np.pi * 31 * np.arange(int(0.3 * SR)) / SR) > 0), 0, 0.5), (nada(m(SCI + f'weird_0{i}.ogg'), -3)[:int(0.6 * SR)], 0, 0.8), (nada(m(O6 + 'slime_03.ogg'), -5), 0.03, 0.4)) for a, b, i in ((900, 220, 1), (300, 1200, 2), (1400, 180, 4))], rms=0.15)
    varian('RetakanMemudar', campur((m(O4 + 'glass_falling_02.ogg')[::-1], 0, 0.5), (gema(petik('glock', [76, 79, 83, 88], 0.09, 0.8), 1.2, 0.3), 0.5, 1)))
    varian('PerisaiRetak', campur((m(O4 + 'glass_breaking_01.ogg'), 0, 0.9), (dentam(110, 0.4, 0.1), 0, 0.8), (nada(m(O4 + 'glass_breaking_06.ogg'), -3), 0.05, 0.4)), campur((m(O4 + 'glass_breaking_03.ogg'), 0, 0.9), (dentam(100, 0.4, 0.1), 0, 0.8)))
    # Pertarungan.
    varian('BossHit', *[campur((m(O4 + f'hit_{i}.ogg'), 0, 0.9), (dentam(80, 0.4, 0.1), 0, 0.9), (m(O4 + 'glass_hit_01.ogg'), 0, 0.3)) for i in ('01', '03', '08')], rms=0.19)
    varian('BossSerang', campur((desau(0.5, 200, 1500, 31), 0, 0.8), (nada(m(RPG + 'spell_fire_01.ogg'), -4), 0.12, 0.9), (dentam(55, 0.6, 0.2), 0.15, 0.9)), campur((desau(0.5, 220, 1300, 32), 0, 0.8), (nada(m(RPG + 'spell_fire_04.ogg'), -3)[:int(1.2 * SR)], 0.1, 0.9), (dentam(50, 0.6, 0.2), 0.15, 0.9)), rms=0.19)
    for nm, not_, tamb in (('Combo', [72, 79, 84], 0.0), ('ComboGreat', [74, 78, 81, 86], 0.35), ('ComboPerfect', [76, 80, 83, 88, 92], 0.6)):
        varian(nm, gema(campur((m(O4 + 'hit_01.ogg'), 0, 0.6), (dentam(80, 0.4, 0.1), 0, 0.8), (petik('glock', not_, 0.06, 0.8), 0.04, 0.9), (petik('harpa', [n - 12 for n in not_], 0.06, 0.6), 0.04, 0.6), (kilau(0.6, 41), 0.1, tamb)), 1.2, 0.2), rms=0.18)
    varian('OliverSelamat', gema(campur((desau(0.6, 400, 3000, 51), 0, 0.5), (petik('harpa', [55, 62, 67, 71, 74, 79], 0.05, 0.9), 0.1, 1), (bunyi('horn', 67, 0.9), 0.35, 0.5)), 1.4, 0.3))
    # Keberhasilan besar.
    akor = lambda not_, ins, t, d, k: [(bunyi(ins, n, d), t, k) for n in not_]
    varian('NaikRank', gema(campur(*akor([67, 72, 76], 'trompet', 0, 0.16, 0.5), *akor([72, 76, 79], 'trompet', 0.2, 0.7, 0.6), (petik('glock', [84, 88, 91, 96], 0.05, 0.8), 0.2, 0.6)), 1.4, 0.25))
    varian('Menang', potong(gema(campur(*akor([60, 64, 67], 'horn', 0, 0.2, 0.5), *akor([65, 69, 72], 'horn', 0.25, 0.2, 0.5), *akor([67, 72, 76, 79], 'trompet', 0.5, 1.2, 0.5), (petik('harpa', [60, 64, 67, 72, 76, 79, 84, 88], 0.045, 1.0), 0.5, 0.8), (m('vsco/VSCO 1 Percussion/varMetal/Cymbals/susp/susp_hit_softmall_f.wav')[:int(2 * SR)], 0.5, 0.25)), 1.4, 0.25), 2.9, 0.6))
    varian('ZonaPulih', potong(gema(campur((desau(1.0, 300, 4000, 61), 0, 0.4), (petik('harpa', [55, 59, 62, 67, 71, 74, 79, 83], 0.07, 1.0), 0.1, 1), *akor([67, 71, 74], 'biola', 0.4, 1.4, 0.45), (kilau(1.2, 62, 2000, 24), 0.4, 0.4)), 1.6, 0.3), 2.9, 0.7))
    varian('StabilityNaik', gema(petik('harpa', [60, 62, 64, 67, 69, 72, 74, 76, 79], 0.045, 0.7), 1.2, 0.25))
    varian('KristalDidapat', potong(gema(campur((petik('glock', [79, 84, 88, 91, 96], 0.08, 1.2), 0, 1), (petik('harpa', [55, 60, 64, 67, 72], 0.08, 1.2), 0, 0.9), (kilau(1.2, 71, 2600, 26), 0.3, 0.45)), 1.6, 0.3), 2.9, 0.6))
    varian('ChronosMenyatu', potong(gema(campur((desau(1.4, 200, 5000, 81), 0, 0.5), (dentam(50, 1.2, 0.5), 1.2, 0.9), *akor([55, 62, 67, 71], 'biola', 0.9, 1.6, 0.5), (petik('glock', [79, 83, 86, 91, 95, 98], 0.07, 1.2), 1.1, 0.8)), 1.6, 0.3), 2.95, 0.7))
    varian('ResetCepat', campur((m('alam/teleport/a.wav')[::-1][-int(0.8 * SR):], 0, 0.6), (petik('marimba', [79, 72, 67], 0.06, 0.3), 0.1, 0.9)))
    lonceng = m(O1 + 'gong_01.ogg')
    varian('Lonceng', gema(campur((nada(lonceng, -5), 0, 1), (nada(m(O1 + 'bell_03.ogg'), -9), 0, 0.5), (bunyi('glock', 67, 1.4), 0, 0.8)), 1.6, 0.2)[:int(2.6 * SR)])
    # Makhluk glitch: tiap jenis punya suara sadar, serang, sakit, dan pulih.
    gl = lambda x, d=0.12: campur((x, 0, 1), (nada(x, 7), 0.02, 0.18), (np.concatenate([np.zeros(int(d * SR)), x]) * 0.25, 0, 1))
    varian('LendirSadar', gl(nada(m(O3 + 'cute_03.ogg'), -4)), gl(nada(m(O3 + 'cute_09.ogg'), -5)))
    varian('LendirLompat', campur((m(O6 + 'slime_15.ogg'), 0, 0.9), (nada(m(O1 + 'spring_07.ogg'), -3), 0, 0.3)), campur((m(O6 + 'slime_13.ogg'), 0, 0.9), (nada(m(O1 + 'spring_05.ogg'), -4), 0, 0.3)), rms=0.13)
    varian('LendirSakit', gl(nada(m(O3 + 'hurt_05.ogg'), 3)), gl(nada(m(O3 + 'cute_08.ogg'), 5)))
    varian('NgengatSadar', gl(m(O3 + 'bug_02.ogg')), gl(m(O3 + 'bug_04.ogg')))
    varian('NgengatTembak', campur((nada(m(SCI + 'misc_01.ogg'), 5), 0, 0.8), (desau(0.25, 800, 3000, 91), 0, 0.7)), campur((nada(m(SCI + 'misc_02.ogg'), 3)[:int(0.4 * SR)], 0, 0.8), (desau(0.25, 900, 2600, 92), 0, 0.7)))
    varian('NgengatSakit', gl(nada(m(O3 + 'bug_01.ogg'), 4)), gl(nada(m(O3 + 'alien_05.ogg'), -4)))
    varian('WekerSadar', campur((m(O2 + 'metal_spring_01.ogg'), 0, 0.7), (nada(m(O1 + 'bell_01.ogg'), -3)[:int(0.5 * SR)], 0.1, 0.7)), campur((m(O2 + 'metal_spring_02.ogg'), 0, 0.7), (nada(m(O1 + 'bell_01.ogg'), -1)[:int(0.5 * SR)], 0.1, 0.7)))
    dering = campur(*[(nada(m(O1 + 'bell_02.ogg'), -2 + (i % 2))[:int(0.12 * SR)], i * 0.055, 0.8) for i in range(13)])
    varian('WekerDering', pudar(dering, 0.02, 0.1), rms=0.15)
    varian('WekerSakit', campur((m(O4 + 'metal_falling_03.ogg'), 0, 0.8), (m(O1 + 'spring_01.ogg')[:int(0.7 * SR)], 0.02, 0.5)), campur((m(O4 + 'metal_falling_05.ogg'), 0, 0.8), (m(O1 + 'spring_02.ogg')[:int(0.7 * SR)], 0.02, 0.5)))
    varian('MakhlukPulih', gema(campur((nada(m(O3 + 'cute_05.ogg'), 3), 0.1, 0.8), (petik('glock', [79, 84, 88], 0.08, 0.6), 0, 0.7), (kilau(0.6, 95), 0.1, 0.4)), 1.0, 0.2))
    # Hewan.
    varian('Gagak', nada(m(O3 + 'monster_05.ogg'), 1), nada(m(O3 + 'monster_02.ogg'), 3), rms=0.12)
    varian('Kucing', nada(m(O3 + 'cute_05.ogg'), 5), nada(m(O3 + 'cute_01.ogg'), 7), rms=0.11)
    varian('RoboAnjing', campur((nada(m(O3 + 'barking_01.ogg'), 4), 0, 0.8), (nada(m(SCI + 'retro_beep_03.ogg'), 2)[:int(0.25 * SR)], 0, 0.25)), campur((nada(m(O3 + 'barking_01.ogg'), 6), 0, 0.8), (nada(m(SCI + 'retro_beep_03.ogg'), 5)[:int(0.25 * SR)], 0, 0.25)), rms=0.12)
    # Boss: raungan khas tiap wizard untuk serangan dan saat terkena.
    varian('LyraSerang', gema(campur((petik('glock', [91, 86, 83, 79, 74], 0.05, 0.7), 0, 0.8), (desau(0.9, 700, 3200, 101), 0, 0.9), (nada(m(SIHIR + '3/a.ogg'), -3), 0.1, 0.8)), 1.4, 0.3)[:int(2.4 * SR)], rms=0.18)
    varian('MalakorSerang', gema(campur((nada(m(RPG + 'creature_roar_02.ogg'), -3), 0, 1), (nada(m(O3 + 'troll_02.ogg'), -5), 0.05, 0.7), (dentam(42, 1.0, 0.35), 0.1, 0.8)), 1.6, 0.3)[:int(2.6 * SR)], rms=0.19)
    varian('VegaSerang', gema(campur((sapu(70, 900, 0.7, 'gergaji', 2.2) * np.linspace(0.1, 0.5, int(0.7 * SR)), 0, 0.6), (nada(m(SCI + 'rocket_01.ogg'), 2)[:int(1.2 * SR)], 0.3, 0.8), (nada(m(SCI + 'retro_laser_01.ogg'), -5), 0.62, 0.7)), 1.2, 0.25)[:int(2.4 * SR)], rms=0.18)
    varian('ParadoxSerang', gema(campur((nada(m(RPG + 'creature_monster_03.ogg'), -2), 0, 0.9), (nada(m(RPG + 'creature_monster_03.ogg'), -9)[::-1], 0, 0.6), (hantu(5)[:int(1.4 * SR)], 0.1, 0.6), (nada(lonceng, -12), 0.2, 0.5)), 1.8, 0.35)[:int(2.8 * SR)], rms=0.18)
    varian('BossGeram', gema(campur((nada(hantu(1)[:int(1.8 * SR)], -4), 0, 0.9), (dentam(45, 1.2, 0.5), 0, 0.8)), 1.6, 0.3)[:int(2.8 * SR)], rms=0.17)


def hantu(i):
    return muat(f'alam/hantu/isi/**/qubodup-GhostMoan0{i}.wav')


def buat_tempur():
    """Pedang, tongkat jam, jurus kuat, dan jurus khas keempat boss."""
    m = muat
    varian('Tebas', *[campur((nada(m(AYUN + f'{i}.wav'), g), 0, 1.0), (desau(0.28, 1400, 5200, 300 + i), 0, 0.5), (nada(m(RPG + f'blade_0{1 + i % 3}.ogg'), 3)[:int(0.4 * SR)], 0.02, 0.22)) for i, g in ((1, 1), (4, 2), (7, 0), (9, 3))], rms=0.14)
    varian('TebasKuat', *[campur((nada(m(AYUN + f'{i}.wav'), -4), 0, 1.0), (desau(0.45, 500, 4200, 320 + i), 0, 0.8), (nada(m(RPG + 'blade_02.ogg'), -1)[:int(0.6 * SR)], 0.03, 0.4), (dentam(80, 0.4, 0.1), 0.05, 0.5)) for i in (2, 6)], rms=0.17)
    varian('PedangKena', *[campur((m(O4 + f'metal_hit_0{i}.ogg')[:int(0.5 * SR)], 0, 0.45), (m(O4 + f'hit_0{j}.ogg'), 0, 0.8), (dentam(85, 0.3, 0.08), 0, 0.9), (kilau(0.2, 330 + i), 0.02, 0.35)) for i, j in ((1, 2), (3, 6), (5, 7))], rms=0.18)
    detak = campur(*[(nada(m(O2 + 'wood_hit_09.ogg'), 7 + i), 0.9 * (1 - 0.86 ** i) / (1 - 0.86 ** 8), 0.35 + 0.08 * i) for i in range(8)])
    varian('IsiDaya', campur((sapu(120, 620, 1.0, 'sinus', 1.6) * np.linspace(0.05, 0.6, int(1.0 * SR)), 0, 0.7), (desau(1.0, 300, 4200, 341), 0, 0.7), (detak, 0, 0.8)), rms=0.13)
    varian('LedakDaya', gema(campur((dentam(48, 0.9, 0.28), 0, 1.0), (m(SCI + 'explosion_01.ogg')[:int(1.4 * SR)], 0, 0.6), (petik('glock', [79, 86, 91, 98], 0.03, 0.9), 0.02, 0.6), (desau(0.8, 4200, 300, 351), 0, 0.7)), 1.3, 0.25)[:int(2.4 * SR)], rms=0.20)
    varian('LaserTembak', *[campur((nada(m(SCI + f'retro_laser_0{i}.ogg'), -3), 0, 0.7), (sapu(1500, 260, 0.35, 'gergaji', 0.5) * np.linspace(0.35, 0.0, int(0.35 * SR)), 0, 0.5), (dentam(70, 0.3, 0.09), 0, 0.6)) for i in (1, 2)], rms=0.15)
    varian('BatuHantam', *[campur((m(O4 + f'rock_breaking_0{i}.ogg'), 0, 1.0), (dentam(52, 0.6, 0.18), 0, 1.0)) for i in (1, 2, 3)], rms=0.19)
    varian('JarumTancap', *[campur((desau(0.16, 5200, 900, 360 + i), 0, 0.6), (nada(m(O4 + f'metal_hit_0{i}.ogg'), 4)[:int(0.6 * SR)], 0.1, 0.7), (dentam(95, 0.25, 0.07), 0.1, 0.7)) for i in (2, 4, 6)], rms=0.16)
    varian('LubangHitam', gema(campur((hantu(2)[:int(1.8 * SR)][::-1], 0, 0.8), (sapu(260, 38, 1.8, 'sinus', 0.7) * np.linspace(0.2, 0.9, int(1.8 * SR)), 0, 0.9), (desau(1.8, 3200, 160, 371), 0, 0.6)), 1.4, 0.3)[:int(2.8 * SR)], rms=0.18)
    varian('BossLenyap', *[campur((desau(0.4, 4200, 500, 380 + i), 0, 0.8), (nada(m(SCI + f'teleport_0{i}.ogg'), 2)[:int(0.7 * SR)], 0, 0.5), (kilau(0.3, 390 + i), 0.05, 0.4)) for i in (1, 2)], rms=0.13)
    varian('GantiSenjata', campur((nada(m(RPG + 'blade_01.ogg'), 2)[:int(0.5 * SR)], 0, 0.6), (petik('glock', [86, 91], 0.05, 0.4), 0.03, 0.6), (desau(0.25, 900, 4000, 398), 0, 0.5)), rms=0.12)


def putar(pola, detik, awal=0.0):
    x = muat(pola, True)
    if x.shape[1] == 1: x = np.repeat(x, 2, 1)
    return x[int(awal * SR):int((awal + detik) * SR)]


def lapis(*xs):
    n = min(len(x) for x, _ in xs)
    return sum(x[:n] * v for x, v in xs)


def penuhi(x, detik):
    """Panjangkan rekaman pendek dengan sambungan lintas-pudar."""
    y = ulang_mulus(x, len(x) / SR * 0.3)
    k = int(np.ceil(detik * SR / len(y)))
    return np.concatenate([y] * k)[:int(detik * SR)]


def buat_ambien():
    a = lambda nama, x, rms, lintas=2.0: AMBIEN.__setitem__(nama, (ulang_mulus(x, lintas), rms))
    a('Angin', lapis((putar('alam/angin/*.wav', 26), 1.0)), 0.09)
    a('AnginSunyi', saring(lapis((putar('alam/angkasa/*.mp3', 30, 4), 1.0)), 40, 5000), 0.09)
    a('Burung', saring(putar('alam/burung/*.wav', 40, 6), 350), 0.07)
    a('Jangkrik', penuhi(saring(putar('alam/jangkrik/*.mp3', 20), 900), 24), 0.06)
    a('Sungai', saring(putar('alam/sungai/*.wav', 24, 8), 120)[:, :1].repeat(1, 1), 0.10)
    air = penuhi(putar('oga/water-splash-slime-sfx/**/loop_water_02.ogg', 7), 16)
    a('AirMancur', saring(air, 300)[:, :1], 0.10)
    deru = np.stack([saring(desis(18, 201), 90, 3500), ], 1)
    a('AirTerjun', deru * 0.5 + penuhi(putar('oga/water-splash-slime-sfx/**/loop_water_02.ogg', 7), 18)[:, :1] * 0.7, 0.13)
    a('Api', saring(putar('alam/api/*.wav', 22, 2), 60)[:, :1], 0.09)
    a('Mesin', saring(lapis((penuhi(putar(SCI + 'loop_machine_02.ogg', 3), 20), 0.6), (penuhi(putar(SCI + 'loop_ambient_01.ogg', 6), 20), 0.6)), 40, 3000), 0.08)
    # Detak kota jam: roda gigi pelan dengan detak setiap detik.
    detak = np.zeros(int(16 * SR))
    for i in range(16):
        for d, x in ((0.0, nada(muat(O2 + 'wood_hit_09.ogg'), 7)), (0.5, nada(muat(O2 + 'wood_hit_05.ogg'), 5))):
            j = int((i + d) * SR)
            e = min(len(detak), j + len(x))
            detak[j:e] += x[:e - j] * 0.8
    AMBIEN['Detak'] = (gema(detak, 0.8, 0.15, ekor=False)[:, None], 0.10)


if __name__ == '__main__':
    tuju = sys.argv[1]
    hanya_tempur = len(sys.argv) > 2 and sys.argv[2] == 'tempur'
    buat_tempur()
    if not hanya_tempur: buat_sfx()
    for k, (x, rms) in SFX.items():
        x = pudar(np.asarray(x), 0, min(0.05, len(x) / SR * 0.2))
        x = x[:int(2.95 * SR)]
        x = ratakan(x / (np.abs(x).max() + 1e-9) * 0.6, rms)
        if k.split('_')[0] == k or True: tulis_wav(os.path.join(tuju, 'Sfx', k + '.wav'), x)
    if not hanya_tempur: buat_ambien()
    for k, (x, rms) in AMBIEN.items():
        x = np.asarray(x)
        x = x[:, 0] if x.shape[1] == 1 else x
        tulis_ogg(os.path.join(tuju, 'Ambien', k + '.ogg'), ratakan(x / np.abs(x).max() * 0.5, rms, 0.8), mutu=0.4)
    print(len(SFX), 'efek,', len(AMBIEN), 'suara alam')
