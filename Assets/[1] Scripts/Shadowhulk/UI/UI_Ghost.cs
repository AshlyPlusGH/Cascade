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

        [SerializeField, ReadOnly] private bool lookAtMouse;

        [SerializeField, ReadOnly] private Entity trackedEntity = null;

        [SerializeField, ReadOnly] private ENUM_TrackingMode mode = ENUM_TrackingMode.Entity;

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
                if (mode == ENUM_TrackingMode.None) return;
            if (mode == ENUM_TrackingMode.Mouse){ SetPosition(MOUSE_ClampedToNodeBorders.position); }
            if (mode == ENUM_TrackingMode.Entity) if (trackedEntity != null){ SetPosition(trackedEntity.GetTargetPosition()); if (!lookAtMouse) SetRotation(trackedEntity.transform.rotation); }
            if (lookAtMouse) LookAtMouse();
        }

        void LookAtMouse(){ transform.rotation = Quaternion.Euler(0,0,MouseOperations.GetAngleToMouse(transform.position)); }

        void OnSelection()
        {
            trackedEntity = Player.localPlayer.STAT_selected;
            SetModeTrackEntity();
            SetLookAtMouse(false);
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
            SetLookAtMouse(newLookAtMouse);
            Show();
        }
        public static void EndPlacement()
        {
            Hide();
            SetLookAtMouse(false);
        }

        public static void SetPosition(Vector2 newPosition){ instance.transform.position = newPosition; }
        public static void SetRotation(Quaternion? newRotation){ instance.transform.rotation = newRotation.Value; }
        public static void SetSprite(Sprite newSprite){ instance.spriteRenderer.sprite = newSprite; }
        public static void SetColor(Color newColor){ instance.spriteRenderer.color = newColor; }
        public static void SetLookAtMouse(bool arg){ instance.lookAtMouse = arg; }

        public static void SetModeTrackNone(){ instance.mode = ENUM_TrackingMode.None; }
        public static void SetModeTrackEntity(){ instance.mode = ENUM_TrackingMode.Entity; SetSprite(instance.trackedEntity?.sprite); }
        public static void SetModeTrackMouse(){ instance.mode = ENUM_TrackingMode.Mouse; }

        enum ENUM_TrackingMode
        {
            None,
            Entity,
            Mouse
        }
    }
}