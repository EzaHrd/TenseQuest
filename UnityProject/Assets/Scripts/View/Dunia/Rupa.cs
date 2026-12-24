using UnityEngine;

namespace TenseQuest.View
{
    // Satu benda di dunia: ilustrasi datar, model 3D, atau tokoh. Warna, tembus pandang, dan arah hadap diatur dengan cara yang sama.
    internal class Rupa
    {
        private static readonly int IdRona = Shader.PropertyToID("_Rona");
        private readonly SpriteRenderer gambar;
        private readonly Renderer[] model;
        private MaterialPropertyBlock blok;
        private Color warna = Color.white;
        private bool tampak = true;

        public Transform T { get; }
        public Tokoh3D Tokoh { get; }
        public Satwa Satwa { get; }

        public Rupa(GameObject go)
        {
            T = go.transform;
            Tokoh = go.GetComponent<Tokoh3D>();
            Satwa = go.GetComponent<Satwa>();
            gambar = go.GetComponent<SpriteRenderer>();
            if (gambar == null && Tokoh == null) model = go.GetComponentsInChildren<Renderer>();
        }

        public Color Warna
        {
            get => warna;
            set
            {
                if (warna == value) return;
                warna = value;
                if (gambar != null)
                {
                    gambar.color = value;
                    return;
                }

                if (Tokoh != null)
                {
                    RonaTokoh();
                    return;
                }

                blok ??= new MaterialPropertyBlock();
                blok.SetColor(IdRona, value);
                foreach (Renderer r in model) r.SetPropertyBlock(value == Color.white ? null : blok);
            }
        }

        // Tokoh tidak dimatikan, hanya disembunyikan, supaya gerakan dan kainnya tidak terputus.
        // Ronanya dilembutkan supaya wajah tokoh yang membeku tetap terbaca.
        private void RonaTokoh() => Tokoh.Rona = tampak ? Color.Lerp(new Color(1f, 1f, 1f, warna.a), warna, 0.65f) : Color.clear;

        public bool Tampak
        {
            set
            {
                if (tampak == value) return;
                tampak = value;
                if (Tokoh != null) RonaTokoh();
                else T.gameObject.SetActive(value);
            }
        }

        // Berputar halus ke arah gerak pada bidang tanah.
        public void Hadap(Vector3 arah, float dt, float cepat = 9f)
        {
            arah.y = 0f;
            if (arah.sqrMagnitude > 0.0001f) T.rotation = Quaternion.Slerp(T.rotation, Quaternion.LookRotation(arah), 1f - Mathf.Exp(-cepat * dt));
        }
    }
}
