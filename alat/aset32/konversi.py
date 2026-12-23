"""Mengubah lembar gambar sumber menjadi sprite 32 px per tile (satu kerapatan untuk seluruh game).

Pakai: python alat/aset32/konversi.py            -> Assets/Resources/Art32/**
Butuh: Pillow, numpy, scipy.
"""
import re
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image, ImageEnhance, ImageFilter
from scipy import ndimage

AKAR = Path(__file__).resolve().parents[2]
SUMBER = Path(__file__).resolve().parent / "sumber"
HD = AKAR / "UnityProject/Assets/Sprites/ClockworkTownHD"
KELUAR = AKAR / "UnityProject/Assets/Resources/Art32"
PPT = 32  # piksel per tile

# lembar: (kolom, baris, [(folder/nama, tinggi dalam tile), ...]) ; tinggi negatif = lebar yang ditentukan
LEMBAR = {
    "tokoh1": (4, 2, [("Tokoh/Doran", 1.75), ("Tokoh/Isolde", 1.7), ("Tokoh/Corvin", 1.65), ("Tokoh/Thessaly", 1.65),
                       ("Tokoh/Oliver", 1.65), ("Tokoh/Selin", 1.6), ("Tokoh/Anak", 1.25), ("Tokoh/Petani", 1.65)]),
    "tokoh2": (4, 2, [("Tokoh/Robo", 1.5), ("Tokoh/Kondektur", 1.65), ("Tokoh/Insinyur", 1.65), ("Tokoh/PenjagaSurya", 1.65),
                       ("Tokoh/Pertapa", 1.65), ("Tokoh/Kesatria", 1.7), ("Tokoh/Pemimpi", 1.45), ("Tokoh/Dirigen", 1.65)]),
    "boss": (4, 2, [("Boss/Lyra", 4.2), ("Boss/Malakor", 4.6), ("Boss/Vega", 4.4), ("Boss/Paradox", 4.8),
                     ("Boss/Lyra_Serang", 0), ("Boss/Malakor_Serang", 0), ("Boss/Vega_Serang", 0), ("Boss/Paradox_Serang", 0)]),
    "bgn_past": (3, 2, [("Bangunan/Past_Lapak", 3.6), ("Bangunan/Past_Menara", 6.0), ("Bangunan/Past_Arsip", 5.4),
                         ("Bangunan/Past_Mercusuar", 7.0), ("Bangunan/Past_Rumah", 5.2), ("Bangunan/Past_Gerbang", 6.4)]),
    "bgn_future": (3, 2, [("Bangunan/Future_Rumahkaca", 4.6), ("Bangunan/Future_MenaraSurya", 6.6), ("Bangunan/Future_Stasiun", 5.4),
                           ("Bangunan/Future_Pembangkit", 5.2), ("Bangunan/Future_Rumah", 5.2), ("Bangunan/Future_Kios", 3.8)]),
    "bgn_lost": (3, 2, [("Bangunan/Lost_MenaraJam", 6.0), ("Bangunan/Lost_Kapel", 6.0), ("Bangunan/Lost_Pondok", 5.0),
                         ("Bangunan/Lost_Panggung", 5.6), ("Bangunan/Lost_Cermin", 5.4), ("Bangunan/Lost_Pulau", 4.6)]),
    "prop_past": (4, 3, [("Prop/Past_Obor", 2.0), ("Prop/Past_Patung", 2.6), ("Prop/Past_Tong", 1.05), ("Prop/Past_Peti", 1.3),
                          ("Prop/Past_Sumur", 2.2), ("Prop/Past_Panji", 2.5), ("Prop/Past_Rak", 2.6), ("Prop/Past_Pohon", 3.4),
                          ("Prop/Past_PohonMati", 3.2), ("Prop/Past_Semak", 1.1), ("Prop/Past_Lengkung", 3.0), ("Prop/Past_Gerobak", 1.6)]),
    "prop_future": (4, 3, [("Prop/Future_Lampu", 2.6), ("Prop/Future_Bangku", 1.2), ("Prop/Future_Hologram", 1.9), ("Prop/Future_Drone", 1.1),
                            ("Prop/Future_Pohon", 2.8), ("Prop/Future_Semak", 1.3), ("Prop/Future_Panel", 1.6), ("Prop/Future_Mesin", 1.8),
                            ("Prop/Future_Baterai", 3.4), ("Prop/Future_Trem", 2.3), ("Prop/Future_Kristal", 1.9), ("Prop/Future_Pagar", 1.0)]),
    "prop_lost": (4, 3, [("Prop/Lost_Lampu", 2.4), ("Prop/Lost_Pilar", 2.2), ("Prop/Lost_Kristal", 1.7), ("Prop/Lost_Jam", 1.9),
                          ("Prop/Lost_Pohon", 3.2), ("Prop/Lost_PohonMati", 3.0), ("Prop/Lost_Jamur", 1.3), ("Prop/Lost_Bangku", 1.2),
                          ("Prop/Lost_Penyanyi", 1.6), ("Prop/Lost_Surat", 1.4), ("Prop/Lost_Patung", 2.4), ("Prop/Lost_Jembatan", 1.9)]),
    "objek": (4, 3, [("Objek/MukaJam", 3.0), ("Objek/Roda", 2.0), ("Objek/Lonceng", 1.8), ("Objek/Kolam", 2.0),
                      ("Objek/Oven", 2.4), ("Objek/Roti", 0.9), ("Objek/Adonan", 0.9), ("Objek/Lentera", 1.4),
                      ("Objek/Meteor", 1.4), ("Objek/KristalKata", 1.1), ("Objek/Pecahan", 1.1), ("Objek/Teleport", 1.9)]),
    "hewan": (4, 3, [("Hewan/Kucing_Duduk", 0.8), ("Hewan/Kucing_A", 0.7), ("Hewan/Kucing_B", 0.7), ("Hewan/Kucing_Tidur", 0.55),
                      ("Hewan/Merpati_Diam", 0.5), ("Hewan/Merpati_A", 0.75), ("Hewan/Merpati_B", 0.6), ("Hewan/Gagak", 0.6),
                      ("Hewan/Robo_A", 0.75), ("Hewan/Robo_B", 0.75), ("Hewan/Rubah_A", 0.85), ("Hewan/Rubah_B", 0.85)]),
    "jalan": (4, 3, [(f"Tokoh/Pemain_{a}_{i}", 1.6) for a in ("Depan", "Belakang", "Samping") for i in range(4)]),
}

# Aset Present World buatan Julfikar: skala aslinya dipertahankan (tile per sprite = piksel / PPU).
PRESENT = {
    "Bangunan": ["ArchiveLibrary", "Bakery", "GardenGreenhouse", "GrandAcademy", "MarketStall", "VillageCottage", "Windmill",
                 "Workshop", "SteamTrain", "StoneBridge"],
    "Prop": ["AltarBase", "Bench", "ClueStand", "Fountain", "Planter", "Signpost", "Streetlamp", "TimeCrystal", "Tree", "WoodenFence"],
    "Tokoh": ["ArchivistBram", "BakerRina", "Clara", "ConductorBima", "GardenerMaya", "MasterHendra"],
}


def kecilkan(im, w, h, warna=30, tepi=True):
    """Kecilkan dengan alfa pra-kali, tegaskan, alfa 1-bit, palet terbatas, lalu gelapkan garis tepi 1 px."""
    im = im.convert("RGBA")
    kecil = im.convert("RGBa").resize((max(1, w), max(1, h)), Image.BOX).convert("RGBA")
    alfa = np.array(kecil.getchannel("A")) >= 118
    rgb = kecil.convert("RGB").filter(ImageFilter.UnsharpMask(1.0, 70, 2))
    rgb = ImageEnhance.Color(rgb).enhance(1.12)
    rgb = np.array(rgb.quantize(warna, method=Image.MEDIANCUT, dither=0).convert("RGB")).astype(float)
    if tepi and min(w, h) > 10:
        luar = ~ndimage.binary_erosion(np.pad(alfa, 1), structure=[[0, 1, 0], [1, 1, 1], [0, 1, 0]])[1:-1, 1:-1] & alfa
        rgb[luar] = rgb[luar] * 0.42 + np.array([10, 8, 18]) * 0.4
    keluar = np.dstack([rgb.clip(0, 255), np.where(alfa, 255, 0)]).astype(np.uint8)
    keluar[~alfa] = 0
    return Image.fromarray(keluar, "RGBA")


def simpan(im, nama):
    p = KELUAR / f"{nama}.png"
    p.parent.mkdir(parents=True, exist_ok=True)
    im.save(p, optimize=True)


def potong(nama, kolom, baris):
    """Pisahkan benda lewat komponen alfa, lalu kelompokkan ke sel grid berdasarkan titik tengahnya."""
    im = Image.open(SUMBER / f"{nama}.webp").convert("RGBA")
    a = np.array(im)
    isi = a[..., 3] > 60
    label, n = ndimage.label(isi, structure=np.ones((3, 3)))
    luas = ndimage.sum(isi, label, range(1, n + 1))
    pusat = ndimage.center_of_mass(isi, label, range(1, n + 1))
    H, W = isi.shape
    milik = np.full(n + 1, -1)
    for i in range(n):
        if luas[i] < 12:
            continue
        cy, cx = pusat[i]
        milik[i + 1] = min(baris - 1, int(cy * baris / H)) * kolom + min(kolom - 1, int(cx * kolom / W))
    peta = milik[label]
    hasil = []
    for k in range(kolom * baris):
        m = peta == k
        ys, xs = np.where(m)
        b = a.copy()
        b[~m] = 0
        hasil.append(Image.fromarray(b[ys.min():ys.max() + 1, xs.min():xs.max() + 1], "RGBA"))
    return hasil


def kerjakan_lembar(lembar):
    k, b, daftar = LEMBAR[lembar]
    potongan = potong(lembar, k, b)
    for i, ((nama, tinggi), im) in enumerate(zip(daftar, potongan)):
        # Bingkai tokoh yang sama memakai skala bingkai acuannya supaya tinggi badan tidak berdenyut.
        acuan = im.height
        if lembar == "jalan":
            acuan = potongan[0].height
        elif lembar == "boss" and i >= k:
            acuan, tinggi = potongan[i - k].height, daftar[i - k][1]
        skala = tinggi * PPT / acuan
        simpan(kecilkan(im, round(im.width * skala), round(im.height * skala)), nama)
    return len(daftar)


def kerjakan_present(folder):
    for nama in PRESENT[folder]:
        ppu = float(re.search(r"spritePixelsToUnits: ([\d.]+)", (HD / f"HD_{nama}.png.meta").read_text())[1])
        im = Image.open(HD / f"HD_{nama}.png").convert("RGBA")
        im = im.crop(im.getchannel("A").point(lambda v: 255 if v > 60 else 0).getbbox())
        simpan(kecilkan(im, round(im.width * PPT / ppu), round(im.height * PPT / ppu)), f"{folder}/Present_{nama}")
    return len(PRESENT[folder])


def kerjakan_latar(_):
    # Latar layar penuh: 683x384 px (menutup 1366x768 pada pembesaran 2x dan 1920x1080 pada 3x).
    judul = Image.open(SUMBER / "judul.webp").convert("RGB")
    simpan(kecilkan(judul, 683, 384, 96, False), "Latar/Judul")
    arena = Image.open(SUMBER / "arena.webp").convert("RGB")
    w, h = arena.width // 2, arena.height // 2
    for i, nama in enumerate(["PRESENT", "PAST", "FUTURE", "LOST"]):
        x, y = (i % 2) * w, (i // 2) * h
        im = arena.crop((x + 4, y + 4, x + w - 4, y + h - 4))
        t = round(im.width * 384 / 683)
        simpan(kecilkan(im.crop((0, im.height - t, im.width, im.height)), 683, 384, 96, False), f"Latar/Arena_{nama}")
    return 5


def main():
    with ProcessPoolExecutor(max_workers=2) as kolam:
        tugas = [kolam.submit(kerjakan_lembar, n) for n in LEMBAR]
        tugas += [kolam.submit(kerjakan_present, f) for f in PRESENT]
        tugas.append(kolam.submit(kerjakan_latar, None))
        n = sum(t.result() for t in tugas)
    print(f"{n} gambar ditulis ke {KELUAR}")


if __name__ == "__main__":
    main()
