# Art Bible Tense Quest

Pegangan visual agar semua aset (karakter, tile, UI, efek) tampil seragam. Detail teknis aset prototype ada di [aset-prototype.md](aset-prototype.md) dan [spesifikasi-aset.md](spesifikasi-aset.md).

## 1. Aturan dasar

| Hal | Nilai |
| :--- | :--- |
| Sudut pandang | Top-down, bukan tampak samping |
| Ukuran tile / sprite karakter | 16 x 16 px (PPU 16, 1 tile = 1 unit) |
| Resolusi acuan kamera | 320 x 180 (Pixel Perfect Camera) |
| Outline | 1 px, warna gelap dari palet dunia yang sama (bukan hitam murni); tanpa anti-aliasing |
| Bayangan | 1 nada lebih gelap dari warna dasar, jatuh ke bawah-kanan |
| Cahaya | Sumber dari kiri-atas; sorotan 1 nada lebih terang |
| Urutan render | Lantai, dekorasi, objek dan karakter (Y-sorting), efek, UI |

## 2. Palet per dunia

Setiap dunia memakai maksimal 16 warna. Karakter pemain dan NPC memakai palet netral agar terbaca di semua dunia.

| Dunia | Suasana | Warna utama | Aksen |
| :--- | :--- | :--- | :--- |
| Present World | Hangat, siang, bengkel jam | Krem `#E8D8B0`, cokelat kayu `#8B5A2B`, hijau lumut `#5E8C4A` | Emas jam `#E0B040` |
| Past World | Sepia, sore, tua | Cokelat tua `#6B4A33`, abu batu `#8A8478`, oranye redup `#C77B3A` | Merah bata `#A8422F` |
| Future World (terkunci) | Dingin, malam, neon | Biru gelap `#1E2A4A`, ungu `#5A3E8C` | Cyan `#40E0D0` |
| Lost Timeline (terkunci) | Glitch, tak stabil | Abu `#4A4A55`, hitam kebiruan `#14141C` | Magenta `#E040A0` |
| UI | Netral gelap, mudah dibaca | Panel `#1B1F2B`, teks `#F4F1E8` | Emas `#E0B040` |

## 3. Versi rusak vs pulih

- **Rusak (anomali):** saturasi diturunkan sekitar 40%, ditambah retakan waktu (`Retakan_Waktu`) dan pergeseran warna ke arah ungu-abu; objek sedikit miring atau terpotong.
- **Pulih:** warna penuh palet dunia, tanpa retakan, ada kilau emas singkat saat transisi (Before → After).
- Satu objek, dua varian sprite atau satu sprite dengan tint + overlay retakan; keduanya harus memakai palet dunia yang sama.

## 4. Struktur folder

```
Assets/Art/
  Present/   tile dan objek Present World
  Past/      tile dan objek Past World
  Karakter/  pemain, NPC, Time Wizard
  UI/        ikon, panel, tombol
  Font/      font piksel dan TMP Font Asset
  Atlas/     Atlas_Present, Atlas_Past, Atlas_UI
Assets/Resources/Art/   aset prototype buatan generator (dimuat lewat Resources)
```

## 5. Preset impor otomatis

`Assets/Editor/PresetImporSpritePiksel.cs` menerapkan ke setiap PNG di `Assets/Art/` dan `Assets/Resources/Art/`: Sprite, PPU 16, filter Point, tanpa kompresi, tanpa mipmap, tanpa penskalaan NPOT. Tidak perlu mengatur manual; cukup taruh PNG di folder yang benar.

## 6. Sprite Atlas

Tiga atlas di `Assets/Art/Atlas/`: `Atlas_Present`, `Atlas_Past`, `Atlas_UI`. Tiap atlas mengemas folder dunianya (Present, Past, UI), tanpa mipmap, kompresi mati, filter Point. Aset baru yang ditaruh di folder tersebut otomatis ikut masuk atlas.

## 7. Font

Font piksel harus berlisensi bebas (mis. SIL OFL), diubah menjadi TMP Font Asset di `Assets/Art/Font/`, dan dicatat di daftar Credits (nama, penulis, lisensi, sumber). Font yang dipakai: **Silkscreen** (SIL OFL 1.1), TMP Font Asset `Assets/Art/Font/Silkscreen SDF.asset`; tercatat di [credits.md](credits.md).

## 8. Paket Visual 2D URP HD-2D Illustrated (Present World — Clockwork Town)

Untuk peningkatan visual dan eksplorasi *Clockwork Town* (`Assets/Scenes/DuniaPresent.unity`), proyek menyediakan peta luas **`112 × 84` ubin** bergaya **2D URP HD-2D Illustrated** (elevated 3/4 top-down RPG) dengan kamera dinamis **Cinemachine 3 (`com.unity.cinemachine`)** yang tetap mempertahankan arsitektur `2D Top-Down Orthographic` (`Rigidbody2D` + `Collider2D`) tanpa bentrok dengan preset piksel:

- **Lokasi folder terpisah dari preset piksel:**
  - `Assets/Sprites/ClockworkTownHD/` — Sprite ilustrasi resolusi tinggi (`FilterMode.Bilinear`, `Uncompressed`, outline tinta gelap `#15151E`, pivot kaki bawah untuk Y-sorting): karakter arah penuh (`HD_Traveler`, `HD_Traveler_Back`, `HD_Traveler_Side`), NPC bernama & warga kota (`HD_MasterHendra`, `HD_BakerRina`, `HD_ArchivistBram`, `HD_GardenerMaya`, `HD_ConductorBima`, `HD_Clara`), bangunan & tengara 6 distrik (`HD_GrandAcademy`, `HD_Workshop`, `HD_Bakery`, `HD_ArchiveLibrary`, `HD_GardenGreenhouse`, `HD_VillageCottage`, `HD_MarketStall`, `HD_Windmill`, `HD_SteamTrain`, `HD_Fountain`, `HD_StoneBridge`), altar (`HD_AltarBase`, `HD_TimeCrystal`), serta dekorasi (`HD_Streetlamp`, `HD_Tree`, `HD_Planter`, `HD_Bench`, `HD_WoodenFence`, `HD_Signpost`).
  - `Assets/Tiles/ClockworkTownHD/` — Sub-ubin `2x2` seamless (`Tile_HD_Cobble_0..1`, `Tile_HD_Grass_0..1`, `Tile_HD_Water_0..1`, `Tile_HD_BorderWall`) + `ClockworkTownHDPalette.prefab` di atas 3 lapisan Tilemap (`Lantai`, `Air` berkolisi dengan 4 celah jembatan batu, dan `Dinding` berkolisi).
- **Kamera Dinamis Cinemachine & HUD Eksplorasi:**
  - `Main Camera` memakai `CinemachineBrain` (`SmartUpdate`) yang dikendalikan oleh `CM_PlayerFollowCamera` (`CinemachineCamera`, `OrthographicSize = 6.85`, `CinemachinePositionComposer` dengan `TargetOffset.y = 1.85` agar karakter tampil natural sedikit di bawah tengah layar menghadap dunia luas di depannya, serta `CinemachineConfiner2D` pada `WorldCameraBounds` `112 × 84`).
  - `WorldMinimapHudView.cs` menampilkan minimap bundar di kanan atas (membaca Tilemap otomatis, kristal pusat, status 4 zona anomali, posisi pemain, dan nama distrik aktif) beserta panel petunjuk objektif di kiri bawah.
- **Pencahayaan 2D URP & Post-Processing:**
  - `Global Light 2D` senja hangat-sejuk (`intensity = 0.74`) dipadukan dengan lentera jalan `Light2D` Point (`#FFB347`), lentera saku pemain, `AltarLight2D` cyan (`#3CF0FF`), dan 4 `LampuZona` yang berubah dari ungu anomali ke cahaya keemasan saat zona pulih.
  - `Assets/Settings/ClockworkTownVolumeProfile.asset` (`Bloom`, `Tonemapping: Neutral`, `ColorAdjustments`, `Vignette`) dengan `renderPostProcessing = true` pada `Main Camera`.
- **Komponen View & Builder pendukung (`TenseQuest.View` / `TenseQuest.EditorTools`):**
  - `YSortOrderView.cs` — Mengurutkan `sortingOrder` otomatis berdasarkan posisi `Y` kaki objek/karakter.
  - `WorldIdleMotionView.cs` — Animasi napas halus NPC dan efek melayang pada *Present Time Crystal*.
  - `PembuatDuniaPresentLuasHD.cs` — Menu Editor `TenseQuest/Bangun Dunia Present Luas (112x84 HD-2D + Cinemachine)` untuk membangun ulang tata letak distrik secara idempoten.

## 9. Standar 32 px (branch `full-version`)

- **Semua gambar 32 px per tile**, PPU 32, filter Point, tanpa kompresi, di `Assets/Resources/Art32/`. Gambar tidak boleh diskalakan dengan pecahan.
- Sumber gambar: lembar dari generator gambar lalu dikecilkan, dibatasi warnanya, dan dibersihkan oleh skrip di `alat/aset32/`; ubin, ikon, panel, partikel, tiang, dan kostum dibuat langsung oleh skrip.
- UI: 1 piksel seni = 3 satuan kanvas (1920 x 1080). Pembesaran selalu bilangan bulat lewat `SkalaPiksel`.
- Font:

| Font | Pakai | Berkas |
| :--- | :--- | :--- |
| **Tense Quest Baca** (buatan sendiri) | Semua teks baca | `alat/aset32/font_baca.py` |
| **Tense Quest Jam** (buatan sendiri, bertema roda jam) | Judul dan angka besar | `alat/aset32/ubin_ui_font.py` |
| Pixelify Sans (OFL) | Cadangan untuk huruf beraksen | `Assets/Art/Font/` |
