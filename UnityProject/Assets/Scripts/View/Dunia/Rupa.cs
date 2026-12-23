using UnityEngine;

namespace TenseQuest.View
{
    // Satu benda di dunia, entah ilustrasi 2D atau model 3D. Warna, tembus pandang, dan arah hadap diatur dengan cara yang sama.
    internal class Rupa
    {
        private static readonly int IdRona = Shader.PropertyToID("_Rona");
        private readonly SpriteRenderer gambar;
        private readonly Renderer[] model;
        private MaterialPropertyBlock blok;
        private Color warna = Color.white;

        public Transform T { get; }

        public Rupa(GameObject go)
        {
            T = go.transform;
            gambar = go.GetComponent<SpriteRenderer>();
            if (gambar == null) model = go.GetComponentsInChildren<Renderer>();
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

                blok ??= new MaterialPropertyBlock();
                blok.SetColor(IdRona, value);
                foreach (Renderer r in model) r.SetPropertyBlock(value == Color.white ? null : blok);
            }
        }

        public bool Tampak
        {
            set
            {
                if (T.gameObject.activeSelf != value) T.gameObject.SetActive(value);
            }
        }

        public bool Balik
        {
            set
            {
                if (gambar != null) gambar.flipX = value;
                else T.localRotation = Quaternion.Euler(0f, value ? 180f : 0f, 0f);
            }
        }

        public Sprite Sprite
        {
            set
            {
                if (gambar != null) gambar.sprite = value;
            }
        }
    }
}
