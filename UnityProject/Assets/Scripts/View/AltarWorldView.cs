using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Objek Altar Kristal di dunia (placeholder: kristal biru). Dibuat lewat kode agar scene tidak diedit;
    // sprite final menyusul bersama aset.
    public class AltarWorldView : MonoBehaviour
    {
        private Sprite sprite;

        // Mengembalikan komponen interaksi yang siap didaftarkan ke PemainInteraksiView.
        public static InteractableView Buat(Vector2 posisi)
        {
            GameObject sudahAda = GameObject.Find("Altar_Kristal");
            if (sudahAda != null && sudahAda.TryGetComponent<InteractableView>(out var interaksiAda))
            {
                return interaksiAda;
            }

            var objek = new GameObject("Altar_Kristal");

            // Nonaktif dulu agar Awake InteractableView berjalan setelah tanda "Tekan E" disiapkan.
            objek.SetActive(false);
            objek.transform.position = posisi;

            var altar = objek.AddComponent<AltarWorldView>();
            var gambar = objek.AddComponent<SpriteRenderer>();
            Sprite aset = Resources.Load<Sprite>("Art/Altar_Kristal");
            if (aset != null)
            {
                gambar.sprite = aset;
            }
            else
            {
                // Cadangan bila aset hilang: kristal biru polos.
                altar.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
                gambar.sprite = altar.sprite;
                gambar.color = new Color(0.35f, 0.85f, 1f, 1f);
                objek.transform.localScale = new Vector3(0.9f, 1.3f, 1f);
            }

            gambar.sortingOrder = 0;

            var badan = objek.AddComponent<BoxCollider2D>();
            badan.isTrigger = true;

            var tanda = BuatTanda(objek.transform);
            var interaksi = objek.AddComponent<InteractableView>();
            interaksi.Siapkan(JenisInteraksi.Altar, tanda);

            objek.SetActive(true);
            return interaksi;
        }

        private static GameObject BuatTanda(Transform induk)
        {
            var tanda = new GameObject("TekanE");
            tanda.transform.SetParent(induk, false);
            // Skala induk tidak boleh memelarkan teks.
            tanda.transform.localScale = new Vector3(1f / induk.localScale.x, 1f / induk.localScale.y, 1f);
            tanda.transform.localPosition = new Vector3(0f, 1.1f, 0f);

            var teks = tanda.AddComponent<TextMeshPro>();
            teks.text = "Tekan E: Altar Kristal";
            teks.fontSize = 3f;
            teks.alignment = TextAlignmentOptions.Center;
            teks.textWrappingMode = TextWrappingModes.NoWrap;
            teks.color = Color.white;
            teks.sortingOrder = 20;
            return tanda;
        }

        private void OnDestroy()
        {
            // Sprite hasil Sprite.Create bukan aset, jadi harus dibuang manual.
            if (sprite != null)
            {
                Destroy(sprite);
            }
        }
    }
}
