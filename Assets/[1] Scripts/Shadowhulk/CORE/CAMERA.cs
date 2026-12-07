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
        [SerializeField] private CinemachinePositionComposer INSTANCE_targetCinemachinePositionComposer;
        [SerializeField] private CAMERA_Zoom INSTANCE_zoom;

        private static CAMERA instance => GetInstance();
            //private static Transform targetTransform => instance.INSTANCE_targetTransform;
            private static CinemachineCamera targetCinemachineCamera => instance.INSTANCE_targetCinemachineCamera;
            private static CinemachinePositionComposer targetCinemachinePositionComposer => instance.INSTANCE_targetCinemachinePositionComposer;
            private static CAMERA_Zoom zoom => instance.INSTANCE_zoom;
            public static Vector2 position => GetPosition();

        [SerializeField, ReadOnly] private static bool isBusy = false;

        static float panSpeed => defaultPanSpeed;
        static readonly float defaultPanSpeed = 0.05f;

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
        public static void PanTo(Vector2 position, float duration = 1)
        {
                if (isBusy) return;
            panToCoroutine = instance.StartCoroutine(COROUTINE_PanTo(position,duration));
        }
            private static IEnumerator COROUTINE_PanTo(Vector2 targetPosition, float duration)
            {
                isBusy = true;

                float distance = Vector2.Distance(targetCinemachineCamera.transform.position,targetPosition);
                float speed = distance/duration;

                while ((Vector2)targetCinemachineCamera.transform.position != targetPosition)
                {
                    SetPosition(Vector2.MoveTowards(targetCinemachineCamera.transform.position,targetPosition,speed));
                }

                isBusy = false;
                yield break;
            }

        public static void PanUp(){ if (isBusy){ return; } SetPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.up*panSpeed); }
        public static void PanDown(){ if (isBusy){ return; } SetPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.down*panSpeed); }
        public static void PanLeft(){ if (isBusy){ return; } SetPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.left*panSpeed); }
        public static void PanRight(){ if (isBusy){ return; } SetPosition((Vector2)targetCinemachineCamera.transform.position + Vector2.right*panSpeed); }
    
        static void SetPosition(Vector2 targetPosition)
        {
            Vector3 finalPosition = new(targetPosition.x,targetPosition.y,targetCinemachineCamera.transform.position.z);
            targetCinemachineCamera.ForceCameraPosition(finalPosition,targetCinemachineCamera.transform.rotation);
        }

        static float GetPanSpeed(){ return defaultPanSpeed * Mathf.InverseLerp(zoom.STAT_zoomMin,zoom.STAT_zoomAtStart,zoom.STAT_zoom); }
        static CAMERA GetInstance(){ return FindAnyObjectByType<CAMERA>(); }
        static Vector2 GetPosition(){ if (instance == null){ return Vector2.zero; } return instance.transform.position; }

        public static void EnableControls(){ isBusy = false; targetCinemachinePositionComposer.enabled = true; }
        public static void DisableControls(){  isBusy = true; targetCinemachinePositionComposer.enabled = false;  }
    }
}