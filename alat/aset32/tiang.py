"""Tiang gantung kayu (lonceng dan lentera): 72x88 piksel seni, digambar per piksel dengan palet kayu peta."""
import sys
from pathlib import Path

from PIL import Image, ImageDraw

AKAR = Path(__file__).resolve().parents[2] / "UnityProject/Assets/Resources/Art32/Objek"
GARIS, GELAP, KAYU, TERANG, KILAU = (43, 26, 24), (92, 56, 36), (138, 86, 48), (178, 118, 64), (214, 158, 92)
BATU = [(58, 54, 66), (104, 98, 108), (142, 134, 138), (178, 170, 166)]


def balok(d, x, y, w, h, tegak):
    d.rectangle((x, y, x + w - 1, y + h - 1), fill=GARIS)
    d.rectangle((x + 1, y + 1, x + w - 2, y + h - 2), fill=KAYU)
    if tegak:
        d.line((x + 1, y + 1, x + 1, y + h - 2), fill=KILAU)
        d.line((x + 2, y + 1, x + 2, y + h - 2), fill=TERANG)
        d.line((x + w - 2, y + 1, x + w - 2, y + h - 2), fill=GELAP)
        for i in range(6, h - 6, 11):
            d.point([(x + 4, y + i), (x + 4, y + i + 1), (x + 3, y + i + 5)], fill=GELAP)
    else:
        d.line((x + 1, y + 1, x + w - 2, y + 1), fill=KILAU)
        d.line((x + 1, y + 2, x + w - 2, y + 2), fill=TERANG)
        d.line((x + 1, y + h - 2, x + w - 2, y + h - 2), fill=GELAP)
        for i in range(7, w - 6, 13):
            d.point([(x + i, y + 4), (x + i + 1, y + 4), (x + i + 5, y + 5)], fill=GELAP)


im = Image.new("RGBA", (72, 88))
d = ImageDraw.Draw(im)
for x in (7, 57):
    balok(d, x, 6, 8, 74, True)
for i in range(13):  # penyangga serong
    for x, a in ((15 + i, 1), (56 - i, -1)):
        d.line((x, 25 - i, x, 28 - i), fill=GARIS)
        d.line((x, 26 - i, x, 27 - i), fill=TERANG if a > 0 else KAYU)
balok(d, 1, 4, 70, 9, False)
for x in (3, 53):  # alas batu
    d.rectangle((x, 76, x + 15, 86), fill=BATU[0])
    d.rectangle((x + 1, 77, x + 14, 85), fill=BATU[1])
    d.rectangle((x + 1, 77, x + 14, 79), fill=BATU[3])
    d.rectangle((x + 1, 80, x + 9, 81), fill=BATU[2])
    d.line((x + 8, 82, x + 8, 85), fill=BATU[0])
d.rectangle((33, 11, 38, 15), fill=GARIS)  # kait besi
d.rectangle((34, 12, 37, 13), fill=BATU[3])
im.save(AKAR / "Tiang.png")
