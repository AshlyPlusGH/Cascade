using System.Collections;
using Ash;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;

namespace Shadowhulk
{
    public class CAMERA : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        //[SerializeField] private Transform INSTANCE_targetTransform;
        [SerializeField] private CinemachineCamera INSTANCE_targetCinemachineCamera;
        [SerializeField] private CAMERA_Zoom INSTANCE_zoom;

        private static CAMERA instance => GetInstance();
            //private static Transform targetTransform => instance.INSTANCE_targetTransform;
            private static CinemachineCamera targetCinemachineCamera => instance.INSTANCE_targetCinemachineCamera;
            private static CAMERA_Zoom zoom => instance.INSTANCE_zoom;
            public static Vector2 position => GetPosition();

        [SerializeField, ReadOnly] private static bool isBusy = false;

        static float panSpeed => defaultPanSpeed;
        static float defaultPanSpeed = 0.05f;

        void Reset(){ FindReferences(); }
        public void FindReferences()
        {
            //if (!targetTransform) INSTANCE_targetTransform = transform;
            if (!INSTANCE_targetCinemachineCamera) INSTANCE_targetCinemachineCamera = FindAnyObjectByType<CinemachineCamera>();
            if (!INSTANCE_zoom) INSTANCE_zoom = FindAnyObjectByType<CAMERA_Zoom>();
        }

        void Awake(){ Setup(); }
        public void Setup(){  }

        static Coroutine panToCoroutine;
        public static void PanTo(Vector2 position, float duration)
        {
                if (isBusy) return;
            panToCoroutine = instance.StartCoroutine(COROUTINE_PanTo(position,duration));
        }
            static IEnumerator COROUTINE_PanTo(Vector2 targetPosition, float duration)
            {
                isBusy = true;

                float distance = Vector2.Distance(targetCinemachineCamera.transform.position,targetPosition);
                float speed = distance/duration;

                while ((Vector2)targetCinemachineCamera.transform.position != targetPosition){ targetCinemachineCamera.ForceCameraPosition(Vector2.MoveTowards(targetCinemachineCamera.transform.position,targetPosition,speed),Quaternion.identity); }

                isBusy = false;
                yield break;
            }

        public static void PanUp(){ if (isBusy){ return; } targetCinemachineCamera.ForceCameraPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.up*panSpeed,Quaternion.identity); }
        public static void PanDown(){ if (isBusy){ return; } targetCinemachineCamera.ForceCameraPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.down*panSpeed,Quaternion.identity); }
        public static void PanLeft(){ if (isBusy){ return; } targetCinemachineCamera.ForceCameraPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.left*panSpeed,Quaternion.identity); }
        public static void PanRight(){ if (isBusy){ return; } targetCinemachineCamera.ForceCameraPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.right*panSpeed,Quaternion.identity); }
    
        static float GetPanSpeed(){ return defaultPanSpeed * Mathf.InverseLerp(zoom.STAT_zoomMin,zoom.STAT_zoomAtStart,zoom.STAT_zoom); }
        static CAMERA GetInstance(){ return FindAnyObjectByType<CAMERA>(); }
        static Vector2 GetPosition(){ if (instance == null){ return Vector2.zero; } return instance.transform.position; }
    }
}