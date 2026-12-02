# Tense Quest — Expo Edition

**Tagline:** *Restore Time. Master English.*

Game petualangan edukasi **2D Top-Down Pixel Art** (Unity `6000.6.7f1`, Windows PC, offline) untuk memulihkan **Chronos Core** yang pecah dengan menguasai penggunaan *tenses* bahasa Inggris lewat investigasi anomali waktu, **Chronos Tuner**, dan duel boss **Time Wizard ("Move & Change")**.

Proyek akhir mata kuliah *Game Development*.

- **Cakupan Expo Edition:** **2 Dunia dimainkan penuh** (*Present World* & *Past World* = **8 tense**) + **2 Dunia ditampilkan terkunci** di Peta Waktu (*Future World* & *Lost Timeline*) sebagai lanjutan pasca-expo.
- **Mode Masuk Ganda:** **Expo Showcase Mode** (5–7 menit langsung main untuk pengunjung booth, tombol reset `F5`) & **Full Campaign Mode** (25–35 menit lengkap dengan *Pre-Test*, 8 Misi, 2 Boss Wizard, *Post-Test*, dan *Mastery Report Card*).
- **Target Sprint 1 (8 Desember 2026):** Satu misi *Simple Present* utuh berjalan dari eksplorasi *top-down*, cek 2 petunjuk anomali, kartu *Chronos Tuner*, 3 soal kontekstual, hingga pemulihan visual zona.

## Tim Pengembang

- **La Ode Julfikar:** Game Concept & Design Lead, Kurikulum & Validasi Grammar, World/Asset Builder, Gameplay Developer
- **Bunga Ira Widiastuti:** Systems & Architecture Lead (MVP Core/View, UI, CSV Data, Build), Reviewer

## Isi Repository

| Folder / File | Isi |
| :--- | :--- |
| `UnityProject/` | Proyek Unity 6 (`6000.6.7f1`) dengan arsitektur MVP (`TenseQuest.Core` & `TenseQuest.View`) |
| `UnityProject/Assets/StreamingAssets/` | Data konten CSV (`dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, `kalibrasi_tes.csv`) |
| `docs/GDD_Tense_Quest_Expo_Edition.md` | **Dokumen Konsep & GDD Utama (v2.0)** — acuan utama desain game |
| `docs/keputusan.md` | Ringkasan keputusan resmi tim (bahasa Indonesia) |
| `docs/arsitektur.md` | Aturan arsitektur Model-View-Presenter (MVP) |
| `docs/format-konten.md` | Panduan pengisian tabel CSV konten misi, soal, dan boss *Move & Change* |
| `docs/pembagian-tugas.md` | Pembagian peran 2 orang dan jadwal paralel 21 hari |
| `docs/plan-implementasi.md` | Urutan pengerjaan Sprint 1 (s.d. 8 Des) & Sprint 2 (9–21 Des) |
| `docs/rencana-issue.md` | Rincian tiap issue GitHub beserta kriteria selesai dan cara tes |
| `CLAUDE.md` | Aturan kerja Git, Unity, dan kode |

## Cara Membuka Proyek

1. Pasang Unity **6000.6.7f1** melalui Unity Hub (sertakan modul *Windows Build Support*).
2. Clone repository ini.
3. Di Unity Hub klik **Add > Add project from disk**, lalu pilih folder `UnityProject/`.

## Alur Kerja Git

`Rencana issue → GitHub Issue → Branch fitur → Implementasi & Tes → Pull Request → Review rekan tim → Merge ke main`

Satu issue = satu branch = satu Pull Request. Jangan push langsung ke `main`. Rinciannya ada di [CLAUDE.md](CLAUDE.md).
