using UnityEngine;

namespace Shadowhulk{
    public class TAG_ENTITY_Selectable : MonoBehaviour
    {
        [SerializeField] private Entity entity;
        public Entity STAT_entity => entity;

        public void Reset(){ if (entity == null) entity = GetComponentInParent<Entity>(); }
    }
}