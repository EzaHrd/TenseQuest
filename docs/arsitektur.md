# Arsitektur: Model-View-Presenter (MVP)

Keputusan desain mengacu pada [GDD_Tense_Quest_Expo_Edition.md](GDD_Tense_Quest_Expo_Edition.md) dan [keputusan.md](keputusan.md). Proyek memakai pola **Model-View-Presenter (MVP)** agar logika kuis, progres waktu, dan duel *Wizard Move & Change* terpisah bersih dari komponen tampilan Unity.

## Alur Komunikasi

```text
Pemain -> View (Unity MonoBehaviour / UI) -> Presenter (Aturan C# Murni) -> Model (Data & State)
          View <- (via Interface I*View)  <- Presenter                   <- Model
```

Contoh pada **Duel Wizard Move & Change**:
1. Pemain mengklik kepingan *Word Runes* `[ Am ]` `[ I ]` `[ speaking ]` `[ English ]` `[ ? ]` lalu menekan tombol **CAST** di `WizardDuelView`.
2. `WizardDuelView` meneruskan daftar token yang dipilih ke `WizardDuelPresenter`.
3. `WizardDuelPresenter` memvalidasi urutan token terhadap langkah aktif di `WizardDuelModel`:
   - Jika **benar**: `SpellCombo` bertambah, langkah maju ke perintah Wizard berikutnya, dan `View` diminta memutar efek serang.
   - Jika **salah ke-1**: sisa kesempatan berkurang menjadi 1, `View` menampilkan petunjuk percobaan ulang.
   - Jika **salah ke-2**: `Presenter` memicu penyelamatan **Professor Oliver**, mengunci jawaban benar ke papan agar rantai tidak putus, menampilkan penjelasan singkat bahasa Indonesia, lalu lanjut ke langkah berikutnya.

## Aturan Lapisan MVP

1. **Model (`Scripts/Model/`):** Hanya menyimpan struktur data dan status permainan (*world stability*, kartu *Codex* yang terbuka, soal aktif, combo, skor Pre/Post-Test). Tidak boleh bergantung pada `UnityEngine` UI atau memanggil `View`.
2. **Data (`Scripts/Data/`):** Membaca dan memvalidasi berkas CSV dari `StreamingAssets/` (`dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, `kalibrasi_tes.csv`) menjadi objek `Model`, serta menyimpan/memuat progres JSON dan ekspor laporan CSV lokal.
3. **Presenter (`Scripts/Presenter/`):** Kelas C# murni (bukan `MonoBehaviour`) yang memegang seluruh aturan permainan:
   - `MissionPresenter` & `IMissionView` — syarat 2 petunjuk anomali, kartu *Chronos Tuner*, validasi 3 soal (*Multiple Choice* & *Word-Crystal Slots*), penambahan *Timeline Stability* `+25%`, dan pembukaan *Chronos Codex*.
   - `WizardDuelPresenter` & `IWizardDuelView` — rantai perintah *MOVE / CHANGE*, validasi kepingan *Word Runes*, *Spell Combo*, dan penyelamatan otomatis Professor Oliver.
   - `CalibrationPresenter` & `ICalibrationView` — alur 8 soal Pre-Test, 8 soal Post-Test, dan perhitungan *Mastery Report Card*.
4. **View (`Scripts/View/`):** Komponen `MonoBehaviour` di scene dan prefab UI (`TopDownPlayerView`, `AnomalyZoneView`, `ChronosTunerView`, `WizardDuelView`, `TimeMapView`, `SceneBootstrap`).
   - Gerak karakter **2D Top-Down** (`Rigidbody2D` + `Collider2D`) dan deteksi jarak tombol `E` adalah urusan fisik/visual dunia, sehingga berada di `View` dan memberi tahu `Presenter` saat pemain berinteraksi.

## Struktur Folder & Assembly Definition

| Folder di `UnityProject/Assets/` | Assembly | Isi |
| :--- | :--- | :--- |
| `Scripts/Model/` | `TenseQuest.Core` | Model dunia, misi anomali, soal, langkah *Move & Change*, progres & skor |
| `Scripts/Data/` | `TenseQuest.Core` | Pembaca CSV UTF-8, validator konten otomatis, penyimpan progres lokal |
| `Scripts/Presenter/` | `TenseQuest.Core` | Presenter misi, duel Wizard, kalibrasi Pre/Post, dan interface `I*View` |
| `Scripts/View/` | `TenseQuest.View` | Gerak karakter *top-down*, zona anomali *Before/After*, UI *TextMeshPro*, `Bootstrap` |
| `Tests/EditMode/` | `TenseQuest.Tests.EditMode` | Unit test otomatis NUnit untuk validator CSV, aturan misi, dan duel *Move & Change* |

- `TenseQuest.Core` **tidak memiliki referensi** ke `TenseQuest.View` maupun `UnityEngine.UI`, sehingga pelanggaran arah ketergantungan langsung tertangkap oleh compiler.
- `TenseQuest.View` mengacu ke `TenseQuest.Core`, `Unity.InputSystem`, dan `Unity.TextMeshPro` (`com.unity.ugui`).

## Tambahan di branch `full-version`

### Core
| Kelas | Tugas |
| :--- | :--- |
| `MantraData`, `PenilaiMantra` | Data satu mantra dan penilaiannya: tepat, tense lain (benar tetapi berakibat lain), atau pudar |
| `MisiMantraPresenter` & `IMisiMantraView` | Alur misi: NPC, 2 petunjuk, 3 kristal kata, kartu Tuner, 3 mantra, zona pulih |
| `TantanganPresenter` | Papan tantangan sampingan memakai `soal.csv` |
| `FisikaWaktu` | Rumus gerak murni: bandul, roda gigi, parabola, tumbang, GLBB, gelombang, pengisian |
| `PetaDunia`, `PembangkitPeta`, `KatalogDekor` | Peta 256 x 192 tile per dunia. Hasilnya selalu sama untuk dunia yang sama, dan semua titik penting dijamin bisa dijangkau |
| `RaporTense` | Catatan percobaan per tense dan ekspor CSV anonim |
| `Kosmetik` | Daftar kostum dan jejak mantra beserta syaratnya |

### View
- **Satu scene `Dunia.unity`** berisi kamera dan `DuniaView`. Dunia yang dimuat ditentukan `SesiGame.Alur.Model.DuniaAktif`.
- `PetaView` menggambar peta ke 4 Tilemap; `AnomaliView` menyusun objek tiap misi dari potongan `BagianAnomali`.
- `PanelDunia` menyimpan tumpukan panel. Hanya panel teratas yang menerima tombol, dan pemain terkunci selama ada panel.
- `SkalaPiksel` menjaga UI pada kelipatan bulat: 1 piksel seni = 3 satuan kanvas.
- `DuniaView.Otomatis.cs` (hanya di Editor) memainkan satu dunia dari awal sampai kristal didapat, untuk uji menyeluruh.

Scene lama (`DuniaPresent`, `DuniaPast`, `Misi`) dan View-nya masih disimpan sebagai rujukan, tetapi tidak ikut di build.
