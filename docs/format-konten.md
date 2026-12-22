# Panduan Format Konten CSV — Tense Quest Expo Edition

Panduan ini digunakan untuk menulis dan memperbarui konten game melalui **Google Sheets** tanpa perlu mengubah kode C# di Unity. Semua file disimpan sebagai **CSV UTF-8 (pemisah koma `,`)** di dalam folder `UnityProject/Assets/StreamingAssets/`.

> **Branch `full-version`:** `kalibrasi_tes.csv` dihapus, dan ada 4 file baru. Lihat bagian 8 di bawah.

---

## 1. Ringkasan 5 File CSV di `StreamingAssets/`

| Nama File | Fungsi Utama | Target Jumlah Baris (Expo Edition) |
| :--- | :--- | :--- |
| **`dunia.csv`** | Daftar 4 dunia, status aktif/terkunci (`playable` / `locked`), dan pesan kunci | **4 baris** (2 aktif + 2 terkunci) |
| **`misi.csv`** | Data 8 zona anomali: 2 petunjuk lingkungan, dialog NPC `[EN/ID]`, & kartu *Chronos Tuner* | **8 baris** (4 Present + 4 Past) |
| **`soal.csv`** | Soal kontekstual tiap misi (*Pilihan Ganda* & *Susun Kata / Word-Crystal Slots*) | **24 baris** (8 misi × 3 soal) |
| **`wizard_boss.csv`** | Rantai duel boss akhir dunia **Time Wizard ("Move & Change")** memakai *Word Runes* | **13 baris** (5 Present + 8 Past/Cross-Time) |
| **`kalibrasi_tes.csv`** | Soal *Chronos Calibration* (**Pre-Test** & **Post-Test**) pada *Full Campaign Mode* | **16 baris** (8 Pre-Test + 8 Post-Test) |

---

## 2. Daftar Kode `tense` Resmi

Salin persis (huruf kecil dengan garis bawah `_`):

| Dunia | Simple | Continuous | Perfect | Perfect Continuous |
| :--- | :--- | :--- | :--- | :--- |
| **Present** *(Playable)* | `simple_present` | `present_continuous` | `present_perfect` | `present_perfect_continuous` |
| **Past** *(Playable)* | `simple_past` | `past_continuous` | `past_perfect` | `past_perfect_continuous` |
| **Future** *(Locked)* | `simple_future` | `future_continuous` | `future_perfect` | `future_perfect_continuous` |
| **Lost Timeline** *(Locked)* | `simple_past_future` | `past_future_continuous` | `past_future_perfect` | `past_future_perfect_continuous` |

---

## 3. Struktur Kolom Tiap File

### A. `dunia.csv`
`id_dunia,urutan,nama_dunia,status_expo,nama_kristal,pesan_terkunci`
- `id_dunia`: `PRESENT`, `PAST`, `FUTURE`, atau `LOST`.
- `status_expo`: `playable` (bisa dimasuki) atau `locked` (tampil terkunci di Peta Waktu).

### B. `misi.csv`
`id_misi,id_dunia,urutan,tense,zona,npc,dialog_en,dialog_id,petunjuk_1,petunjuk_2,judul_kartu,garis_waktu,penjelasan_id,rumus_positif,rumus_negatif,rumus_tanya`
- `petunjuk_1` & `petunjuk_2`: Teks bukti waktu pada 2 objek di sekitar NPC yang diperiksa pemain dengan tombol `E`.
- `dialog_en` & `dialog_id`: Percakapan pengantar NPC dalam bahasa Inggris dan terjemahannya saat tombol `[ID]` diklik.
- `garis_waktu`: Kode visual bar waktu di *Chronos Tuner* (mis. `PAST --[•••]--> NOW --> FUTURE`).

### C. `soal.csv`
`id_soal,id_misi,urutan,tipe_soal,tense,kalimat_soal,opsi_atau_token,jawaban_benar,bantuan_id,penjelasan_id`
- Satu misi berisi tepat **3 soal** (`urutan` `1` sampai `3`).
- `tipe_soal`:
  - `pilihan_ganda`: `opsi_atau_token` berisi 3–4 pilihan dipisah tanda pipa `|` (contoh: `opens|is opening|opened`). `jawaban_benar` harus sama persis dengan salah satu pilihan (`opens`).
  - `susun_kata` (*Word-Crystal Slots*): `opsi_atau_token` berisi kepingan kata acak dipisah `|` (contoh: `Does|Do|Is|the bell|ring|ringing`). `jawaban_benar` berisi rangkaian kepingan benar dipisah spasi (`Does the bell ring`).
- `tense` tiap soal **sama dengan** `tense` misinya di `misi.csv` (cocokkan lewat `id_misi`).
- **Aturan kualitas pengecoh:** Pastikan kalimat memiliki **penanda waktu yang mengunci tepat 1 jawaban benar**, dan gunakan pengecoh lintas-*tense* yang wajar (hindari opsi `-ing` berdiri sendiri tanpa `am/is/are/was/were`).
- **Hanya satu pilihan yang boleh cocok.** Masukkan tiap pilihan salah ke kalimatnya dan baca ulang. Hati-hati dengan bentuk lampau: pada *Every morning, I ___ fish at the river*, jawaban `caught` **juga benar** (kebiasaan di masa lalu), jadi `caught` tidak boleh dijadikan pengecoh kecuali kalimatnya memberi tanda jelas bahwa kebiasaan itu masih berlaku sekarang.

### D. `wizard_boss.csv` (Duel Time Wizard "Move & Change")
`id_langkah,id_dunia,urutan,nama_boss,kalimat_awal,label_awal,jenis_perintah,instruksi_target,kumpulan_rune,jawaban_token,tips_oliver_id`
- `jenis_perintah`: `MOVE` (pindah tense, pola tetap), `CHANGE` (tense tetap, pindah pola `[+]`/`[-]`/`[?]`), atau `MOVE_CHANGE` (ubah keduanya).
- `kumpulan_rune`: 7–9 kepingan kata (*Word Runes*) dipisah tanda `|` (mis. `I|am|is|do|speak|speaking|English|.`).
- `jawaban_token`: Urutan kepingan *Word Runes* yang benar dipisah tanda `|` (mis. `I|am|speaking|English|.`).
- `tips_oliver_id`: Penjelasan 1 kalimat bahasa Indonesia dari **Professor Oliver** bila pemain keliru 2 kali pada langkah tersebut.
- **Aturan kata kerja wajib:** Gunakan hanya **kata kerja aksi (*dynamic action verbs*)** seperti *speak, repair, build, study, guard, sail*. **Dilarang** memakai *stative verbs* (*know, like, want, believe, own*) karena tidak alami dalam bentuk *Continuous*.

### E. `kalibrasi_tes.csv` (Pre-Test & Post-Test)
`id_tes,jenis_tes,urutan,tense,kalimat_soal,pilihan_1,pilihan_2,pilihan_3,pilihan_4,jawaban_benar,penjelasan_id`
- `jenis_tes`: `PRE` (8 soal awal) atau `POST` (8 soal akhir dengan tingkat kesulitan setara, kalimat berbeda).
- `jawaban_benar`: Angka `1` sampai `4` sesuai kolom pilihan yang benar.

---

## 4. Cara Ekspor Aman dari Google Sheets (Jangan Simpan lewat Excel!)

1. Buat 1 dokumen Google Sheets dengan 5 tab: `dunia`, `misi`, `soal`, `wizard_boss`, `kalibrasi_tes`.
2. Untuk mengunduh tiap tab: buka tab tersebut → pilih **File > Download > Comma-separated values (.csv)**.
3. Ubah nama file sesuai tabel di atas (`dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, `kalibrasi_tes.csv`) lalu salin ke `UnityProject/Assets/StreamingAssets/`.
4. **Peringatan Excel:** Jangan membuka lalu menyimpan CSV lewat Microsoft Excel pengaturan regional Indonesia karena pemisah koma `,` akan berubah menjadi titik koma `;`.

---

## 5. Mengganti Contoh `[DUMMY]` dengan Konten Asli

- Teks contoh diawali label `[DUMMY]` supaya ketahuan saat tampil di layar. Konten asli **tidak** memakai label ini.
- Konten asli **menimpa** baris `[DUMMY]`, **bukan ditambahkan di bawahnya**. Contoh: untuk `PRESENT_M1`, ganti isi baris `PRESENT_M1_Q1` sampai `PRESENT_M1_Q3`. Kalau ditambahkan, misi itu berisi lebih dari 3 soal dengan `id_soal` ganda.
- Konten baru (misi lain) memakai kode baru, misalnya `PRESENT_M2`.

---

## 6. Daftar Periksa Sebelum Menyerahkan

**Semua file**
- [ ] Ada 5 file dengan nama tepat: `dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, `kalibrasi_tes.csv`
- [ ] Baris pertama (nama kolom) tidak diubah, urutannya pun tidak
- [ ] Tidak ada sel kosong (pengecualian: `pesan_terkunci` pada dunia `playable`)
- [ ] Tidak ada kode (`id_...`) yang sama dua kali dalam satu file
- [ ] `tense` disalin persis dari daftar di bagian 2
- [ ] Tidak ada `[DUMMY]` tersisa pada konten yang sudah asli
- Build rilis menolak `[DUMMY]` otomatis (`KontenLoader.Muat(folder, true)`); lihat `docs/review-konten.md`.

**Misi dan soal**
- [ ] Tiap misi punya 1 baris di `misi.csv` berisi **2 petunjuk**, `dialog_en`, dan `dialog_id`
- [ ] Tiap misi punya tepat **3 soal** di `soal.csv` (`urutan` 1 sampai 3)
- [ ] `tense` soal sama dengan `tense` misinya
- [ ] Hanya satu jawaban yang cocok di tiap kalimat (sudah dicoba satu per satu)
- [ ] `pilihan_ganda`: `jawaban_benar` sama persis dengan salah satu pilihan
- [ ] `susun_kata`: `jawaban_benar` bisa disusun dari kepingan yang tersedia

**Boss dan kalibrasi**
- [ ] Tiap langkah boss punya 7–9 *Word Runes*, dan semua `jawaban_token` ada di `kumpulan_rune`
- [ ] Kalimat boss hanya memakai kata kerja aksi
- [ ] `kalibrasi_tes.csv`: `jawaban_benar` berupa angka 1–4, dan soal `PRE` serta `POST` setara tetapi kalimatnya berbeda

---

## 7. Catatan untuk Developer

- File disimpan sebagai UTF-8 dengan pemisah koma.
- Pembaca CSV harus menerima akhir baris **CRLF maupun LF**, serta file dengan atau tanpa **BOM** UTF-8.
- Teks bisa memuat koma dan tanda kutip (dibungkus `"..."`, tanda kutip di dalamnya ditulis dua kali).
- Pada `susun_kata`, satu kepingan bisa berisi beberapa kata (`the town bell`). Cocokkan jawaban berdasarkan kepingan, jangan memecah per spasi.

---

## 8. File Tambahan di Branch `full-version`

Jumlah baris: `misi.csv` 16, `mantra.csv` 48, `soal.csv` 48 (dipakai papan tantangan), `wizard_boss.csv` 4 boss, `pecahan.csv` 24, `warga.csv` 48.

### A. `mantra.csv` (inti permainan, 3 baris per misi)
`id_mantra,id_misi,urutan,tahap,pola,situasi_id,keping,jawaban_token,efek,akibat_id,bantuan_id`
- `tahap`: `TUNTUN` (huruf awal tiap slot terlihat), `PETUNJUK`, atau `MANDIRI`.
- `pola`: `+`, `-`, atau `?`.
- `keping`: semua kepingan dipisah `|`, termasuk pengecoh dan tanda baca. Tulis dengan huruf besar/kecil yang tepat.
- `jawaban_token`: urutan kepingan yang benar, dipisah `|`.
- `efek`: apa yang dilakukan objek di dunia, misalnya `RUTIN`, `SEDANG`, `SELESAI`, `LAMA`, `LAMPAU`, `RENCANA`, `ANDAI`, `TANYA`.
- `akibat_id`: kejadian yang terlihat beserta alasannya. Maksimal 2 kalimat.

### B. `mantra_varian.csv` (kalimat benar dengan tense lain)
`id_mantra,jawaban_token,tense,efek,akibat_id`
- Dipakai saat pemain menyusun kalimat yang gramatikal, tetapi tense atau maknanya tidak cocok dengan situasi.
- Semua kepingannya harus tersedia di `keping` milik mantra tersebut.

### C. `pecahan.csv` (kisah tersembunyi, 6 per dunia)
`id_pecahan,id_dunia,urutan,judul_en,judul_id,isi_id`

### D. `warga.csv` (ucapan warga, 12 per dunia)
`id_warga,id_dunia,tense,kalimat_en,arti_id`
- Kalimatnya menjadi contoh `tense` yang tertulis di baris itu.
