# Pembagian Tugas Tim & Jadwal 21 Hari

Disusun berdasarkan [GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md) dan [keputusan.md](keputusan.md) untuk tim 2 orang (**La Ode Julfikar** & **Bunga Ira Widiastuti**).

---

## 1. Pembagian Peran Utama

| Area Kerja | PIC Utama | Pendukung / Reviewer |
| :--- | :--- | :--- |
| Konsep Game, Desain Misi Anomali, & Aturan *Move & Change* | **Julfikar** | Bunga |
| Naskah Dialog `[EN/ID]`, Kartu *Chronos Tuner*, & 53 Butir Soal CSV | **Julfikar** | Bunga (uji keterbacaan) + Pemeriksa Grammar |
| Pencarian Paket Aset 2D Top-Down Pixel Art, Audio, & Catatan Lisensi | **Julfikar** | Bunga |
| Penyusunan Tilemap *Present World* & *Past World* (`40×30`) + Gerak Top-Down | **Julfikar** | Bunga |
| Arsitektur MVP (`TenseQuest.Core` & `TenseQuest.View`), Pembaca & Validator CSV | **Bunga** | Julfikar |
| UI *Chronos Tuner*, *Chronos Codex (`Tab`)*, & Panel Duel *Wizard Move & Change* | **Bunga** | Julfikar |
| Alur Mode (`Expo Showcase` vs. `Full Campaign`), Peta Waktu, Save/Load, & Build `.exe` | **Bunga** | Julfikar |
| Pengujian Gabungan, Uji PC Kedua Offline, & Persiapan Booth Expo | **Bersama** | — |

---

## 2. Target Konten (53 Butir Terukur — Bukan 120 Soal)

Karena cakupan Expo dikunci secara cerdas pada **2 dunia aktif (8 tense)** dan **2 dunia terkunci**, beban penulisan konten oleh Julfikar menjadi fokus dan berkualitas tinggi:

1. **`dunia.csv`:** 4 baris (*Present* & *Past* aktif; *Future* & *Lost Timeline* terkunci).
2. **`misi.csv`:** 8 baris kartu *Chronos Tuner* + 16 petunjuk lingkungan (*clues*) + dialog NPC `[EN/ID]`.
3. **`soal.csv`:** 8 misi × 3 soal kontekstual = **24 soal** (campuran *Pilihan Ganda* & *Susun Kata / Word-Crystal Slots*).
4. **`wizard_boss.csv`:** **5 langkah** *Move & Change* Wizard Dunia 1 (*Present*) + **8 langkah** *Move & Change* Archmage Dunia 2 (*Past & Cross-Time*) = **13 langkah boss**.
5. **`kalibrasi_tes.csv`:** **8 soal Pre-Test** + **8 soal Post-Test** setara = **16 soal kalibrasi**.

**Total keseluruhan:** **53 butir soal/langkah** (semua menggunakan kata kerja aksi yang natural dan diperiksa akurasi grammar-nya paling lambat 15 Desember).

---

## 3. Jadwal Paralel 21 Hari (Desember 2026)

| Periode | Fokus Bunga (Sistem MVP, UI, & Build) | Fokus Julfikar (Konten CSV, Tilemap Top-Down, & Gameplay Dunia) |
| :--- | :--- | :--- |
| **2–4 Des** *(Pondasi Sprint 1)* | Siapkan pembaca CSV (`Data`), `MissionPresenter` (MVP), dan kerangka UI *TextMeshPro*. | Buat gerak **2D Top-Down** (`TopDownPlayerView`), interaksi `E` pada 2 petunjuk + NPC, serta tulis konten asli **Present World (`M1–M4`)**. |
| **5–8 Des** *(Gerbang 1 Misi Utuh)* | Selesaikan panel *Chronos Tuner* (Garis Waktu Visual, Pilihan Ganda, Susun Kata, Bantuan, Umpan Balik ID) + Build `.exe` uji PC kedua. | Selesaikan pemulihan zona *Before → After* (`AnomalyZoneView`), pasang konten `PRESENT_M1` asli, pilih paket aset *top-down* berlisensi, dan tulis **Wizard Dunia 1 (5 langkah)**. |
| **9–12 Des** *(Duel Wizard & Present Utuh)* | Bangun **`WizardDuelPresenter` & `WizardDuelView`** (klik *Word Runes*, *Spell Combo*, penyelamatan Prof. Oliver) + **Chronos Codex (`Tab`)**. | Susun Tilemap lengkap **Present World (`40×30`, 4 zona + Altar)**, tulis konten **Past World (`M5–M8`)** + **Archmage Dunia 2 (8 langkah)**. |
| **13–15 Des** *(Past World & Peta Waktu)* | Bangun **Peta Waktu** (2 dunia aktif + 2 dunia terkunci), *Timeline Stability %*, dan *Save/Load* JSON lokal. | Susun Tilemap **Past World (`40×30`)**, tulis **16 soal Pre/Post-Test**, dan lakukan **validasi grammar bersama pendidik bahasa Inggris**. |
| **16–18 Des** *(Mode Ganda & Poles)* | Pasang Menu Utama (**Expo Showcase Mode** + **`F5` Reset** vs. **Full Campaign Mode**), *Mastery Report Card* (+ log `.csv`), serta efek suara & getar layar. | Pasang musik latar eksplorasi/boss, SFX klik & kristal, adegan pemulihan **Chronos Core**, dan layar penutup Expo Edition. |
| **19–22 Des** *(QA & Build Rilis)* | Perbaikan bug akhir, kunci rasio resolusi (`1920×1080` & `1366×768`), build rilis Windows `.exe` + cadangan offline di PC kedua. | Uji coba main penuh (3–5 penguji untuk *Full Mode* & simulasi pengunjung 5 menit untuk *Expo Mode*), perbaiki salah ketik, siapkan materi booth Expo. |
