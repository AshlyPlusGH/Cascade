using NaughtyAttributes;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Shadowhulk
{
    public class UI_PingTracker : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        //Components
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private TextMeshProUGUI distanceText;
        [SerializeField] private Image image;

        //Data
        [SerializeField] private Transform trackedTransform;
            private Vector2 trackedPosition => trackedTransform.position;
            private Vector2 trackedScreenPosition => UnityEngine.Camera.main.WorldToScreenPoint(trackedPosition);

        private bool expires;
        private float lifetime;

        [Header("Settings")]
        //STATIC
        static float cameraPanDuration = 10;
        static float edgePadding = 10f; //Minimum distance from screen edges in pixels
        static Vector2 screenOffset = new Vector2(0f, 0); //Optional offset from the object

        //Pointers
        private Canvas parentCanvas => GetComponentInParent<Canvas>();

        void Reset(){ FindReferences(); }
        public void FindReferences()
        {
            if (!rectTransform) rectTransform = GetComponent<RectTransform>();
            if (!distanceText) distanceText = GetComponentInChildren<TextMeshProUGUI>();
            if (!image) image = GetComponentInChildren<Image>();
            GetComponentInChildren<Button>()?.onClick.AddListener(GoToTrackedEntity);
        }

        void Awake(){ if (debug) Setup(trackedTransform, Color.white); } //FOR DEBUGGING
        [Button] void DBEUG_Setup(){ Setup(trackedTransform, Color.white); }
        public void Setup(Transform newTrackedTransform, Color tint, Sprite newPingImage = null, float newLifetime = -1)
        {
                if (trackedTransform == null){ trackedTransform = newTrackedTransform; }
                if (trackedTransform == null){ Destroy(gameObject); }
            FindReferences();
                if (newPingImage) image.sprite = newPingImage;
            image.color = tint;

            if (newLifetime != -1){ expires = true; lifetime = Mathf.Clamp(newLifetime,0,newLifetime); }

            UpdatePosition();
            Show();
        }

        public void PinSelected()
        {
                if (Player.localPlayer.STAT_selected == null) return;
            New(Player.localPlayer.STAT_selected.transform,Color.white,Player.localPlayer.STAT_selected.sprite);
        }

        public void Update()
        {
            UpdatePosition();
            HandleLifetime();
        }

        [Button] public void GoToTrackedEntity(){ CAMERA.PanTo(trackedTransform.position, cameraPanDuration); }

        void HandleLifetime()
        {
                if (!expires) return;
            lifetime -= Time.deltaTime; if (lifetime <= 0) Destroy(gameObject);
        }

        void UpdatePosition()
        {
                if (trackedTransform == null){ Debug.Log("CRITICAL ERROR: Tracked Transform not Set!"); return; }
            //Apply your desired offset (scaled to match the canvas)
            float scaleFactor = parentCanvas.scaleFactor;
            Vector2 targetScreenPos = trackedScreenPosition + (screenOffset * scaleFactor);

            //Calculate the UI element's actual pixel dimensions on screen
            Vector2 size = rectTransform.rect.size * scaleFactor;
            Vector2 pivot = rectTransform.pivot;

            // Distance from the pivot to each edge in screen pixels
            float leftExtent = size.x * pivot.x;
            float rightExtent = size.x * (1f - pivot.x);
            float bottomExtent = size.y * pivot.y;
            float topExtent = size.y * (1f - pivot.y);

            //Clamp the screen position within the screen bounds
            float minX = leftExtent + edgePadding;
            float maxX = Screen.width - rightExtent - edgePadding;
            float minY = bottomExtent + edgePadding;
            float maxY = Screen.height - topExtent - edgePadding;

            targetScreenPos.x = Mathf.Clamp(targetScreenPos.x, minX, maxX);
            targetScreenPos.y = Mathf.Clamp(targetScreenPos.y, minY, maxY);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentCanvas.GetComponent<RectTransform>(), 
                targetScreenPos, 
                UnityEngine.Camera.main, 
                out Vector2 localPoint)) rectTransform.localPosition = localPoint;

            UpdateDistanceText();
        }

        void UpdateDistanceText()
        {
            string text = Vector2.Distance(trackedPosition,CAMERA.position).ToString("F0");
            distanceText.text = $"{text}m";
        }

        public void Show(){ GetComponent<CanvasGroup>().alpha = 1; }
        public void Hide(){ GetComponent<CanvasGroup>().alpha = 0; }

        static string resourcePath = "Shadowhulk/UI/[PingTracker]";
        static Transform parent => FindAnyObjectByType<TAG_UI_PINGTRACKER_Parent>().transform;
        public static UI_PingTracker New(Transform trackedTransform,Color tint,Sprite sprite,float lifetime = -1)
        {
            GameObject newPTGO = Instantiate(Resources.Load(resourcePath),parent) as GameObject;
            newPTGO.GetComponent<UI_PingTracker>().Setup(trackedTransform,tint,sprite,lifetime);
            return newPTGO.GetComponent<UI_PingTracker>();
        }
    }
}