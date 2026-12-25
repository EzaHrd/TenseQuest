using UnityEngine;

namespace TenseQuest.View
{
    // Memasang senjata di genggaman tangan kanan atau di punggung tokoh Humanoid mana pun, setelah semua gerakan badan selesai dihitung.
    [DefaultExecutionOrder(60)]
    internal class PegangSenjata : MonoBehaviour
    {
        private Transform senjata, tangan, telunjuk, kelingking, tengah, dada;
        private Tokoh3D tokoh;
        private float ujung;

        public bool DiTangan { get; set; } = true;
        public Quaternion Ubah { get; set; } = Quaternion.identity; // putaran tambahan terhadap genggaman
        public Transform Senjata => senjata;
        public Vector3 Pangkal => senjata.position + senjata.up * (ujung * 0.42f);
        public Vector3 Ujung => senjata.position + senjata.up * ujung;

        // ujung = jarak dari genggaman ke ujung senjata.
        public static PegangSenjata Pasang(Tokoh3D tokoh, string kunci, float ujung)
        {
            var p = new GameObject("Pegang " + kunci).AddComponent<PegangSenjata>();
            p.transform.SetParent(tokoh.transform, false);
            p.tokoh = tokoh;
            p.ujung = ujung;
            p.senjata = AlatDunia.Model(p.transform, kunci, Vector3.zero).transform;
            p.tangan = tokoh.Tulang(HumanBodyBones.RightHand);
            p.telunjuk = tokoh.Tulang(HumanBodyBones.RightIndexProximal);
            p.kelingking = tokoh.Tulang(HumanBodyBones.RightLittleProximal);
            p.tengah = tokoh.Tulang(HumanBodyBones.RightMiddleProximal);
            p.dada = tokoh.Tulang(HumanBodyBones.UpperChest) ?? tokoh.Tulang(HumanBodyBones.Chest);
            foreach (Transform t in p.GetComponentsInChildren<Transform>()) t.gameObject.layer = tokoh.gameObject.layer;
            return p;
        }

        public void Tampak(bool ya)
        {
            if (senjata.gameObject.activeSelf != ya) senjata.gameObject.SetActive(ya);
        }

        private void LateUpdate()
        {
            if (!DiTangan)
            {
                Transform b = tokoh.transform;
                Vector3 belakang = -dada.forward;
                if (Vector3.Dot(belakang, b.forward) > 0f) belakang = -b.forward;
                belakang = Vector3.ProjectOnPlane(-b.forward, b.up).normalized;
                Quaternion q = Quaternion.LookRotation(-belakang, b.up) * Quaternion.Euler(0f, 0f, 142f);
                senjata.SetPositionAndRotation(dada.position + belakang * 0.19f + b.up * 0.16f + b.right * 0.17f, q);
                return;
            }

            if (telunjuk == null || kelingking == null)
            {
                senjata.SetPositionAndRotation(tangan.position, tangan.rotation);
                return;
            }

            // Poros genggaman menyilang telapak dari kelingking ke telunjuk; tepi tajam searah buku jari.
            Vector3 atas = (telunjuk.position - kelingking.position).normalized, jari = (tengah.position - tangan.position).normalized;
            Vector3 telapak = Vector3.Cross(atas, jari).normalized;
            Quaternion r = Quaternion.LookRotation(telapak, atas) * Ubah;
            senjata.SetPositionAndRotation(Vector3.Lerp(tangan.position, tengah.position, 0.85f) + telapak * 0.022f, r);
        }
    }
}
