using NaughtyAttributes;
using UnityEngine;

namespace Shadowhulk{
    public class Sensor : MonoBehaviour
    {
        [SerializeField,ReadOnly] private Entity controllingEntity;

        [SerializeField,ReadOnly] private Quaternion targetRotation;

        void Awake(){ targetRotation = transform.rotation; }
        public void Setup(Entity newControllingEntity)
        {
            controllingEntity = newControllingEntity;
            targetRotation = transform.rotation;
        }

        public void Update()
        {
            HandleRotation();
        }

        public void OnTriggerEnter2D(Collider2D collision)
        {
            Entity enteringEntity = collision?.GetComponent<Entity>();
                if (enteringEntity == null) return;
            Detect(enteringEntity);
        }

        public void Detect(Entity detected)
        {
                if (detected == null) return;
            UI_PingTracker.New(detected.transform,Color.white,detected.sprite,60);
        }

        private void HandleRotation()
        {
                if (transform.rotation == targetRotation) return;
            transform.rotation = targetRotation;
        }

        public void Rotate(Quaternion newRotation){ targetRotation = newRotation; }
    }
}