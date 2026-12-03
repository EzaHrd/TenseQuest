using UnityEngine;

namespace TenseQuest.View
{
    public enum JenisInteraksi
    {
        Petunjuk,
        Npc,
        AltarBoss
    }

    // Objek yang bisa diperiksa pemain (petunjuk, NPC, atau Altar Kristal Boss).
    [RequireComponent(typeof(Collider2D))]
    public class InteractableView : MonoBehaviour
    {
        [SerializeField] private JenisInteraksi jenis;
        [SerializeField] private int indeksPetunjuk; // 0 = petunjuk_1, 1 = petunjuk_2
        [SerializeField] private GameObject tandaTekanE;

        private Collider2D badan;

        public JenisInteraksi Jenis => jenis;
        public int IndeksPetunjuk => indeksPetunjuk;
        public bool TandaTerlihat => tandaTekanE != null && tandaTekanE.activeSelf;

        private void Awake()
        {
            badan = GetComponent<Collider2D>();
            TampilkanTanda(false);
        }

        public void TampilkanTanda(bool tampil)
        {
            if (tandaTekanE != null)
            {
                tandaTekanE.SetActive(tampil);
            }
        }

        public float JarakDari(Vector2 titik)
        {
            return Vector2.Distance(titik, badan.ClosestPoint(titik));
        }
    }
}
