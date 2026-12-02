# Aturan Kerja Tense Quest

Game petualangan edukasi **2D Top-Down Pixel Art** di Unity 6 (`6000.6.7f1`), C#, Windows PC, offline. Proyek Unity berada di `UnityProject/`.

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
5. `docs/pembagian-tugas.md` & `docs/rencana-issue.md` — Pembagian PIC, jadwal, dan spesifikasi tiap issue

Jika ada hal yang belum jelas di dokumen, diskusikan dan sepakati bersama antara **Julfikar** dan **Bunga** sebelum mengubah aturan inti.

## Ringkasan Konsep yang Wajib Dijaga (Jangan Menyimpang!)

- **Cakupan Dunia Expo:** **2 dunia dimainkan penuh** (*Present World* & *Past World* = 8 tense) dan **2 dunia ditampilkan terkunci** di Peta Waktu (*Future World* & *Lost Timeline*). Jangan membuka paksa ke-4 dunia sebelum Expo selesai.
- **Kamera & Eksplorasi:** **2D Top-Down Orthographic** (`WASD` / tombol panah di bidang X-Y dengan `Rigidbody2D` & `Collider2D`), **bukan** tampak samping (*side-view*).
- **Alur Misi Anomali:** Periksa **2 petunjuk lingkungan (clues)** (`E`) → Bicara dengan NPC (ada tombol terjemahan cerita `[EN/ID]`) → Baca kartu **Chronos Tuner** (garis waktu visual + penjelasan singkat bahasa Indonesia + rumus `[+]/[-]/[?]`) → Jawab **3 soal kontekstual** (*Multiple Choice* & *Word-Crystal Slots*) → Visual zona pulih (*Before → After*), **Timeline Stability +25%**, kartu **Chronos Codex (`Tab`)** terbuka.
- **Boss Akhir Dunia:** Duel **Time Wizard ("Move & Change")** di Crystal Altar menggunakan klik **Word Runes** (tanpa ketik kalimat bebas di keyboard): perintah **MOVE** (geser tense) dan **CHANGE** (ubah pola `[+]` / `[-]` / `[?]`), lengkap dengan penyelamatan otomatis Professor Oliver bila 2x keliru agar rantai soal tidak macet. **Bukan** panggung pidato lisan.
- **Mode Masuk Menu Utama:** Sediakan **Expo Showcase Mode** (5–7 menit, lewati Pre/Post-Test, `F5` reset cepat) dan **Full Campaign Mode** (Pre-Test 8 soal → 8 Misi & 2 Boss Wizard → Post-Test 8 soal → *Mastery Report Card*).

## Aturan Teknis Unity

- Pastikan **Visible Meta Files** dan **Force Text** selalu aktif.
- File `.meta` wajib ikut di-commit bersama aset/skrip/foldernya.
- Folder `Library/`, `Temp/`, `Logs/`, `Obj/`, `Build/`, `Builds/`, `UserSettings/` tidak boleh di-commit.
- Gunakan **TextMeshPro (`TMP_Text`)** bawaan paket `com.unity.ugui` untuk teks UI yang tajam di semua resolusi (`1920×1080` maupun `1366×768`).
- Jangan dua orang mengedit file `.unity` (scene) atau `.prefab` yang sama secara bersamaan; pisahkan UI menjadi prefab mandiri.
- Sebelum membuat aset piksel final, boleh memakai sprite/tilemap placeholder sederhana atau paket aset berlisensi jelas yang dicatat di daftar atribusi Credits.
- Soal contoh sementara wajib diawali label `[DUMMY]` dan diganti sebelum rilis.
- Repository ini bersifat **publik**: jangan pernah menyimpan password, API key, atau data pribadi penguji.
