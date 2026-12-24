"""Merekam semua ucapan tokoh (naskah.tsv) dengan Kokoro-82M (Apache 2.0), sepenuhnya di komputer sendiri.

python bicara.py FOLDER_KELUARAN [nama pembicara ...]
Naskah dibuat dari Unity: menu TenseQuest/Suara/Tulis naskah. Berkas keluaran bernama kunci di kolom pertama.
Rekaman yang sudah ada dilewati, jadi aman dijalankan ulang setelah naskah berubah.
"""
import os
import sys
from multiprocessing import Pool

import numpy as np
from scipy import signal

import alat

LAJU = 24000
# suara, tempo, geser nada (semitone), efek
TOKOH = {
    'Pemain': ('af_heart', 0.95, 0, None),
    'Oliver': ('bm_george', 0.95, 0, None),
    'Narator': ('bf_emma', 0.9, 0, None),
    'MasterHendra': ('bm_lewis', 0.95, 0, None),
    'Selin': ('bf_alice', 0.95, 0, None),
    'BakerRina': ('af_bella', 1.0, 0, None),
    'ConductorBima': ('am_michael', 1.0, 0, None),
    'Doran': ('am_fenrir', 0.95, -1.5, None),
    'Isolde': ('bf_isabella', 0.92, 0, None),
    'Corvin': ('bm_daniel', 0.95, 0, None),
    'Thessaly': ('af_kore', 0.95, 0, None),
    'Robo': ('af_nova', 0.95, 0, 'robot'),
    'Kondektur': ('af_sarah', 0.97, 0, None),
    'Insinyur': ('am_liam', 1.0, 0, None),
    'PenjagaSurya': ('am_onyx', 0.93, 0, None),
    'Kesatria': ('bm_fable', 0.95, -1, None),
    'Pertapa': ('am_santa', 0.95, 0, None),
    'Pemimpi': ('am_puck', 0.95, 1.5, None),
    'Dirigen': ('bf_lily', 0.93, -0.5, None),
    'Petani': ('am_eric', 0.98, 0, None),
    'Anak': ('af_jessica', 0.95, 3, None),
    'Clara': ('af_aoede', 0.97, 0, None),
    'ArchivistBram': ('am_adam', 0.95, 0, None),
    'GardenerMaya': ('af_river', 0.95, 0, None),
    'Lyra': ('af_sky', 0.88, 0, 'aula'),
    'Malakor': ('bm_lewis', 0.95, -3.5, 'gua'),
    'Vega': ('af_alloy', 0.95, 0, 'mesin'),
    'Paradox': ('am_echo', 0.92, -1, 'ganda'),
}
# Ejaan khusus supaya diucapkan benar.
EJA = {'read, read, read.': 'read, red, red.'}


def olah(x, efek):
    n = len(x)
    if efek == 'robot':
        t = np.arange(n) / alat.SR
        x = 0.6 * x + 0.5 * x * np.sin(2 * np.pi * 62 * t)
        d = int(0.009 * alat.SR)
        x[d:] += 0.45 * x[:-d]
        return alat.saring(x, 180, 7000)
    if efek == 'mesin':
        t = np.arange(n) / alat.SR
        geser = (0.010 + 0.0035 * np.sin(2 * np.pi * 0.7 * t)) * alat.SR
        y = x + 0.6 * np.interp(np.arange(n) - geser, np.arange(n), x) + 0.18 * x * np.sin(2 * np.pi * 95 * t)
        return alat.gema(y, 1.0, 0.16)
    if efek == 'aula': return alat.gema(x, 1.6, 0.2)
    if efek == 'gua': return alat.gema(alat.saring(x, 60) + 0.35 * alat.saring(x, None, 300), 1.8, 0.2, 3500)
    if efek == 'ganda':
        rendah = np.interp(np.arange(n) - 0.028 * alat.SR, np.arange(n), geser_nada(x, -4)[:n].copy() if n else x)
        return alat.gema(x * 0.8 + 0.55 * rendah, 1.4, 0.18)
    return x


def geser_nada(x, semitone):
    """Geser nada tanpa mengubah lama ucapan (tumpang-tambah jendela pendek yang disejajarkan)."""
    y = alat.nada(x, semitone)
    n, lompat = 1764, 882
    jendela = np.hanning(n)
    hasil, bobot = np.zeros(len(x) + n * 2), np.zeros(len(x) + n * 2)
    rasio, cari = len(y) / len(x), 400
    y = np.concatenate([y, np.zeros(n * 2 + cari)])
    for t in range(0, len(x), lompat):
        s = int(t * rasio)
        if t and np.abs(hasil[t:t + lompat]).max() > 1e-4:
            c = signal.correlate(y[max(0, s - cari):s + cari + lompat], hasil[t:t + lompat], 'valid')
            s = max(0, s - cari) + int(np.argmax(c))
        potong = y[s:s + n]
        hasil[t:t + len(potong)] += potong * jendela[:len(potong)]
        bobot[t:t + len(potong)] += jendela[:len(potong)]
    return (hasil / np.maximum(bobot, 0.3))[:len(x)]


_mesin = None


def siapkan():
    global _mesin
    import onnxruntime as rt
    from kokoro_onnx import Kokoro
    o = rt.SessionOptions()
    o.intra_op_num_threads = 3
    b = os.environ['TQ_BAHAN'] + '/kokoro/'
    _mesin = Kokoro.from_session(rt.InferenceSession(b + 'kokoro-v1.0.onnx', o, providers=['CPUExecutionProvider']), b + 'voices-v1.0.bin')


def rekam(a):
    folder, kunci, siapa, teks = a
    suara, tempo, nada, efek = TOKOH[siapa]
    x, laju = _mesin.create(EJA.get(teks, teks), voice=suara, speed=tempo, lang='en-gb' if suara[0] == 'b' else 'en-us')
    x = signal.resample_poly(np.asarray(x, float), alat.SR, laju)
    ada = np.flatnonzero(np.abs(x) > 0.01)
    x = x[max(0, ada[0] - 1300):ada[-1] + 5000]
    if nada: x = geser_nada(x, nada)
    x = alat.pudar(olah(x, efek), 0.01, 0.08)
    x = alat.ratakan(x, 0.13, 0.85)
    alat.tulis_ogg(f'{folder}/{kunci}.ogg', signal.resample_poly(x, LAJU, alat.SR), LAJU, 0.4)
    return kunci, siapa, len(teks), len(x) / alat.SR


if __name__ == '__main__':
    folder, pilih = sys.argv[1], sys.argv[2:]
    baris = [b.rstrip('\n').split('\t') for b in open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'naskah.tsv'), encoding='utf8')]
    kerja = [(folder, *b) for b in baris if (not pilih or b[1] in pilih) and not os.path.exists(f'{folder}/{b[0]}.ogg')]
    os.makedirs(folder, exist_ok=True)
    total = 0
    with Pool(4, siapkan) as p:
        for kunci, siapa, n, lama in p.imap_unordered(rekam, kerja):
            total += lama
            if not 0.03 < lama / n < 0.13: print(f'periksa {kunci} {siapa}: {n} huruf, {lama:.1f} detik')
    print(f'{len(kerja)} ucapan, {total:.0f} detik')
    yatim = {f[:-4] for f in os.listdir(folder) if f.endswith('.ogg')} - {b[0] for b in baris}
    if yatim: print('tidak dipakai lagi:', ' '.join(sorted(yatim)))
