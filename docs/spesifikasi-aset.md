# Spesifikasi Aset Pixel Art Top-Down — Tense Quest

Dokumen ini menjawab issue #19. Acuan: [GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md) §3, §4, §8 dan [pembagian-tugas.md](pembagian-tugas.md).

> **Status: USULAN, menunggu persetujuan Julfikar dan Bunga.** Lisensi dan ukuran tile sudah diperiksa di halaman resmi paket (7 Desember 2026). **Isi tiap paket belum diperiksa** karena halaman paket hanya menampilkan tag, bukan daftar sprite. Kolom "Status" di bagian 3 menunjukkan mana yang pasti dan mana yang harus dicek setelah paket diunduh oleh PIC aset.
>
> `docs/04_Checklist_Aset.xlsx` masih memakai konsep lama (tampak samping, panggung pidato, 16 NPC). **Jangan dipakai** sebelum diperbarui mengikuti daftar di dokumen ini.

---

## 1. Paket yang diusulkan

| Peran | Paket | Ukuran | Jumlah | Lisensi | Sumber |
| :--- | :--- | :---: | :---: | :--- | :--- |
| Lingkungan (lantai, dinding, bangunan, properti kota) | **Kenney — Tiny Town** | 16 × 16 | 130 | CC0 1.0 | https://kenney.nl/assets/tiny-town |
| Karakter (pemain, NPC) dan properti pelengkap | **Kenney — Tiny Dungeon** | 16 × 16 | 130 | CC0 1.0 | https://kenney.nl/assets/tiny-dungeon |

**Alasan memilih:**
1. Keduanya CC0 dan bergaya sama (16 × 16, palet senada), jadi satu tampilan tanpa menimpa gaya.
2. Kenney menyatakan bahwa semua aset di halaman paket berlisensi CC0, boleh dipakai komersial, dan **atribusi tidak wajib** (halaman dukungan Kenney). Kredit tetap kami cantumkan secara sukarela.
3. Repository ini publik. CC0 memperbolehkan salin, ubah, dan distribusi ulang tanpa izin, sehingga aset boleh ikut di-commit.
4. Tidak ada paket berbayar atau berlisensi tidak jelas yang dibutuhkan.

**Bukti lisensi yang diperiksa:** halaman Tiny Town dan Tiny Dungeon menampilkan "CC0 License" yang menaut ke https://creativecommons.org/publicdomain/zero/1.0/; halaman https://kenney.nl/support memuat pernyataan CC0 dan bahwa atribusi tidak wajib.

---

## 2. Spesifikasi teknis (usulan)

| Hal | Nilai |
| :--- | :--- |
| Ukuran tile | **16 × 16 px** |
| Ukuran sprite karakter | **16 × 16 px** (satu tile) |
| Pixels Per Unit | **16** (1 tile = 1 unit Unity) |
| Peta dunia | 40 × 30 tile, sesuai [keputusan.md](keputusan.md) §3 |
| Import Texture | Sprite Mode `Multiple`, Filter Mode `Point (no filter)`, Compression `None`, Mip Maps mati |
| Kamera | Orthographic. Disarankan Pixel Perfect Camera (URP 2D) dengan resolusi acuan 480 × 270, kelipatan bulat dari 1920 × 1080 (4×); perlu diuji juga di 1366 × 768 |
| Urutan render | Lantai, dekorasi, objek dan karakter, selubung efek, UI |
| Sudut pandang | Top-down; hindari sprite tampak samping |

---

## 3. Kebutuhan Sprint 1 (`PRESENT_M1`, Clockmaker's Workshop)

Status: **Pasti** = sudah dipastikan dari sumber resmi. **Cek** = harus dicocokkan dengan isi paket setelah diunduh. **Buat** = hampir pasti tidak ada di paket, perlu dibuat atau diganti.

| Kebutuhan (dari issue #19) | Sumber yang diusulkan | Status | Catatan / rencana cadangan |
| :--- | :--- | :---: | :--- |
| Tileset lantai | Tiny Town | Cek | Cari ubin tanah/batu/kayu yang cocok untuk lantai bengkel |
| Tileset dinding | Tiny Town | Cek | Dinding bangunan atau pagar sebagai batas ruang |
| Perlengkapan bengkel jam (meja kerja, rak, jam) | Tiny Town + Tiny Dungeon | Cek / Buat | Jam dinding atau jam besar kemungkinan **tidak ada**; cadangan: gambar sendiri 16 × 16 atau pakai properti lain yang mirip (mis. bundar/tower) |
| Karakter pemain, 4 arah | Tiny Dungeon | Cek | Pastikan ada pose bawah/atas/samping. Jika hanya satu pose, cadangan: satu sprite per arah (kiri = cermin kanan), tanpa animasi jalan |
| NPC Master Hendra | Tiny Dungeon | Cek | Pilih karakter yang berbeda jelas dari pemain; boleh variasi warna |
| Objek petunjuk 1: papan jadwal | Tiny Town (tanda/papan) | Cek / Buat | Cadangan: sprite papan 16 × 16 buatan sendiri |
| Objek petunjuk 2: catatan lonceng kota | Tiny Town atau Tiny Dungeon (gulungan, buku, lonceng) | Cek / Buat | Cadangan: ikon gulungan/catatan buatan sendiri |
| Zona sebelum dan sesudah pulih | Lihat bagian 4 | Pasti | Tidak membutuhkan aset ganda |
| Panel UI: dialog, Chronos Tuner, slot kepingan kata | Dibuat di Unity (kotak berwarna, TMP) | Pasti | Sudah dibangun lewat kode di T04–T06; tidak diambil dari paket |

**Kesimpulan sementara:** lingkungan dan karakter kemungkinan besar tercukupi oleh dua paket. Jam, papan jadwal, dan catatan lonceng adalah risiko terbesar dan mungkin butuh gambar kecil buatan sendiri. Jumlahnya hanya 2–3 sprite 16 × 16.

---

## 4. Aturan versi rusak dan pulih

Agar tidak menggandakan pekerjaan aset:

- **Pulih = sprite asli** dengan palet paket apa adanya (cerah).
- **Rusak = sprite yang sama** dengan perlakuan visual: pudar/desaturasi, nuansa ungu gelap, dan glitch (geser acak singkat).
- Perlakuan itu dikerjakan lewat kode (`EfekZonaView`, T07) atau tint pada `SpriteRenderer`, bukan lewat sprite terpisah.
- Jika nanti dibutuhkan efek per objek (NPC dan objek terlihat berubah, sesuai [keputusan.md](keputusan.md) §3), cukup tambah materi tint per `SpriteRenderer`, tanpa gambar baru.

---

## 5. Kebutuhan Sprint 2 (daftar awal, belum dipilih)

Belum perlu diputuskan sekarang. Dicatat dari issue #19 agar tidak hilang:

- Peta Present (*Clockwork Town*) dan Past (*Ancient Stone Citadel*): 4 zona dan Altar Kristal masing-masing.
- Professor Oliver, Lyra, Malakor, dan 8 warga.
- Peta Waktu 4 dunia, termasuk siluet terkunci dengan rantai.
- 8 kartu Chronos Codex, kristal waktu, Chronos Core.
- Musik eksplorasi dan boss; suara interaksi, jawaban, dan kristal (paket audio berlisensi jelas dicari terpisah).

---

## 6. Daftar sumber, lisensi, dan atribusi (untuk layar Credits)

| Aset | Pembuat | Lisensi | Tautan lisensi | Wajib atribusi? | Teks kredit yang diusulkan |
| :--- | :--- | :--- | :--- | :---: | :--- |
| Tiny Town | Kenney (kenney.nl) | CC0 1.0 Universal | https://creativecommons.org/publicdomain/zero/1.0/ | Tidak | "Tiny Town by Kenney (kenney.nl), CC0" |
| Tiny Dungeon | Kenney (kenney.nl) | CC0 1.0 Universal | https://creativecommons.org/publicdomain/zero/1.0/ | Tidak | "Tiny Dungeon by Kenney (kenney.nl), CC0" |
| Sprite buatan sendiri (bila ada) | Tim Tense Quest | Ikuti keputusan tim | — | — | — |

Catatan: logo Kenney tidak boleh dipakai terpisah; cukup menyebut nama "Kenney".

---

## 7. Aturan pemakaian

1. Hanya aset berlisensi jelas (CC0 atau setara) yang boleh masuk proyek. Tanpa lisensi jelas = tidak dipakai.
2. Simpan aset di `UnityProject/Assets/Art/<NamaPaket>/` bersama berkas `License` atau tautan lisensinya.
3. Jangan meng-commit arsip `.zip` unduhan; ambil hanya sprite yang dipakai (beserta `.meta`).
4. Jangan mengunggah aset ke issue atau komentar (repo publik).
5. Setiap aset baru wajib ditambahkan ke tabel bagian 6 pada PR yang sama.

---

## 8. Yang perlu diputuskan tim

- [ ] Setuju dengan dua paket Kenney (Tiny Town dan Tiny Dungeon) sebagai paket utama?
- [ ] Setuju dengan ukuran 16 × 16 dan PPU 16?
- [ ] Siapa yang mengunduh paket dan mengisi kolom "Cek" di bagian 3 (usulan: Julfikar, dengan dukungan Bunga)?
- [ ] Jika jam, papan jadwal, atau catatan lonceng tidak ada di paket: gambar sendiri atau cari paket tambahan?

Setelah keputusan di atas disepakati, pemasangan aset ke scene `Misi` dikerjakan di issue terpisah (di luar cakupan #19).
