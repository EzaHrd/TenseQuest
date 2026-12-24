# Tense Quest Versi 3D

Acuan tampilan, kontrol, fisika, dan suara sejak Desember 2026. Aturan belajar dan urutan misi tetap mengikuti [keputusan.md](keputusan.md).

## Keputusan

| Hal | Keputusan |
| :--- | :--- |
| Tokoh | Anime ringkas, sekitar 5 kepala, rancangan asli. Model dibuat sendiri di Blender, gerakan dasar dari pustaka CC0 |
| Dunia | Semua bangunan dan benda dibuat ulang di Blender. Letak dan ciri Clockwork Town buatan Julfikar dipertahankan, berkas aslinya tidak dihapus |
| Luas | 256 x 192 meter dan 12 zona tantangan per dunia, ditata untuk kamera belakang dengan penanda yang terlihat dari jauh |
| Kamera | Di belakang pemain, diputar tetikus. Bidikan sihir membantu otomatis |
| Cahaya | Present: siang dan malam berputar. Past: senja. Future: malam neon. Lost: matahari bergerak mundur |
| Fisika | Kain dan rambut, badan dan kaki, makhluk dan boss, benda yang bisa didorong, pohon, air, daun, dan angin |
| Suara | Musik per dunia dengan lapisan pertarungan, langkah menurut permukaan, suara alam dari arahnya, dan semua tokoh berbicara |
| Kecepatan | Target 60 fps. Mode **Ringan** di Pengaturan untuk komputer dengan kartu grafis bawaan |

## Kontrol

| Tombol | Fungsi |
| :--- | :--- |
| WASD, Shift | Jalan, lari |
| Tetikus | Memutar kamera |
| J / klik kiri | Tembak sihir |
| Ctrl, Spasi | Berguling, melompat |
| E | Bicara, periksa, lanjut |
| R | Mendengar lagi ucapan tokoh |
| Tab, M, Esc | Codex, peta, jeda |
| F5 | Kembali ke menu |

Penunjuk tetikus muncul sendiri saat ada pilihan yang harus diklik.

## Susunan

| Tempat | Isi |
| :--- | :--- |
| `Blender/` | Resep model. `cetak.py` membuat berkas `.benda`, `tokoh.py` membuat tokoh |
| `Suara/` | Skrip musik, efek, dan ucapan. Cara pakai di `Suara/README.md` |
| `Assets/Scenes/Dunia.unity` | Satu scene untuk empat dunia |
| `Assets/Scripts/View/Dunia/` | Pemain, kamera, tokoh, makhluk, cahaya, fisika, dan panel |
| `Assets/Studio/` | Benda khusus untuk foto gambar judul, tidak ikut ke dalam build |

Membuat ulang gambar: masuk Play Mode di scene `Dunia`, lalu panggil `DuniaView.BuatPotret`, `BuatJudul`, atau `PotretPeta`.

## Uji otomatis

- `UjiAlurView` memainkan alur dari Boot sampai Ending. Di Development Build: `TenseQuest.exe -ujiAlur Kampanye -ujiFolder <folder>` (atau `Expo`). Save uji ditulis di folder itu, bukan di save pemain.
- `DuniaView.Otomatis` memainkan satu dunia atau kedua belas zona dari Editor.
- Kode uji hanya ada di Editor dan Development Build.
- `TenseQuest.exe -ujiCepat <folder> [-ujiMutu ringan]` mengukur kecepatan gambar di keempat dunia. Tambahkan `-force-device-index 1` untuk memakai kartu grafis kedua. Tutup Unity Editor dulu, karena ia ikut memakai kartu grafis.

## Hasil uji (24 Desember 2026)

| Uji | Hasil |
| :--- | :--- |
| EditMode | 274 lulus, 0 gagal |
| Kampanye otomatis di `.exe` (1920 x 1080) | Tamat: 16 misi, 4 boss, rapor, dan save terbaca kembali |
| Expo otomatis di `.exe` (1366 x 768) | Tamat, `F5` kembali ke menu |
| 12 zona di tiap dunia | 48 dari 48 menang |
| Kalimat yang diucapkan selama permainan otomatis | Semua punya rekaman |

Kecepatan di `.exe`, 1920 x 1080, laptop pengembang (Ryzen 7 8845HS), rata-rata fps:

| Kartu grafis dan mutu | Present | Past | Future | Lost |
| :--- | ---: | ---: | ---: | ---: |
| RTX 3050 6GB, Tinggi | 91 | 89 | 114 | 94 |
| Radeon 780M bawaan, Ringan | 83 | 147 | 109 | 77 |
| Radeon 780M bawaan, Tinggi | 34 | 72 | 71 | 37 |

Belum diuji: PC lain, siswa sungguhan, keseimbangan tingkat sulit oleh manusia, dan mutu suara dengan telinga manusia. Pemain otomatis hanya membuktikan game tidak macet.
