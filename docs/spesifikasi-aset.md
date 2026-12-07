# Spesifikasi Aset Pixel Art Top-Down — Tense Quest

Dokumen ini menjawab issue #19. Acuan: [GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md) §3, §4, §8 dan [pembagian-tugas.md](pembagian-tugas.md).

> **Status: USULAN, menunggu persetujuan Julfikar dan Bunga.** Lisensi dan ukuran tile diperiksa di halaman resmi paket (Desember 2026). **Isi tiap paket belum diperiksa** karena halaman paket hanya menampilkan tag, bukan daftar sprite. Kolom "Status" di bagian 3 menunjukkan mana yang sudah pasti dan mana yang harus dicek setelah paket diunduh oleh PIC aset.
>
> `docs/04_Checklist_Aset.xlsx` masih memakai konsep lama (tampak samping, panggung pidato, 16 NPC). **Jangan dipakai** sebelum diperbarui mengikuti daftar di dokumen ini.

---

## 1. Paket yang diusulkan

| Peran | Paket | Ukuran | Jumlah | Lisensi | Sumber |
| :--- | :--- | :---: | :---: | :--- | :--- |
| Lingkungan (lantai, dinding, bangunan, properti kota) | **Kenney — Tiny Town** | 16 × 16 | 130 | CC0 1.0 | https://kenney.nl/assets/tiny-town |
| Karakter (pemain, NPC) dan properti pelengkap | **Kenney — Tiny Dungeon** | 16 × 16 | 130 | CC0 1.0 | https://kenney.nl/assets/tiny-dungeon |

**Alasan memilih:**
1. Keduanya CC0, berukuran sama (16 × 16), dan berasal dari pembuat yang sama, sehingga diperkirakan senada. **Kesenadaan palet belum diverifikasi** dan harus dilihat langsung setelah paket diunduh. Perlu dicatat Tiny Dungeon bertema fantasi, sedangkan kota jam ini bertema kota.
2. Kenney menyatakan bahwa semua aset di halaman paket berlisensi CC0, boleh dipakai komersial, dan **atribusi tidak wajib**. Kredit tetap kami cantumkan secara sukarela, dan logo Kenney tidak boleh dipakai terpisah (cukup menyebut nama "Kenney").
3. Repository ini publik. CC0 memperbolehkan salin, ubah, dan distribusi ulang tanpa izin, sehingga aset boleh ikut di-commit.
4. Tidak ada paket berbayar atau berlisensi tidak jelas yang dibutuhkan.

**Bukti lisensi:** halaman kedua paket menampilkan "CC0 License" yang menaut ke https://creativecommons.org/publicdomain/zero/1.0/, dan https://kenney.nl/support memuat pernyataan CC0 serta atribusi tidak wajib.

---

## 2. Spesifikasi teknis (usulan)

| Hal | Nilai |
| :--- | :--- |
| Ukuran tile | **16 × 16 px** |
| Ukuran sprite karakter di dunia | **16 × 16 px** (satu tile) |
| Pixels Per Unit | **16** (1 tile = 1 unit Unity) |
| Peta dunia | 40 × 30 tile, sesuai [keputusan.md](keputusan.md) §3 |
| Import Texture | Sprite Mode `Multiple`, Filter Mode `Point (no filter)`, Compression `None`, Mip Maps mati. Sheet Kenney berisi jarak antar-tile, jadi saat slicing atur *padding* dan *spacing* sesuai sheet (cek berkas `Tilesheet` yang menyertai paket) |
| Kamera | Orthographic dengan **Pixel Perfect Camera** (URP). Proyek sudah punya `Assets/Settings/Renderer2D.asset` |
| Resolusi acuan kamera | **320 × 180** (usulan). Alasan di bawah |
| Urutan render | Lantai, dekorasi, objek dan karakter, selubung efek, UI |
| Sudut pandang | Top-down; hindari sprite tampak samping |

**Mengapa 320 × 180, bukan 480 × 270:**
- 1920 × 1080 adalah 6× dari 320 × 180, sedangkan 1366 × 768 memberi 4,27× sehingga dipakai 4× (1280 × 720) dengan pinggiran hitam tipis. Dengan 480 × 270, 1366 × 768 hanya memberi 2,84× dan jatuh ke 2× (960 × 540), yaitu pinggiran hitam besar.
- Jendela pandang 320 × 180 adalah 20 × 11,25 tile (orthographic size 5,625), jadi **kamera harus mengikuti pemain** di peta 40 × 30. Jendela pandang mengisi sekitar seperempat peta.
- Alternatif bila pinggiran hitam tidak diinginkan: mode *Upscale Render Texture* atau mengorbankan kerapian piksel di 1366 × 768. Nilai ini harus **diuji** di kedua resolusi sebelum disepakati.

---

## 3. Kebutuhan Sprint 1 (`PRESENT_M1`, Clockmaker's Workshop)

Status: **Pasti** = sudah dipastikan dari sumber resmi. **Cek** = harus dicocokkan dengan isi paket setelah diunduh. **Buat** = hampir pasti tidak ada di paket, perlu dibuat atau diganti. **Tanpa aset** = tidak membutuhkan sprite dari paket.

| Kebutuhan (dari issue #19) | Sumber yang diusulkan | Status | Catatan / rencana cadangan |
| :--- | :--- | :---: | :--- |
| Tileset lantai | Tiny Town | Cek | Cari ubin tanah/batu/kayu yang cocok untuk lantai bengkel |
| Tileset dinding | Tiny Town | Cek | Dinding bangunan atau pagar sebagai batas ruang |
| Perlengkapan bengkel jam (meja kerja, rak, jam) | Tiny Town + Tiny Dungeon | Cek / Buat | Jam dinding atau menara jam kemungkinan **tidak ada**; cadangan: gambar sendiri 16 × 16 atau pakai properti lain yang mirip |
| Karakter pemain, 4 arah | Tiny Dungeon | Cek | Pastikan ada pose bawah/atas/samping. Jika hanya satu pose, cadangan: satu sprite per arah (kiri = cermin kanan), tanpa animasi jalan. Jika tidak ada pose yang layak: cari paket karakter top-down CC0 lain atau gambar sendiri |
| NPC Master Hendra | Tiny Dungeon | Cek | Pilih karakter yang berbeda jelas dari pemain; boleh variasi warna |
| Objek petunjuk 1: papan jadwal | Tiny Town (tanda/papan) | Cek / Buat | Cadangan: sprite papan 16 × 16 buatan sendiri |
| Objek petunjuk 2: catatan lonceng kota | Tiny Town atau Tiny Dungeon (gulungan, buku, lonceng) | Cek / Buat | Cadangan: ikon gulungan/catatan buatan sendiri |
| Zona sebelum dan sesudah pulih | Lihat bagian 4 | Tanpa aset | Tidak membutuhkan aset ganda, tetapi efeknya harus dicek terbaca |
| Panel UI: dialog, Chronos Tuner, slot kepingan kata | Dibuat di Unity (kotak berwarna, TMP) | Tanpa aset | Sudah dibangun lewat kode (T04–T06) sebagai **placeholder**; gaya final UI belum diputuskan |

**Kesimpulan sementara:** lingkungan dan karakter kemungkinan besar tercukupi oleh dua paket. Jam, papan jadwal, dan catatan lonceng adalah risiko terbesar dan mungkin butuh gambar kecil buatan sendiri (sekitar 2–3 sprite 16 × 16).

---

## 4. Aturan versi rusak dan pulih

Agar tidak menggandakan pekerjaan aset:

- **Pulih = sprite asli** dengan palet paket apa adanya (cerah).
- **Rusak = sprite yang sama** dengan perlakuan visual: pudar/desaturasi, nuansa ungu gelap, dan glitch (geser acak singkat).
- Perlakuan itu dikerjakan lewat kode atau tint pada `SpriteRenderer`, bukan lewat sprite terpisah.
- Jika nanti dibutuhkan efek per objek (NPC dan objek terlihat berubah, sesuai [keputusan.md](keputusan.md) §3), cukup tambah material tint per `SpriteRenderer`, tanpa gambar baru.

**Yang belum dipastikan:** efek saat ini (`EfekZonaView`, T07) hanya selubung ungu berkedip dan belum mendesaturasi sprite. GDD meminta kontras "Vibrant Restored vs. Desaturated Glitch". Setelah aset Kenney terpasang, periksa apakah selubung itu cukup terbaca di atas palet cerahnya. Jika tidak, tambahkan desaturasi (mis. melalui Color Adjustments pada Volume URP).

---

## 5. Kebutuhan Sprint 2 (daftar awal, belum dipilih)

Belum perlu diputuskan sekarang. Dicatat dari issue #19 beserta usulan ukuran supaya tidak hilang. Semua ukuran di bawah **hanya usulan** dan diputuskan saat issue terkait dikerjakan.

| Kebutuhan | Usulan ukuran | Catatan |
| :--- | :--- | :--- |
| Peta Present (*Clockwork Town*) dan Past (*Ancient Stone Citadel*): 4 zona + Altar Kristal | Tile 16 × 16, peta 40 × 30 | Cek kecukupan paket untuk tema batu/kota kuno |
| Professor Oliver, Lyra, Malakor, Master Hendra, 8 warga | Sprite dunia 16 × 16 | Sekitar 12 karakter unik; **kecukupan jumlah karakter di Tiny Dungeon belum dicek** |
| Wizard/boss pada layar duel | Potret 64 × 64 (usulan) | Diputuskan saat duel dikerjakan |
| Kristal waktu | 16 × 16 di dunia, 32 × 32 untuk ikon UI | |
| Chronos Core | 32 × 32 atau 48 × 48 | |
| Peta Waktu (4 dunia, siluet terkunci dengan rantai) | Gambar UI, bukan tile | Dibuat sendiri atau dari paket UI |
| 8 kartu Chronos Codex | Gambar UI atau panel 9-slice | |
| Musik eksplorasi dan boss; suara interaksi, jawaban, kristal | — | Dicari terpisah dengan syarat lisensi yang sama (CC0 atau setara) |

---

## 6. Daftar sumber, lisensi, dan atribusi (untuk layar Credits)

CC0 berlaku per paket, jadi satu baris per paket mencakup semua aset di dalamnya. Aset yang berasal dari paket lain atau buatan sendiri **wajib mendapat baris sendiri** pada PR yang menambahkannya.

| Aset | Pembuat | Lisensi | Tautan lisensi | Wajib atribusi? | Teks kredit yang diusulkan |
| :--- | :--- | :--- | :--- | :---: | :--- |
| Tiny Town | Kenney (kenney.nl) | CC0 1.0 Universal | https://creativecommons.org/publicdomain/zero/1.0/ | Tidak | "Tiny Town by Kenney (kenney.nl), CC0" |
| Tiny Dungeon | Kenney (kenney.nl) | CC0 1.0 Universal | https://creativecommons.org/publicdomain/zero/1.0/ | Tidak | "Tiny Dungeon by Kenney (kenney.nl), CC0" |
| Sprite buatan sendiri (bila ada) | Tim Tense Quest | **Usulan: CC0**, mengikuti paket agar seragam. Menunggu keputusan tim | — | — | — |

---

## 7. Aturan pemakaian

1. Hanya aset berlisensi jelas (CC0 atau setara) yang boleh masuk proyek. Tanpa lisensi jelas = tidak dipakai.
2. Simpan aset di `UnityProject/Assets/Art/<NamaPaket>/` bersama berkas lisensinya. **Folder `Art/` adalah konvensi baru** dan belum ada di tabel folder [arsitektur.md](arsitektur.md); perlu disetujui tim (lihat bagian 8).
3. Jangan meng-commit arsip `.zip` unduhan; ambil hanya sprite yang dipakai (beserta `.meta`).
4. Jangan mengunggah aset ke issue atau komentar (repo publik).
5. Setiap aset baru wajib ditambahkan ke tabel bagian 6 pada PR yang sama.

---

## 8. Yang perlu diputuskan tim

- [ ] Setuju dengan dua paket Kenney (Tiny Town dan Tiny Dungeon) sebagai paket utama?
- [ ] Setuju dengan ukuran 16 × 16 dan PPU 16?
- [ ] Setuju dengan resolusi acuan kamera 320 × 180 (pinggiran hitam tipis di 1366 × 768), atau memilih alternatif di bagian 2?
- [ ] Setuju dengan folder `UnityProject/Assets/Art/<NamaPaket>/` (dan menambahkannya ke `arsitektur.md`)?
- [ ] Lisensi sprite buatan sendiri: CC0 seperti paket?
- [ ] Siapa yang mengunduh paket dan mengisi kolom "Cek" di bagian 3 (usulan: Julfikar, dengan dukungan Bunga)?
- [ ] Jika jam, papan jadwal, atau catatan lonceng tidak ada di paket: gambar sendiri atau cari paket tambahan?

Setelah keputusan di atas disepakati, pemasangan aset ke scene `Misi` dikerjakan di issue terpisah (di luar cakupan #19).
