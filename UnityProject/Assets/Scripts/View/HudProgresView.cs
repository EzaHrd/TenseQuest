using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // HUD atas layar: persentase Timeline Stability dunia dan tombol buka Chronos Codex (Tab).
    public class HudProgresView : MonoBehaviour
    {
        [SerializeField] private TMP_Text teksStabilitas;
        [SerializeField] private RectTransform isiBarStabilitas;
        [SerializeField] private UnityEngine.UI.Button tombolCodex;
        [SerializeField] private TMP_Text teksTombolCodex;

        public event Action TombolCodexDitekan;

        public string TeksStabilitas => teksStabilitas != null ? teksStabilitas.text : string.Empty;
        public string TeksCodex => teksTombolCodex != null ? teksTombolCodex.text : string.Empty;

        private void Awake()
        {
            if (tombolCodex != null)
            {
                tombolCodex.onClick.AddListener(() => TombolCodexDitekan?.Invoke());
            }
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            {
                TombolCodexDitekan?.Invoke();
            }
        }

        public void Perbarui(int stabilitasPersen, int jumlahCodex)
        {
            int persenTerbatas = Mathf.Clamp(stabilitasPersen, 0, 100);
            if (teksStabilitas != null)
            {
                teksStabilitas.text = $"TIMELINE STABILITY: {persenTerbatas}%";
            }

            if (isiBarStabilitas != null)
            {
                isiBarStabilitas.anchorMax = new Vector2(persenTerbatas / 100f, 1f);
            }

            if (teksTombolCodex != null)
            {
                teksTombolCodex.text = $"[Tab] Chronos Codex ({jumlahCodex})";
            }
        }
    }
}
