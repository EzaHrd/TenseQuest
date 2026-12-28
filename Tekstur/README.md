# Tekstur dan langit Tense Quest

Tekstur foto dan langit di game dibuat dari skrip di folder ini, jadi bisa dibuat ulang kapan saja.

| Skrip | Hasil |
| :--- | :--- |
| `olah.py` | Foto bahan menjadi tiga gambar: warna (`X.jpg`), arah permukaan (`X_Normal.jpg`), dan sifat (`X_Sifat.jpg`) |
| `langit.py` | Foto langit HDRI menjadi langit yang terlihat (`Langit_X.exr`), pantulannya (`Pantul_X.exr`), dan arah cahayanya (`langit.json`) |
| `padatkan.py` | Mengecilkan berkas langit. Wajib dijalankan setelah `langit.py` |

## Cara kerjanya

- **Warna** dinetralkan di sekitar kelabu tengah. Warna akhirnya ditentukan material di Unity, jadi satu foto bisa dipakai beberapa dunia.
- **Sifat** menyimpan tiga hal: merah = kekasaran, hijau = teduh celah, biru = tinggi permukaan (dipakai genangan dan tepi jalan).
- Tekstur yang dekat dengan pemain berukuran 2048 piksel, sisanya 1024.

## Membuat ulang

1. Pasang Python dengan `numpy` dan `opencv-python`, serta Blender untuk `padatkan.py`.
2. Unduh bahan di bawah. Letakkan sebagai `<folder>/<ID>/<ID>.zip` untuk ambientCG dan `<folder>/<nama>/<nama>.hdr` untuk Poly Haven.
3. Dari folder utama repo:

```
python Tekstur/olah.py <folder bahan> [nama ...]
python Tekstur/langit.py <folder langit>
blender -b -P Tekstur/padatkan.py
```

4. Di Unity pilih **TenseQuest > HD > 1 Material**. Untuk kota, lanjutkan dengan **3 Clockwork Town**.

## Bahan dan lisensinya

Semuanya CC0 1.0, jadi bebas dipakai dan diubah.

| Dipakai untuk | Sumber | ID |
| :--- | :--- | :--- |
| Tanah, jalan, lantai, tebing | [ambientCG](https://ambientcg.com) | Grass004, Ground037, Ground106, PavingStones070, PavingStones128, PavingStones138, Tiles141, MetalPlates004, Rock029, Rock030 |
| Bahan bangunan dan benda | [ambientCG](https://ambientcg.com) | Wood059, Rock058, Plaster007, Concrete036, Metal046B, Metal048C, Fabric062, Bark012, ThatchedRoof002A |
| Clockwork Town | [ambientCG](https://ambientcg.com) | PavingStones150, Bricks113A, PaintedPlaster017, RoofingTiles003, Planks037A |
| Langit | [Poly Haven](https://polyhaven.com/hdris) (versi *puresky*) | kloppenheim_06, kloofendal_48d_partly_cloudy, industrial_sunset_02, qwantani_moonrise, evening_road_01, qwantani_night, belfast_sunset |

Foto mentah tidak disimpan di repo karena besar.
