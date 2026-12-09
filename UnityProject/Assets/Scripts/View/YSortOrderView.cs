using UnityEngine;

namespace TenseQuest.View
{
    // Mengatur urutan gambar SpriteRenderer berdasarkan posisi Y kaki agar karakter bisa berjalan di depan/belakang objek secara alami.
    [RequireComponent(typeof(SpriteRenderer))]
    public class YSortOrderView : MonoBehaviour
    {
        [SerializeField] private Transform titikAcuanY;
        [SerializeField] private int urutanDasar = 500;
        [SerializeField] private float presisiPerUnit = 20f;
        [SerializeField] private bool objekBergerak;

        private SpriteRenderer perenderSprite;

        private void Awake()
        {
            perenderSprite = GetComponent<SpriteRenderer>();
            PerbaruiUrutan();
        }

        private void LateUpdate()
        {
            if (objekBergerak)
            {
                PerbaruiUrutan();
            }
        }

        public void PerbaruiUrutan()
        {
            if (perenderSprite == null)
            {
                perenderSprite = GetComponent<SpriteRenderer>();
            }

            if (perenderSprite == null)
            {
                return;
            }

            float posisiY = titikAcuanY != null ? titikAcuanY.position.y : transform.position.y;
            perenderSprite.sortingOrder = urutanDasar - Mathf.RoundToInt(posisiY * presisiPerUnit);
        }
    }
}
