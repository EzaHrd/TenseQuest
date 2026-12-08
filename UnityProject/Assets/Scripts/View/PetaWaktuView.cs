using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Layar Peta Waktu: empat simpul dunia (dua dimainkan, dua terkunci dengan rantai + siluet) dan empat slot
    // kristal Chronos Core. Seluruh UI dibangun lewat kode sehingga scene hanya berisi satu objek ini.
    public class PetaWaktuView : MonoBehaviour, IPetaWaktuView
    {
        private static readonly Color WarnaLatar = new Color(0.05f, 0.06f, 0.12f);
        private static readonly Color WarnaTerkunci = new Color(0.1f, 0.1f, 0.15f);
        private static readonly Color WarnaRantai = new Color(0.55f, 0.57f, 0.62f);
        private static readonly Color WarnaKristal = new Color(0.4f, 0.85f, 1f);
        private static readonly Color WarnaSlotKosong = new Color(0.18f, 0.2f, 0.3f);

        private PetaWaktuPresenter presenter;
        private RectTransform akar;
        private RectTransform wadahDunia;
        private RectTransform wadahSlot;
        private TMP_Text teksKristal;
        private TMP_Text teksPesan;
        private Coroutine pesanBerjalan;

        private void Start()
        {
            if (!SesiGame.Pastikan(TujuanScene.PetaWaktu))
            {
                return;
            }

            SesiGame.Alur.Model.SceneSaatIni = TujuanScene.PetaWaktu;
            if (SesiGame.Alur.Model.Mode == ModePermainan.Belum)
            {
                SesiGame.Alur.Model.Mode = ModePermainan.Kampanye; // membuka scene ini langsung dari Editor
            }

            if (FindAnyObjectByType<ResetCepatView>() == null)
            {
                gameObject.AddComponent<ResetCepatView>();
            }

            SiapkanEventSystem();
            Bangun();
            presenter = new PetaWaktuPresenter(this, SesiGame.Alur, SesiGame.Konten.Dunia, () => SesiGame.Kampanye.Kristal);
            presenter.Mulai();
        }

        public void TampilkanPeta(IReadOnlyList<DuniaPetaInfo> dunia, int kristalTerisi, int jumlahSlot)
        {
            SoalView.Kosongkan(wadahDunia);
            SoalView.Kosongkan(wadahSlot);

            for (int i = 0; i < dunia.Count; i++)
            {
                BuatSimpul(dunia[i], i);
            }

            for (int i = 0; i < jumlahSlot; i++)
            {
                BuatSlot(i < kristalTerisi);
            }

            teksKristal.text = $"Chronos Core: {kristalTerisi} / {jumlahSlot} kristal";
        }

        public void TampilkanPesan(string pesan)
        {
            if (pesanBerjalan != null)
            {
                StopCoroutine(pesanBerjalan);
            }

            pesanBerjalan = StartCoroutine(JalankanPesan(pesan));
        }

        private IEnumerator JalankanPesan(string pesan)
        {
            teksPesan.text = pesan;
            yield return new WaitForSecondsRealtime(4f);
            teksPesan.text = string.Empty;
            pesanBerjalan = null;
        }

        private static void SiapkanEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.transform.SetAsLastSibling();
        }

        private void Bangun()
        {
            var canvasGo = new GameObject("CanvasPeta", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var skala = canvasGo.GetComponent<CanvasScaler>();
            skala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            skala.referenceResolution = new Vector2(1920, 1080);
            skala.matchWidthOrHeight = 0.5f;
            akar = (RectTransform)canvasGo.transform;

            var latar = BuatGambar(akar, "Latar", WarnaLatar);
            Rentang(latar.rectTransform);

            var judul = BuatTeks(akar, "Judul", "PETA WAKTU", 56, FontStyles.Bold, new Vector2(0, 440), new Vector2(1200, 90));
            judul.color = new Color(0.95f, 0.85f, 0.5f);
            BuatTeks(akar, "Subjudul", "Pilih dunia yang ingin dipulihkan", 28, FontStyles.Normal, new Vector2(0, 375), new Vector2(1200, 50)).color = new Color(0.7f, 0.75f, 0.9f);

            var garis = BuatGambar(akar, "GarisWaktu", new Color(0.3f, 0.35f, 0.55f));
            garis.rectTransform.anchoredPosition = new Vector2(0, 80);
            garis.rectTransform.sizeDelta = new Vector2(1500, 8);

            wadahDunia = new GameObject("Dunia", typeof(RectTransform)).GetComponent<RectTransform>();
            wadahDunia.SetParent(akar, false);
            wadahDunia.anchoredPosition = new Vector2(0, 80);

            wadahSlot = new GameObject("SlotKristal", typeof(RectTransform), typeof(HorizontalLayoutGroup)).GetComponent<RectTransform>();
            wadahSlot.SetParent(akar, false);
            wadahSlot.anchoredPosition = new Vector2(0, -330);
            wadahSlot.sizeDelta = new Vector2(600, 90);
            var grup = wadahSlot.GetComponent<HorizontalLayoutGroup>();
            grup.spacing = 40;
            grup.childAlignment = TextAnchor.MiddleCenter;
            grup.childControlWidth = grup.childControlHeight = false;
            grup.childForceExpandWidth = grup.childForceExpandHeight = false;

            teksKristal = BuatTeks(akar, "TeksKristal", string.Empty, 30, FontStyles.Bold, new Vector2(0, -255), new Vector2(900, 50));
            teksKristal.color = WarnaKristal;
            teksPesan = BuatTeks(akar, "Pesan", string.Empty, 30, FontStyles.Italic, new Vector2(0, -430), new Vector2(1500, 80));
            teksPesan.color = new Color(1f, 0.8f, 0.5f);
        }

        private void BuatSimpul(DuniaPetaInfo info, int indeks)
        {
            bool terkunci = info.Status == StatusDunia.Terkunci;
            bool menunggu = info.Status == StatusDunia.MenungguDunia;
            float x = -675f + indeks * 450f;

            Color warna = terkunci ? WarnaTerkunci
                : menunggu ? new Color(0.35f, 0.3f, 0.28f)
                : info.IdDunia == "PRESENT" ? new Color(0.95f, 0.78f, 0.35f)
                : new Color(0.85f, 0.5f, 0.33f);

            var node = BuatGambar(wadahDunia, "Dunia_" + info.IdDunia, warna);
            node.rectTransform.anchoredPosition = new Vector2(x, 0);
            node.rectTransform.sizeDelta = new Vector2(300, 360);
            var tombol = node.gameObject.AddComponent<Button>();
            tombol.targetGraphic = node;
            string id = info.IdDunia;
            tombol.onClick.AddListener(() =>
            {
                if (terkunci)
                {
                    Suara.Sfx(TenseQuest.Model.JenisSfx.Gembok);
                }

                presenter.PilihDunia(id);
            });

            var pemicu = node.gameObject.AddComponent<EventTrigger>();
            TambahPemicu(pemicu, EventTriggerType.PointerEnter, () => ArahkanKe(id));
            TambahPemicu(pemicu, EventTriggerType.PointerExit, () => { if (pesanBerjalan == null) teksPesan.text = string.Empty; });

            if (terkunci)
            {
                // Siluet: tanda tanya besar di balik rantai.
                BuatTeks(node.rectTransform, "Siluet", "?", 150, FontStyles.Bold, new Vector2(0, 20), new Vector2(280, 200)).color = new Color(0.25f, 0.27f, 0.38f);
                BuatRantai(node.rectTransform, 38f);
                BuatRantai(node.rectTransform, -38f);
                var gembok = BuatGambar(node.rectTransform, "Gembok", WarnaRantai);
                gembok.rectTransform.sizeDelta = new Vector2(70, 56);
                gembok.rectTransform.anchoredPosition = Vector2.zero;
            }

            BuatTeks(node.rectTransform, "Nama", info.NamaDunia, 34, FontStyles.Bold, new Vector2(0, 135), new Vector2(280, 60))
                .color = terkunci ? new Color(0.5f, 0.52f, 0.62f) : menunggu ? new Color(0.93f, 0.93f, 0.96f) : new Color(0.12f, 0.1f, 0.12f);

            string status = terkunci ? "TERKUNCI" : menunggu ? "BELUM TERBUKA" : info.Status == StatusDunia.Selesai ? "SELESAI" : "TERBUKA";
            BuatTeks(node.rectTransform, "Status", status, 28, FontStyles.Bold, new Vector2(0, -145), new Vector2(280, 50))
                .color = terkunci ? new Color(0.85f, 0.55f, 0.55f) : menunggu ? new Color(0.93f, 0.93f, 0.96f) : new Color(0.12f, 0.1f, 0.12f);

            if (info.PunyaKristal && !terkunci)
            {
                var kristal = BuatGambar(node.rectTransform, "Kristal", WarnaKristal);
                kristal.rectTransform.sizeDelta = new Vector2(54, 54);
                kristal.rectTransform.anchoredPosition = new Vector2(0, -60);
                kristal.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            }
        }

        private void ArahkanKe(string idDunia)
        {
            if (pesanBerjalan == null)
            {
                teksPesan.text = presenter.Tooltip(idDunia);
            }
        }

        private static void BuatRantai(RectTransform induk, float sudut)
        {
            var rantai = BuatGambar(induk, "Rantai", WarnaRantai);
            rantai.rectTransform.sizeDelta = new Vector2(380, 14);
            rantai.rectTransform.localRotation = Quaternion.Euler(0, 0, sudut);
        }

        private void BuatSlot(bool terisi)
        {
            var slot = BuatGambar(wadahSlot, "Slot", terisi ? WarnaKristal : WarnaSlotKosong);
            slot.rectTransform.sizeDelta = new Vector2(56, 56);
            slot.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        private static void TambahPemicu(EventTrigger pemicu, EventTriggerType jenis, System.Action aksi)
        {
            var entri = new EventTrigger.Entry { eventID = jenis };
            entri.callback.AddListener(_ => aksi());
            pemicu.triggers.Add(entri);
        }

        private static Image BuatGambar(Transform induk, string nama, Color warna)
        {
            var go = new GameObject(nama, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(induk, false);
            var gambar = go.GetComponent<Image>();
            gambar.color = warna;
            return gambar;
        }

        private static TMP_Text BuatTeks(Transform induk, string nama, string isi, float ukuran, FontStyles gaya, Vector2 posisi, Vector2 dimensi)
        {
            var go = new GameObject(nama, typeof(RectTransform));
            go.transform.SetParent(induk, false);
            var teks = go.AddComponent<TextMeshProUGUI>();
            teks.text = isi;
            teks.fontSize = ukuran;
            teks.fontStyle = gaya;
            teks.alignment = TextAlignmentOptions.Center;
            teks.raycastTarget = false;
            teks.rectTransform.anchoredPosition = posisi;
            teks.rectTransform.sizeDelta = dimensi;
            return teks;
        }

        private static void Rentang(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
