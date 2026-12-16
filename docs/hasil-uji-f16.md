# Hasil Uji F16 — QA Penuh dan Build Rilis Expo Offline

Perluasan [hasil-uji-sprint1.md](hasil-uji-sprint1.md) untuk issue #51. Tanpa data pribadi: PC disebut "PC-1"; folder `UnityProject/Builds/` tidak di-commit.

## 1. Sudah diuji otomatis atau oleh AI (PC-1)

| Pemeriksaan | Hasil |
| :--- | :--- |
| Kompilasi Unity 6000.6.7f1 di branch ini | Lulus, 0 error |
| Tes EditMode (`TenseQuest.Tests`) | **221 lulus, 0 gagal** |
| Scene di Build Settings | Boot, MenuUtama, Intro, PetaWaktu, DuniaPresent, DuniaPast, Ending, Misi (Boot paling awal) |
| Build Windows 64-bit (`BuildPipeline`) | Sukses, 0 error, sekitar 103 MB, tanpa dependensi jaringan |
| Jalankan `.exe` 1366×768 (mode jendela, 25 dtk) | Log Player tanpa baris `Exception`/`Error` |
| Jalankan `.exe` 1920×1080 (mode jendela, 25 dtk) | Log Player tanpa baris `Exception`/`Error` |
| Konten rilis (`TolakDummy`) | Tidak ada label `[DUMMY]`; validator rilis lulus |
| Credits | Lengkap: font (Silkscreen, Liberation Sans), sprite dan audio buatan tim, paket Unity, konten soal |

Selama pengerjaan F01–F15, alur dimainkan di Editor (misi, duel, Peta Waktu, kedua mode, pengaturan, Ending) dengan Console tanpa error; tiap PR mencatat bukti ujinya.

## 2. Belum bisa diuji AI — perlu manusia

Kriteria #51 berikut membutuhkan orang dan perangkat nyata. Tandai setelah dilakukan.

- [ ] **Expo Showcase Mode** dimainkan dari awal sampai Ending (1 kali) di build `.exe`
- [ ] **Full Campaign Mode** dimainkan dari Pre-Test sampai Mastery Report di build `.exe`
- [ ] Kedua dunia (Present dan Past) dimainkan penuh, termasuk duel Time Wizard dan penyelamatan Oliver (salah 2×)
- [ ] Uji **PC-2** tanpa internet (Wi-Fi mati), tanpa Unity terpasang
- [ ] **60 FPS** stabil di 1920×1080 dan 1366×768 (catat PC-1/PC-2, bukan nama pengguna)
- [ ] Layar penuh (bukan hanya mode jendela) di kedua resolusi
- [ ] Pemeriksaan konten oleh pendidik ([review-konten.md](review-konten.md))
- [ ] Build rilis dibuat dari **tag rilis** setelah PR ini di-merge (mis. `v1.0-expo`); AI tidak membuat tag

## 3. Catatan temuan

| # | Temuan | Status |
| :-: | :--- | :--- |
| 1 | Setelah berpindah branch, Unity menampilkan dialog "scene modified externally" yang menghalangi perintah otomatis | Hanya terjadi di Editor; tidak memengaruhi build |
| 2 | Uji alur lewat `.exe` baru memeriksa startup dan log; interaksi penuh perlu pemain | Lihat bagian 2 |
