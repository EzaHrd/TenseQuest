# Panduan dan Lembar Hasil Uji — Sprint 1 (`PRESENT_M1`)

Dokumen ini untuk issue #8: menguji satu misi utuh dan build `.exe` offline. Bagian 1–6 adalah **panduan**. Bagian 7 adalah **lembar hasil** yang diisi saat menguji. Acuan: [keputusan.md](keputusan.md) §5, [plan-implementasi.md](plan-implementasi.md), [format-konten.md](format-konten.md).

> **Aturan pencatatan:** tulis hasil tanpa data pribadi. Sebut PC sebagai "PC-1" dan "PC-2", jangan menulis nama pengguna Windows, nama orang, atau alamat. Folder `UnityProject/Builds/` sudah di-ignore oleh `.gitignore`; jangan menambahkan hasil build ke commit.

> **Status:** kode sampai PR #32 belum pernah dikompilasi atau dimainkan oleh penulisnya (Unity batchmode tidak berlisensi di mesin penulis). Anggap **pengujian ini sebagai kompilasi dan uji pertama**. Temuan galat kompilasi dicatat di bagian 7.1.

---

## 1. Prasyarat

| Hal | Syarat |
| :--- | :--- |
| Branch | `main` sudah memuat PR #29 (soal), #30 (pemulihan), #32 (duel boss). Ambil `git pull origin main` |
| Unity | **6000.6.7f1** |
| Scene di Build Profiles | `Assets/Scenes/Misi.unity` aktif dan menjadi scene pertama (sudah tertulis di `EditorBuildSettings.asset`) |
| Konten | `StreamingAssets/` berisi 5 file CSV. Soal masih berlabel `[DUMMY]` (itu wajar untuk sprint ini) |
| Layar | Resolusi 1920 × 1080; untuk uji kedua gunakan 1366 × 768 |

---

## 2. Langkah A: Unit test di Unity

1. Buka proyek `UnityProject/` di Unity. Tunggu kompilasi selesai.
2. Buka tab **Console**. **Catat setiap error merah** (terutama `error CSxxxx`) di bagian 7.1. Jika ada error kompilasi, hentikan di sini dan laporkan; jangan lanjut ke langkah B.
3. Buka **Window > General > Test Runner > EditMode > Run All**.
4. Catat jumlah test yang lulus dan gagal di bagian 7.1. Target: **semua lulus**.

Unity membuat file `.meta` otomatis. Jika `git status` menunjukkan `.meta` yang berubah (mis. `SoalView.cs.meta`), commit perubahan itu di PR hasil uji.

---

## 3. Langkah B: Uji di Unity Editor (tombol Play)

Buka `Assets/Scenes/Misi.unity`, tekan **Play**. Selama pengujian Console tidak boleh menampilkan error merah (peringatan kuning boleh dicatat).

**Kontrol:** `WASD` atau tombol panah untuk bergerak, `E` untuk memeriksa.

### Skenario 1: Jalur lancar, semua jawaban benar

| # | Langkah | Hasil yang diharapkan |
| :-: | :--- | :--- |
| 1 | Mulai Play | Ruangan tertutup selubung ungu berkedip. HUD kiri atas: "Timeline Stability: 0%". Kristal biru terlihat (Altar) |
| 2 | Jalan ke arah NPC (Master Hendra) dan tekan `E` **sebelum** memeriksa petunjuk | Pesan "Periksa 2 petunjuk dulu." Gerak terkunci, tutup membuka kunci |
| 3 | Periksa dua objek petunjuk dengan `E` (papan jadwal dan catatan lonceng) | Panel "Petunjuk terkumpul 1/2" lalu "2/2". Objek yang sama tidak dihitung dua kali |
| 4 | Tekan `E` pada NPC | Dialog Inggris muncul. Tombol terjemahan beralih Inggris ke Indonesia dan sebaliknya |
| 5 | Lanjut dari dialog | Kartu **Chronos Tuner**: judul, garis waktu, penjelasan Indonesia, rumus `[+] [-] [?]` |
| 6 | Tekan tombol mulai | Soal 1 dari 3 (pilihan ganda). Urutan opsi acak |
| 7 | Jawab `opens` | Soal 2 dari 3 |
| 8 | Jawab `does not open` | Soal 3 dari 3 (susun kata, kepingan acak) |
| 9 | Klik kepingan `Does`, `the town bell`, `ring` berurutan lalu **Kirim** | Panel "Semua soal benar!" dengan Stability 25% dan nama kartu Codex |
| 10 | Tekan Tutup | Selubung ungu **berkilat terang lalu memudar hilang**. HUD menjadi 25%. Muncul notifikasi "Kartu Chronos Codex terbuka" sekitar 3,5 detik |

### Skenario 2: Salah beberapa kali dan Bantuan

Ulangi dari awal (stop lalu Play) sampai soal 1, lalu:

| # | Langkah | Hasil yang diharapkan |
| :-: | :--- | :--- |
| 1 | Jawab salah (`is opening`) 3 kali pada soal 1 | Tiap kali muncul penjelasan Indonesia dan "Coba lagi". **Tetap soal 1**, urutan opsi **tidak berubah** |
| 2 | Tekan **Bantuan** | Teks bantuan tampil. Tekan lagi: tertutup. Urutan opsi tidak berubah |
| 3 | Tekan tombol Tutup panel (jika terlihat) atau coba tekan Esc | Panel soal **tidak bisa ditutup** selama soal berjalan |
| 4 | Jawab benar sampai soal 3. Di soal 3 susun salah (`Do`, `the town bell`, `ring`) lalu Kirim | Penjelasan salah, slot **kosong kembali**, soal 3 tetap |
| 5 | Susun benar lalu Kirim | Panel hasil, Stability 25% |

### Skenario 3: Misi sudah pulih dan Altar

| # | Langkah | Hasil yang diharapkan |
| :-: | :--- | :--- |
| 1 | Setelah misi pulih, tekan `E` pada NPC lagi | Pesan "sudah distabilkan". Stability **tetap 25%**, tidak bertambah |
| 2 | Di **run baru**, langsung tekan `E` di Altar (kristal biru) tanpa menyelesaikan misi | Pesan "Altar belum aktif ... 0% dari 25%". Duel tidak terbuka |
| 3 | Selesaikan misi seperti skenario 1 lalu tekan `E` di Altar | Duel terbuka, "Langkah 1/5", boss "Lyra, Wizard of the Present" |

### Skenario 4: Duel lancar

Jawaban benar per langkah (klik Word Runes lalu **CAST**):

| Langkah | Kalimat awal | Perintah | Susunan benar |
| :-: | :--- | :--- | :--- |
| 1 | I speak English. | MOVE ke Present Continuous [+] | `I am speaking English .` |
| 2 | I am speaking English. | CHANGE ke Present Continuous [-] | `I am not speaking English .` |
| 3 | I am not speaking English. | CHANGE ke Present Continuous [?] | `Am I speaking English ?` |
| 4 | Am I speaking English? | MOVE ke Present Perfect [?] | `Have I spoken English ?` |
| 5 | Have I spoken English? | MOVE_CHANGE ke Present Perfect Continuous [+] | `I have been speaking English .` |

Hasil yang diharapkan: tiap jawaban benar langsung menaikkan **Combo** (1x, 2x, ... 5x), lalu panel menunjukkan "Duel selesai! Mantra benar mandiri: 5/5". Tombol **Tutup** baru muncul di akhir. Tutup memberi pesan "Duel selesai! Kamu mendapatkan Present Crystal." Tekan Tutup lagi. Tekan `E` di Altar sekali lagi: "Kristal dunia ini sudah kamu miliki."

### Skenario 5: Duel dengan salah dua kali (penyelamatan Oliver)

| # | Langkah | Hasil yang diharapkan |
| :-: | :--- | :--- |
| 1 | Di langkah 1, CAST dengan susunan salah (mis. hanya `I`) | "Belum tepat. Sisa kesempatan: 1." Pilihan runes dikosongkan, Combo 0 |
| 2 | CAST salah lagi | **Professor Oliver menstabilkan mantra**: kalimat benar dan tips Indonesia. Duel **otomatis lanjut ke langkah 2** |
| 3 | Selesaikan langkah 2–5 dengan benar | Duel selesai, ringkasan menunjukkan mantra mandiri 4/5 |
| 4 | Selama duel berjalan, coba menutup panel | Tidak ada tombol Tutup sampai duel selesai |

---

## 4. Langkah C: Build `.exe`

1. Buka **File > Build Profiles** (atau Build Settings), pilih platform **Windows**, pastikan `Misi.unity` tercentang.
2. Klik **Build**. Pilih folder `UnityProject/Builds/Sprint1/` (folder ini di-ignore oleh git). Nama berkas: `TenseQuest.exe`.
3. Setelah selesai, pastikan folder `TenseQuest_Data/StreamingAssets/` berisi 5 file CSV (Unity menyalinnya otomatis).
4. Catat di bagian 7.1 apakah build selesai tanpa error, dan ukuran folder build.

---

## 5. Langkah D: Uji `.exe` di luar Unity, offline

1. **Putuskan koneksi internet** (matikan Wi-Fi atau cabut kabel LAN). Konfirmasi dengan membuka peramban: harus gagal memuat halaman.
2. Jalankan `TenseQuest.exe` dari folder build (bukan dari Unity).
3. Ulangi **skenario 1 sampai 5** di atas pada build. Perhatikan khususnya:
   - CSV terbaca: jika muncul panel "Konten gagal dimuat", catat pesan galatnya.
   - Tidak ada crash, macet, atau layar hitam.
   - Teks tajam, tidak terpotong, tombol bisa diklik.
4. Uji pada **dua resolusi**: 1920 × 1080 dan 1366 × 768. Ubah resolusi lewat pengaturan layar Windows, lalu jalankan ulang `.exe` (jendela game tidak bisa diubah ukurannya).
5. **PC kedua (jika tersedia):** salin seluruh folder `Sprint1/` ke PC lain (flashdisk atau berkas zip, jangan lewat repo), jangan instal Unity, lalu ulangi langkah 1–4.

---

## 6. Cara melaporkan temuan

Buat komentar di issue #8 atau issue baru dengan format:

- **Judul:** satu kalimat (mis. "Panel soal tidak muncul setelah menekan Mulai").
- **Skenario dan nomor langkah** (mis. Skenario 1, langkah 6).
- **Yang diharapkan / yang terjadi.**
- **Lingkungan:** Editor atau `.exe`, PC-1 atau PC-2, resolusi.
- **Pesan Console** (salin teks error saja, tanpa path yang memuat nama pengguna Windows).

Jangan melampirkan tangkapan layar yang menampilkan nama pengguna atau akun.

---

## 7. Lembar hasil (diisi saat menguji)

Isi dengan `Lulus`, `Gagal`, atau `-` (tidak diuji), lalu tulis catatan singkat.

### 7.1 Persiapan

| Hal | Hasil | Catatan |
| :--- | :---: | :--- |
| Tanggal uji | | |
| Commit `main` yang diuji (7 karakter pertama) | | |
| Kompilasi di Unity tanpa error (Console) | | Salin error `CSxxxx` bila ada |
| EditMode tests: jumlah lulus / gagal | | |
| Build `.exe` selesai tanpa error | | |
| Ukuran folder build | | |

### 7.2 Skenario (Editor)

| Skenario | Hasil | Catatan |
| :--- | :---: | :--- |
| 1 Jalur lancar sampai pulih | | |
| 2 Salah beberapa kali dan Bantuan | | |
| 3 Zona pulih dan Altar belum aktif | | |
| 4 Duel lancar sampai kristal | | |
| 5 Duel dengan penyelamatan Oliver | | |

### 7.3 Build `.exe` offline

| Pemeriksaan | PC-1 1920×1080 | PC-1 1366×768 | PC-2 |
| :--- | :---: | :---: | :---: |
| `.exe` berjalan dan membaca CSV | | | |
| Skenario 1 | | | |
| Skenario 2 | | | |
| Skenario 3 | | | |
| Skenario 4 | | | |
| Skenario 5 | | | |
| Tanpa internet (sudah diputus dan dicek) | | | |
| Tanpa crash atau macet | | | |
| Teks tajam dan tidak terpotong | | | |

### 7.4 Kriteria selesai issue #8

- [ ] Alur utuh jalan: jalan top-down, 2 petunjuk, dialog `[EN/ID]`, kartu Chronos Tuner, 3 soal, dunia pulih
- [ ] Build `.exe` berjalan dan membaca CSV
- [ ] Diuji tanpa internet, di PC kedua bila tersedia
- [ ] Tidak ada crash atau macet; Console tanpa error
- [ ] Hasil uji dicatat tanpa data pribadi; folder `Builds/` tidak ikut di-commit

### 7.5 Temuan

| # | Skenario / langkah | Deskripsi | Tingkat (blokir / mengganggu / kosmetik) | Issue |
| :-: | :--- | :--- | :---: | :--- |
| | | | | |

---

## 8. Hal yang sudah diketahui (jangan dihitung sebagai temuan baru)

- Semua teks soal dan duel masih berlabel `[DUMMY]`.
- Tampilan masih placeholder: selubung ungu untuk zona rusak, kristal biru untuk Altar, kotak berwarna untuk UI. Aset final menunggu keputusan di PR #31.
- **Ambang Altar sementara 25%** (aturan resmi 100%). Nilainya ada di field `ambangAltar` pada `SceneBootstrap`.
- **Posisi Altar** `(-5.5, 3)` belum pernah dilihat langsung. Jika menutupi objek lain, catat sebagai temuan kosmetik.
- Duel hanya untuk Present World. Duel Past World, `F5` reset, menu dua mode, Pre/Post-Test, save, dan audio belum termasuk Sprint 1.
