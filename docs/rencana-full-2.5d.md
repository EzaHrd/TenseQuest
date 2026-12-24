# Rencana Tense Quest Full 2,5D

> **Sudah digantikan** oleh versi full 3D: [versi-3d.md](versi-3d.md). Berkas ini disimpan sebagai riwayat.

Cabang `full-2.5d`, dikerjakan dari `main` (setelah Clockwork Town 2,5D buatan Julfikar). Hasilnya diajukan sebagai **PR draf dan tidak digabung otomatis**.

> **Perlu persetujuan Julfikar dan Bunga.** Cabang ini membuka empat dunia, memakai dunia 3D, dan mengganti Pre/Post-Test dengan rapor dari permainan. Itu berbeda dari `CLAUDE.md` dan `keputusan.md`. Dokumen inti di `main` belum diubah; ubah hanya bila tim setuju.

## Keputusan

| Hal | Keputusan |
| :--- | :--- |
| Gaya gambar | Satu gaya ilustrasi halus untuk semua: tokoh 2D di dunia 3D. Aset piksel dan font piksel lama tidak dipakai di jalur ini |
| Isi | 4 dunia, 16 tense, 16 misi, 4 boss. Kalimat pemain mengubah dunia (mantra) |
| Pertarungan | Makhluk glitch berkeliaran. Hindari, tembak sampai pusing, lalu pulihkan dengan kalimat yang tepat. Pemain tidak bisa mati |
| Luas | 256 x 192 meter per dunia. Clockwork Town menjadi pusat Present World |
| Zona | 12 zona per dunia: sarang glitch, teka-teki fisika, balapan waktu, reruntuhan rahasia, dan permainan kata bahasa Inggris. Semua bisa diulang |
| Cahaya | Present: siang dan malam berputar. Past: senja. Future: malam neon. Lost: matahari bergerak mundur |
| Fisika | Dipakai saat menjelaskan tense atau menjadi tantangan: jatuh, bandul, dorongan, lontaran, timbangan |
| Font | Judul Risque, teks baca Andika (SIL OFL) |

## Susunan kode

- `Scripts/Model`: aturan murni C# (peta, mantra, duel, zona, progres) dan diuji di `Tests/EditMode`.
- `Scripts/Presenter`: alur soal dan duel.
- `Scripts/View/Dunia`: dunia 3D, pemain, sihir, makhluk, cahaya, HUD, panel.
- `Editor/PembuatDekor`, `PembuatKota`, `PembuatMaterialHD`: menu `TenseQuest/HD` untuk membangun ulang prefab dunia.
- `Assets/Scenes/Dunia.unity`: satu scene untuk empat dunia. `DuniaPresent.unity` milik Julfikar tidak diubah; kotanya dibaca lalu disalin menjadi prefab `HD/Dekor/Kota`.

## Cara main

| Tombol | Fungsi |
| :--- | :--- |
| WASD / panah, Shift | Jalan, lari |
| E | Bicara, periksa, lanjut |
| J / klik kiri | Tembak sihir |
| Ctrl, Spasi | Berguling, melompat |
| Tab, M, Esc | Codex, peta, jeda |
| F5 | Kembali ke menu (untuk ganti pengunjung pameran) |

Alur satu dunia: periksa dua petunjuk, bicara dengan warga, jawab tiga soal, wilayah pulih. Setelah empat misi, altar membuka duel Move & Change. Dua belas zona tantangan bersifat pilihan.

## Uji otomatis

- `UjiAlurView` memainkan alur dari Boot sampai Ending. Di Development Build: `TenseQuest.exe -ujiAlur Kampanye -ujiFolder <folder>` (atau `Expo`). Save uji ditulis di folder itu, bukan di save pemain.
- `DuniaView.Otomatis` memainkan satu dunia, isi sampingan, atau kedua belas zona dari Editor.
- Kode uji hanya ada di Editor dan Development Build.

## Hasil uji (23 Desember 2026)

| Uji | Hasil |
| :--- | :--- |
| EditMode | 269 lulus, 0 gagal |
| Kampanye otomatis di Editor | Tamat: 16 misi, 4 boss, save terbaca kembali |
| 12 zona di tiap dunia | 48 dari 48 selesai |
| Expo di `.exe` (1366 x 768) | Tamat |
| Kampanye di `.exe` (1920 x 1080) | Tamat, save terbaca kembali |
| Kecepatan di Editor (PC pengembang) | sekitar 150 sampai 180 fps |

Belum diuji: PC lain, siswa sungguhan, dan keseimbangan tingkat sulit oleh manusia. Pemain otomatis hanya membuktikan game tidak macet.
