using UnityEngine;

namespace TenseQuest.View
{
    public enum JenisInteraksi
    {
        Petunjuk,
        Npc,
        Altar
    }

    // Objek yang bisa diperiksa pemain (petunjuk atau NPC).
    [RequireComponent(typeof(Collider2D))]
    public class InteractableView : MonoBehaviour
    {
        [SerializeField] private JenisInteraksi jenis;
        [SerializeField] private int indeksPetunjuk; // 0 = petunjuk_1, 1 = petunjuk_2
        [SerializeField] private string idMisi = "PRESENT_M1"; // misi pemilik objek (kosong untuk altar)
        [SerializeField] private GameObject tandaTekanE;

        private Collider2D badan;

        public JenisInteraksi Jenis => jenis;
        public int IndeksPetunjuk => indeksPetunjuk;
        public string IdMisi => idMisi;
        public bool TandaTerlihat => tandaTekanE.activeSelf;

        private void Awake()
        {
            badan = GetComponent<Collider2D>();

            // Tulisan putih berbingkai gelap agar terbaca di atas rumput maupun batu.
            var teks = tandaTekanE.GetComponent<TMPro.TMP_Text>();
            if (teks != null)
            {
                teks.color = Color.white;
                teks.outlineColor = new Color32(20, 16, 40, 255);
                teks.outlineWidth = 0.3f;
                teks.fontStyle = TMPro.FontStyles.Bold;
            }

            TampilkanTanda(false);
        }

        // Untuk objek yang dibuat lewat kode (mis. Altar). Panggil sebelum komponen aktif (Awake).
        public void Siapkan(JenisInteraksi jenisBaru, GameObject tanda)
        {
            jenis = jenisBaru;
            tandaTekanE = tanda;
        }

        public void TampilkanTanda(bool tampil)
        {
            tandaTekanE.SetActive(tampil);
        }

        public float JarakDari(Vector2 titik)
        {
            return Vector2.Distance(titik, badan.ClosestPoint(titik));
        }
    }
}
