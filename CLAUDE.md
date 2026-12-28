# Aturan Kerja Tense Quest

Game petualangan edukasi **3D bergaya anime ringkas** di Unity 6 (`6000.6.7f1`), C#, Windows PC, offline. Proyek Unity berada di `UnityProject/`.

## Aturan Wajib Git & Kolaborasi

1. **Satu issue = satu branch = satu Pull Request.**
2. **Dilarang push langsung ke `main`.** Semua perubahan masuk melalui Pull Request.
3. **Review berpasangan:** Setiap Pull Request diperiksa rekan tim sebelum di-merge ke `main`. AI tidak pernah melakukan merge otomatis.
4. **Fokus cakupan issue:** Kerjakan sesuai kriteria selesai di issue. Usulan tambahan dicatat di deskripsi PR.
5. **Jangan `git push --force` ke `main`.**

## Dokumen Acuan Resmi (Urutan Prioritas)

1. `docs/GDD_Tense_Quest_Expo_Edition.md` — **Konsep & Game Design Document utama (Expo Edition v2.0)**
2. `docs/keputusan.md` — Ringkasan keputusan desain & teknis tim dalam bahasa Indonesia
3. `docs/arsitektur.md` — Aturan arsitektur **Model-View-Presenter (MVP)** (`TenseQuest.Core` & `TenseQuest.View`)
4. `docs/format-konten.md` — Skema CSV resmi di `StreamingAssets/`
5. `docs/versi-3d.md` — **Acuan tampilan, kontrol, fisika, dan suara versi 3D.** Bila berbeda dari GDD atau dokumen lama yang masih menulis 2D dan dua dunia, ikuti berkas ini dan `keputusan.md` bagian 0
6. `docs/pembagian-tugas.md` & `docs/rencana-issue.md` — Pembagian PIC, jadwal, dan spesifikasi tiap issue

Jika ada hal yang belum jelas di dokumen, diskusikan dan sepakati bersama antara **Julfikar** dan **Bunga** sebelum mengubah aturan inti.

## Ringkasan Konsep yang Wajib Dijaga (Jangan Menyimpang!)

- **Cakupan Dunia:** **4 dunia dimainkan penuh** (*Present*, *Past*, *Future*, *Lost Timeline* = 16 tense, 16 misi, 4 boss, 48 zona tantangan). Dunia berikutnya terbuka di Peta Waktu setelah kristal dunia sebelumnya didapat.
- **Kamera & Eksplorasi:** dunia 3D dengan **kamera di belakang pemain**. `WASD` berjalan, tetikus memutar pandangan, bidikan sihir membantu otomatis, dan penunjuk tetikus muncul sendiri saat menjawab soal.
- **Gaya:** tokoh anime ringkas (sekitar 5 kepala) buatan sendiri di Blender, cahaya dunia yang wajar, dan ciri tiap dunia tetap. Rancangan tokoh harus asli, tidak meniru tokoh game lain. Letak dan ciri Clockwork Town buatan Julfikar dipertahankan.
- **Alur Misi Anomali:** Periksa **2 petunjuk lingkungan (clues)** (`E`) → Bicara dengan NPC (ada tombol terjemahan cerita `[EN/ID]`) → Baca kartu **Chronos Tuner** (garis waktu visual + penjelasan singkat bahasa Indonesia + rumus `[+]/[-]/[?]`) → Jawab **3 soal kontekstual** (*Multiple Choice* & *Word-Crystal Slots*) → Visual zona pulih (*Before → After*), **Timeline Stability +25%**, kartu **Chronos Codex (`Tab`)** terbuka.
- **Boss Akhir Dunia:** Duel **Time Wizard ("Move & Change")** di Crystal Altar menggunakan klik **Word Runes** (tanpa ketik kalimat bebas di keyboard): perintah **MOVE** (geser tense) dan **CHANGE** (ubah pola `[+]` / `[-]` / `[?]`), lengkap dengan penyelamatan otomatis Professor Oliver bila 2x keliru agar rantai soal tidak macet. **Bukan** panggung pidato lisan.
- **Mode Masuk Menu Utama:** **Expo Showcase Mode** (5–7 menit, `F5` reset cepat, tidak menyimpan) dan **Full Campaign Mode** (4 dunia, tersimpan otomatis, ditutup rapor per tense yang dihitung dari jawaban selama bermain).

## Aturan Teknis Unity

- Pastikan **Visible Meta Files** dan **Force Text** selalu aktif.
- File `.meta` wajib ikut di-commit bersama aset/skrip/foldernya.
- Folder `Library/`, `Temp/`, `Logs/`, `Obj/`, `Build/`, `Builds/`, `UserSettings/` tidak boleh di-commit.
- Gunakan **TextMeshPro (`TMP_Text`)** bawaan paket `com.unity.ugui` untuk teks UI yang tajam di semua resolusi (`1920×1080` maupun `1366×768`).
- Jangan dua orang mengedit file `.unity` (scene) atau `.prefab` yang sama secara bersamaan; pisahkan UI menjadi prefab mandiri.
- Model 3D dibuat lewat resep di `Blender/`, suara lewat skrip di `Suara/`, tekstur foto dan langit lewat skrip di `Tekstur/`. Ubah resepnya lalu cetak ulang, jangan mengedit hasilnya dengan tangan.
- Kalimat Inggris yang diucapkan tokoh harus punya rekaman. Setelah mengubah kalimat, ikuti langkah di `Suara/README.md`.
- Aset pihak ketiga hanya boleh yang lisensinya jelas, dan wajib dicatat di `docs/credits.md` serta daftar Kredit di dalam game.
- Soal contoh sementara wajib diawali label `[DUMMY]` dan diganti sebelum rilis.
- Repository ini bersifat **publik**: jangan pernah menyimpan password, API key, atau data pribadi penguji.
