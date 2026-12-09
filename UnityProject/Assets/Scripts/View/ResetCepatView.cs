using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Tombol F5 di booth: kembali ke menu utama dengan state bersih dari scene mana pun.
    public class ResetCepatView : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame && SesiGame.Siap)
            {
                Suara.Sfx(TenseQuest.Model.JenisSfx.ResetCepat);
                SesiGame.Alur.ResetCepat();
            }
        }
    }
}
