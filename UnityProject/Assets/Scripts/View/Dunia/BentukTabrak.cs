using UnityEngine;

namespace TenseQuest.View
{
    // Menyimpan bentuk padat sebuah model (tanpa daun, air, dan api). Dibuat otomatis oleh ImporterBenda dari model itu sendiri,
    // jadi tabrakan selalu cocok dengan yang terlihat.
    public class BentukTabrak : MonoBehaviour
    {
        public Mesh Bentuk;

        // Memasang tabrakan. Pohon cukup batangnya; semak dan bunga bisa ditembus.
        public static void Pasang(GameObject go)
        {
            string nama = go.name.Substring(go.name.LastIndexOf('/') + 1);
            if (BisaDitembus(nama) || go.GetComponent<Collider>() != null) return;
            if (BatangSaja(nama))
            {
                var k = go.AddComponent<CapsuleCollider>();
                k.radius = 0.42f;
                k.height = 5f;
                k.center = Vector3.up * 2f;
                return;
            }

            var b = go.GetComponent<BentukTabrak>();
            if (b != null && b.Bentuk != null) go.AddComponent<MeshCollider>().sharedMesh = b.Bentuk;
        }

        public static bool BisaDitembus(string nama) => nama == "Past_Semak" || nama == "Present_Semak" || nama == "Present_Bunga";

        private static bool BatangSaja(string nama) => nama.EndsWith("_Pohon") && !nama.StartsWith("Future") || nama.EndsWith("_Pohon2") || nama.EndsWith("_Pinus");
    }
}
