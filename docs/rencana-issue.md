# Rencana Issue: 8 Desember 2026, satu misi utuh

**Status: DRAF, menunggu review.** Belum ada yang dikirim ke GitHub.
Disusun 1 Desember 2026. Acuan: PRD, GDD, Pembagian Tugas, [keputusan.md](keputusan.md), [arsitektur.md](arsitektur.md).
Revisi 2: pemangkasan **Tahap A** diterapkan dan arsitektur **MVP** dipakai.

Nomor `T00`–`T16` adalah nomor sementara (`T02` ditunda). Saat dikirim, diganti nomor issue GitHub.

## Ringkasan

| No | Judul | Hasil yang bisa dilihat | Menunggu | PIC (usulan) | Jam | Prioritas | Target |
|---|---|---|---|---|---|---|---|
| T00 | Kerangka MVP | Folder, assembly, dan panduan masuk repo | - | Bunga | 2 | P0 | 2 Des |
| T01 | Format konten dan contoh misi DUMMY | File CSV contoh dan panduan isi | - | Bunga | 2 | P0 | 2 Des |
| T03 | Layar dunia dan karakter berjalan | Kotak karakter bisa jalan | T00 | Julfikar | 3 | P0 | 2 Des |
| T04 | Interaksi NPC dengan tombol E | Tekan E membuka panel percakapan | T03 | Julfikar | 2 | P0 | 3 Des |
| T05 | Soal dimuat dari file CSV | Panel menampilkan soal dari file | T01, T04 | Bunga | 5 | P0 | 3 Des |
| T06 | Percakapan 6 soal berurutan | Jawab 6 soal sampai selesai | T05 | Bunga | 4 | P0 | 4 Des |
| T07 | Pengecekan otomatis konten | File salah ditolak dengan pesan jelas | T05 | Julfikar | 4 | P0 | 5 Des |
| T08 | Build Windows pertama | Game jalan di luar Unity | T05 | Bunga | 2 | P0 | 4 Des |
| T09 | Salah jawab: nyawa dan penjelasan | Nyawa berkurang, penjelasan muncul | T06 | Bunga | 3 | P0 | 5 Des |
| T10 | Kalah dan ulang dari soal 1 | Salah kelima mengulang misi | T09 | Bunga | 2 | P0 | 6 Des |
| T11 | Pengacakan pilihan jawaban | Urutan pilihan diacak sesuai aturan | T10 | Bunga | 1 | P0 | 6 Des |
| T12 | Tombol bantuan | Bantuan buka/tutup tanpa efek samping | T11 | Julfikar | 2 | P0 | 6 Des |
| T13 | Kartu kapan tense dipakai | Kartu muncul sebelum soal 1 | T06 | Julfikar | 2 | P0 | 6 Des |
| T14 | Perubahan dunia dan layar menang | Gambar berganti, layar menang | T06 | Julfikar | 3 | P0 | 7 Des |
| T15 | Uji satu misi (satu putaran) | Daftar bug dan perbaikannya | T07, T10–T14 | Bersama | 2 | P0 | 7 Des |
| T16 | Build akhir diuji di PC kedua (offline) | Misi tamat di PC lain tanpa internet | T08, T15 | Bunga | 3 | P0 | 8 Des |

Bisa mulai langsung: **T00, T01**.
**Ditunda:** T02 (spesifikasi aset). Julfikar memakai aturan aset di Checklist Aset.

## Apakah realistis sampai 8 Desember?

| Hitungan (2–8 Desember) | Jam |
|---|---|
| Pengerjaan 16 issue | 42 |
| Review Bunga: 7 issue besar × 0,5 jam, 9 issue kecil × 0,25 jam | sekitar 6 |
| **Total** | **sekitar 48** |
| Dengan cadangan untuk junior (+20%) | sekitar 58 |
| Kapasitas minimal di PRD (satu developer) | 25 |

**Hanya realistis jika Bunga dan Julfikar sanggup minimal 48 jam gabungan (sekitar 7 jam per hari).**

- Draf pertama menyebut Tahap A menjadi sekitar 41 jam. Itu terlalu optimistis: tanpa MVP, hitungan rincinya sekitar 44 jam.
- MVP menambah sekitar 4 jam (T00, T05, T06).
- Pengerjaan: Bunga 24 jam, Julfikar 16 jam, bersama 2 jam. Review menambah sekitar 6 jam untuk Bunga.
- Julfikar juga harus menyerahkan konten dan aset Present paling lambat 8 Desember.
- Angka jam adalah perkiraan kasar dengan bantuan AI.

### Tahap A yang diterapkan

- T02 ditunda.
- T15 menjadi satu putaran uji.
- Tes otomatis hanya untuk pengecekan konten (T07) dan aturan nyawa (T09, T10), ditambah satu tes contoh di T00.
- Review issue kecil sekitar 15 menit.

### Cadangan bila terlambat (Tahap B, belum disetujui)

Bila T09 belum selesai pada 5 Desember, Bunga memutuskan apakah T07 pindah ke 9 Desember (hemat 4 jam) dan T08 digabung ke T16 (hemat 2 jam). Memindah T07 mengubah keputusan.md §1.

## Aturan untuk semua issue

- Ikuti [CLAUDE.md](../CLAUDE.md): satu issue = satu branch = satu PR; hanya Bunga yang merge.
- Ikuti [arsitektur.md](arsitektur.md) (MVP). Syarat tiap PR berisi kode: View tidak berisi aturan game, Model tidak mengenal View atau Presenter.
- Hanya bentuk dasar Unity, UI Unity, dan font bawaan (`Text` lama dengan `LegacyRuntime`, tanpa TextMeshPro). Tidak mengunduh apa pun. Tanpa audio.
- Soal contoh diberi label `DUMMY`.
- Jangan dua issue mengubah scene yang sama bersamaan. Buat tiap panel sebagai prefab.
- Setiap PR: Console tanpa error, file `.meta` ikut.

---

## T00: Kerangka MVP

**Tujuan:** Semua issue berikutnya punya tempat kode yang sama dan aturan yang jelas.

**Konteks dan rujukan:** keputusan.md §4; arsitektur.md; PRD Arsitektur Sistem.

**Langkah**
1. Buat folder sesuai arsitektur.md.
2. Buat Assembly Definition `TenseQuest.Core`, `TenseQuest.View`, dan tes Edit Mode.
3. Buat satu contoh kecil Model, Presenter, interface View, dan satu tes yang lulus.
4. Masukkan `docs/arsitektur.md`, `docs/keputusan.md` terbaru, dan `docs/rencana-issue.md`.
5. Tambahkan rujukan arsitektur.md di CLAUDE.md.

**Kriteria selesai**
- [ ] Struktur folder sesuai arsitektur.md
- [ ] `Core` tidak mengacu ke `View`
- [ ] Satu tes contoh lulus di Test Runner
- [ ] Dokumen dan CLAUDE.md terbarui
- [ ] Console tanpa error

**Cara mengetes:** Buka proyek, periksa Console, jalankan Test Runner.

**Ketergantungan:** Tidak ada.
**Tidak dikerjakan:** fitur game, library pihak ketiga.
**Branch:** `t00-kerangka-mvp` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T01: Format konten dan contoh misi DUMMY

**Tujuan:** Julfikar bisa mulai menulis soal, dan program punya data untuk dibaca.

**Konteks dan rujukan:** PRD Use Case 3 dan P0 #8; GDD Game Design Definitions (Konten); keputusan.md §2 dan Catatan lain; Pembagian Tugas (Persiapan s.d. 3 Des).

**Langkah**
1. Buat `soal.csv` dengan kolom: `id`, `id_misi`, `urutan`, `tense`, `pembicara`, `soal`, `pilihan_1`, `pilihan_2`, `pilihan_3`, `jawaban` (angka 1–3), `bantuan`, `penjelasan`.
2. Buat `misi.csv` dengan kolom: `id_misi`, `tense`, `judul_kartu`, `teks_kartu`.
3. Isi satu misi Simple Present: 6 soal berlabel `DUMMY` yang membentuk percakapan.
4. Simpan di `UnityProject/Assets/StreamingAssets/` (UTF-8, pemisah koma).
5. Tulis `docs/format-konten.md`: arti tiap kolom, satu contoh, cara mengunduh CSV dari Google Sheets.

**Kriteria selesai**
- [ ] Dua file CSV berisi satu misi, 6 soal, semuanya berlabel DUMMY
- [ ] Tiap soal punya 3 pilihan, 1 jawaban, bantuan, dan penjelasan
- [ ] Panduan bisa dipahami tanpa membuka Unity
- [ ] Panduan sudah dikirim ke Julfikar

**Cara mengetes:** Buka CSV di spreadsheet; kolom tidak bergeser. Julfikar mencoba menambah satu baris hanya dengan panduan.

**Ketergantungan:** Tidak ada.
**Tidak dikerjakan:** kode pembaca, soal asli, soal boss.
**Branch:** `t01-format-konten` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T03: Layar dunia dan karakter berjalan

**Tujuan:** Pemain bisa berjalan di satu layar dunia.

**Konteks dan rujukan:** PRD Use Case 1 dan Batasan Teknis (satu layar tanpa scrolling); GDD Technical Specs dan User Interface (Kontrol); keputusan.md §1.

**Langkah**
1. Buat scene `Misi` dan jadikan satu-satunya scene di Build Settings.
2. Susun latar dan lantai dari bentuk dasar.
3. Buat karakter (kotak) yang bergerak dengan WASD dan tombol panah di area jalan (kode di `Scripts/View/`).
4. Batasi karakter agar tidak keluar area; kamera diam.

**Kriteria selesai**
- [ ] WASD dan tombol panah menggerakkan karakter
- [ ] Karakter tidak bisa keluar layar
- [ ] Tampilan utuh pada 1920×1080 dan 1366×768

**Cara mengetes:** Tekan Play, coba semua tombol, dorong ke setiap tepi, ganti ukuran Game view.

**Ketergantungan:** T00.
**Tidak dikerjakan:** NPC, animasi, gambar asli, menu.
**Branch:** `t03-layar-dunia` · **Perkiraan:** 3 jam · **Prioritas:** P0

## T04: Interaksi NPC dengan tombol E

**Tujuan:** Pemain bisa memulai percakapan.

**Konteks dan rujukan:** PRD Interaksi Utama #1; GDD User Interface (Kontrol, Panel soal).

**Langkah**
1. Tambah satu NPC (bentuk dasar berwarna lain).
2. Saat karakter dekat, tampilkan tulisan "Tekan E".
3. View meneruskan tombol E ke Presenter; Presenter menyuruh View membuka panel percakapan kosong.
4. Kunci gerak karakter selama panel terbuka.

**Kriteria selesai**
- [ ] Tulisan "Tekan E" hanya muncul saat dekat
- [ ] E saat jauh tidak melakukan apa-apa
- [ ] Karakter tidak bergerak saat panel terbuka

**Cara mengetes:** Tekan E dari jauh dan dekat; saat panel terbuka, tekan WASD dan E berulang.

**Ketergantungan:** T03.
**Tidak dikerjakan:** isi soal, kartu tense.
**Branch:** `t04-interaksi-npc` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T05: Soal dimuat dari file CSV

**Tujuan:** Isi game berasal dari data, bukan ditulis di kode.

**Konteks dan rujukan:** PRD P0 #8, Use Case 3, Model Data; keputusan.md §1.

**Langkah**
1. Buat data misi dan soal di `Model`.
2. Di `Data`, baca `soal.csv` dan `misi.csv` dari `StreamingAssets`, termasuk teks berkoma dan bertanda kutip.
3. Presenter mengambil soal pertama dan menyuruh View menampilkan pembicara, soal, dan 3 pilihan.

**Kriteria selesai**
- [ ] Panel menampilkan soal pertama dari file
- [ ] Mengubah teks di CSV mengubah tampilan tanpa mengubah kode
- [ ] Teks berisi koma dan tanda kutip tampil benar
- [ ] Teks panjang tidak terpotong

**Cara mengetes:** Ubah soal 1 menjadi kalimat panjang berkoma dan bertanda kutip, lalu Play.

**Ketergantungan:** T01, T04.
**Tidak dikerjakan:** pengecekan konten (T07), menjawab (T06).
**Branch:** `t05-muat-csv` · **Perkiraan:** 5 jam · **Prioritas:** P0

## T06: Percakapan 6 soal berurutan

**Tujuan:** Pemain bisa menjawab dari soal 1 sampai 6.

**Konteks dan rujukan:** PRD P0 #1; GDD Winning dan Player Properties (Progres soal); keputusan.md §3 (urutan soal tidak diacak).

**Langkah**
1. Buat Presenter misi (mesin aturan): jawab, benar/salah, selesai. Soal aktif disimpan di Model.
2. Tiga tombol pilihan bisa diklik dengan mouse.
3. Benar: tampilkan teks "Benar" dan lanjut. Salah: tampilkan "Salah" dan tetap di soal itu.
4. Tampilkan progres 1/6.

**Kriteria selesai**
- [ ] Soal tampil sesuai kolom `urutan`
- [ ] Progres maju hanya saat benar
- [ ] Setelah soal 6 benar, panel tertutup dan tercatat "misi selesai"
- [ ] Benar/salah ditandai dengan teks, bukan hanya warna
- [ ] Aturan ada di Presenter; tombol hanya meneruskan klik

**Cara mengetes:** Jawab semua benar; ulangi dengan beberapa salah.

**Ketergantungan:** T05.
**Tidak dikerjakan:** nyawa, penjelasan, acak, layar menang.
**Branch:** `t06-enam-soal` · **Perkiraan:** 4 jam · **Prioritas:** P0

## T07: Pengecekan otomatis konten

**Tujuan:** Soal yang tidak lengkap atau salah tidak masuk ke game.

**Konteks dan rujukan:** PRD P0 #8, Use Case 3, Strategi Pengujian; keputusan.md §2.

**Langkah**
1. Tolak: kolom kosong, `id` ganda, jumlah soal misi bukan 6, pilihan bukan tepat 3, `jawaban` bukan tepat satu angka 1–3.
2. Tolak juga misi tanpa kartu tense.
3. Pengecekan ditulis di `Data`; Presenter menyuruh View menampilkan pesan di layar berisi nama file, nomor baris, dan alasan; misi tidak dimulai.
4. Tambah tes otomatis untuk tiap kasus.

**Kriteria selesai**
- [ ] Setiap kasus di atas ditolak dengan pesan yang menyebut baris
- [ ] Kolom pilihan ke-4 yang terisi ditolak
- [ ] CSV contoh DUMMY lolos
- [ ] File hilang memunculkan pesan, bukan crash
- [ ] Tes otomatis lulus

**Cara mengetes:** Rusak salinan CSV, satu kesalahan per percobaan, lalu Play.

**Ketergantungan:** T05.
**Tidak dikerjakan:** pengecekan grammar, soal boss, editor soal.
**Branch:** `t07-cek-konten` · **Perkiraan:** 4 jam · **Prioritas:** P0

## T08: Build Windows pertama

**Tujuan:** Menemukan masalah build sejak awal.

**Konteks dan rujukan:** PRD Dukungan Platform dan Risiko (Build bermasalah di PC expo).

**Langkah**
1. Atur build Windows 64-bit.
2. Build ke folder `UnityProject/Builds/` (tidak ikut repo).
3. Jalankan hasilnya; pastikan CSV terbaca.
4. Tulis `docs/cara-build.md`.

**Kriteria selesai**
- [ ] File `.exe` berjalan di luar Unity
- [ ] Soal dari CSV tampil di build
- [ ] Mengubah CSV di folder build mengubah soal
- [ ] Folder build tidak ikut di PR

**Cara mengetes:** Jalankan `.exe`, temui NPC, periksa soal.

**Ketergantungan:** T05.
**Tidak dikerjakan:** installer, ikon aplikasi, uji PC kedua (boleh dicoba bila PC tersedia).
**Branch:** `t08-build-awal` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T09: Salah jawab, nyawa, dan penjelasan

**Tujuan:** Kesalahan punya akibat dan memberi pelajaran.

**Konteks dan rujukan:** PRD P0 #3 dan #5, Use Case 2; GDD Player Properties (Nyawa).

**Langkah**
1. Simpan nyawa di Model; aturan pengurangannya di Presenter.
2. Tampilkan indikator nyawa (angka dan bentuk dasar).
3. Saat salah: kurangi 1, tampilkan panel penjelasan dengan tombol tutup.
4. Setelah ditutup, soal yang sama muncul lagi.
5. Tambah tes otomatis Presenter dengan View tiruan.

**Kriteria selesai**
- [ ] Nyawa mulai dari 5 dan berkurang 1 tiap salah
- [ ] Penjelasan sesuai soal yang dijawab
- [ ] Pilihan tidak bisa diklik saat penjelasan terbuka
- [ ] Tes otomatis nyawa lulus

**Cara mengetes:** Salah di soal 1 dan soal 3; klik cepat berulang pada pilihan.

**Ketergantungan:** T06.
**Tidak dikerjakan:** kalah dan ulang (T10), suara.
**Branch:** `t09-nyawa-penjelasan` · **Perkiraan:** 3 jam · **Prioritas:** P0

## T10: Kalah dan ulang dari soal 1

**Tujuan:** Salah kelima mengulang percobaan.

**Konteks dan rujukan:** PRD P0 #3 dan Use Case 2; GDD Losing; keputusan.md §1.

**Langkah**
1. Pada salah kelima, tampilkan penjelasan, lalu layar "Coba lagi".
2. Tombol "Coba lagi" memulai dari soal 1 dengan 5 nyawa.
3. Tambah tes otomatis.

**Kriteria selesai**
- [ ] Salah ke-4 belum mengakhiri percobaan
- [ ] Salah ke-5 memunculkan layar "Coba lagi"
- [ ] Setelah ulang: soal 1, nyawa 5, progres 1/6
- [ ] Bisa kalah dan ulang berkali-kali tanpa macet

**Cara mengetes:** Kalah di soal 1; kalah di soal 6; kalah dua kali berturut-turut.

**Ketergantungan:** T09.
**Tidak dikerjakan:** simpan progres, kembali ke menu.
**Branch:** `t10-kalah-ulang` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T11: Pengacakan pilihan jawaban

**Tujuan:** Pemain tidak menghafal posisi jawaban.

**Konteks dan rujukan:** keputusan.md §3; PRD Use Case 2.

**Langkah**
1. Acak urutan 3 pilihan saat soal dimunculkan di awal percobaan.
2. Acak lagi setelah panel penjelasan ditutup.
3. Acak dilakukan di Presenter; penilaian mengikuti isi pilihan, bukan posisi.

**Kriteria selesai**
- [ ] Pilihan diacak di tiap soal dan tiap percobaan baru
- [ ] Diacak lagi setelah penjelasan ditutup
- [ ] Urutan soal tidak pernah berubah
- [ ] Jawaban benar tetap dinilai benar di posisi mana pun

Hasil acak boleh kebetulan sama dengan urutan sebelumnya.

**Cara mengetes:** Mainkan 3 kali dan catat posisi jawaban benar; salah beberapa kali.

**Ketergantungan:** T10.
**Tidak dikerjakan:** acak urutan soal.
**Branch:** `t11-acak-pilihan` · **Perkiraan:** 1 jam · **Prioritas:** P0

## T12: Tombol bantuan

**Tujuan:** Pemain bisa memahami soal tanpa hukuman.

**Konteks dan rujukan:** PRD P0 #5; GDD Player Rewards (Bantuan); keputusan.md §3.

**Langkah**
1. Tambah tombol "Bantuan" di panel soal.
2. Tampilkan teks `bantuan` soal aktif dengan tombol tutup.

**Kriteria selesai**
- [ ] Bantuan bisa dibuka kapan saja saat soal tampil
- [ ] Nyawa tidak berkurang
- [ ] Buka/tutup tidak mengacak ulang pilihan
- [ ] Teks bantuan sesuai soal aktif

**Cara mengetes:** Catat urutan pilihan, buka-tutup bantuan 5 kali, bandingkan.

**Ketergantungan:** T11.
**Tidak dikerjakan:** tutorial, terjemahan otomatis.
**Branch:** `t12-bantuan` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T13: Kartu kapan tense dipakai

**Tujuan:** Pemain tahu konteks tense sebelum menjawab.

**Konteks dan rujukan:** PRD P0 #1; GDD Game Design Definitions (Misi).

**Langkah**
1. Saat E ditekan, tampilkan kartu dari `misi.csv`.
2. Tombol "Mulai" membuka soal 1.

**Kriteria selesai**
- [ ] Kartu berbahasa Indonesia muncul sebelum soal 1
- [ ] Isinya berasal dari CSV
- [ ] "Mulai" bisa diklik dengan mouse
- [ ] Karakter tetap terkunci saat kartu terbuka

**Cara mengetes:** Ubah teks kartu di CSV, Play, temui NPC.

**Ketergantungan:** T06.
**Tidak dikerjakan:** tutorial kontrol; kartu saat "Coba lagi" (lihat Pertanyaan terbuka).
**Branch:** `t13-kartu-tense` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T14: Perubahan dunia dan layar menang

**Tujuan:** Jawaban pemain terlihat mengubah dunia.

**Konteks dan rujukan:** PRD P0 #1 dan Interaksi Utama #2; GDD Player Properties (Misi selesai); keputusan.md §1.

**Langkah**
1. Buat objek "sebelum" dan "sesudah" dari bentuk dasar (misalnya jembatan putus dan jembatan dibangun).
2. Setelah soal 6 benar: tutup panel, tukar objek, jeda singkat agar terlihat.
3. Tampilkan layar menang: "Misi selesai", tombol "Main lagi" dan "Keluar".

**Kriteria selesai**
- [ ] Objek berganti hanya setelah soal 6 benar
- [ ] Perubahan terlihat sebelum layar menang menutupinya
- [ ] "Main lagi" mengembalikan dunia, nyawa, dan progres ke awal
- [ ] "Keluar" menutup game di build

**Cara mengetes:** Tamatkan misi, pilih "Main lagi", tamatkan lagi.

**Ketergantungan:** T06.
**Tidak dikerjakan:** EXP, autosave, gambar asli, suara.
**Branch:** `t14-menang` · **Perkiraan:** 3 jam · **Prioritas:** P0

## T15: Uji satu misi (satu putaran)

**Tujuan:** Misi stabil sebelum build akhir.

**Konteks dan rujukan:** PRD Tujuan & Kriteria Keberhasilan (definisi stabil) dan Use Case 1–2; keputusan.md.

**Langkah**
1. Uji setiap butir keputusan.md §1–§3.
2. Mainkan satu putaran: kalah sekali, ulang, lalu menang.
3. Catat bug. Perbaiki yang kecil di PR ini; yang besar diusulkan sebagai issue baru.
4. Catat durasi main.

**Kriteria selesai**
- [ ] Semua butir keputusan.md diberi tanda lulus atau gagal (build PC kedua diuji di T16)
- [ ] Satu putaran penuh tanpa error di Console
- [ ] Menjawab dan memilih tombol bisa hanya dengan mouse
- [ ] Durasi dicatat (target 3–5 menit)

**Cara mengetes:** Ikuti daftar periksa di deskripsi PR.

**Ketergantungan:** T07, T10, T11, T12, T13, T14.
**Tidak dikerjakan:** fitur baru.
**Branch:** `t15-uji-misi` · **Perkiraan:** 2 jam · **Prioritas:** P0

## T16: Build akhir diuji di PC kedua tanpa internet

**Tujuan:** Membuktikan misi berjalan di komputer lain.

**Konteks dan rujukan:** PRD Dukungan Platform dan Performa; Pembagian Tugas (Sistem inti); keputusan.md §1.

**Langkah**
1. Build dari `main` terbaru.
2. Salin ke PC Windows kedua, matikan internet.
3. Tamatkan misi, lalu coba kalah dan ulang.
4. Catat hasil di `docs/hasil-uji-8-des.md` tanpa data pribadi.

**Kriteria selesai**
- [ ] Misi bisa ditamatkan di PC kedua dalam keadaan offline
- [ ] Tidak ada crash atau macet
- [ ] Tampilan tidak terpotong
- [ ] Hasil uji tercatat

**Cara mengetes:** Sesuai langkah di atas.

**Ketergantungan:** T08, T15, dan PC kedua tersedia.
**Tidak dikerjakan:** build rilis, uji dengan penguji.
**Branch:** `t16-uji-pc-kedua` · **Perkiraan:** 3 jam · **Prioritas:** P0

---

## Setelah 8 Desember (kelompok besar, belum dirinci)

| Paling lambat | Kelompok pekerjaan |
|---|---|
| 8 Des | Tinjauan: cakupan empat dunia diteruskan atau dikurangi |
| 12 Des | Boss pidato; EXP dan level; peta dunia dan status kunci; autosave, Lanjutkan, Game Baru; menu utama; 16 misi dan 4 boss berjalan dengan placeholder; soal asli dan finalisasi Present |
| 14 Des | Finalisasi Past; tutorial, laporan, dan log belajar; build Present beku untuk uji coba |
| 15–17 Des | Uji coba dengan penguji dan perbaikan temuan |
| 16 Des | Finalisasi Future |
| 18 Des | Finalisasi Lost Timeline; pengaturan, credits, sinopsis, dialog penutup; fitur dibekukan; kunci dunia yang belum stabil |
| 18–22 Des | Perbaikan bug, dua kali main penuh, uji offline di PC kedua |
| 22 Des | Build rilis dan cadangannya |
| 22–29 Des | Expo |

## Menunggu aset

Tidak dibuatkan issue sampai aset dan catatan lisensinya tersedia.

| Pekerjaan | Aset di Checklist |
|---|---|
| Pasang latar, lantai, dan dekorasi Present | P01, P02 |
| Pasang karakter pemain dan animasinya | G05 |
| Pasang NPC Present | P06–P09 |
| Pasang gambar sebelum dan sesudah | P10–P13 |
| Pasang panel, tombol, dan ikon | U01–U18 |
| Pasang font judul dan teks | F01, F02 |
| Suara dialog, benar, salah (PRD: benar/salah lewat teks **dan suara**) | A02–A04 |
| Musik, suara naik level, dan penonton | A01, A05–A07, P05 |
| Logo, ikon aplikasi, latar menu dan peta | G01–G04 |
| Professor Oliver, penonton, panggung | G06, G07, P03 |
| Gambar kecil dunia di peta | P04 |
| Aset Past, Future, Lost Timeline | S, T, L |
| Isi Credits | Lisensi semua aset |

## Pertanyaan terbuka

1. Berapa jam yang sanggup diberikan Bunga dan Julfikar pada 2–8 Desember?
2. Layar menang berisi "Main lagi" dan "Keluar" (usulan T14). Setuju?
3. Tanpa menu utama, game dibuka langsung di layar dunia (usulan). Setuju?
4. Setelah kalah, "Coba lagi" langsung ke soal 1 tanpa kartu tense (usulan). Setuju?
5. Apakah PC Windows kedua sudah ada?
