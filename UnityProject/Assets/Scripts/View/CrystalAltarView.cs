using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Visual Altar Kristal di peta: terkunci -> siap duel Time Wizard -> kristal dunia pulih.
    public class CrystalAltarView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer dasarAltar;
        [SerializeField] private SpriteRenderer intiKristal;
        [SerializeField] private TMP_Text labelStatus;

        private static readonly Color WarnaDasarTerkunci = new Color(0.26f, 0.28f, 0.35f, 1f);
        private static readonly Color WarnaDasarSiap = new Color(0.18f, 0.42f, 0.56f, 1f);
        private static readonly Color WarnaDasarSelesai = new Color(0.24f, 0.52f, 0.36f, 1f);

        private static readonly Color WarnaIntiTerkunci = new Color(0.45f, 0.48f, 0.56f, 0.7f);
        private static readonly Color WarnaIntiSiap = new Color(0.28f, 0.90f, 1f, 1f);
        private static readonly Color WarnaIntiSelesai = new Color(1f, 0.88f, 0.36f, 1f);

        public void AturStatus(bool siapDuel, bool kristalDiraih)
        {
            if (kristalDiraih)
            {
                if (dasarAltar != null) dasarAltar.color = WarnaDasarSelesai;
                if (intiKristal != null) intiKristal.color = WarnaIntiSelesai;
                if (labelStatus != null)
                {
                    labelStatus.text = "PRESENT CRYSTAL PULIH";
                    labelStatus.color = new Color(1f, 0.95f, 0.65f, 1f);
                }

                return;
            }

            if (siapDuel)
            {
                if (dasarAltar != null) dasarAltar.color = WarnaDasarSiap;
                if (intiKristal != null) intiKristal.color = WarnaIntiSiap;
                if (labelStatus != null)
                {
                    labelStatus.text = "ALTAR AKTIF — DUEL WIZARD";
                    labelStatus.color = new Color(0.68f, 0.96f, 1f, 1f);
                }

                return;
            }

            if (dasarAltar != null) dasarAltar.color = WarnaDasarTerkunci;
            if (intiKristal != null) intiKristal.color = WarnaIntiTerkunci;
            if (labelStatus != null)
            {
                labelStatus.text = "ALTAR KRISTAL (TERKUNCI)";
                labelStatus.color = new Color(0.78f, 0.80f, 0.86f, 0.9f);
            }
        }
    }
}
