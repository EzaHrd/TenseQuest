using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Sementara (sampai menu jeda F14): Esc kembali ke Peta Waktu dari scene dunia.
    public class KeluarDuniaView : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && SesiGame.Siap)
            {
                SesiGame.Alur.KembaliKePeta();
            }
        }
    }
}
