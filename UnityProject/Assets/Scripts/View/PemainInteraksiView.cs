using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Mencari objek terdekat, menampilkan "Tekan E", dan meneruskan tombol E.
    [RequireComponent(typeof(TopDownPlayerView))]
    public class PemainInteraksiView : MonoBehaviour
    {
        [SerializeField] private InteractableView[] objek;
        [SerializeField] private float jarakMaksimum = 1.2f;

        private TopDownPlayerView gerak;
        private InputAction aksi;
        private InteractableView terdekat;

        public event Action<InteractableView> Dipilih;

        private void Awake()
        {
            gerak = GetComponent<TopDownPlayerView>();
            aksi = InputSystem.actions.FindAction("Player/Interact", true);
        }

        // Menambah objek yang dibuat lewat kode ke daftar yang bisa diperiksa.
        public void Daftarkan(InteractableView baru)
        {
            int panjang = objek == null ? 0 : objek.Length;
            Array.Resize(ref objek, panjang + 1);
            objek[panjang] = baru;
        }

        private void OnEnable()
        {
            aksi.Enable();
        }

        private void OnDisable()
        {
            Pilih(null);
        }

        private void Update()
        {
            // Saat panel terbuka gerak terkunci: tidak ada tanda dan E diabaikan.
            Pilih(gerak.GerakTerkunci ? null : CariTerdekat());

            if (terdekat != null && aksi.WasPressedThisFrame())
            {
                Suara.Sfx(TenseQuest.Model.JenisSfx.Interaksi);
                Dipilih?.Invoke(terdekat);
            }
        }

        private InteractableView CariTerdekat()
        {
            InteractableView hasil = null;
            float jarakTerbaik = jarakMaksimum;
            if (objek == null)
            {
                return null;
            }

            foreach (InteractableView o in objek)
            {
                if (o == null || !o.isActiveAndEnabled)
                {
                    continue;
                }

                float jarak = o.JarakDari3D(transform.position);
                if (jarak <= jarakTerbaik)
                {
                    jarakTerbaik = jarak;
                    hasil = o;
                }
            }

            return hasil;
        }

        private void Pilih(InteractableView baru)
        {
            if (baru == terdekat)
            {
                return;
            }

            if (terdekat != null)
            {
                terdekat.TampilkanTanda(false);
            }

            terdekat = baru;
            if (terdekat != null)
            {
                terdekat.TampilkanTanda(true);
            }
        }
    }
}
