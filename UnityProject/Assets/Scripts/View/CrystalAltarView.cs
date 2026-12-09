using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Visual Altar Kristal di pusat peta: terkunci (0-75%) -> siap duel Time Wizard (100%) -> kristal dunia pulih.
    public class CrystalAltarView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer dasarAltar;
        [SerializeField] private SpriteRenderer intiKristal;
        [SerializeField] private Light2D lampuAltar;
        [SerializeField] private TMP_Text labelStatus;

        private static readonly Color WarnaDasarTerkunci = new Color(0.70f, 0.74f, 0.86f, 1f);
        private static readonly Color WarnaDasarSiap = Color.white;
        private static readonly Color WarnaDasarSelesai = new Color(1f, 0.97f, 0.86f, 1f);

        private static readonly Color WarnaIntiTerkunci = new Color(0.58f, 0.66f, 0.80f, 0.86f);
        private static readonly Color WarnaIntiSiap = new Color(0.84f, 1f, 1f, 1f);
        private static readonly Color WarnaIntiSelesai = new Color(1f, 0.98f, 0.82f, 1f);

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
                if (lampuAltar != null)
                {
                    lampuAltar.color = new Color(1f, 0.90f, 0.48f, 1f);
                    lampuAltar.intensity = 2.05f;
                }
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
                if (lampuAltar != null)
                {
                    lampuAltar.color = new Color(0.24f, 0.94f, 1f, 1f);
                    lampuAltar.intensity = 1.85f;
                }
                if (labelStatus != null)
                {
                    labelStatus.text = "ALTAR AKTIF (100%) — DUEL LYRA";
                    labelStatus.color = new Color(0.68f, 0.96f, 1f, 1f);
                }

                return;
            }

            if (dasarAltar != null) dasarAltar.color = WarnaDasarTerkunci;
            if (intiKristal != null) intiKristal.color = WarnaIntiTerkunci;
            if (lampuAltar != null)
            {
                lampuAltar.color = new Color(0.32f, 0.72f, 0.96f, 1f);
                lampuAltar.intensity = 0.75f + (stabilitasSaatIni / 100f) * 0.65f;
            }
            if (labelStatus != null)
            {
                labelStatus.text = $"ALTAR KRISTAL ({stabilitasSaatIni}% / {syaratStabilitas}%)";
                labelStatus.color = new Color(0.88f, 0.92f, 0.98f, 0.96f);
            }
        }
    }
}
