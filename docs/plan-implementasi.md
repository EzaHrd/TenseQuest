# Plan Implementasi — Satu Misi Utuh (8 Desember 2026)

Pandangan tingkat tinggi untuk pelaksana. **Status: DRAF, menunggu APPROVE ISSUE.** Belum dikirim ke GitHub.

Dokumen pendamping:
- [rencana-issue.md](rencana-issue.md): rincian tiap issue (langkah, kriteria selesai, cara mengetes).
- [keputusan.md](keputusan.md): keputusan tim.
- [arsitektur.md](arsitektur.md): aturan MVP.

Berkas ini hanya memberi gambaran besar dan urutan. Saat satu issue dikerjakan, **baca juga rincian issue itu di rencana-issue.md** sebagai acuan "selesai".

## Gambaran besar

- **Target:** satu misi Simple Present bisa dimainkan dari jalan ke NPC sampai layar menang.
- **Arsitektur:** MVP. Aturan game di **Presenter**, data di **Model**, tampilan di **View**. Pembaca CSV di `Data`.
- **Placeholder:** hanya bentuk dasar dan UI Unity. Tanpa aset unduhan, tanpa audio. Soal berlabel DUMMY.
- **Cara kerja:** satu issue = satu branch = satu PR; hanya Bunga yang merge.

## Urutan pengerjaan (gelombang ketergantungan)

Issue dalam satu gelombang bisa dikerjakan paralel. Gelombang berikutnya menunggu yang sebelumnya.

| Gelombang | Issue | Catatan |
|---|---|---|
| 0 | T00, T01 | Mulai langsung; keduanya pondasi |
| 1 | T03 | Butuh kerangka MVP |
| 2 | T04 | |
| 3 | T05 | Titik temu data dan tampilan |
| 4 | T06, T07, T08 | Paralel setelah data masuk |
| 5 | T09, T13, T14 | Paralel setelah 6 soal jalan |
| 6–8 | T10 → T11 → T12 | Rantai nyawa, acak, bantuan |
| 9 | T15 | Uji gabungan |
| 10 | T16 | Build di PC kedua |

## Ringkasan tiap issue

Format: **Tujuan singkat** · pendekatan · *(menunggu · branch · PIC · jam)*

- **T00 Kerangka MVP** — Siapkan folder, dua assembly (`Core`, `View`), dan satu contoh Model-Presenter-View yang lulus tes. Masukkan dokumen ke repo. *(— · `t00-kerangka-mvp` · Bunga · 2j)*
- **T01 Format konten** — Buat `soal.csv` dan `misi.csv` berisi satu misi DUMMY, plus panduan isi untuk Julfikar. *(— · `t01-format-konten` · Bunga · 2j)*
- **T03 Layar dunia** — Satu layar, karakter kotak berjalan (WASD/panah) dalam batas, kamera diam. *(T00 · `t03-layar-dunia` · Julfikar · 3j)*
- **T04 Interaksi NPC** — Dekati NPC, "Tekan E" muncul, E membuka panel; gerak terkunci saat panel terbuka. *(T03 · `t04-interaksi-npc` · Julfikar · 2j)*
- **T05 Muat CSV** — `Data` membaca CSV ke `Model`; Presenter menyuruh View menampilkan soal pertama dan 3 pilihan. *(T01, T04 · `t05-muat-csv` · Bunga · 5j)*
- **T06 Enam soal** — Presenter menjalankan 6 soal berurutan, benar lanjut, progres 1/6, selesai di soal 6. *(T05 · `t06-enam-soal` · Bunga · 4j)*
- **T07 Cek konten** — `Data` menolak soal tak lengkap/ganda/jumlah salah dengan pesan baris; ada tes otomatis. *(T05 · `t07-cek-konten` · Julfikar · 4j)*
- **T08 Build Windows** — Build `.exe` yang membaca CSV di luar Unity; tulis cara build. *(T05 · `t08-build-awal` · Bunga · 2j)*
- **T09 Nyawa dan penjelasan** — 5 nyawa di Model, salah mengurangi 1 dan membuka penjelasan; ada tes. *(T06 · `t09-nyawa-penjelasan` · Bunga · 3j)*
- **T10 Kalah dan ulang** — Salah kelima memunculkan "Coba lagi", ulang dari soal 1 dengan 5 nyawa; ada tes. *(T09 · `t10-kalah-ulang` · Bunga · 2j)*
- **T11 Acak pilihan** — Presenter mengacak urutan 3 pilihan tiap soal dan tiap percobaan, acak lagi setelah penjelasan ditutup; ada tes. *(T10 · `t11-acak-pilihan` · Bunga · 1j)*
- **T12 Bantuan** — Tombol bantuan menampilkan teks tanpa mengurangi nyawa dan tanpa mengacak ulang. *(T11 · `t12-bantuan` · Julfikar · 2j)*
- **T13 Kartu tense** — Kartu kapan tense dipakai muncul sebelum soal 1, isinya dari CSV. *(T06 · `t13-kartu-tense` · Julfikar · 2j)*
- **T14 Dunia berubah dan menang** — Soal 6 benar menukar objek dunia, lalu layar menang ("Main lagi"/"Keluar"). *(T06 · `t14-menang` · Julfikar · 3j)*
- **T15 Uji satu misi** — Satu putaran penuh (kalah, ulang, menang), cek semua butir keputusan.md, catat bug dan durasi. *(T07, T10–T14 · `t15-uji-misi` · Bersama · 2j)*
- **T16 Uji PC kedua** — Build dari `main`, jalankan offline di PC kedua sampai misi tamat, catat hasil. *(T08, T15 · `t16-uji-pc-kedua` · Bunga · 3j)*

## Target per tanggal

| Tanggal | Harus jalan |
|---|---|
| 2 Des | T00, T01, T03 |
| 3 Des | T04, T05 |
| 4 Des | T06, T08 |
| 5 Des | T07, T09 |
| 6 Des | T10, T11, T12, T13 |
| 7 Des | T14, T15 |
| 8 Des | T16 — satu misi utuh tamat di PC kedua, offline |

Total pengerjaan sekitar 42 jam, ditambah review sekitar 6 jam. Realistis hanya bila tim sanggup sekitar 7 jam gabungan per hari (lihat rencana-issue.md).

## Catatan untuk pelaksana (junior / AI)

1. Sebelum mulai: baca issue-nya di GitHub, lalu rincian di rencana-issue.md, lalu keputusan.md dan arsitektur.md.
2. Kerjakan hanya isi issue. Temuan lain ditulis di PR sebagai usulan, tidak dikerjakan.
3. Jangan dua orang mengubah scene yang sama bersamaan; buat tiap panel sebagai prefab.
4. Tiap PR: Console tanpa error, file `.meta` ikut, dan aturan MVP terjaga (View tanpa aturan game, Model tanpa kenal View/Presenter).
