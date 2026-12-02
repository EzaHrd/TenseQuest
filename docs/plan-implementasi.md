# Plan Implementasi — Tense Quest Expo Edition

Dokumen ini memetakan urutan pengerjaan teknis dalam dua sprint yang selaras penuh dengan [GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md), [keputusan.md](keputusan.md), dan [arsitektur.md](arsitektur.md).

---

## Sprint 1 (2–8 Desember 2026): Satu Misi Anomali Top-Down Utuh (`PRESENT_M1`)

**Tujuan Sprint 1:** Membuktikan seluruh lingkaran inti (*core gameplay loop*) berjalan mulus dari awal sampai akhir pada satu misi **Simple Present** sebelum memperbanyak konten ke 8 misi.

### Gelombang Ketergantungan Sprint 1

| Gelombang | Issue | Ringkasan Hasil | PIC |
| :---: | :--- | :--- | :--- |
| **0** | **T00**, **T01** | Kerangka MVP (`Core` & `View`) + Skema 5 file CSV & contoh `[DUMMY]` yang benar | Bunga & Julfikar |
| **1** | **T02**, **T03** | Gerak karakter **2D Top-Down** (`WASD`/Panah + `Collider2D`) & pembaca/validator CSV ke `Model` | Julfikar (T02), Bunga (T03) |
| **2** | **T04**, **T05** | Zona Anomali: periksa **2 petunjuk (`E`)** + dialog NPC dengan toggle **`[EN/ID]`** + kartu **Chronos Tuner** | Julfikar (T04), Bunga (T05) |
| **3** | **T06**, **T07** | Penyelesaian **3 soal kontekstual** (*Pilihan Ganda* & *Word-Crystal Slots*), tombol **Bantuan**, penjelasan ID, dan pemulihan dunia (*Before → After* + *Codex Card*) | Bunga (T06), Julfikar (T07) |
| **4** | **T08** | Uji gabungan satu misi utuh + build `.exe` Windows offline di PC kedua | Bersama |

---

## Sprint 2 (9–21 Desember 2026): Dua Dunia Utuh, Boss Wizard "Move & Change", & Mode Expo

**Tujuan Sprint 2:** Menyelesaikan **Present World** & **Past World** (8 misi), membangun pertarungan boss ikonik **Time Wizard ("Move & Change")**, menampilkan **Future World** & **Lost Timeline** terkunci di Peta Waktu, serta memisahkan **Expo Showcase Mode** dan **Full Campaign Mode**.

### Daftar Modul Sprint 2

| Issue | Modul | Ringkasan Hasil | PIC |
| :--- | :--- | :--- | :--- |
| **T09** | **Duel Wizard Move & Change (Core & UI)** | `WizardDuelPresenter` + `WizardDuelView`: papan kalimat dasar, perintah **MOVE / CHANGE**, klik **Word Runes**, *Spell Combo*, dan penyelamatan otomatis **Professor Oliver** saat 2x salah | Bunga |
| **T10** | **Tilemap & 4 Zona Present World + Konten Asli** | Map *Clockwork Town* (`40×30`), 4 zona anomali (`M1–M4`), Altar **Lyra (Wizard of the Present)**, dan konten CSV asli Present | Julfikar |
| **T11** | **Chronos Codex (`Tab`) & Timeline Stability** | Buku saku 8 kartu referensi tense yang bisa dibuka kapan saja (termasuk saat melawan Wizard) + bar stabilitas dunia `0–100%` | Bunga |
| **T12** | **Tilemap & 4 Zona Past World + Konten Asli** | Map *Ancient Stone Citadel* (`40×30`), 4 zona anomali (`M5–M8`), Altar **Malakor (Chronos Archmage)** 2 fase (*Past* + *Cross-Time*) | Julfikar |
| **T13** | **Peta Waktu (2 Aktif + 2 Terkunci) & Save/Load** | Layar *Time Map* dengan status kristal, 2 dunia terkunci (*Future* & *Lost Timeline*), serta autosave JSON lokal | Bunga |
| **T14** | **Mode Ganda, Pre/Post Calibration, & Report Card** | Menu Utama (**Expo Showcase Mode** + `F5` reset vs. **Full Campaign Mode**), 8 soal Pre-Test & 8 soal Post-Test, layar **Mastery Report Card** + log `.csv` | Bunga & Julfikar |
| **T15** | **Audio, Efek Visual, & Penutup Chronos Core** | Musik eksplorasi/boss, SFX interaksi/kristal, animasi pemulihan separuh Chronos Core, serta pemeriksaan akhir grammar oleh pendidik | Julfikar & Bunga |
| **T16** | **QA Penuh & Build Rilis Expo (Offline)** | Pengujian 2 mode penuh tanpa error, uji layar `1920×1080` & `1366×768`, dan rilis `.exe` final di PC kedua | Bersama |
