# Suara Tense Quest

Semua suara di `UnityProject/Assets/Resources/Audio/` dibuat dari skrip di folder ini, jadi bisa dibuat ulang kapan saja.

| Skrip | Hasil |
| :--- | :--- |
| `efek.py` | 144 efek (`Sfx/`) dan 10 suara alam (`Ambien/`), diracik dari rekaman CC0 dan gelombang buatan |
| `musik.py` | 17 lagu (`Musik/`) karangan tim, dimainkan dengan contoh instrumen orkestra VSCO 2 CE |
| `periksa_musik.py` | Memeriksa partitur: hitungan bar dan nada yang bertabrakan dengan akor |
| `bicara.py` | 365 ucapan tokoh (`Bicara/`) dari `naskah.tsv`, dibuat di komputer sendiri dengan Kokoro-82M |

## Membuat ulang

1. Pasang Python dengan `numpy scipy soundfile kokoro-onnx`.
2. Unduh bahan pada tabel di bawah ke satu folder, lalu arahkan variabel `TQ_BAHAN` ke folder itu.
3. Jalankan, misalnya: `python efek.py ../UnityProject/Assets/Resources/Audio`.
   Tambahkan `tempur` di akhir `efek.py` untuk membuat suara pertarungan saja.

Kalau kalimat di game berubah: di Unity pilih **TenseQuest > Suara > Tulis naskah**, lalu jalankan
`python bicara.py ../UnityProject/Assets/Resources/Audio/Bicara`. Hanya kalimat baru yang direkam, dan skrip menyebut rekaman yang tidak dipakai lagi.
Tes `SemuaUcapan_PunyaRekaman` gagal bila ada kalimat yang belum direkam.

## Bahan dan lisensinya

| Bahan | Pembuat | Lisensi |
| :--- | :--- | :--- |
| Paket efek benda, kayu dan logam, makhluk, pecahan, air, RPG, fiksi ilmiah | rubberduck (OpenGameArt) | CC0 1.0 |
| Different steps on wood, stone, leaves, gravel and mud | TinyWorlds (OpenGameArt) | CC0 1.0 |
| Fantozzi's Footsteps, Ghost moans | qubodup (OpenGameArt) | CC0 1.0 |
| Magic Spell SFX | JaggedStone (OpenGameArt) | CC0 1.0 |
| Teleport Spell | Ogrebane (OpenGameArt) | CC0 1.0 |
| Swishes Sound Pack | artisticdude (OpenGameArt) | CC0 1.0 |
| Park ambiences, wind1, Space Winds | Thimras, Luke.RUSTLTD, aquinn (OpenGameArt) | CC0 1.0 |
| Fireplace loop, Crickets | PagDev, 2DPIXX (OpenGameArt) | CC0 1.0 |
| VSCO 2 Community Edition (contoh instrumen) | Versilian Studios | CC0 1.0 |
| Kokoro-82M (model suara) | hexgrad | Apache 2.0 |

Bahan mentah tidak disimpan di repo karena besar.
