# Aturan Kerja Tense Quest

Game Unity 2D (6000.6.7f1), C#, Windows, offline. Proyek Unity ada di `UnityProject/`.
Tim masih setingkat junior: jelaskan dengan bahasa Indonesia sederhana.

## Aturan wajib

1. Satu issue = satu branch = satu Pull Request.
2. **Dilarang push langsung ke `main`.**
3. **Dilarang merge.** Hanya Bunga yang boleh merge. AI/Claude tidak pernah merge, termasuk auto-merge.
4. Jangan mengerjakan apa pun di luar isi issue. Temuan lain dicatat di Pull Request sebagai usulan.
5. Jangan force push atau menghapus `main`.

## Acuan

- `docs/01_PRD_Tense_Quest.pdf`: kebutuhan produk
- `docs/02_GDD_Tense_Quest.pdf`: aturan game
- `docs/03_Pembagian_Tugas_Tim.pdf`: PIC dan tanggal
- `docs/keputusan.md`: keputusan tim, mengalahkan dokumen lain untuk hal yang dibahas di sana
- `docs/arsitektur.md`: aturan arsitektur MVP

Jika dokumen bertentangan atau tidak jelas, tanyakan ke Bunga. Jangan menebak.

## Alur satu issue

1. `git switch main` lalu `git pull`.
2. Buat branch dengan nama yang tertulis di issue.
3. Kerjakan sesuai langkah dan kriteria selesai.
4. Tes sesuai "Cara mengetes".
5. Push branch, buka Pull Request ke `main`, tulis `Closes #<nomor issue>`.
6. Tunggu review Bunga.

## Aturan Unity

- Biarkan **Visible Meta Files** dan **Force Text** aktif.
- File `.meta` selalu ikut di-commit bersama file atau foldernya.
- Folder `Library`, `Temp`, `Logs`, `Obj`, `Build`, `UserSettings` tidak boleh di-commit.
- Jangan dua orang mengubah scene atau prefab yang sama di waktu bersamaan.

## Aset dan data

- Belum ada aset. Pakai bentuk dasar, UI, dan font bawaan Unity. Jangan mengunduh apa pun.
- Aset tanpa lisensi yang jelas tidak dipakai.
- Soal contoh diberi label `DUMMY`.
- Repository ini **publik**: jangan commit password, token, data pribadi, atau data penguji.
