# Rencana Full Build Tense Quest (4 dunia, 16 tense)

Hasil sesi tanya-jawab dan diskusi banyak sudut pandang, 23 Desember 2026.
**Status: usulan di branch terpisah.** Rencana ini mengubah aturan inti di `CLAUDE.md` dan `keputusan.md`, jadi `main` tidak disentuh sampai Julfikar dan Bunga menilai hasil yang bisa dimainkan.

## 1. Kondisi sekarang (diperiksa langsung di Unity)

| Temuan | Bukti |
| :--- | :--- |
| Kerapatan piksel campur | Sprite Present World memakai sekitar 20 nilai PPU berbeda (64 sampai 360) dengan filter halus. Past World 16 px dengan filter tajam |
| Font masih bawaan Unity | Teks di `DuniaPresent`, `DuniaPast`, dan 3 prefab UI menunjuk ke LiberationSans. Silkscreen ada di proyek, tetapi tidak dipakai scene mana pun |
| Menu dan Peta Waktu belum bergambar | Hanya kotak warna polos dan teks |
| Semua misi berpola sama | 2 petunjuk, dialog, kartu, 3 soal di panel. Dunia tidak ikut menjelaskan tense |
| Boss tidak bereaksi | Duel berupa panel susun kata tanpa penyihir yang terlihat menyerang |

## 2. Keputusan

| Topik | Keputusan |
| :--- | :--- |
| Ukuran bit | **32 px per tile** untuk semua gambar, UI, dan efek. Filter Point, tanpa skala pecahan |
| Cakupan | **4 dunia, 16 tense**, 4 boss |
| Inti main | **Mantra tense mengubah dunia** (bagian 3) |
| Boss | Menyerang, tetapi pemain tidak bisa kalah. Tanpa batas waktu membaca |
| Peta | **256 x 192 tile** per dunia, dengan titik teleport jam |
| Isi dunia | Warga dan hewan hidup, pecahan waktu tersembunyi, tantangan sampingan, kostum dan jejak mantra |
| Pre/post-test | Dihapus. Diganti rapor yang dihitung dari permainan |
| Font | Judul dan angka dirancang sendiri bertema roda jam. Teks baca memakai Pixelify Sans (OFL) |
| Aset | Generator gambar, kode, atau aset bebas, asalkan hasil akhirnya konsisten |
| Kerja | Satu branch terpisah, dikerjakan sampai selesai tanpa jeda penilaian. Tanpa tenggat |

## 3. Inti permainan: satu objek, beberapa keadaan waktu

1. Pemain menemukan objek yang waktunya rusak, lalu memeriksa petunjuk di sekitarnya.
2. Pemain mengumpulkan **kristal kata** di area itu.
3. Pemain menyusun **kalimat utuh** sebagai mantra.
4. Objek berubah sesuai tense yang dipakai. Contoh jembatan:

| Mantra | Yang terjadi |
| :--- | :--- |
| *The workers are building the bridge.* | Tukang sedang bekerja, jembatan setengah jadi |
| *The workers have built the bridge.* | Jembatan sudah jadi dan bisa dilewati |
| *The workers will build the bridge.* | Hanya garis rancangan yang tampak |

**Tense yang salah tetap memberi akibat yang terlihat**, ditambah alasan singkat berbahasa Indonesia. Kalimat yang tidak gramatikal membuat mantra pudar dan menandai kepingan yang keliru. Bantuan selalu tersedia tanpa penalti, dan kesalahan tidak mengulang misi dari awal.

Tiap misi berisi 3 mantra: dituntun, dengan petunjuk, lalu mandiri memakai pola `[-]` atau `[?]`.

## 4. Enam belas misi

Fisika hanya dipakai bila gerakannya ikut menjelaskan tense.

| # | Tense | Objek dan mantra | Fisika |
| :-: | :--- | :--- | :--- |
| 1 | Simple Present | Jam kota berdentang setiap jam (kebiasaan) | Rasio roda gigi |
| 2 | Present Continuous | Air mancur beku kembali jatuh | Gerak parabola tetesan |
| 3 | Present Perfect | Roti sudah matang, hasilnya ada sekarang | - |
| 4 | Present Perfect Continuous | Kereta sudah menunggu sejak pukul 8, uapnya menumpuk | Percepatan kereta |
| 5 | Simple Past | Lapak pasar runtuh kemarin, kejadian diputar ulang | Jatuh bebas |
| 6 | Past Continuous | Lentera sedang berayun ketika meteor lewat | Bandul `T = 2π√(L/g)` |
| 7 | Past Perfect | Murid sudah pulang sebelum rak roboh, urutkan dua kejadian | Tumbang berantai |
| 8 | Past Perfect Continuous | Lampu mercusuar sudah lama menyala sebelum badai | Pendinginan |
| 9 | Simple Future | Jembatan cahaya akan terbuka | - |
| 10 | Future Continuous | Trem akan sedang melintas pukul 9, tepatkan waktu naik | Kecepatan tetap |
| 11 | Future Perfect | Baterai akan sudah penuh saat fajar | Laju pengisian |
| 12 | Future Perfect Continuous | Menara surya akan sudah berputar selama 10 jam | Kecepatan sudut |
| 13 | Past Future | Janji lama yang belum ditepati | - |
| 14 | Past Future Continuous | Pulau yang seharusnya sedang melayang | Gravitasi rendah |
| 15 | Past Future Perfect | Jembatan dari kejadian yang tidak pernah terjadi | - |
| 16 | Past Future Perfect Continuous | Paduan suara yang seharusnya sudah lama bernyanyi | Gelombang |

## 5. Boss

Lyra (Present), Malakor (Past), penyihir Future, dan Paradox Sovereign (Lost). Duel **Move & Change** dipertahankan. Tambahannya:

- Boss terlihat di arena dan melancarkan serangan yang temponya mengikuti jawaban, bukan jam.
- Jawaban benar memantulkan serangan. Combo menaikkan kekuatan pantulan.
- Jawaban salah meretakkan perisai kristal. Bila perisai habis, Professor Oliver menolong dan duel lanjut ke langkah berikutnya.

## 6. Dunia yang luas tetapi tidak kosong

- Tiap dunia dibagi distrik, dan tiap layar harus punya minimal satu hal untuk dilihat atau dilakukan.
- Warga mengucapkan kegiatannya dalam bahasa Inggris sesuai keadaan waktunya, jadi dunia menjadi contoh tense.
- Peta Present buatan Julfikar dipakai sebagai pusat kota, lalu diperluas ke luar. Aset aslinya disimpan.
- Dunia terbuka berurutan di Campaign. Di dalam satu dunia, urutan misi bebas.
- Expo Showcase tetap 5 sampai 7 menit: satu area kecil, satu misi, satu duel. `F5` tetap untuk reset.

## 7. Rapor dari permainan

Tiap mantra mencatat tense, pola, percobaan ke berapa, dan pemakaian Bantuan. Rapor membandingkan percobaan awal dan akhir untuk 16 tense, dan bisa diekspor ke CSV anonim. Ini menunjukkan perkembangan di dalam permainan, **bukan** pengganti pre/post-test yang setara untuk penelitian.

## 8. Urutan pengerjaan

Game harus tetap bisa dimainkan di akhir setiap tahap.

1. Branch, pembaruan dokumen, font, dan alat konversi 32 px
2. Sistem mantra di `TenseQuest.Core` beserta tesnya
3. UI baru: menu, Peta Waktu, HUD, papan mantra, Codex
4. Present World lengkap dan Lyra
5. Past World dan Malakor
6. Future World dan boss
7. Lost Timeline dan boss
8. Isi sampingan, kosmetik, rapor, Expo, Ending
9. Build `.exe`, uji main sampai tamat, perbaikan

Pemeriksaan mandiri di tiap tahap: tes EditMode, screenshot tiap layar di 1920x1080 dan 1366x768, serta pemeriksa otomatis yang menolak sprite di luar 32 px dan teks yang memakai font bawaan.

## 9. Risiko

| Risiko | Penanganan |
| :--- | :--- |
| Julfikar masih mengubah Present World di `main` | Perubahan `main` ditarik di awal tiap tahap. Sebaiknya ia diberi tahu |
| Konversi otomatis ke 32 px kurang rapi pada wajah kecil | Karakter dirapikan per sprite setelah konversi |
| Generator gambar di Canva atau Figma belum dicoba, dan memakai kuota akun | Diuji di tahap 1. Bila tidak cocok, aset dibuat lewat kode |
| Peta 256 x 192 terasa sepi | Diukur dengan aturan satu hal per layar |
| Tense Lost Timeline sulit untuk SMP | Diberi konteks cerita dan bantuan lebih banyak |
| Soal baru belum diperiksa pendidik | Ditandai jelas di `review-konten.md`. Tetap perlu guru |
| Tanpa jeda penilaian, arah yang keliru baru ketahuan di akhir | Tiap tahap di-commit terpisah, jadi bisa dinilai kapan saja |
