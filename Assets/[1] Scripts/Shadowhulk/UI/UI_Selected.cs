using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace Shadowhulk
{
    public class UI_Selected : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        [SerializeField,ReadOnly] private bool isSetup;

        public static UI_Selected instance => FindAnyObjectByType<UI_Selected>();
        static CanvasGroup canvasGroup => instance.GetComponent<CanvasGroup>();
        static Image image => instance.GetComponentInChildren<Image>();
        static Entity selected => Player.localPlayer?.STAT_selected;

        void Awake(){ Setup(); }
        public async void Setup()
        {
                while (Player.localPlayer == null){ isSetup = false; await Awaitable.NextFrameAsync(); }
            Player.localPlayer.onSelection += OnSelection;
            Player.localPlayer.onDeselection += OnDeselection;

            isSetup = true;
        }

        public static void UpdateUI()
        {
            image.sprite = selected?.sprite;
        }

        static void OnSelection(){ Show(); }
        static void OnDeselection(){ Hide(); }

        public static void Show(){ UpdateUI(); canvasGroup.alpha = 1; }
        public static void Hide(){ canvasGroup.alpha = 0; }
    }
}