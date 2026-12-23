# Review Konten (F15)

Dokumen ini mencatat pemeriksaan konten sebelum rilis. **Pemeriksaan bahasa dan pedagogi akhir tetap dilakukan pendidik**; kolom tanda tangan di bawah sengaja dikosongkan sampai itu terjadi.

## Yang dijaga mesin (tes `KontenFinalTests`)
- Tidak ada label `[DUMMY]` di lima CSV. Build rilis (bukan Editor, bukan Development Build) menolak konten ber-`[DUMMY]` lewat `KontenLoader.Muat(folder, tolakDummy: true)`.
- Jumlah: 8 misi, 24 soal, duel Lyra 5 langkah dan Malakor 8 langkah, 16 soal kalibrasi (8 PRE + 8 POST).
- Setiap penjelasan, bantuan, dan tips Oliver maksimal 2 kalimat.
- Kalimat duel memakai kata kerja aksi (speak, walk), bukan kata kerja statis.
- Soal kalibrasi: 4 pilihan unik, jawaban 1-4, ada tanda `___`.
- Tidak ada spasi ganda atau spasi di ujung teks.

## Perubahan hasil pemeriksaan awal
| Berkas | Soal | Perubahan | Alasan |
|---|---|---|---|
| `kalibrasi_tes.csv` | PRE_Q8 | "He was very tired because he ___ all day." menjadi "By the time the bell rang, he ___ in the field for ten hours." | Pilihan "worked" juga benar pada kalimat lama sehingga ambigu |
| `kalibrasi_tes.csv` | POST_Q8 | Ditambah "before we arrived" | Menegaskan kejadian lampau acuan untuk Past Perfect Continuous |
| semua CSV | semua | Label `[DUMMY]` dihapus | Syarat rilis |

## Untuk diperiksa pendidik
- [ ] 8 misi (dialog EN/ID, petunjuk, kartu Chronos Tuner, rumus)
- [ ] 24 soal (kunci jawaban, pengecoh, bantuan, penjelasan)
- [ ] Duel Lyra (5 langkah) dan Malakor (8 langkah): kalimat, rune, tips Oliver
- [ ] 16 soal kalibrasi: kesetaraan tingkat kesulitan PRE dan POST per tense
- [ ] Catatan: ragam bahasa Inggris (British/American) dan terjemahan Indonesia konsisten

Pemeriksa: ______________  Tanggal: ______________

---

# Tambahan branch `full-version`

**Semua konten di bawah ini ditulis dengan bantuan AI dan belum diperiksa pendidik.** Mesin hanya menjamin formatnya (tes `MisiMantraTests`, `KontenFinalTests`), bukan mutu bahasanya.

- [ ] 48 mantra (`mantra.csv`): kalimat, pengecoh, situasi, bantuan
- [ ] 71 varian (`mantra_varian.csv`): benar secara grammar, dan alasannya tepat
- [ ] 8 misi baru Future World dan Lost Timeline (`misi.csv`)
- [ ] 24 soal baru Future dan Lost (`soal.csv`)
- [ ] Duel Vega dan Paradox (`wizard_boss.csv`)
- [ ] 48 ucapan warga (`warga.csv`) dan 24 kisah pecahan (`pecahan.csv`)
- [ ] Apakah empat tense Past Future cocok untuk siswa SMP, atau sebaiknya bersifat pilihan

Pemeriksa: ______________  Tanggal: ______________
