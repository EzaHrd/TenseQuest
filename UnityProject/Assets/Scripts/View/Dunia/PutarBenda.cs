using UnityEngine;

namespace TenseQuest.View
{
    // Roda gigi, baling-baling, jarum jam, dan cincin yang berputar tetap. Diam saat tidak terlihat kamera.
    public class PutarBenda : MonoBehaviour
    {
        public Vector3 Sumbu = Vector3.forward;
        public float Laju = 30f; // derajat per detik

        private void OnBecameVisible() => enabled = true;

        private void OnBecameInvisible() => enabled = false;

        // Sudut dihitung dari waktu, supaya roda gigi yang saling mengait tetap seirama setelah sempat berhenti.
        private void Update() => transform.localRotation = Quaternion.AngleAxis(Mathf.Repeat(Time.time * Laju, 360f), Sumbu);
    }
}
