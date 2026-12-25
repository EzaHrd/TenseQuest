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
| Senjata | Pedang untuk jarak dekat (lebih kuat) dan tongkat jam untuk jarak jauh. Klik beruntun memainkan tiga gerakan, tahan klik memakai Ledakan Waktu |
| Tabrakan | Semua benda padat menahan pemain. Semak bisa diterobos, tetapi bergoyang dan memperlambat. Rumput, bunga, dan jamur kecil bebas dilewati |
| Duel | Aturan *Move & Change* tetap. Tiap jawaban dimainkan sebagai adegan: pemain menebas atau menembak, boss berpindah tempat dan membalas |
| Suara | Musik per dunia dengan lapisan pertarungan, langkah menurut permukaan, suara alam dari arahnya, dan semua tokoh berbicara |
| Kecepatan | Target 60 fps. Mode **Ringan** di Pengaturan untuk komputer dengan kartu grafis bawaan |

## Kontrol

| Tombol | Fungsi |
| :--- | :--- |
| WASD, Shift | Jalan, lari |
| Tetikus | Memutar kamera |
| J / klik kiri | Menyerang dengan senjata yang dipegang |
| Tahan J / klik kiri 1 detik | Ledakan Waktu (jeda 6 detik) |
| Q, atau 1 dan 2 | Ganti pedang dan tongkat jam |
| Ctrl, Spasi | Berguling, melompat |
| E | Bicara, periksa, lanjut |
| R | Mendengar lagi ucapan tokoh |
| Tab, M, Esc | Codex, peta, jeda |
| F5 | Kembali ke menu |

Penunjuk tetikus muncul sendiri saat ada pilihan yang harus diklik. Guncangan layar bisa dikurangi atau dimatikan di Pengaturan.

## Jurus boss

| Boss | Jurus biasa | Jurus besar (fase 2 ke atas) |
| :--- | :--- | :--- |
| Lyra (Present) | Hujan jarum jam, roda gigi | Jam raksasa jatuh |
| Malakor (Past) | Badai pasir, batu puing | Kolom runtuh |
| Vega (Future) | Drone laser, sapuan laser | Sinar orbit |
| Paradox (Lost) | Hujan kristal, lubang hitam | Lubang hitam besar dengan petir |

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

## Hasil uji (25 Desember 2026)

| Uji | Hasil |
| :--- | :--- |
| EditMode | 275 lulus, 0 gagal |
| Kampanye otomatis di `.exe` (jendela 1280 x 720) | Tamat: 16 misi, 4 boss, rapor, dan save terbaca kembali |
| Expo otomatis di `.exe` (jendela 1280 x 720) | Tamat |
| 12 zona di tiap dunia | 48 dari 48 menang |
| Kalimat yang diucapkan selama permainan otomatis | Semua punya rekaman |

Kecepatan di `.exe`, 1920 x 1080, laptop pengembang (Ryzen 7 8845HS), rata-rata fps:

| Kartu grafis dan mutu | Present | Past | Future | Lost |
| :--- | ---: | ---: | ---: | ---: |
| RTX 3050 6GB, Tinggi | 109 | 88 | 105 | 96 |
| Radeon 780M bawaan, Ringan | 148 | 154 | 164 | 128 |
| Radeon 780M bawaan, Tinggi (sebelum pembaruan pertarungan) | 34 | 72 | 71 | 37 |

Belum diuji: PC lain, siswa sungguhan, keseimbangan tingkat sulit oleh manusia, dan mutu suara dengan telinga manusia. Pemain otomatis hanya membuktikan game tidak macet.
