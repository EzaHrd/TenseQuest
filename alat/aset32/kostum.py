"""Kostum pemain: geser rona piksel biru (jubah) pada sprite Pemain; bentuk dan ukuran piksel tetap sama."""
import colorsys
from pathlib import Path

from PIL import Image

AKAR = Path(__file__).resolve().parents[2] / "UnityProject/Assets/Resources/Art32"
# rona tujuan, pengali kejenuhan, pengali terang
WARNA = {"merah": (0.99, 1.05, 1.15), "hijau": (0.36, 0.85, 1.0), "ungu": (0.77, 0.95, 1.12), "emas": (0.115, 1.05, 1.45)}


def ganti(gambar, rona, jenuh, terang):
    hasil = gambar.convert("RGBA")
    px = hasil.load()
    for y in range(hasil.height):
        for x in range(hasil.width):
            r, g, b, a = px[x, y]
            h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            if a and 0.55 < h < 0.72 and s > 0.35 and v > 0.12:
                r, g, b = colorsys.hsv_to_rgb(rona, min(1, s * jenuh), min(1, v * terang))
                px[x, y] = (round(r * 255), round(g * 255), round(b * 255), a)
    return hasil


def main():
    tujuan = AKAR / "Kostum"
    tujuan.mkdir(exist_ok=True)
    for berkas in sorted((AKAR / "Tokoh").glob("Pemain_*_*.png")):
        akhiran = berkas.stem.removeprefix("Pemain_")
        for nama, w in WARNA.items():
            ganti(Image.open(berkas), *w).save(tujuan / f"{nama}_{akhiran}.png")


if __name__ == "__main__":
    main()
