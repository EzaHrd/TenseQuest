using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Suara latar dunia: angin yang ikut hembusan, burung siang dan jangkrik malam, serta air, api, dan mesin di tempatnya masing-masing.
    // Telinga pemain diletakkan di kepala tokoh, bukan di kamera, supaya jarak suara terasa benar dengan kamera di belakang.
    internal class SuaraAlam : MonoBehaviour
    {
        private static readonly int IdMalam = Shader.PropertyToID("_TQ_Malam");

        private Transform pemain, telinga;
        private AudioListener telingaKamera;
        private string dunia;
        private AudioSource angin, siang, malam, latar, sungai, pancur, terjun, api;
        private float hitung, tegang;

        public static void Buat(Transform induk, string idDunia, Transform pemain)
        {
            var go = new GameObject("SuaraAlam");
            go.transform.SetParent(induk, false);
            var s = go.AddComponent<SuaraAlam>();
            s.dunia = idDunia;
            s.pemain = pemain;
            s.telinga = new GameObject("Telinga").transform;
            s.telinga.SetParent(go.transform, false);
            if (Camera.main != null && Camera.main.TryGetComponent(out s.telingaKamera)) s.telingaKamera.enabled = false;
            s.telinga.gameObject.AddComponent<AudioListener>();
            s.angin = s.Sumber(idDunia == "LOST" ? "AnginSunyi" : "Angin");
            if (idDunia != "LOST")
            {
                s.siang = s.Sumber("Burung");
                s.malam = s.Sumber("Jangkrik");
                s.sungai = s.Sumber("Sungai", 15f);
            }

            s.latar = idDunia == "FUTURE" ? s.Sumber("Mesin") : idDunia == "PRESENT" ? s.Sumber("Detak") : null;
            s.pancur = s.Sumber("AirMancur", 17f);
            s.api = s.Sumber("Api", 11f);
            if (idDunia == "PRESENT") s.terjun = s.Sumber("AirTerjun", 34f);
        }

        private void OnDestroy()
        {
            if (telingaKamera != null) telingaKamera.enabled = true;
            if (AudioView.Aktif != null) AudioView.Aktif.Tegangan = 0f;
        }

        // jangkauan 0 = terdengar di mana-mana.
        private AudioSource Sumber(string nama, float jangkauan = 0f)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = Resources.Load<AudioClip>("Audio/Ambien/" + nama);
            s.outputAudioMixerGroup = AudioView.Aktif != null ? AudioView.Aktif.GrupAlam : null;
            s.loop = true;
            s.volume = 0f;
            s.dopplerLevel = 0f;
            if (jangkauan > 0f)
            {
                s.spatialBlend = 1f;
                s.rolloffMode = AudioRolloffMode.Linear;
                s.minDistance = 1.5f;
                s.maxDistance = jangkauan;
                s.spread = 70f;
            }

            return s;
        }

        private void Update()
        {
            Vector3 p = pemain.position;
            Camera k = Camera.main;
            telinga.SetPositionAndRotation(p + Vector3.up * 1.4f, k != null ? k.transform.rotation : Quaternion.identity);
            float dt = Time.unscaledDeltaTime, gelap = Mathf.Clamp01(Shader.GetGlobalFloat(IdMalam));
            Atur(angin, 0.22f + 0.5f * CahayaDunia.Hembusan(p) + Mathf.Clamp01(p.y / 12f) * 0.2f, dt);
            Atur(siang, (dunia == "FUTURE" ? 0.18f : 0.42f) * (1f - gelap), dt);
            Atur(malam, 0.36f * gelap, dt);
            if (dunia == "FUTURE") Atur(latar, 0.3f, dt);
            else Atur(latar, 0.34f * Mathf.Clamp01(1.4f - new Vector2(p.x, p.z).magnitude / 34f), dt);

            hitung -= dt;
            if (hitung <= 0f)
            {
                hitung = 0.4f;
                Letak(sungai, AirTerdekat(p));
                Letak(pancur, EfekDunia.Terdekat('P', p));
                Letak(terjun, EfekDunia.Terdekat('T', p));
                Letak(api, EfekDunia.Terdekat('A', p));
            }

            Atur(sungai, 0.5f, dt);
            Atur(pancur, 0.6f, dt);
            Atur(terjun, 0.8f, dt);
            Atur(api, 0.55f, dt);

            tegang -= dt;
            if (MakhlukView.AdaYangMengejar) tegang = 2.5f;
            if (AudioView.Aktif != null) AudioView.Aktif.Tegangan = tegang > 0f ? 1f : 0f;
        }

        // Sumber yang nyaris tak terdengar dihentikan supaya tidak membebani prosesor.
        private static void Atur(AudioSource s, float keras, float dt)
        {
            if (s == null || s.clip == null) return;
            if (s.spatialBlend > 0f && !s.gameObject.activeSelf) return;
            s.volume = Mathf.MoveTowards(s.volume, keras, dt * 0.35f);
            if (s.volume > 0.005f && !s.isPlaying) s.Play();
            else if (s.volume <= 0.005f && s.isPlaying) s.Pause();
        }

        private void Letak(AudioSource s, Vector3? tempat)
        {
            if (s == null) return;
            bool ada = tempat.HasValue && (tempat.Value - telinga.position).sqrMagnitude < s.maxDistance * s.maxDistance;
            if (ada)
            {
                // Berpindah pelan agar suara sungai tidak melompat dari satu tepi ke tepi lain.
                s.transform.position = s.gameObject.activeSelf ? Vector3.Lerp(s.transform.position, tempat.Value, 0.6f) : tempat.Value;
            }

            if (s.gameObject.activeSelf != ada) s.gameObject.SetActive(ada);
        }

        private static Vector3? AirTerdekat(Vector3 p)
        {
            PetaDunia peta = AlatDunia.Peta;
            int cx = Mathf.FloorToInt(p.x), cy = Mathf.FloorToInt(p.z);
            float terbaik = 15f * 15f;
            Vector3? hasil = null;
            for (int x = -14; x <= 14; x++)
            {
                for (int y = -14; y <= 14; y++)
                {
                    float d = x * x + y * y;
                    if (d >= terbaik || !PetaDunia.Dalam(cx + x, cy + y) || !peta.AirMenghalangi(cx + x, cy + y)) continue;
                    terbaik = d;
                    hasil = new Vector3(cx + x + 0.5f, -0.4f, cy + y + 0.5f);
                }
            }

            return hasil;
        }
    }
}
