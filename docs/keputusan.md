# Keputusan Resmi Tim — Tense Quest (Expo Edition)

Diselaraskan bersama berdasarkan konsep utama **Tense Quest — Expo Edition (v2.0)** ([GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md)). Dokumen ini menggantikan draf PRD/GDD lama yang sempat menyimpang ke konsep 16 tense / *side-view* / panggung pidato.

---

## 0. Versi Full 3D (Desember 2026)

Bagian ini **menggantikan** bagian 1 sampai 3 di bawah bila isinya berbeda. Rinciannya ada di [versi-3d.md](versi-3d.md).

1. **Empat dunia dibuka:** 16 tense, 16 misi, 4 Time Wizard (Lyra, Malakor, Vega, Paradox), dan 48 zona tantangan.
2. **Full 3D:** tokoh, makhluk, bangunan, dan benda dibuat di Blender dengan gaya anime ringkas. Kamera berada di belakang pemain.
3. **Pre/Post-Test diganti rapor** yang dihitung dari jawaban selama bermain.
4. **Yang tidak berubah:** cerita Chronos Core, urutan misi, isi soal, aturan duel *Move & Change*, bantuan tanpa hukuman, Mode Expo, arsitektur MVP, dan data CSV.
5. **Semua tokoh bersuara** dalam bahasa Inggris, dibuat tanpa internet, supaya pemain ikut belajar pengucapan.
6. **Pertarungan:** pemain membawa pedang dan tongkat jam. Duel tetap *Move & Change*, tetapi tiap jawaban dimainkan sebagai adegan serangan dan tiap boss punya jurus khas. Efek bergaya anime memakai tekstur dasar CC0.
7. **Tabrakan:** semua benda padat menahan pemain, sedangkan semak bisa diterobos sambil memperlambat langkah.
8. **Grafis:** dunia memakai foto bahan dan foto langit CC0, sedangkan tokoh, makhluk, dan boss tetap bergaya anime. Mutu **Tinggi** memakai semua efek, mutu **Ringan** hanya yang murah. Keduanya minimal 60 fps di laptop pengembang.
9. **Clockwork Town** berubah rupa menjadi kota jam Eropa yang hangat. Letak bangunan dan jalan tidak berubah, dan berkas asli Julfikar tidak dihapus. **Menunggu persetujuan Julfikar**; perubahannya berada di commit terpisah supaya bisa ditolak tanpa mengganggu yang lain.

---

## 1. Cakupan Dunia & Cerita Inti

1. **Cerita Chronos Core:** Inti waktu (**Chronos Core**) pecah menjadi **4 Time Crystals**. Dipandu **Professor Oliver**, pemain menjelajahi lini waktu yang rusak untuk memulihkan anomali, mengalahkan penjaga **Time Wizard**, dan mengumpulkan kristal waktu.
2. **Cakupan Expo (2 Dunia Aktif + 2 Dunia Terkunci):**
   - **Present World (Aktif):** *Simple Present*, *Present Continuous*, *Present Perfect*, *Present Perfect Continuous* → Hadiah: **Present Crystal**.
   - **Past World (Aktif):** *Simple Past*, *Past Continuous*, *Past Perfect*, *Past Perfect Continuous* → Hadiah: **Past Crystal**.
   - **Future World & Lost Timeline (Terkunci di Peta Waktu):** Ditampilkan secara sengaja dengan siluet khas, ikon gembok, dan pesan bahwa petualangan berlanjut di pembaruan berikutnya.

---

## 2. Mode Permainan di Menu Utama

Agar cocok untuk pengunjung pameran (waktu coba singkat) **sekaligus** memenuhi kebutuhan evaluasi akademik:

- **Expo Showcase Mode (5–7 menit):** Lewati Pre-Test/Post-Test → sinopsis singkat 20 detik → misi pilihan Present & Past → duel *Time Wizard Move & Change* → penutup Chronos Core. Dilengkapi tombol **`F5` Quick Reset** ke menu utama untuk pergantian pengunjung booth.
- **Full Campaign Mode (25–35 menit):** *Chronos Calibration* (**8 soal Pre-Test**) → 4 Misi Present + Boss Wizard Present → 4 Misi Past + Boss Archmage Past → *Final Calibration* (**8 soal Post-Test**) → **Mastery Report Card** (perbandingan skor awal vs. akhir per tense + log `.csv` lokal anonim).

---

## 3. Kamera, Eksplorasi, dan Alur Satu Misi

1. **Kamera 2D Top-Down & Peta Eksplorasi Multi-Distrik:** Perspektif atas-bawah 3/4 (*elevated 3/4 orthographic top-down*), gerak **WASD / Tombol Panah** (+ `Shift` untuk berlari) memakai `Rigidbody2D` dan `Collider2D` dengan kamera dinamis **Cinemachine** (`CinemachineCamera` + `CinemachinePositionComposer` + `CinemachineConfiner2D`) dan minimap bundar penunjuk distrik. Satu dunia terdiri dari 1 scene Tilemap utuh tanpa loading antar-area (*Present World* diperluas ke **`112 × 84` tile** berisi 6 distrik eksplorasi, jembatan kanal, rambu arah, **4 Zona Anomali**, dan **1 Altar Kristal** di tengah).
2. **Urutan Misi Anomali:**
   - **Investigasi 2 Petunjuk (`E`):** Pemain memeriksa 2 objek bukti di sekitar NPC (mis. papan jadwal atau jejak kejadian) agar konteks waktu terlihat jelas sebelum menjawab.
   - **Dialog NPC (`[EN / ID]`):** Dialog cerita berbahasa Inggris sederhana (A2–B1) dengan tombol **terjemahan bahasa Indonesia (`[ID]`)** satu klik agar kosakata cerita tidak menghambat pemahaman grammar.
   - **Kartu Chronos Tuner:** Satu layar ringkas berisi **Garis Waktu Visual (`PAST ──●──► NOW ──► FUTURE`)**, penjelasan singkat bahasa Indonesia, dan pola `[+]` `[-]` `[?]`.
   - **3 Soal Kontekstual per Misi:** Menggabungkan **Pilihan Ganda** (pengecoh berupa perbandingan *tense* yang nyata, bukan jebakan `-ing` tanpa *to be*) dan **Susun Kata / Word-Crystal Slots** (klik kepingan kata kerja ke slot kalimat).
   - **Bantuan & Umpan Balik Ramah Belajar:** Tombol **Bantuan** tersedia kapan saja tanpa penalti. Jawaban salah menampilkan alasan singkat berbahasa Indonesia lalu mengizinkan pemain mencoba lagi soal tersebut **tanpa me-reset misi kembali ke soal 1**.
   - **Pemulihan Dunia (*Before → After*):** Saat ke-3 soal selesai, efek gangguan (*glitch*/warna pudar) hilang, objek/NPC kembali normal, **Timeline Stability** dunia naik `+25%`, dan kartu referensi **Chronos Codex (`Tab`)** untuk tense tersebut terbuka.

---

## 4. Mekanik Boss Akhir Dunia: Duel Time Wizard "Move & Change"

Saat **Timeline Stability** sebuah dunia mencapai **100%** (4 misi selesai), Altar Kristal memanggil **Time Wizard** penjaga dunia tersebut:

1. **Aturan "Move & Change" (Adaptasi Metode *English Cafe*):**
   - Wizard menampilkan **satu kalimat dasar kata kerja aksi (*action verb*)** beserta informasi tense dan polanya (mis. `"I speak English."` — *Simple Present `[+]`*).
   - Wizard menembakkan perintah berantai pada kalimat yang **sama**:
     - ⚡ **MOVE:** Pindahkan kalimat ke *tense* lain dengan pola tetap (mis. ke *Present Continuous `[+]`* → `"I am speaking English."`).
     - 🔄 **CHANGE:** Ubah pola kalimat ke **Positif `[+]`**, **Negatif `[-]`**, atau **Interogatif `[?]`** (mis. ke `[-]` → `"I am not speaking English."`, lalu ke `[?]` → `"Am I speaking English?"`).
     - 🌟 **MOVE + CHANGE:** Ubah *tense* sekaligus polanya dalam satu giliran (khusus klimaks).
2. **Input Klik Word Runes (Tanpa Ketik Keyboard):**
   - Pemain menyusun kalimat balasan dengan mengklik **7–9 kepingan kata (*Word Runes*)** di bagian bawah layar lalu menekan **CAST**. Ini mencegah bug salah ketik, huruf besar/kecil, atau singkatan (`I'm` vs `I am`), sekaligus melatih pembalikan posisi kata bantu pada kalimat tanya `[?]`.
3. **Anti-Macet (Penyelamatan Professor Oliver) & Spell Combo:**
   - Pemain mendapat **2 kesempatan** di tiap langkah (dan boleh membuka **Chronos Codex** lewat `Tab`).
   - Jawaban benar beruntun pada percobaan pertama meningkatkan **Spell Combo (`2x`, `3x`, `4x`, `5x`)**.
   - Bila pemain keliru **2 kali** di satu langkah, **Professor Oliver menstabilkan mantra**, menampilkan kalimat yang benar beserta alasan 1 baris bahasa Indonesia, **mengunci kalimat benar tersebut ke papan**, dan duel berlanjut ke langkah berikutnya sehingga rantai soal tidak pernah macet.
4. **Dua Pertarungan Boss di Expo Edition:**
   - **Akhir Present World — Lyra, Wizard of the Present (5 Langkah):** Menguji 4 *Present Tenses* + pola `[+]/[-]/[?]` → Hadiah: **Present Crystal**.
   - **Akhir Past World — Malakor, The Chronos Archmage (8 Langkah, 2 Fase):** Fase 1 (4 langkah *Past Tenses*), Fase 2 (4 langkah *Cross-Timeline* lintas *Present ↔ Past*) → Hadiah: **Past Crystal** & penutup Expo Edition.

---

## 5. Arsitektur Kode & Data Konten

1. **Arsitektur MVP (`TenseQuest.Core` & `TenseQuest.View`):** Dipertahankan! Semua aturan misi, skor, dan validasi token *Move & Change* berada di C# murni (`Model` + `Presenter` di dalam `TenseQuest.Core`) sehingga mudah dites otomatis lewat EditMode Test Runner. Komponen Unity (`MonoBehaviour`, gerak *top-down*, panel UI, animasi) berada di `TenseQuest.View`.
2. **Data Berbasis CSV di `StreamingAssets/`:** Semua teks dunia, petunjuk anomali, kartu *Chronos Tuner*, soal misi, rantai *Wizard Move & Change*, serta soal Pre/Post-Test dibaca dari file CSV UTF-8 yang ditulis di Google Sheets (lihat [format-konten.md](format-konten.md)).
3. **Target Sprint 1 (8 Desember 2026):** Satu misi **Simple Present (`PRESENT_M1`)** berjalan utuh secara *top-down* dari jalan ke zona anomali → periksa 2 petunjuk → dialog NPC `[EN/ID]` → kartu *Chronos Tuner* → 3 soal → dunia berubah (*Before → After*) → build `.exe` diuji offline.
