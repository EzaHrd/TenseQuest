# Aset Prototype Buatan Sendiri (pengganti sementara)

Untuk prototype Sprint 1, aset pixel art **dibuat lewat kode** (bukan diunduh), sehingga tidak ada masalah lisensi dan tidak perlu atribusi pihak ketiga.

- Pembuat: `UnityProject/Assets/Editor/PembuatAsetPiksel.cs` (menu **TenseQuest > Buat Aset Piksel**). Hasil: `Assets/Resources/Art/*.png` (16 px per petak, PPU 16, filter Point, tanpa kompresi).
- Pemasang ke scene: `UnityProject/Assets/Editor/PasangAsetMisi.cs` (menu **TenseQuest > Pasang Aset ke Scene Misi**). Aman dijalankan berulang.
- Kamera memakai **Pixel Perfect Camera** (PPU 16, referensi 320x180).
- Isi: pemain 4 arah x 3 bingkai, Master Hendra, papan pengumuman, lonceng, monumen jam, altar kristal, lantai plaza, dinding bata, pohon, semak, peti, dan retakan waktu (hilang saat zona pulih).
- Lisensi: milik tim/CC0. Dapat diganti dengan paket berlisensi (mis. Kenney) kapan saja tanpa mengubah kode, cukup menimpa PNG dengan nama sama.

Catatan: `Retakan_Waktu` tidak dipasang ke scene oleh `PasangAsetMisi`. Sprite ini dimuat saat runtime lewat `Resources.Load("Art/Retakan_Waktu")` di `EfekZonaView`, ditaruh di 5 posisi tetap (`PosisiRetakan`), dan dihapus saat zona pulih.
