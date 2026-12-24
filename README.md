# Tense Quest — Expo Edition

**Tagline:** *Restore Time. Master English.*

Game petualangan edukasi **3D bergaya anime ringkas** (Unity `6000.6.7f1`, Windows PC, offline) untuk memulihkan **Chronos Core** yang pecah dengan menguasai penggunaan *tenses* bahasa Inggris lewat investigasi anomali waktu, **Chronos Tuner**, dan duel boss **Time Wizard ("Move & Change")**.

Proyek akhir mata kuliah *Game Development*.

- **Isi:** 4 dunia (*Present*, *Past*, *Future*, *Lost Timeline*), 16 tense, 16 misi, 4 duel boss, dan 48 zona tantangan.
- **Mode Masuk Ganda:** **Expo Showcase Mode** (5–7 menit untuk pengunjung booth, reset `F5`) dan **Full Campaign Mode** (tersimpan otomatis, ditutup rapor per tense).
- **Target Sprint 1 (8 Desember 2026):** Satu misi *Simple Present* utuh berjalan dari eksplorasi *top-down*, cek 2 petunjuk anomali, kartu *Chronos Tuner*, 3 soal kontekstual, hingga pemulihan visual zona.

## Tim Pengembang

- **La Ode Julfikar:** Game Concept & Design Lead, Kurikulum & Validasi Grammar, World/Asset Builder, Gameplay Developer
- **Bunga Ira Widiastuti:** Systems & Architecture Lead (MVP Core/View, UI, CSV Data, Build), Reviewer

## Isi Repository

| Folder / File | Isi |
| :--- | :--- |
| `UnityProject/` | Proyek Unity 6 (`6000.6.7f1`) dengan arsitektur MVP (`TenseQuest.Core` & `TenseQuest.View`) |
| `UnityProject/Assets/StreamingAssets/` | Data konten CSV (`dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, `kalibrasi_tes.csv`) |
| `Blender/` | Resep pembuat model 3D (tokoh, bangunan, benda) |
| `Suara/` | Skrip pembuat musik, efek, dan suara tokoh |
| `docs/versi-3d.md` | **Acuan versi 3D:** kontrol, dunia, fisika, suara, dan cara uji |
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
