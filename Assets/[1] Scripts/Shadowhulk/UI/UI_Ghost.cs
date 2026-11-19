using System.Collections;
using NaughtyAttributes;
using UnityEngine;

namespace Shadowhulk
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class UI_Ghost : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        [SerializeField] private SpriteRenderer spriteRenderer;

        private bool lookAtMouse;
        private Entity trackedEntity = null;

        private static UI_Ghost instance => FindAnyObjectByType<UI_Ghost>();

        [SerializeField,ReadOnly] bool isSetup = false;

        void Reset(){ FindReferences(); }
        public void FindReferences()
        {
            if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Awake(){ Setup(); }
        public async void Setup()
        {
                while (Player.localPlayer == null){ isSetup = false; await Awaitable.NextFrameAsync(); }
            Player.localPlayer.onSelection += OnSelection;
            Player.localPlayer.onDeselection += OnDeselection;

            isSetup = true;
        }

        void Update()
        {
            if (lookAtMouse) LookAtMouse();
            else if (trackedEntity){ SetPosition(trackedEntity.GetTargetPosition()); SetRotation(trackedEntity.transform.rotation); }
        }

        void LookAtMouse(){ transform.rotation = Quaternion.Euler(0,0,MouseOperations.GetAngleToMouse(transform.position)); }

        void OnSelection()
        {
            trackedEntity = Player.localPlayer.STAT_selected;
            Show();
        }
        void OnDeselection()
        {
            Hide();
            trackedEntity = null;
        }

        public static void Show(){ instance.spriteRenderer.enabled = true; }
        public static void Hide(){ instance.spriteRenderer.enabled = false; }

        public static void StartPlacement(Vector2 newPosition, Sprite newSprite = null, bool newLookAtMouse = true)
        {
            SetPosition(newPosition);
            SetSprite(newSprite);
            instance.lookAtMouse = newLookAtMouse;
            Show();
        }
        public static void EndPlacement()
        {
            Hide();
            instance.lookAtMouse = false;
        }

        public static void SetPosition(Vector2 newPosition){ instance.transform.position = newPosition; }
        public static void SetRotation(Quaternion? newRotation){ instance.transform.rotation = newRotation.Value; }
        public static void SetSprite(Sprite newSprite){ instance.spriteRenderer.sprite = newSprite; }
        public static void SetColor(Color newColor){ instance.spriteRenderer.color = newColor; }
    }
}