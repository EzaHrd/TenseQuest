# Tense Quest Versi 3D

Acuan tampilan, kontrol, fisika, dan suara sejak Desember 2026. Aturan belajar dan urutan misi tetap mengikuti [keputusan.md](keputusan.md).

## Keputusan

| Hal | Keputusan |
| :--- | :--- |
| Tokoh | Anime ringkas, sekitar 5 kepala, rancangan asli. Model dibuat sendiri di Blender, gerakan dasar dari pustaka CC0 |
| Dunia | Semua bangunan dan benda dibuat ulang di Blender. Letak dan ciri Clockwork Town buatan Julfikar dipertahankan, berkas aslinya tidak dihapus |
| Luas | 256 x 192 meter dan 12 zona tantangan per dunia, ditata untuk kamera belakang dengan penanda yang terlihat dari jauh |
| Kamera | Di belakang pemain, diputar tetikus. Bidikan sihir membantu otomatis |
| Cahaya | Present: siang dan malam berputar. Past: senja. Future: malam neon. Lost: matahari bergerak mundur. Langitnya foto HDRI yang ikut menerangi dan memantul di benda |
| Fisika | Kain dan rambut, badan dan kaki, makhluk dan boss, benda yang bisa didorong, pohon, air, daun, dan angin |
| Senjata | Pedang untuk jarak dekat (lebih kuat) dan tongkat jam untuk jarak jauh. Klik beruntun memainkan tiga gerakan, tahan klik memakai Ledakan Waktu |
| Tabrakan | Semua benda padat menahan pemain. Semak bisa diterobos, tetapi bergoyang dan memperlambat. Rumput, bunga, dan jamur kecil bebas dilewati |
| Duel | Aturan *Move & Change* tetap. Tiap jawaban dimainkan sebagai adegan: pemain menebas atau menembak, boss berpindah tempat dan membalas |
| Suara | Musik per dunia dengan lapisan pertarungan, langkah menurut permukaan, suara alam dari arahnya, dan semua tokoh berbicara |
| Kecepatan | Target 60 fps. Mode **Ringan** di Pengaturan untuk komputer dengan kartu grafis bawaan |
| Warna | Present hangat segar, Past emas berdebu, Future biru dengan sentuhan merah muda, Lost ungu seperti mimpi. Dunia yang rusak lebih pudar, lalu berwarna penuh saat pulih |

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

## Efek gambar

| Efek | Tinggi | Ringan |
| :--- | :---: | :---: |
| Tekstur foto, arah permukaan, kekasaran | Ya | Ya |
| Langit HDRI dan pantulannya | Ya | Ya |
| Warna khas tiap dunia, bloom, partikel | Ya | Ya, partikel lebih sedikit |
| Cahaya menembus daun, rumput, kain, dan kristal | Ya | Ya |
| Bayangan lembut | Ya | Tepi biasa |
| AO layar (teduh di celah dan sudut) | Ya | Hanya teduh yang dipanggang di model |
| Pantulan layar dan genangan air | Ya | Tidak |
| Blur gerak dan asap bertepi lembut | Ya | Tidak |

- Genangan ada di jalan Present, Past, dan Future. Lost tidak bergenang.
- Blur gerak hanya menyala saat berguling, menebas, memakai Ledakan Waktu, dan saat jurus besar boss. Blur mati saat panel terbuka dan saat **Kurangi Gerak** aktif.
- Pantulan layar bawaan URP disembunyikan Unity di balik simbol kompilasi `URP_SCREEN_SPACE_REFLECTION`. Menu **TenseQuest > HD > 5 Mutu Gambar** memasang simbol dan fiturnya.
- Rupa Clockwork Town diatur di `Assets/Editor/BahanKota.cs`.

## Susunan

| Tempat | Isi |
| :--- | :--- |
| `Blender/` | Resep model. `cetak.py` membuat berkas `.benda`, `tokoh.py` membuat tokoh |
| `Suara/` | Skrip musik, efek, dan ucapan. Cara pakai di `Suara/README.md` |
| `Tekstur/` | Skrip tekstur foto dan langit. Cara pakai di `Tekstur/README.md` |
| `Assets/Scenes/Dunia.unity` | Satu scene untuk empat dunia |
| `Assets/Scripts/View/Dunia/` | Pemain, kamera, tokoh, makhluk, cahaya, fisika, dan panel |
| `Assets/Studio/` | Benda khusus untuk foto gambar judul, tidak ikut ke dalam build |

Membuat ulang gambar: masuk Play Mode di scene `Dunia`, lalu panggil `DuniaView.BuatPotret`, `BuatJudul`, atau `PotretPeta`. Gambar pembuka tiap dunia (`HD/Latar/`) adalah tangkapan layar alun-alunnya tanpa pemain dan tanpa panel. Ulangi keduanya bila rupa dunia berubah.

## Uji otomatis

- `UjiAlurView` memainkan alur dari Boot sampai Ending. Di Development Build: `TenseQuest.exe -ujiAlur Kampanye -ujiFolder <folder>` (atau `Expo`). Save uji ditulis di folder itu, bukan di save pemain.
- `DuniaView.Otomatis` memainkan satu dunia atau kedua belas zona dari Editor.
- Kode uji hanya ada di Editor dan Development Build.
- `TenseQuest.exe -ujiCepat <folder> [-ujiMutu ringan]` mengukur kecepatan gambar di keempat dunia. Tambahkan `-force-device-index 1` untuk memakai kartu grafis kedua. Tutup Unity Editor dulu, karena ia ikut memakai kartu grafis.

## Hasil uji (28 Desember 2026)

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
| RTX 3050 6GB, Tinggi | 83 | 86 | 103 | 101 |
| Radeon 780M bawaan, Ringan | 104 | 107 | 109 | 99 |

Titik terberat: 70 fps di RTX (Tinggi) dan 63 fps di Radeon (Ringan). Sesaat setelah masuk dunia, gambar bisa turun sebentar karena benda baru pertama kali dimuat. Mutu Tinggi tidak disarankan untuk kartu grafis bawaan.

Belum diuji: PC lain, siswa sungguhan, keseimbangan tingkat sulit oleh manusia, dan mutu suara dengan telinga manusia. Pemain otomatis hanya membuktikan game tidak macet.
