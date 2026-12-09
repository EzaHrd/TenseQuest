using UnityEngine;

namespace TenseQuest.View
{
    // Memberi gerakan napas halus pada NPC/objek hidup atau efek melayang lembut pada kristal dan anomali.
    public class WorldIdleMotionView : MonoBehaviour
    {
        [SerializeField] private float amplitudoNapasSkala = 0.022f;
        [SerializeField] private float amplitudoMelayangY;
        [SerializeField] private float frekuensiHz = 0.75f;

        private Vector3 skalaAwal;
        private Vector3 posisiLokalAwal;
        private float faseAcak;

        private void Awake()
        {
            skalaAwal = transform.localScale;
            posisiLokalAwal = transform.localPosition;
            Vector3 p = transform.position;
            faseAcak = Mathf.Abs(p.x * 1.37f + p.y * 2.19f) % (Mathf.PI * 2f);
        }

        private void Update()
        {
            float sudut = Time.time * frekuensiHz * Mathf.PI * 2f + faseAcak;
            float gelombang = Mathf.Sin(sudut);

            if (amplitudoNapasSkala > 0.0001f)
            {
                float regangY = 1f + gelombang * amplitudoNapasSkala;
                float regangX = 1f - gelombang * (amplitudoNapasSkala * 0.45f);
                transform.localScale = new Vector3(
                    skalaAwal.x * regangX,
                    skalaAwal.y * regangY,
                    skalaAwal.z);
            }

            if (amplitudoMelayangY > 0.0001f)
            {
                transform.localPosition = new Vector3(
                    posisiLokalAwal.x,
                    posisiLokalAwal.y + gelombang * amplitudoMelayangY,
                    posisiLokalAwal.z);
            }
        }
    }
}
