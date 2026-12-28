"""Mengubah foto bahan CC0 (ambientCG) menjadi tekstur game.

    python -I Tekstur/olah.py <folder unduhan> [nama ...]

Tiap bahan menghasilkan tiga berkas:
    X.jpg         warna foto yang dinetralkan: rata-ratanya kelabu tengah (0,5 linear), jadi warna akhir ditentukan
                  oleh palet dunia, sedangkan ragam warna dan guratan aslinya tetap dari foto
    X_Normal.jpg  arah permukaan (OpenGL, Y ke atas)
    X_Sifat.jpg   R = kekasaran (roughness), G = teduh celah (AO), B = tinggi permukaan
"""
import os, sys, zipfile
import cv2
import numpy as np
from concurrent.futures import ThreadPoolExecutor

AKAR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TANAH, BAHAN, KOTA = (os.path.join(AKAR, "UnityProject", "Assets", "Art", n) for n in ("Tanah", "Bahan", "Kota"))

# nama hasil: (folder, asal, ukuran, kontras warna, perata noda besar, geser kasar)
DAFTAR = {
    "Rumput": (TANAH, "Grass004", 2048, 0.85, 0.8, 0.0),
    "RumputKering": (TANAH, "Ground037", 2048, 0.9, 0.6, 0.0),
    "Batu": (TANAH, "PavingStones070", 2048, 0.9, 0.6, -0.05),
    "Kerikil": (TANAH, "Ground106", 2048, 0.9, 0.7, 0.0),
    "Ubin": (TANAH, "PavingStones128", 2048, 0.9, 0.5, -0.08),
    "UbinTua": (TANAH, "PavingStones138", 2048, 0.8, 0.6, 0.0),
    "UbinMimpi": (TANAH, "Tiles141", 2048, 1.0, 0.4, 0.0),
    "Pelat": (TANAH, "MetalPlates004", 2048, 1.0, 0.3, 0.05),
    "Tebing": (TANAH, "Rock030", 1024, 0.9, 0.7, 0.0),
    "TebingTua": (TANAH, "Rock029", 1024, 0.9, 0.7, 0.0),
    "Kayu": (BAHAN, "Wood059", 1024, 0.9, 0.7, 0.0),
    "Batu3D": (BAHAN, "Rock058", 1024, 0.8, 0.7, 0.0),
    "Plester": (BAHAN, "Plaster007", 1024, 1.0, 0.5, 0.0),
    "Genteng": (BAHAN, "Concrete036", 1024, 0.7, 0.6, -0.12),
    "Logam": (BAHAN, "Metal046B", 1024, 0.45, 0.6, 0.0),
    "Kuningan": (BAHAN, "Metal048C", 1024, 0.7, 0.6, 0.0),
    "Kain": (BAHAN, "Fabric062", 1024, 0.9, 0.8, 0.0),
    "Kulit": (BAHAN, "Bark012", 1024, 0.85, 0.7, 0.0),
    "Jerami": (BAHAN, "ThatchedRoof002A", 1024, 0.9, 0.7, 0.0),
    "KotaJalan": (KOTA, "PavingStones150", 2048, 0.9, 0.6, -0.05),
    "KotaTembok": (KOTA, "Bricks113A", 2048, 0.85, 0.5, 0.0),
    "KotaPlester": (KOTA, "PaintedPlaster017", 2048, 1.0, 0.5, 0.0),
    "KotaAtap": (KOTA, "RoofingTiles003", 2048, 0.85, 0.5, -0.1),
    "KotaKayu": (KOTA, "Planks037A", 2048, 0.8, 0.6, 0.0),
}

# Ragam warna yang terlalu ramai diredam (1 = apa adanya).
JENUH = {"RumputKering": 0.35, "KotaKayu": 0.45, "UbinTua": 0.75, "Batu3D": 0.6, "Kerikil": 0.8}


def baca(z, akhir, bendera):
    for n in z.namelist():
        if n.endswith("_" + akhir + ".jpg"):
            return cv2.imdecode(np.frombuffer(z.read(n), np.uint8), bendera)
    return None


def buram(a, s):
    """Buram yang menyambung di tepi (tekstur berulang)."""
    k = a.shape[0]
    kecil = cv2.resize(a, (128, 128), interpolation=cv2.INTER_AREA)
    t = np.tile(kecil, (3, 3) + (1,) * (kecil.ndim - 2))
    t = cv2.GaussianBlur(t, (0, 0), s * 128)[128:256, 128:256]
    t = np.tile(t, (3, 3) + (1,) * (kecil.ndim - 2))
    b = cv2.resize(t, (3 * k, 3 * k), interpolation=cv2.INTER_CUBIC)
    return b[k:2 * k, k:2 * k]


def simpan(p, a, mutu):
    cv2.imwrite(p, np.clip(a * 255 + 0.5, 0, 255).astype(np.uint8), [cv2.IMWRITE_JPEG_QUALITY, mutu, cv2.IMWRITE_JPEG_SAMPLING_FACTOR, cv2.IMWRITE_JPEG_SAMPLING_FACTOR_444])


def olah(nama, sumber):
    folder, asal, uk, kontras, rata, geser = DAFTAR[nama]
    os.makedirs(folder, exist_ok=True)
    z = zipfile.ZipFile(os.path.join(sumber, asal, asal + ".zip"))

    def kec(a):
        if a is None:
            return None
        h, w = a.shape[:2]
        if h != w:                                             # foto 2:1 diulang supaya persegi
            a = np.tile(a, ((max(1, round(w / h))), max(1, round(h / w))) + (1,) * (a.ndim - 2))
        return a if a.shape[:2] == (uk, uk) else cv2.resize(a, (uk, uk), interpolation=cv2.INTER_AREA)

    c = kec(baca(z, "Color", cv2.IMREAD_COLOR)).astype(np.float32) / 255
    lin = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    mu = lin.mean((0, 1))
    lin = np.maximum(lin / mu, 1e-3)
    lin /= np.maximum(buram(lin, 0.12), 0.05) ** rata          # noda besar yang membuat ubin terlihat berulang
    lin = lin ** kontras
    abu = lin.mean(2, keepdims=True)
    lin = abu + (lin - abu) * JENUH.get(nama, 1.0)
    lin *= 0.5 / lin.mean((0, 1))
    lin = np.where(lin > 0.75, 0.75 + (1 - np.exp(-(lin - 0.75) * 4)) * 0.25, lin)
    s = np.where(lin <= 0.0031308, lin * 12.92, 1.055 * np.clip(lin, 0, 1) ** (1 / 2.4) - 0.055)
    simpan(os.path.join(folder, nama + ".jpg"), s, 84)

    n = kec(baca(z, "NormalGL", cv2.IMREAD_COLOR)).astype(np.float32) / 127.5 - 1
    n /= np.maximum(np.linalg.norm(n, axis=2, keepdims=True), 1e-4)
    simpan(os.path.join(folder, nama + "_Normal.jpg"), n * 0.5 + 0.5, 88)

    kasar = kec(baca(z, "Roughness", cv2.IMREAD_GRAYSCALE)).astype(np.float32) / 255
    ao = kec(baca(z, "AmbientOcclusion", cv2.IMREAD_GRAYSCALE))
    t = kec(baca(z, "Displacement", cv2.IMREAD_GRAYSCALE)).astype(np.float32)
    lo, hi = np.percentile(t, [0.5, 99.5])
    t = np.clip((t - lo) / max(hi - lo, 1), 0, 1)
    if ao is None:                                             # sebagian bahan halus tidak punya AO: hitung dari tinggi
        ao = np.clip(1 - np.maximum(buram(t, 0.03) - t, 0) * 1.2, 0.35, 1)
    else:
        ao = ao.astype(np.float32) / 255
    sifat = np.dstack([t, ao, np.clip(kasar + geser, 0.04, 1)]).astype(np.float32)  # urutan BGR
    if uk > 1024:
        sifat = cv2.resize(sifat, (1024, 1024), interpolation=cv2.INTER_AREA)
    simpan(os.path.join(folder, nama + "_Sifat.jpg"), sifat, 88)
    return f"{nama:13s} <- {asal:18s} kasar {kasar.mean():.2f} ao {ao.mean():.2f}"


if __name__ == "__main__":
    cv2.setNumThreads(2)
    pilih = sys.argv[2:] or list(DAFTAR)
    with ThreadPoolExecutor(5) as e:
        for r in e.map(lambda n: olah(n, sys.argv[1]), pilih):
            print(r)
