using TenseQuest.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Satu komponen untuk suara UI umum: klik tombol apa pun (termasuk tombol prefab) dan panel buka/tutup
    // (musik direndahkan selama ada panel). Panel dikenali dari kunci gerak pemain, karena semua panel mengunci gerak.
    public class PenyadapSuaraUi : MonoBehaviour
    {
        private TopDownPlayerView pemain;
        private bool panelTerbuka;

        public static void Pasang(TopDownPlayerView pemain)
        {
            var go = new GameObject("PenyadapSuaraUi");
            go.AddComponent<PenyadapSuaraUi>().pemain = pemain;
        }

        private void Update()
        {
            if (SesiGame.Audio == null)
            {
                return;
            }

            if (pemain != null && pemain.GerakTerkunci != panelTerbuka)
            {
                panelTerbuka = pemain.GerakTerkunci;
                if (panelTerbuka) SesiGame.Audio.PanelDibuka(); else SesiGame.Audio.PanelDitutup();
            }

            // Klik dikenali saat tombol mouse dilepas di atas tombol yang terpilih (Button memilih dirinya saat ditekan).
            if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame && EventSystem.current != null)
            {
                GameObject terpilih = EventSystem.current.currentSelectedGameObject;
                if (terpilih != null && terpilih.TryGetComponent(out Button tombol) && tombol.interactable)
                {
                    bool rune = terpilih.transform.parent != null && (terpilih.transform.parent.name == "Rune" || terpilih.transform.parent.name == "Jawaban");
                    Suara.Sfx(rune ? JenisSfx.RuneKlik : JenisSfx.KlikTombol);
                }
            }
        }

        private void OnDestroy()
        {
            // Pindah scene saat panel masih terbuka: seimbangkan ducking.
            if (panelTerbuka && SesiGame.Audio != null)
            {
                SesiGame.Audio.PanelDitutup();
            }
        }
    }
}
