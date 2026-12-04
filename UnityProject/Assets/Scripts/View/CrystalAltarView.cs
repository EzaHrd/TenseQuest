using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Visual Altar Kristal di pusat peta: terkunci (0-75%) -> siap duel Time Wizard (100%) -> kristal dunia pulih.
    public class CrystalAltarView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer dasarAltar;
        [SerializeField] private SpriteRenderer intiKristal;
        [SerializeField] private TMP_Text labelStatus;

        private static readonly Color WarnaDasarTerkunci = new Color(0.28f, 0.30f, 0.38f, 1f);
        private static readonly Color WarnaDasarSiap = new Color(0.18f, 0.46f, 0.62f, 1f);
        private static readonly Color WarnaDasarSelesai = new Color(0.24f, 0.56f, 0.36f, 1f);

        private static readonly Color WarnaIntiTerkunci = new Color(0.50f, 0.54f, 0.64f, 0.78f);
        private static readonly Color WarnaIntiSiap = new Color(0.32f, 0.92f, 1f, 1f);
        private static readonly Color WarnaIntiSelesai = new Color(1f, 0.90f, 0.38f, 1f);

        public void AturStatus(bool siapDuel, bool kristalDiraih)
        {
            AturStatus(siapDuel ? 100 : 0, 100, kristalDiraih);
        }

        public void AturStatus(int stabilitasSaatIni, int syaratStabilitas, bool kristalDiraih)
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

            if (stabilitasSaatIni >= syaratStabilitas)
            {
                if (dasarAltar != null) dasarAltar.color = WarnaDasarSiap;
                if (intiKristal != null) intiKristal.color = WarnaIntiSiap;
                if (labelStatus != null)
                {
                    labelStatus.text = "ALTAR AKTIF (100%) — DUEL LYRA";
                    labelStatus.color = new Color(0.68f, 0.96f, 1f, 1f);
                }

                return;
            }

            if (dasarAltar != null) dasarAltar.color = WarnaDasarTerkunci;
            if (intiKristal != null) intiKristal.color = WarnaIntiTerkunci;
            if (labelStatus != null)
            {
                labelStatus.text = $"ALTAR KRISTAL ({stabilitasSaatIni}% / {syaratStabilitas}%)";
                labelStatus.color = new Color(0.84f, 0.86f, 0.92f, 0.95f);
            }
        }
    }
}
