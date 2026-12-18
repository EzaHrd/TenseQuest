using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Komponen serbaguna untuk elemen hidup di dunia 2.5D HD-2D Diorama:
    // 1. Billboard menghadap bidang kamera (karakter 2D, NPC, pohon, teks dunia)
    // 2. Putaran mekanis halus (baling-baling kincir angin, jarum jam Akademi, kristal melayang)
    // 3. Aliran UV tekstur air kanal & air terjun
    // 4. Penyelaras fokus Depth-of-Field (Bokeh) kamera ke posisi pemain
    public class DioramaBillboard3DView : MonoBehaviour
    {
        public enum ModePerilaku
        {
            BillboardKamera,
            PutarPorosLokal,
            AlirkanTeksturAir,
            FokusDepthOfFieldKeTarget,
            ProxyTargetKameraTerbatas
        }

        [SerializeField] private ModePerilaku mode = ModePerilaku.BillboardKamera;
        [SerializeField] private bool kunciPitchTegak;
        [SerializeField] private Vector3 kecepatanPutarDerajat = new Vector3(0f, 0f, -24f);
        [SerializeField] private Vector2 kecepatanAlirUv = new Vector2(0.04f, -0.02f);
        [SerializeField] private Transform targetFokus;
        [SerializeField] private Volume volumeGlobal;
        [SerializeField] private Vector2 batasX = new Vector2(-39f, 39f);
        [SerializeField] private Vector2 batasZ = new Vector2(-29f, 24f);

        private Renderer perender;
        private Material materialInstans;
        private DepthOfField dof;
        private static readonly int BaseMapStId = Shader.PropertyToID("_BaseMap_ST");
        private Vector4 stAwal = new Vector4(1f, 1f, 0f, 0f);

        public void AturBillboard(bool tegakPenuh)
        {
            mode = ModePerilaku.BillboardKamera;
            kunciPitchTegak = tegakPenuh;
        }

        public void AturPutaran(Vector3 derajatPerDetik)
        {
            mode = ModePerilaku.PutarPorosLokal;
            kecepatanPutarDerajat = derajatPerDetik;
        }

        public void AturAliranAir(Vector2 aliranUv, Vector2 tilingAwal)
        {
            mode = ModePerilaku.AlirkanTeksturAir;
            kecepatanAlirUv = aliranUv;
            stAwal = new Vector4(tilingAwal.x, tilingAwal.y, 0f, 0f);
        }

        public void AturFokusDof(Transform sasaran, Volume vol)
        {
            mode = ModePerilaku.FokusDepthOfFieldKeTarget;
            targetFokus = sasaran;
            volumeGlobal = vol;
        }

        public void AturProxyKamera(Transform sasaran, Vector2 rentangX, Vector2 rentangZ)
        {
            mode = ModePerilaku.ProxyTargetKameraTerbatas;
            targetFokus = sasaran;
            batasX = rentangX;
            batasZ = rentangZ;
        }

        private void Update()
        {
            if (mode == ModePerilaku.ProxyTargetKameraTerbatas && targetFokus != null)
            {
                Vector3 p = targetFokus.position;
                transform.position = new Vector3(
                    Mathf.Clamp(p.x, batasX.x, batasX.y),
                    p.y,
                    Mathf.Clamp(p.z, batasZ.x, batasZ.y));
            }
        }

        private void Awake()
        {
            if (mode == ModePerilaku.AlirkanTeksturAir)
            {
                perender = GetComponent<Renderer>();
                if (perender != null && perender.sharedMaterial != null)
                {
                    stAwal = perender.sharedMaterial.GetVector(BaseMapStId);
                    if (stAwal.x <= 0.001f) stAwal = new Vector4(1f, 1f, 0f, 0f);
                }
            }
        }

        private void LateUpdate()
        {
            switch (mode)
            {
                case ModePerilaku.BillboardKamera:
                    PerbaruiBillboard();
                    break;
                case ModePerilaku.PutarPorosLokal:
                    transform.Rotate(kecepatanPutarDerajat * Time.deltaTime, Space.Self);
                    break;
                case ModePerilaku.AlirkanTeksturAir:
                    PerbaruiAir();
                    break;
                case ModePerilaku.FokusDepthOfFieldKeTarget:
                    PerbaruiFokusDof();
                    break;
            }
        }

        private void PerbaruiBillboard()
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            if (kunciPitchTegak)
            {
                Vector3 maju = cam.transform.forward;
                maju.y = 0f;
                if (maju.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.LookRotation(maju.normalized, Vector3.up);
                }
            }
            else
            {
                // Sedikit condong mengikuti sudut kamera diorama (~55% pitch kamera) seperti Octopath Traveler
                Vector3 eulerCam = cam.transform.eulerAngles;
                transform.rotation = Quaternion.Euler(eulerCam.x * 0.55f, eulerCam.y, 0f);
            }
        }

        private void PerbaruiAir()
        {
            if (perender == null) perender = GetComponent<Renderer>();
            if (perender == null) return;

            if (materialInstans == null && Application.isPlaying)
            {
                materialInstans = perender.material;
            }

            if (materialInstans != null)
            {
                float ox = Mathf.Repeat(Time.time * kecepatanAlirUv.x, 1f);
                float oy = Mathf.Repeat(Time.time * kecepatanAlirUv.y, 1f);
                materialInstans.SetVector(BaseMapStId, new Vector4(stAwal.x, stAwal.y, ox, oy));
            }
        }

        private void PerbaruiFokusDof()
        {
            if (targetFokus == null) return;
            if (dof == null && volumeGlobal != null && volumeGlobal.profile != null)
            {
                volumeGlobal.profile.TryGet(out dof);
            }

            if (dof != null)
            {
                float jarak = Vector3.Distance(transform.position, targetFokus.position + Vector3.up * 0.8f);
                dof.focusDistance.value = Mathf.Clamp(jarak, 4f, 60f);
            }
        }

        private void OnDestroy()
        {
            if (materialInstans != null)
            {
                Destroy(materialInstans);
            }
        }
    }
}
