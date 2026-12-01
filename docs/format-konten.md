# Panduan Mengisi Soal Tense Quest

Untuk penulis konten. Anda tidak perlu membuka Unity.

## 1. Dua file yang diisi

| File | Isinya | Satu baris berarti |
|---|---|---|
| `soal.csv` | Semua soal percakapan | satu soal |
| `misi.csv` | Kartu "kapan tense ini dipakai" | satu misi |

CSV adalah tabel sederhana yang disimpan sebagai teks. Game membaca kedua file ini dari
folder `UnityProject/Assets/StreamingAssets/`. Contoh yang sudah jadi ada di folder itu:
[soal.csv](../UnityProject/Assets/StreamingAssets/soal.csv) dan
[misi.csv](../UnityProject/Assets/StreamingAssets/misi.csv).

Satu misi = **6 soal** di `soal.csv` + **1 baris** di `misi.csv`.

## 2. Arti kolom `soal.csv`

Baris pertama berisi nama kolom. **Jangan diubah** namanya maupun urutannya.

| Kolom | Artinya | Bahasa | Contoh isi |
|---|---|---|---|
| `id` | Kode unik soal | - | `PRESENT_M1_Q1` |
| `id_misi` | Kode misi tempat soal ini berada | - | `PRESENT_M1` |
| `urutan` | Urutan percakapan, 1 sampai 6 | - | `1` |
| `tense` | Tense yang diuji, pilih dari daftar di bagian 5 | - | `simple_present` |
| `pembicara` | Siapa yang mengucapkan kalimat. Pemain ditulis `You` | Inggris | `Pak Budi` |
| `soal` | Kalimat yang rumpang. Bagian kosong ditulis `___` (tiga garis bawah) | Inggris | `Every morning, I ___ fish at the river.` |
| `pilihan_1` | Pilihan jawaban pertama | Inggris | `catch` |
| `pilihan_2` | Pilihan jawaban kedua | Inggris | `am catching` |
| `pilihan_3` | Pilihan jawaban ketiga | Inggris | `caught` |
| `jawaban` | Nomor pilihan yang benar: `1`, `2`, atau `3` | - | `1` |
| `bantuan` | Petunjuk saat pemain menekan tombol bantuan | Indonesia | `Petunjuk "every morning" menandakan kebiasaan.` |
| `penjelasan` | Muncul saat pemain salah menjawab | Indonesia | `Kebiasaan sehari-hari memakai Simple Present.` |

## 3. Arti kolom `misi.csv`

| Kolom | Artinya | Bahasa | Contoh isi |
|---|---|---|---|
| `id_misi` | Kode misi, sama persis dengan yang di `soal.csv` | - | `PRESENT_M1` |
| `tense` | Tense misi ini, dari daftar yang sama | - | `simple_present` |
| `judul_kartu` | Judul kartu | Indonesia (nama tense boleh Inggris) | `Simple Present` |
| `teks_kartu` | Penjelasan singkat kapan tense dipakai | Indonesia (contoh kalimat boleh Inggris) | `Dipakai untuk kebiasaan, fakta umum, dan jadwal tetap.` |

Setiap misi yang punya soal **harus** punya baris kartu di sini.

## 4. Aturan mengisi

1. **Tidak boleh ada sel kosong.**
2. **Kode:**
   - Misi: dunia + nomor misi, huruf besar. Contoh: `PRESENT_M1`. Boss kelak: `PRESENT_BOSS`.
   - Soal: kode misi + nomor soal. Contoh: `PRESENT_M1_Q1` sampai `PRESENT_M1_Q6`.
   - Tidak boleh ada dua soal dengan `id` yang sama.
3. **`urutan`** 1 sampai 6. Soal muncul sesuai urutan ini, tidak diacak. Buatlah seperti percakapan yang nyambung.
4. **Selalu 3 pilihan:** 1 benar dan 2 salah. Pilihan salah sebaiknya tense atau bentuk yang sering tertukar.
5. **`jawaban`** hanya berisi angka. Posisi jawaban benar bebas, karena game mengacak urutan pilihan.
6. **Koma dan tanda kutip boleh dipakai.** Di Google Sheets, ketik seperti biasa. Saat diunduh,
   Sheets otomatis membungkus teksnya. (Kalau mengedit file CSV langsung sebagai teks: bungkus
   teks yang berisi koma atau tanda kutip dengan `"..."`, dan tulis tanda kutip di dalamnya dua
   kali, `""`.)
7. **Label DUMMY** hanya untuk soal contoh: kolom `soal` dan `judul_kartu` diawali `[DUMMY] `.
   Label ini tampil di layar supaya soal contoh ketahuan. **Soal asli tidak memakai label ini.**

## 5. Daftar nilai `tense`

Salin persis: huruf kecil, dipisah garis bawah. Ejaan lain akan ditolak.

| Kelompok | Simple | Continuous | Perfect | Perfect Continuous |
|---|---|---|---|---|
| Present | `simple_present` | `present_continuous` | `present_perfect` | `present_perfect_continuous` |
| Past | `simple_past` | `past_continuous` | `past_perfect` | `past_perfect_continuous` |
| Future | `simple_future` | `future_continuous` | `future_perfect` | `future_perfect_continuous` |
| Past Future | `simple_past_future` | `past_future_continuous` | `past_future_perfect` | `past_future_perfect_continuous` |

## 6. Contoh satu baris lengkap

| Kolom | Isi sel |
|---|---|
| `id` | `PRESENT_M1_Q1` |
| `id_misi` | `PRESENT_M1` |
| `urutan` | `1` |
| `tense` | `simple_present` |
| `pembicara` | `Pak Budi` |
| `soal` | `[DUMMY] Every morning, I ___ fish at the river.` |
| `pilihan_1` | `catch` |
| `pilihan_2` | `am catching` |
| `pilihan_3` | `caught` |
| `jawaban` | `1` |
| `bantuan` | `Petunjuk "every morning" menandakan kebiasaan.` |
| `penjelasan` | `Kebiasaan sehari-hari memakai Simple Present: subjek I + kata kerja bentuk dasar.` |

Baris yang sama di dalam file CSV (dibuat otomatis oleh Sheets):

```csv
PRESENT_M1_Q1,PRESENT_M1,1,simple_present,Pak Budi,"[DUMMY] Every morning, I ___ fish at the river.",catch,am catching,caught,1,"Petunjuk ""every morning"" menandakan kebiasaan.","Kebiasaan sehari-hari memakai Simple Present: subjek I + kata kerja bentuk dasar."
```

## 7. Cara kerja dengan Google Sheets (disarankan)

**Menyiapkan:**

1. Buat satu spreadsheet baru di Google Sheets.
2. Buat dua tab, beri nama `soal` dan `misi`.
3. Di tab `soal`, pilih *File > Import > Upload*, pilih `soal.csv` contoh, lalu pilih
   *Replace current sheet* dan pemisah *Comma*. Ulangi di tab `misi` dengan `misi.csv`.
4. Tulis soal baru di baris bawahnya.

**Mengunduh (lakukan untuk tiap tab):**

1. Buka tab yang mau diunduh.
2. Pilih *File > Download > Comma-separated values (.csv)*. Yang terunduh hanya tab yang sedang dibuka.
3. Ganti nama file hasil unduhan menjadi tepat `soal.csv` atau `misi.csv`.
4. Serahkan kedua file ke Bunga.

## 8. Peringatan: jangan simpan lewat Excel

Di Windows berbahasa Indonesia, Excel biasanya menyimpan CSV dengan **titik koma** (`;`), sehingga
game tidak bisa membacanya. Membuka CSV dengan klik ganda juga bisa menumpuk semua isi di satu kolom.

- **Jangan** menyimpan file CSV dari Excel.
- Kalau terpaksa melihat isinya di Excel: pakai *Data > From Text/CSV*, pilih pemisah *Comma*,
  lalu tutup tanpa menyimpan.

## 9. Daftar periksa sebelum menyerahkan

- [ ] Setiap misi punya tepat 6 soal, `urutan` 1 sampai 6
- [ ] Setiap soal punya 3 pilihan, semuanya terisi
- [ ] `jawaban` berisi 1, 2, atau 3 dan menunjuk pilihan yang benar
- [ ] Tidak ada sel kosong
- [ ] Tidak ada `id` yang sama dua kali
- [ ] `tense` disalin dari daftar
- [ ] Setiap misi punya baris di `misi.csv`
- [ ] Nama file tepat `soal.csv` dan `misi.csv`

## Catatan untuk developer

File disimpan sebagai UTF-8 dengan pemisah koma. Pembaca CSV harus menerima akhir baris CRLF
maupun LF, serta BOM UTF-8.
