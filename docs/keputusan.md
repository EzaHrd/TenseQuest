# Keputusan Tim

Diputuskan Bunga, 1 Desember 2026. Dipakai sebagai acuan issue.
Jika berbeda dengan PRD, GDD, atau Pembagian Tugas untuk hal yang dibahas di sini, ikuti dokumen ini.

## 1. Isi "satu misi utuh" (target 8 Desember)

Satu misi Present: **Simple Present**.

**Termasuk:**

- Satu layar dunia, karakter berjalan (WASD/panah), interaksi NPC (E)
- Kartu singkat kapan tense dipakai
- Percakapan 6 soal berurutan di panel soal
- Pilihan jawaban diacak, tombol bantuan, penjelasan saat salah
- 5 nyawa; kesalahan kelima mengulang dari soal 1 dengan 5 nyawa
- Jawaban benar keenam menukar gambar di dunia, lalu layar menang
- Soal dimuat dari data dengan pengecekan otomatis
- Build dicoba di PC Windows kedua dalam keadaan offline

**Tidak termasuk (dikerjakan 9–18 Desember):** boss, EXP, level, peta dunia, autosave, menu utama lengkap, laporan, log belajar, pengaturan, credits, tutorial, sinopsis.

Semua visual memakai placeholder bawaan Unity, tanpa audio.
Soal memakai data **DUMMY** sampai soal asli dari Julfikar tersedia.

## 2. Pilihan jawaban

- 3 pilihan per soal: 1 benar, 2 salah. Berlaku juga untuk boss.
- Pilihan salah memakai tense atau bentuk yang sering tertukar.
- Pengecekan konten **menolak** soal yang jumlah pilihannya bukan 3, atau jawaban benarnya bukan tepat 1.

## 3. Pengacakan

- Urutan pilihan diacak setiap kali soal dimunculkan di awal percobaan.
- Diacak lagi setelah jawaban salah (sesudah penjelasan ditutup).
- Membuka atau menutup bantuan **tidak** mengacak ulang.
- Urutan soal **tidak pernah** diacak.

## 4. Arsitektur: Model-View-Presenter (MVP)

Diputuskan Bunga, 1 Desember 2026. MVP menjadi arsitektur resmi proyek, dengan rujukan Unity.
MVP adalah **pola desain yang diakui**, bukan standar formal seperti ISO.

| Lapisan MVP | Perannya menurut Unity | Bagian di Tense Quest |
|---|---|---|
| **Model** | Menyimpan data, tanpa menjalankan logika gameplay | Data dunia dan soal, progres, isi file save, log belajar |
| **View** | Menampilkan data di layar dan menangani input pemain | Layar dunia, dialog, panel soal, panggung pidato |
| **Presenter** | Perantara: mengambil data untuk View dan mengubah Model sesuai input | Mesin aturan: jawaban, nyawa, ulang, menang, kalah |

Aturan penerapannya ada di [arsitektur.md](arsitektur.md).

## Catatan lain

- **Format konten:** soal diisi di spreadsheet, lalu disimpan sebagai CSV untuk dibaca game.
- **Tim pengerjaan:** issue dikerjakan Julfikar dan Bunga, keduanya setingkat junior. Hanya Bunga yang me-review dan merge.
- **Akun GitHub:** repository berada di akun `EzaHrd`.
