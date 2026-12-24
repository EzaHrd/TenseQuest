# Alat bersama untuk resep suara: memuat rekaman, instrumen, gema, dan penyeimbang keras-pelan.
# Bahan mentah (rekaman CC0) tidak ikut di repo; letaknya diberikan lewat variabel lingkungan TQ_BAHAN.
import glob, os, re
import numpy as np
import soundfile as sf
from scipy import signal

SR = 44100
BAHAN = os.environ.get('TQ_BAHAN', 'bahan')
_simpan = {}


def muat(pola, stereo=False):
    """Rekaman pertama yang cocok dengan pola, 44,1 kHz, hening di depan dibuang."""
    kunci = (pola, stereo)
    if kunci in _simpan:
        return _simpan[kunci].copy()
    berkas = sorted(glob.glob(os.path.join(BAHAN, pola), recursive=True))
    if not berkas:
        raise FileNotFoundError(pola)
    x, r = sf.read(berkas[0], always_2d=True)
    x = x if stereo else x.mean(1, keepdims=True)
    if r != SR:
        g = np.gcd(r, SR)
        x = signal.resample_poly(x, SR // g, r // g, axis=0)
    a = np.abs(x).max(1)
    x = x[max(0, int(np.argmax(a > a.max() * 0.02)) - 40):]
    x = x / (np.abs(x).max() + 1e-9)
    x = x if stereo else x[:, 0]
    _simpan[kunci] = x
    return x.copy()


def nada(x, semitone):
    """Geser nada sekaligus tempo, seperti memutar pita lebih cepat atau lambat."""
    n = max(8, int(round(len(x) / 2 ** (semitone / 12))))
    return signal.resample(x, n) if abs(semitone) > 0.01 else x


def potong(x, detik, pudar=0.05):
    x = x[:int(detik * SR)].copy()
    n = min(len(x), max(1, int(pudar * SR)))
    x[-n:] *= np.linspace(1, 0, n) ** 1.5 if x.ndim == 1 else (np.linspace(1, 0, n) ** 1.5)[:, None]
    return x


def pudar(x, masuk=0.0, keluar=0.02):
    x = x.copy()
    a, b = int(masuk * SR), int(keluar * SR)
    if a: x[:a] *= np.linspace(0, 1, a) ** 1.5
    if b: x[-b:] *= np.linspace(1, 0, min(b, len(x))) ** 1.5
    return x


def saring(x, rendah=None, tinggi=None, orde=2):
    """rendah: buang di bawah frekuensi itu. tinggi: buang di atasnya."""
    if rendah: x = signal.sosfilt(signal.butter(orde, rendah, 'highpass', fs=SR, output='sos'), x, axis=0)
    if tinggi: x = signal.sosfilt(signal.butter(orde, tinggi, 'lowpass', fs=SR, output='sos'), x, axis=0)
    return x


def campur(*lapis):
    """Tiap lapis: (gelombang, detik mulai, keras)."""
    n = max(int(t * SR) + len(x) for x, t, _ in lapis)
    y = np.zeros(n)
    for x, t, v in lapis:
        i = int(t * SR)
        y[i:i + len(x)] += x * v
    return y


def sapu(f0, f1, detik, bentuk='sinus', lengkung=1.0):
    u = np.linspace(0, 1, int(detik * SR)) ** lengkung
    fase = 2 * np.pi * np.cumsum(f0 * (f1 / f0) ** u) / SR
    return np.sin(fase) if bentuk == 'sinus' else signal.sawtooth(fase) if bentuk == 'gergaji' else np.sign(np.sin(fase))


def desis(detik, benih=1):
    return np.random.default_rng(benih).normal(0, 0.35, int(detik * SR))


def luruh(x, tau):
    return x * np.exp(-np.arange(len(x)) / SR / tau)


def _ruang(detik, benih, terang):
    r = np.random.default_rng(benih)
    n = int(detik * SR)
    t = np.arange(n) / SR
    h = r.normal(0, 1, n) * 10 ** (-3 * t / detik)
    h = saring(h, 180, terang)
    h[:int(0.012 * SR)] = 0
    for d in (0.013, 0.019, 0.027, 0.037, 0.051):
        h[int((d + r.uniform(0, 0.004)) * SR)] += r.choice([-1, 1]) * 6 * (1 - d * 9)
    return h / np.sqrt((h ** 2).sum())


def gema(x, detik=1.2, basah=0.25, terang=6000, ekor=True):
    h = _ruang(detik, 5, terang)
    y = signal.fftconvolve(x, h)
    kering = np.zeros(len(y))
    kering[:len(x)] = x
    y = kering * (1 - basah * 0.4) + y * basah
    return y if ekor else y[:len(x)]


def gema_stereo(x, detik=2.2, terang=5200):
    """Gema aula untuk musik: kiri dan kanan memakai pantulan berbeda."""
    return np.stack([signal.fftconvolve(x[:, i], _ruang(detik, 11 + i, terang)) for i in (0, 1)], 1)


def batasi(x, puncak=0.9):
    """Pembatas halus: bagian yang melewati ambang ditekan melengkung, bukan dipotong."""
    a = puncak * 0.72
    m = np.abs(x)
    return np.where(m > a, np.sign(x) * (a + (puncak - a) * np.tanh((m - a) / (puncak - a))), x)


def ratakan(x, rms, puncak=0.9):
    """Samakan keras rata-rata bagian yang berbunyi, lalu jaga puncaknya."""
    for _ in range(12):
        aktif = np.abs(x) > 0.01
        if not aktif.any(): return x
        kini = np.sqrt((x[aktif] ** 2).mean())
        if abs(kini - rms) < 0.002: break
        x = batasi(x * (rms / kini), puncak)
    return x


def ulang_mulus(x, lintas=1.0):
    """Sambung ujung ke awal dengan lintas-pudar supaya putaran tidak terdengar patah."""
    n = int(lintas * SR)
    n = min(n, len(x) // 3)
    u = np.linspace(0, 1, n)
    u = u[:, None] if x.ndim == 2 else u
    y = x[:-n].copy()
    y[:n] = x[:n] * np.sqrt(u) + x[-n:] * np.sqrt(1 - u)
    return y


def tulis_wav(path, x):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    d = (np.clip(x, -1, 1) * 32767).astype('<i2')
    kanal = 1 if d.ndim == 1 else d.shape[1]
    import struct
    b = d.tobytes()
    with open(path, 'wb') as f:
        f.write(b'RIFF' + struct.pack('<I', 36 + len(b)) + b'WAVEfmt ' + struct.pack('<IHHIIHH', 16, 1, kanal, SR, SR * 2 * kanal, 2 * kanal, 16) + b'data' + struct.pack('<I', len(b)) + b)


def tulis_ogg(path, x, laju=SR, mutu=0.45):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    kanal = 1 if x.ndim == 1 else x.shape[1]
    with sf.SoundFile(path, 'w', laju, kanal, format='OGG', subtype='VORBIS', compression_level=1 - mutu) as f:
        for i in range(0, len(x), 8192):
            f.write(x[i:i + 8192])


# ---------- Instrumen (VSCO 2 Community Edition, CC0) ----------
_N = {'C': 0, 'C#': 1, 'D': 2, 'D#': 3, 'E': 4, 'F': 5, 'F#': 6, 'G': 7, 'G#': 8, 'A': 9, 'A#': 10, 'B': 11}
_FOLDER = {
    'biola': ('Strings/Violin Section/susVib', 24), 'biola_getar': ('Strings/Violin Section/Trem', 24),
    'biola_pendek': ('Strings/Violin Section/Spic', 24), 'biola_petik': ('Strings/Violin Section/Pizz', 24),
    'biola_alto': ('Strings/Viola Section/susvib', 24), 'selo': ('Strings/Cello Section/susvib', 24),
    'selo_pendek': ('Strings/Cello Section/spic', 24), 'bas': ('Strings/Solo Contrabass/SusVib', 24),
    'bas_petik': ('Strings/Solo Contrabass/Pizz', 24), 'harpa': ('Strings/Harp', 12),
    'suling': ('Woodwinds/Flute/susvib', 24), 'obo': ('Woodwinds/Oboe/Vib', 24), 'klarinet': ('Woodwinds/Clarinet/susLong', 24),
    'horn': ('Brass/F Horn/sus', 24), 'trompet': ('Brass/Trumpet/sus', 24), 'trombon': ('Brass/Tenor Trombone/sus', 24),
    'piano': ('Keys/Upright Nr1', 12), 'glock': ('Percussion/Glock', 24), 'marimba': ('Percussion/Marimba', 24),
    'organ': ('Keys/Organ/Quiet', 0)}
_petik = {'harpa', 'piano', 'glock', 'marimba', 'biola_petik', 'bas_petik', 'biola_pendek', 'selo_pendek'}
_peta = {}
_nada = {}


def _instrumen(nama):
    if nama in _peta: return _peta[nama]
    folder, geser = _FOLDER[nama]
    d = {}
    for p in sorted(glob.glob(os.path.join(BAHAN, 'vsco', folder, '*.wav'))):
        b = os.path.basename(p)
        if nama == 'organ':
            q = re.search(r'Man3Quiet_(\d+)', b)
            m = 36 + int(q[1]) - 122
        else:
            q = re.search(r'[_ ]([A-G]#?)(\d)[_.]', b)
            m = _N[q[1]] + 12 * int(q[2]) + geser
        d.setdefault(m, []).append(p)
    _peta[nama] = d
    return d


def bunyi(nama, midi, lama, giliran=0):
    """Satu nada instrumen sebagai mono, keras sudah disamakan antarnada."""
    d = _instrumen(nama)
    dekat = min(d, key=lambda m: abs(m - midi) + (0.4 if m < midi else 0))
    pilih = d[dekat][giliran % len(d[dekat])]
    lama = max(0.05, lama)
    kunci = (pilih, midi)
    if kunci not in _nada:
        x, r = sf.read(pilih, always_2d=True)
        x = x.mean(1)
        a = np.abs(x)
        x = x[max(0, int(np.argmax(a > a.max() * (0.06 if nama in _petik else 0.12))) - int(0.004 * r)):]
        x = x[:int(13 * r)]
        baru = int(round(len(x) * SR / r / 2 ** ((midi - dekat) / 12)))
        x = signal.resample(x, baru)
        inti = x[:int(1.2 * SR)]
        x = x / (np.sqrt((inti ** 2).mean()) + 1e-9) * (0.10 if nama in _petik else 0.12)
        _nada[kunci] = x
    x = _nada[kunci]
    lepas = 0.6 if nama in ('harpa', 'piano', 'glock', 'marimba') else 0.12 if nama in _petik else 0.22
    n = min(len(x), int((lama + lepas) * SR))
    y = x[:n].copy()
    k = min(n, int(lepas * SR))
    y[-k:] *= np.cos(np.linspace(0, np.pi / 2, k)) ** 2
    if nama not in _petik:
        k = min(n, int(0.03 * SR))
        y[:k] *= np.linspace(0, 1, k)
    return y
