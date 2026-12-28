"""Mengubah foto langit HDRI CC0 (Poly Haven) menjadi langit tiap dunia.

    python -I Tekstur/langit.py <folder unduhan>
    blender -b -P Tekstur/padatkan.py

Tiap langit menghasilkan:
    Langit_X.exr   4096 x 1152, dari puncak langit sampai 11 derajat di bawah ufuk. Mataharinya dihapus, karena
                   matahari di game bergerak sendiri dan digambar oleh shader.
    Pantul_X.exr   bola langit kecil untuk pantulan dan cahaya sekitar
    langit.json    arah matahari di foto dan ragam cahaya sekitar menurut arah
"""
import json, os, sys
os.environ["OPENCV_IO_ENABLE_OPENEXR"] = "1"
import cv2
import numpy as np
from concurrent.futures import ThreadPoolExecutor

AKAR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TUJU = os.path.join(AKAR, "UnityProject", "Assets", "Resources", "HD", "Langit")


def lin(h, k=1.0):
    c = np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)], np.float32)
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4) * k


# nama: (foto, atas, tengah, ufuk, awan terang, kuat pewarnaan, terang, tanah untuk pantulan)
DAFTAR = {
    "Fajar": ("kloppenheim_06", "#5a80c8", "#c2b0da", "#ffd6bd", "#ffe9df", 0.72, 1.0, "#8d8476"),
    "Siang": ("kloofendal_48d_partly_cloudy", "#2a6fce", "#6fb2ee", "#cfe6f6", "#ffffff", 0.78, 1.0, "#8f8a72"),
    "Senja": ("industrial_sunset_02", "#4a5aa8", "#d58fa0", "#ffb478", "#ffd9b8", 0.75, 1.0, "#84694f"),
    "Malam": ("qwantani_moonrise", "#0c1440", "#1d2c66", "#46548f", "#8fa0dc", 0.80, 1.0, "#1f2440"),
    "Purba": ("evening_road_01", "#6a5f8e", "#cf8f7c", "#ffbe74", "#ffdcae", 0.92, 1.0, "#80603f"),
    "Neon": ("qwantani_night", "#0a1036", "#22347c", "#7a5cc0", "#9fc0ff", 0.85, 1.0, "#18284a"),
    "Mimpi": ("belfast_sunset", "#2c2470", "#7a63c0", "#f2b4d2", "#ffd9f2", 0.95, 1.0, "#4a3f78"),
}
SINAR = {"Fajar": 0.9, "Siang": 0.7, "Senja": 0.9, "Purba": 1.0, "Mimpi": 0.5}  # terang di sekitar matahari
LUMA = np.array([0.2126, 0.7152, 0.0722], np.float32)


def olah(nama, sumber):
    foto, atas, tengah, ufuk, awan, kuat, terang, tanah = DAFTAR[nama]
    h = cv2.imread(os.path.join(sumber, foto, foto + ".hdr"), cv2.IMREAD_UNCHANGED)[:, :, ::-1].astype(np.float32)
    H, W = h.shape[:2]
    el = 90 - (np.arange(H, dtype=np.float32) + 0.5) / H * 180
    az = (np.arange(W, dtype=np.float32) + 0.5) / W * 360 - 180
    kecil = cv2.resize(h, (720, 360), interpolation=cv2.INTER_AREA)
    k = kecil[:182] @ LUMA
    y, x = np.unravel_index(k.argmax(), k.shape)
    if foto == "qwantani_night":
        y, x = 170, 460                                        # cahaya kota di ufuk, bukan matahari
    sel, saz = 90 - (y + 0.5) / 2, (x + 0.5) / 2 - 180

    # Terang relatif terhadap langit biru setinggi itu (persentil rendah supaya awan tetap terlihat putih).
    L = h @ LUMA
    med = np.percentile(cv2.resize(L[: H // 2], (512, H // 2), interpolation=cv2.INTER_AREA), 32, axis=1)
    med = cv2.GaussianBlur(med.reshape(-1, 1).astype(np.float32), (0, 0), H / 22, borderType=cv2.BORDER_REPLICATE).ravel()
    med = np.interp(np.arange(H), np.arange(H // 2), med)
    r = L / np.maximum(med[:, None], 1e-5)
    e, s = np.radians(el)[:, None], np.radians(az)[None, :]
    sudut = np.degrees(np.arccos(np.clip(np.sin(e) * np.sin(np.radians(sel)) + np.cos(e) * np.cos(np.radians(sel)) * np.cos(s - np.radians(saz)), -1, 1)))
    malam = nama in ("Malam", "Neon")
    halus = cv2.resize(cv2.GaussianBlur(cv2.resize(r, (W // 4, H // 4), interpolation=cv2.INTER_AREA), (0, 0), W / 4 / 360 * 1.2), (W, H))
    if malam:
        # Langit malam: cahaya di sekitar bulan foto diratakan, bintangnya dipertahankan dan sedikit dikuatkan.
        bintang = np.clip(r - halus - 0.12, 0, 6) * np.clip((sudut - 7) / 8, 0, 1) * np.clip((el[:, None] - 6) / 12, 0, 1)
        r = 1 + np.tanh((halus - 1) * 0.35) * (0.30 if nama == "Neon" else 0.45) + bintang * 3.0
    else:
        # Sinar di sekitar matahari tetap ada, inti mataharinya dihapus.
        batas = 1.55 + SINAR[nama] * np.exp(-(sudut / 26) ** 2)
        r = np.where(r > batas, batas + (1 - np.exp(-(r - batas) * 0.5)) * 0.55, r)
        inti = np.clip(1 - (sudut - 2) / 5, 0, 1); inti = inti * inti * (3 - 2 * inti)
        luas = cv2.resize(cv2.GaussianBlur(cv2.resize(r, (W // 8, H // 8), interpolation=cv2.INTER_AREA), (0, 0), W / 8 / 360 * 4), (W, H))
        r = r * (1 - inti) + luas * inti

    # Palet dunia dari ufuk ke puncak; bagian yang terang condong ke warna awan.
    t = np.clip((el + 2) / 24, 0, 1)[:, None]; t = t * t * (3 - 2 * t)
    u = np.clip((el - 15) / 55, 0, 1)[:, None]; u = u * u * (3 - 2 * u)
    g = lin(ufuk)[None] * (1 - t) + lin(tengah)[None] * t
    g = (g * (1 - u) + lin(atas)[None] * u) * terang
    a = np.clip((r - 1.15) / 1.6, 0, 1)[..., None]
    if malam:
        a = np.clip((r - 1.6) / 1.5, 0, 1)[..., None]          # hanya bintang yang memakai warna awan
    warna = g[:, None] * r[..., None]
    cerah = lin(awan)[None, None] * (g @ LUMA)[:, None, None] / max(1e-4, float(lin(awan) @ LUMA)) * r[..., None]
    warna = warna * (1 - a * 0.8) + cerah * (a * 0.8)
    asli = h / np.maximum(L[..., None], 1e-6) * (g @ LUMA)[:, None, None] * r[..., None]
    c = warna * kuat + asli * (1 - kuat)

    baris = int(H * 101.25 / 180)
    keluar = c[:baris]
    d8 = [cv2.IMWRITE_EXR_TYPE, cv2.IMWRITE_EXR_TYPE_HALF, cv2.IMWRITE_EXR_COMPRESSION, cv2.IMWRITE_EXR_COMPRESSION_ZIP]  # padatkan.py mengubahnya menjadi DWAA
    cv2.imwrite(os.path.join(TUJU, "Langit_" + nama + ".exr"), keluar[:, :, ::-1].astype(np.float32), d8)

    # Bola pantulan: belahan bawah memakai warna tanah.
    b = c.copy()
    bawah = np.clip((-el) / 6, 0, 1)[:, None, None]
    b = b * (1 - bawah) + lin(tanah)[None, None] * float((g @ LUMA)[H // 4]) * 1.6 * bawah
    b = cv2.resize(b.astype(np.float32), (512, 256), interpolation=cv2.INTER_AREA)
    cv2.imwrite(os.path.join(TUJU, "Pantul_" + nama + ".exr"), b[:, :, ::-1], [cv2.IMWRITE_EXR_TYPE, cv2.IMWRITE_EXR_TYPE_HALF, cv2.IMWRITE_EXR_COMPRESSION, cv2.IMWRITE_EXR_COMPRESSION_ZIP])

    # Ragam mendatar: seberapa lebih terang (dan berwarna apa) cahaya dari tiap sisi dibanding rata-ratanya.
    e2 = np.radians(90 - (np.arange(256) + 0.5) / 256 * 180)[:, None]
    a2 = np.radians((np.arange(512) + 0.5) / 512 * 360 - 180)[None]
    bobot = np.cos(e2) * np.ones_like(a2)
    rata = (b * bobot[..., None]).sum((0, 1)) / bobot.sum()
    dx = (b * (bobot * np.cos(e2) * np.sin(a2))[..., None]).sum((0, 1)) / bobot.sum() * 2 / rata
    dz = (b * (bobot * np.cos(e2) * np.cos(a2))[..., None]).sum((0, 1)) / bobot.sum() * 2 / rata
    return nama, {"foto": foto, "azimut": round(saz, 2), "tinggi": round(sel, 2), "x": [round(float(v), 4) for v in dx], "z": [round(float(v), 4) for v in dz],
                  "ufuk": [round(float(v), 4) for v in np.median(c[H // 2 - 24:H // 2 - 8], axis=(0, 1))]}


if __name__ == "__main__":
    os.makedirs(TUJU, exist_ok=True)
    cv2.setNumThreads(2)
    with ThreadPoolExecutor(3) as e:
        hasil = dict(e.map(lambda n: olah(n, sys.argv[1]), sys.argv[2:] or list(DAFTAR)))
    p = os.path.join(TUJU, "langit.json")
    lama = {k["nama"]: k for k in json.load(open(p))["isi"]} if os.path.exists(p) else {}
    lama.update({n: {"nama": n, **h} for n, h in hasil.items()})
    json.dump({"isi": [lama[k] for k in DAFTAR if k in lama]}, open(p, "w"), indent=1)
    for k in lama.values():
        print(k)
