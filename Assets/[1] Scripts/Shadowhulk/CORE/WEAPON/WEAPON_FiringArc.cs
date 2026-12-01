using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace Shadowhulk
{
    public class WEAPON_FiringArc : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        [SerializeField] private Collider2D area;
        public Collider2D STAT_area => area;

        [SerializeField] private List<Renderer> visuals = new();

        [SerializeField, ReadOnly] private List<Entity> entitiesInArea = new();
        public List<Entity> STAT_entitiesInArea => entitiesInArea;

        private event Action onArcContentsChanged;

        void Reset(){ if (area == null) area = GetComponent<Collider2D>(); }

        public void OnTriggerEnter2D(Collider2D enteringObject)
        {
                Log("Object Entering Firing Arc: " + enteringObject);
            Entity enteringEntity = enteringObject?.GetComponent<Entity>();
                Log("Entity Entering Firing Arc: " + enteringEntity);
                if (enteringEntity == null) return;
                Log("Entity Entering Firing Arc is Valid!");
            TrackEntity(enteringEntity);
        }
        void TrackEntity(Entity entity)
        {
                if (entitiesInArea.Contains(entity)) return;
            entitiesInArea.Add(entity);
            entity.onDestroyed += () => EntityDestroyed(entity);
            onArcContentsChanged?.Invoke();
        }
        public void EntityDestroyed(Entity entity){ UntrackEntity(entity); }
        public void OnTriggerExit2D(Collider2D leavingObject)
        {
                Log("Object Leaving Firing Arc: " + leavingObject);
            Entity leavingEntity = leavingObject?.GetComponent<Entity>();
                if (leavingEntity == null) return;
            UntrackEntity(leavingEntity);
        }
        void UntrackEntity(Entity entity)
        {
            entity.onDestroyed -= () => EntityDestroyed(entity);
            if (entitiesInArea.Contains(entity)) entitiesInArea.Remove(entity);
            onArcContentsChanged?.Invoke();
        }

        public void RegisterListener(Action listener){ onArcContentsChanged += listener; }
        public void UnregisterListener(Action listener){ onArcContentsChanged -= listener; }

        public void Show(){ visuals.ForEach(visual => {visual.enabled = true;}); }
        public void Hide(){ visuals.ForEach(visual => {visual.enabled = false;}); }
    }
}