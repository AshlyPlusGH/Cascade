using UnityEngine;
using UnityEngine.Events;
using Unity.Cinemachine;

namespace Ash {
    public class CAMERA_Zoom : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents); }}

        [Space(10)]
        
        [SerializeField] private Camera target;
        [SerializeField] private CinemachineCamera targetCinemachine;

        [SerializeField] private int zoomMax = 10;
        public int STAT_zoomMax => zoomMax;
        [SerializeField] private int zoomMin = 1;
        public int STAT_zoomMin => zoomMin;
        int zoomAtStart;
        public int STAT_zoomAtStart => zoomAtStart;
        public int STAT_zoom => GetZoom();

        [Space(10)]

        [SerializeField] private int zoomSpeed = 1;

        [Space(10)]

        [SerializeField] private ENUM_CAMERA_Type cameraType = ENUM_CAMERA_Type.Standard;

        [Space(10)]

        [SerializeField] private UnityEvent unityEventOnScroll;

        void Awake(){ Setup(); }
        void Setup()
        {
                if ((target == null) && (targetCinemachine == null)){ this.enabled = false; return; }
            if (target != null){
                if (target.orthographicSize < zoomMin){ target.orthographicSize = zoomMin; }
                if (target.orthographicSize > zoomMax){ target.orthographicSize = zoomMax; }
                zoomAtStart = (int)target.orthographicSize;
            }
            else if (targetCinemachine != null){
                cameraType = ENUM_CAMERA_Type.Cinemachine;
                if (targetCinemachine.Lens.OrthographicSize < zoomMin){ targetCinemachine.Lens.OrthographicSize = zoomMin; }
                if (targetCinemachine.Lens.OrthographicSize > zoomMax){ targetCinemachine.Lens.OrthographicSize = zoomMax; }
                zoomAtStart = (int)targetCinemachine.Lens.OrthographicSize;
            }
        }

        void Update(){ Scroll(); }
        void Scroll()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            if (scroll == 0){ return; }

            switch (cameraType)
            {
                case ENUM_CAMERA_Type.Standard:
                    StandardScroll(scroll);
                    break;
                case ENUM_CAMERA_Type.Cinemachine:
                    CinemachineScroll(scroll);
                    break;
            }

            unityEventOnScroll.Invoke();
        }
            void StandardScroll(float scroll)
            {
                if (scroll < 0f)
                {
                    // Scroll up
                    if (target.orthographicSize + zoomSpeed >= zoomMax){ target.orthographicSize = zoomMax; }
                    target.orthographicSize += zoomSpeed;
                }
                else if (scroll > 0f)
                {
                    // Scroll down
                    if (target.orthographicSize - zoomSpeed <= zoomMin){ target.orthographicSize = zoomMin; }
                    if (target.orthographicSize - zoomSpeed > 1){
                        target.orthographicSize -= zoomSpeed;
                    }
                }
            }
            void CinemachineScroll(float scroll)
            {
                if (scroll < 0f)
                {
                    // Scroll up
                    if (targetCinemachine.Lens.OrthographicSize + zoomSpeed >= zoomMax){ targetCinemachine.Lens.OrthographicSize = zoomMax; return; }
                    targetCinemachine.Lens.OrthographicSize += zoomSpeed;
                }
                else if (scroll > 0f)
                {
                    // Scroll down
                    if (targetCinemachine.Lens.OrthographicSize - zoomSpeed <= zoomMin){ targetCinemachine.Lens.OrthographicSize = zoomMin; }
                    if (targetCinemachine.Lens.OrthographicSize - zoomSpeed > 1){
                        targetCinemachine.Lens.OrthographicSize -= zoomSpeed;
                    }
                }
            }

        public int GetZoom()
        {
            int toReturn;

            if (cameraType == ENUM_CAMERA_Type.Standard){ toReturn = (int)target.orthographicSize; }
            else { toReturn = (int)targetCinemachine.Lens.OrthographicSize; }

            return toReturn;
        }
    }

    enum ENUM_CAMERA_Type
    {
        Standard,
        Cinemachine
    }
}
