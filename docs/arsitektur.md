# Arsitektur: Model-View-Presenter (MVP)

Keputusan dan tabel peran ada di [keputusan.md §4](keputusan.md).
Berkas ini berisi cara menerapkannya. **Status: usulan, ikut direview bersama rencana issue.**

## Alurnya

```text
Pemain -> View -> Presenter -> Model
          View <- Presenter <- Model
```

Contoh: pemain mengklik pilihan. View memberi tahu Presenter. Presenter memeriksa jawaban,
mengubah nyawa di Model, lalu menyuruh View menampilkan penjelasan.

## Aturan

1. **Model** hanya menyimpan data. Tidak ada aturan game dan tidak mengenal View atau Presenter.
2. **View** hanya menampilkan dan meneruskan input. Tidak memutuskan benar/salah dan tidak mengubah Model.
3. **Presenter** berisi aturan game. Berupa kelas C# biasa (bukan `MonoBehaviour`).
4. Presenter berbicara dengan View lewat **interface** (daftar kemampuan View), sehingga bisa dites dengan View tiruan.
5. Satu objek penyambung (`Bootstrap`) membuat Model dan Presenter lalu menghubungkannya ke View.
6. Gerak karakter hanya urusan tampilan, jadi tetap di View.

## Folder

| Folder di `UnityProject/Assets/` | Isi |
|---|---|
| `Scripts/Model/` | Data misi, soal, keadaan percobaan |
| `Scripts/Presenter/` | Presenter dan interface View |
| `Scripts/Data/` | Pembaca CSV dan pengecekan konten (mengisi Model) |
| `Scripts/View/` | Komponen layar, panel, `Bootstrap` |
| `Tests/EditMode/` | Tes otomatis |

`Scripts/Data/` bukan lapisan keempat MVP. Isinya hanya pemasok data untuk Model.

## Batas antar bagian

Pakai dua Assembly Definition: `TenseQuest.Core` (Model, Presenter, Data) dan `TenseQuest.View`.
`Core` tidak mengacu ke `View`, sehingga pelanggaran arah langsung muncul sebagai error.
