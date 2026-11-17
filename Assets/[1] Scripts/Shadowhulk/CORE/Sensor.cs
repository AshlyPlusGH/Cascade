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

        private void HandleRotation()
        {
                if (transform.rotation == targetRotation) return;
            transform.rotation = targetRotation;
        }

        public void Rotate(Quaternion newRotation){ targetRotation = newRotation; }
    }
}