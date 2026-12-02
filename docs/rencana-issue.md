# Rencana Issue Detail — Tense Quest Expo Edition

Acuan utama: [GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md), [keputusan.md](keputusan.md), [arsitektur.md](arsitektur.md), dan [format-konten.md](format-konten.md).

## Aturan Umum Semua Issue

- Satu issue = satu branch = satu Pull Request ke `main`.
- Patuhi pemisahan MVP: aturan permainan & validasi berada di `TenseQuest.Core` (`Model`, `Data`, `Presenter`); komponen scene & UI berada di `TenseQuest.View`.
- Gunakan **TextMeshPro (`TMP_Text`)** bawaan `com.unity.ugui`.
- Sertakan file `.meta` setiap menambah skrip, prefab, scene, atau folder. Console Unity harus bersih dari error.

---

## SPRINT 1: Pondasi & Satu Misi Anomali Utuh (Target 8 Desember)

### T00: Kerangka MVP & Pembersihan Proyek Unity
- **Tujuan:** Menyiapkan Assembly Definition `TenseQuest.Core`, `TenseQuest.View` (dengan referensi `Unity.InputSystem` & `Unity.TextMeshPro`), `TenseQuest.Tests.EditMode`, serta membersihkan paket AI pre-release yang tidak dipakai.
- **Kriteria selesai:**
  - [ ] `TenseQuest.Core` tidak mengacu ke `TenseQuest.View`.
  - [ ] Unit test EditMode dasar berjalan hijau di Test Runner.
  - [ ] Dokumen konsep v2.0, keputusan, arsitektur, dan format konten tersimpan rapi di `docs/`.

### T01: Skema 5 CSV & Contoh Konten `[DUMMY]` Sesuai Konsep
- **Tujuan:** Menyediakan `dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, dan `kalibrasi_tes.csv` di `Assets/StreamingAssets/` beserta panduan pengisian di `docs/format-konten.md`.
- **Kriteria selesai:**
  - [ ] `dunia.csv` memuat 2 dunia `playable` (*Present*, *Past*) dan 2 dunia `locked` (*Future*, *Lost*).
  - [ ] `misi.csv` & `soal.csv` memuat contoh `PRESENT_M1` dengan 2 petunjuk anomali, dialog `[EN/ID]`, garis waktu visual, dan 3 soal kontekstual (pengecoh antar-*tense* asli, campuran *Pilihan Ganda* & *Susun Kata*).
  - [ ] `wizard_boss.csv` memuat contoh 5 langkah rantai **Move & Change** dengan kumpulan *Word Runes*.

### T02: Eksplorasi Dunia 2D Top-Down (`TopDownPlayerView`)
- **Tujuan:** Pemain dapat bergerak 4/8 arah secara **2D Top-Down** (`WASD` dan tombol panah) memakai `Rigidbody2D` dan `Collider2D`, serta dapat dikunci geraknya saat UI terbuka.
- **Branch:** `t02-gerak-topdown` · **PIC:** Julfikar
- **Kriteria selesai:**
  - [ ] Gerak atas, bawah, kiri, kanan, dan diagonal berkecepatan konsisten (vektor ternormalisasi).
  - [ ] Karakter tertahan dinding/batas `Collider2D` dan tidak keluar area peta pada resolusi `1920×1080` maupun `1366×768`.
  - [ ] Fungsi `SetMovementLocked(true/false)` menghentikan karakter seketika saat berdialog/membuka *Chronos Tuner*.

### T03: Pembaca & Validator Otomatis CSV (`Data` → `Model`)
- **Tujuan:** Memuat file CSV dari `StreamingAssets` ke `Model` (mendukung koma dan tanda kutip UTF-8) sekaligus menolak baris yang tidak valid dengan pesan baris yang jelas + unit test EditMode.
- **Branch:** `t03-muat-validasi-csv` · **PIC:** Bunga
- **Kriteria selesai:**
  - [ ] Menolak ID ganda, kolom wajib kosong, jawaban yang tidak ada di daftar pilihan/token, atau misi aktif tanpa 3 soal.
  - [ ] Semua file CSV contoh di `StreamingAssets/` lolos validasi otomatis di unit test.

### T04: Zona Anomali, Investigasi 2 Petunjuk, & Interaksi NPC (`E`)
- **Tujuan:** Pemain memeriksa 2 petunjuk lingkungan di sekitar anomali sebelum berbicara dengan NPC dan melihat dialog cerita berfitur toggle `[EN/ID]`.
- **Branch:** `t04-zona-anomali-petunjuk` · **PIC:** Julfikar
- **Kriteria selesai:**
  - [ ] Indikator `"Tekan E"` muncul saat mendekati objek petunjuk maupun NPC.
  - [ ] Memeriksa petunjuk menampilkan teks bukti waktu (`1/2`, `2/2` petunjuk terkumpul).
  - [ ] Dialog NPC memiliki tombol **`[ ID / EN ]`** untuk menampilkan terjemahan cerita bahasa Indonesia.

### T05: Kartu Pelajaran Diegetik "Chronos Tuner"
- **Tujuan:** Menampilkan kartu ringkas sebelum soal dimulai berisi Garis Waktu Visual (`PAST ──●──► NOW ──► FUTURE`), arti singkat bahasa Indonesia, rumus `[+]` `[-]` `[?]`, dan contoh kalimat anomali.
- **Branch:** `t05-kartu-chronos-tuner` · **PIC:** Bunga
- **Kriteria selesai:**
  - [ ] Isi kartu berasal 100% dari `misi.csv`.
  - [ ] Tombol `"Mulai Stabilisasi"` melanjutkan ke soal 1 dari 3.

### T06: Mesin 3 Soal Kontekstual (*Pilihan Ganda* & *Word-Crystal Slots*), Bantuan, & Umpan Balik
- **Tujuan:** Menjalankan 3 soal per misi di `MissionPresenter` & `ChronosTunerView` dengan tombol **Bantuan** bebas penalti dan penjelasan bahasa Indonesia saat keliru tanpa me-reset ke soal 1.
- **Branch:** `t06-tiga-soal-misi` · **PIC:** Bunga
- **Kriteria selesai:**
  - [ ] Mendukung soal tipe `pilihan_ganda` (urutan opsi diacak) dan `susun_kata` (klik kepingan kata masuk/keluar slot).
  - [ ] Tombol Bantuan menampilkan `bantuan_id` tanpa mengacak ulang pilihan.
  - [ ] Jawaban salah menampilkan `penjelasan_id` lalu mengizinkan coba ulang soal aktif.
  - [ ] Unit test `MissionPresenter` lulus di Test Runner.

### T07: Pemulihan Visual Dunia (*Before → After*), Stability +25%, & Kartu Codex
- **Tujuan:** Setelah soal ke-3 benar, tampilan zona anomali berubah dari rusak (*glitch*/pudar) menjadi pulih, stabilitas dunia bertambah `+25%`, dan kartu **Chronos Codex** terbuka.
- **Branch:** `t07-pemulihan-dunia` · **PIC:** Julfikar
- **Kriteria selesai:**
  - [ ] Perubahan visual di peta terlihat jelas setelah panel ditutup.
  - [ ] Misi yang sudah pulih ditandai selesai dan tidak menambah *Timeline Stability* dua kali.

### T08: Uji Satu Misi Utuh & Build Windows Offline Pertama
- **Tujuan:** Menguji alur lengkap `PRESENT_M1` dari jalan *top-down* hingga dunia pulih pada build `.exe` di luar Unity Editor (dan di PC kedua bila tersedia).
- **Branch:** `t08-uji-build-sprint1` · **PIC:** Bersama

---

## SPRINT 2: Dua Dunia, Duel Wizard "Move & Change", & Mode Expo (9–21 Desember)

### T09: Sistem Boss Duel Time Wizard "Move & Change" (`WizardDuelPresenter` & `WizardDuelView`)
- **Tujuan:** Membangun pertarungan boss akhir dunia berbasis rantai transformasi kalimat (*MOVE* tense & *CHANGE* `[+]/[-]/[?]`) dengan klik **Word Runes**, **Spell Combo**, dan penyelamatan otomatis **Professor Oliver**.
- **Branch:** `t09-duel-wizard-move-change` · **PIC:** Bunga
- **Kriteria selesai:**
  - [ ] Menampilkan kalimat saat ini, label tense/pola aktif, dan badge perintah Wizard (`MOVE`, `CHANGE`, atau `MOVE + CHANGE`).
  - [ ] Pemain merangkai jawaban dengan mengklik kepingan *Word Runes* (bisa klik ulang untuk batal pilih) lalu menekan **CAST**.
  - [ ] Benar pada percobaan ke-1 menaikkan `SpellCombo`; salah ke-1 memberi kesempatan kedua; salah ke-2 memicu bantuan **Professor Oliver** yang menampilkan jawaban benar + alasan singkat ID dan mengunci kalimat benar tersebut sebagai dasar langkah berikutnya (anti-*softlock*).
  - [ ] Unit test `WizardDuelPresenter` menguji skenario menang mulus, combo, dan penyelamatan 2x salah.

### T10: Tilemap Present World Lengkap (`40×30`), 4 Zona, & Boss Lyra
- **Tujuan:** Menyusun scene *Clockwork Town* lengkap dengan 4 zona mikro (*Simple Present*, *Present Continuous*, *Present Perfect*, *Present Perfect Continuous*), Altar Kristal yang terbuka saat stabilitas `100%`, serta konten CSV asli Present.
- **Branch:** `t10-present-world-utuh` · **PIC:** Julfikar

### T11: Buku Saku Chronos Codex (`Tab`) & HUD Stabilitas
- **Tujuan:** Memungkinkan pemain menekan `Tab` (atau tombol UI) kapan saja—termasuk saat melawan Time Wizard—untuk melihat kartu ringkasan tense yang sudah berhasil dibuka.
- **Branch:** `t11-chronos-codex-hud` · **PIC:** Bunga

### T12: Tilemap Past World Lengkap (`40×30`), 4 Zona, & Boss Archmage Malakor
- **Tujuan:** Menyusun scene *Ancient Stone Citadel* dengan 4 zona *Past Tenses* (`M5–M8`) serta duel 8 langkah **Chronos Archmage** (4 langkah *Past* + 4 langkah *Cross-Timeline Present ↔ Past*).
- **Branch:** `t12-past-world-utuh` · **PIC:** Julfikar

### T13: Peta Waktu (2 Dunia Aktif + 2 Dunia Terkunci) & Save/Load Lokal
- **Tujuan:** Menampilkan **Present World** & **Past World** yang bisa dimasuki, menampilkan **Future World** & **Lost Timeline** dalam keadaan terkunci dengan pesan teaser resmi, serta menyimpan progres pemain ke JSON lokal.
- **Branch:** `t13-peta-waktu-save` · **PIC:** Bunga

### T14: Mode Masuk Ganda (`Expo Showcase` vs `Full Campaign`), Pre/Post-Test, & Report Card
- **Tujuan:** Menyediakan tombol **Expo Showcase Mode** (langsung main 5–7 menit + shortcut reset `F5`) dan **Full Campaign Mode** (*Pre-Test* 8 soal → Petualangan → *Post-Test* 8 soal → layar **Mastery Report Card** & ekspor `.csv` lokal).
- **Branch:** `t14-mode-expo-dan-kalibrasi` · **PIC:** Bunga & Julfikar

### T15: Musik, SFX, Efek Visual, & Layar Penutup Chronos Core
- **Tujuan:** Memasang musik eksplorasi & boss, efek suara interaksi/jawaban/kristal, serta adegan penutup pengembalian *Present Crystal* & *Past Crystal* ke **Chronos Core**.
- **Branch:** `t15-audio-poles-ending` · **PIC:** Julfikar & Bunga

### T16: QA Akhir, Validasi Grammar Final, & Build Rilis Expo
- **Tujuan:** Memastikan seluruh 53 butir soal telah lolos cek grammar pendidik, bebas crash pada 2x main penuh, tampil proporsional di `1920×1080` & `1366×768`, dan menghasilkan build `.exe` rilis + cadangan offline untuk hari Expo.
- **Branch:** `t16-rilis-expo` · **PIC:** Bersama
