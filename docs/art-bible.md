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
  - `PembuatDuniaPresentLuasHD.cs` — Menu Editor `TenseQuest/Bangun Dunia Present Luas (112x84 HD-2D + Cinemachine)` untuk membangun ulang tata letak distrik 2D secara idempoten.

## 9. Paket Visual 2.5D URP "HD-2D Diorama" (3D Environment + 2D Upright Shadow-Casting Characters)

Untuk peningkatan visual *Present World (Clockwork Town)* (`Assets/Scenes/DuniaPresent.unity`) ke gaya **2.5D HD-2D Diorama** (*Octopath Traveler* / *Dragon Quest HD-2D*), proyek menambahkan renderer 3D URP berdampingan dengan `Renderer2D.asset` (indeks `0` tetap untuk adegan 2D seperti `Misi.unity` dan `DuniaPast.unity`, sementara `Assets/Settings/UniversalRenderer3D.asset` pada indeks `1` digunakan oleh kamera perspektif `DuniaPresent.unity`):

- **Palet Tunggal (`Assets/Scripts/View/ClockworkDioramaPalette.cs`):**
  - Batu jalan `#D6CCC4`, batu pahat `#E5DDD0`, plester krem `#F5EAD6`, kayu ek `#7A4F30`, atap sirap biru `#6D89B5`, rumput `#76B85B`, air kanal turquoise, matahari sore hangat `#FFE3B8`, ambient langit sejuk `#6F95CE`, serta aksen emisi HDR untuk jendela (`#FFB84D` HDR), lentera (`#FFC45E` HDR), dan *Present Time Crystal* (`#38F0FF` HDR).
- **Tekstur, Material, & Mesh 3D (`Assets/Materials/ClockworkDiorama3D/`, `Assets/Models/ClockworkDiorama3D/`):**
  - 17 tekstur seamless + normal/emission map untuk jalan batu timbul, kanal air cekung berdinding batu dengan 4 jembatan lengkung batu 3D, tangga batu 10 tingkat menuju Teras *Grand Chronos Academy* (`+2.20m`), tebing air terjun berbuih & kincir angin berputar (`+2.50m`), rumah beratap sirap biru & jendela HDR, lapak pasar bergaris 3D, kubah kaca konservatori 3D, dan air mancur kristal pusat.
- **Shader Karakter 2.5D Berbayangan 3D (`Assets/Shaders/HD2DSpriteLit.shader`):**
  - Shader URP alpha-cutout lit `TenseQuest/HD2DSpriteLit` (`ForwardLit`, `ShadowCaster`, `DepthOnly`) yang membaca `unity_SpriteProps.xy` (`flipX`) dan `unity_SpriteColor`, sehingga seluruh sprite karakter, NPC, petunjuk, dan pepohonan menerima cahaya matahari/lentera 3D serta melempar bayangan 3D dua sisi ke permukaan jalan dan tangga.
- **Kamera Perspektif Cinemachine 3, Bokeh DoF, & Navigasi 3D:**
  - `TopDownPlayerView.cs` (`modeDunia3D = true`) memakai `CharacterController` (`stepOffset = 0.36m`) untuk mendaki tangga dan jembatan 3D secara mulus sambil mengganti sprite arah (`HD_Traveler_Back`, `HD_Traveler`, `HD_Traveler_Side`).
  - `Main Camera` perspektif (`FOV = 40.5°`, pitch `16.2°`) dikendalikan `CM_PlayerFollowCamera` (`CinemachineFollow`, `FollowOffset = (0, 8.9, -20.2)`) dengan `CameraFollowProxy3D`, `Assets/Settings/ClockworkDiorama3DVolumeProfile.asset` (`ACES Tonemapping`, `Bloom`, `Bokeh DepthOfField` fokus otomatis ke pemain via `DioramaBillboard3DView.cs`, `ColorAdjustments`, `Vignette`), serta `WorldMinimapHudView.cs` yang memindai geometri 3D via raycast ke minimap bundar kanan atas.
  - Builder idempoten: `Assets/Editor/PembuatDuniaPresent25DDiorama.cs` (`TenseQuest/Bangun Dunia Present 2.5D HD-2D Diorama (3D World + 2D Characters)`).

