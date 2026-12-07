using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using NaughtyAttributes;
using PurrNet;
using UnityEngine;

namespace Shadowhulk{
    //A selectable object with health and a position
    [RequireComponent(typeof(PURRNET_NetworkObject))]
    public class Entity : MonoBehaviour
    {
        #region DEBUG

            [SerializeField] private bool debug;
            [SerializeField, ShowIf("debug")] private bool DEBUG_spawnAsHost = false;
            [SerializeField, ShowIf("debug")] private bool DEBUG_spawnAsEnemy = false;
                private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

                    [SerializeField] private ulong DEBUG_PlayerIDToSet;
                [Button] void DEBUG_GiveOwnershipToHost(){ ownedObject.SetPlayerIDHost(); }
                [Button] void DEBUG_GiveOwnershipToSpecified(){ ownedObject.SetPlayerID(new PlayerID(DEBUG_PlayerIDToSet,true)); }
                [Button] void DEBUG_GiveOwnershipToBot17(){ ownedObject.SetPlayerID(new PlayerID(17,true)); }
                [Button] void DEBUG_CreatePingTracker(){ UI_PingTracker.New(transform,Color.white,null); }

            [Space(10)]

        #endregion

        #region Component Variables

            [SerializeField] private PURRNET_NetworkObject ownedObject;
                protected void UpdateNetwork(Expression<Action> expr){ ownedObject.UpdateNetwork(expr,GetType().ToString()); }
                public PlayerID? owner => ownedObject.owner;
                private bool isLocallyControlled => ownedObject.isLocallyControlled;

            [SerializeField] protected SpriteRenderer spriteRenderer;
                public Sprite sprite => spriteRenderer.sprite;
    
            [SerializeField] protected Sensor[] sensors;
            public Sensor[] STAT_sensors => sensors;

            [SerializeField] protected Weapon[] weapons;
            public Weapon[] STAT_weapons => weapons;

        #endregion

        #region Data Variables

            [SerializeField] protected int currentNode = -1;
            public int STAT_currentNode => currentNode;
            //STAT_currentBiome => Map.GetBiomeTypeAtPosition(transform.position);

            [SerializeField] protected bool invincible = false;
            [SerializeField] protected int hullPoints = 1;
            public int STAT_hullPoints => hullPoints;
            [SerializeField] protected int armorPoints;
            public int STAT_armorPoints => armorPoints;
            [SerializeField] protected int shieldPoints;
            public int STAT_shieldPoints => shieldPoints;

            //WORKING VARS
            [SerializeField, ReadOnly] protected Vector2 targetPosition;
                private bool hasReachedTargetPosition = true;
            [SerializeField, ReadOnly] private List<Vector2> movementQueue = new();
            
        #endregion

        #region Events

            public event Action onSelected;
            public event Action onDeselected;
            public event Action onDestroyed;

        #endregion

        void Reset(){ FindReferences(); }
            protected virtual void FindReferences()
            {
                if (ownedObject == null) ownedObject = GetComponent<PURRNET_NetworkObject>();
                if ((sensors == null) || (sensors.Length == 0)) sensors = GetComponentsInChildren<Sensor>();
                if ((weapons == null) || (weapons.Length == 0)) weapons = GetComponentsInChildren<Weapon>();
            }

        void Awake(){ Setup(); }
            public virtual void Setup()
            {
                    if (DEBUG_spawnAsHost) DEBUG_GiveOwnershipToHost();
                    if (DEBUG_spawnAsEnemy) DEBUG_GiveOwnershipToBot17();
                foreach(var sensor in sensors){ sensor.Setup(this); }
                foreach(var weapon in weapons){ weapon.Setup(this); }
            }

        protected virtual void Update()
        {
                if (!isLocallyControlled) return;
            HandleMovement(); //Triggers Move(); handles Queue.
        }

        protected virtual void OnDestroy(){ onDestroyed?.Invoke(); }

        #region Functions

            //NETWORK NOTES
            //Local
            //  QueueMove
            //  RotateSensors
            //  Selected
            //  Deselected
            //  Move //SYNCED BY NETWORK TRANSFORM
            //  Rotate //SYNCED BY NETWORK TRANSFORM
            //  Die //SYNCED BY DAMAGE() METHOD
            //Networked
            //  Damage

            public virtual void Move(){ Teleport(targetPosition); }
            public virtual void ImmediateMove(Vector2 newTargetPosition){ targetPosition = newTargetPosition; hasReachedTargetPosition = false; } //Add TargetPosition to Queue
            public virtual void QueueMove(Vector2 newTargetPosition){ movementQueue.Add(newTargetPosition); } //Add TargetPosition to Queue
            public virtual void ClearMovementQueue(){ movementQueue.Clear(); }
            public virtual void Teleport(Vector2 teleportTargetPosition){ transform.position = teleportTargetPosition; }
            public virtual void Rotate(){}
            public virtual void RotateSensors(Quaternion newRotation){ foreach(var sensor in sensors) sensor.Rotate(newRotation); }
            public virtual void Selected(){ OnSelected(); }
            public virtual void Deselected(){ OnDeselected(); }
            /*NETWORKED*/ public virtual void Damage(int damage, bool isSource = true)
            {
                /*1-VARS COPIED TO NEW REFERENCES*/ int INPUT_damage = damage;
                /*1-NETWORK UPDATE STORE*/ Expression<Action> expr = () => Damage(INPUT_damage, false); //Can shrink to one via a Get Expression<Action> that converts references to new references

                    Log($"Taking {damage} Damage!");
                //DAMAGE ALL
                    //Shields
                    if (damage > 0)
                    {
                        int shieldDamage = Mathf.Clamp(damage,0,shieldPoints);
                        shieldPoints -= shieldDamage;
                        damage -= shieldDamage;
                    }
                    //Armor
                    if (damage > 0)
                    {
                        int armorDamage = Mathf.Clamp(damage,0,armorPoints);
                        armorPoints -= armorDamage;
                        damage -= armorDamage;
                    }
                    //Hull
                    if (damage > 0)
                    {
                        int hullDamage = Mathf.Clamp(damage,0,hullPoints);
                        hullPoints -= hullDamage;
                        damage -= hullDamage;
                    }

                //DEATH CHECK
                    if (hullPoints <= 0) Die();

                /*2-NETWORK UPDATE FIRE*/ if (isSource) UpdateNetwork(expr); //Updates all other machines if this is the source of the call
            }
            public virtual void Die()
            { 
                    if (invincible) return;
                    Log("DESTROYED!"); 
                gameObject.SetActive(false);
            }

        #endregion

        #region Back End Workings

            void HandleMovement()
            {
                    //No Movement Needed
                    if ((hasReachedTargetPosition == true) && ((movementQueue?.Count == 0) || (movementQueue == null))) return;
                //Pop new movement from Queue
                if ((hasReachedTargetPosition == true) && (movementQueue.Count > 0))
                {
                    targetPosition = movementQueue[0];
                    movementQueue.RemoveAt(0);
                    hasReachedTargetPosition = false;
                }

                //Move
                Move();

                //Check if Reached
                if (QueryHasReachedTargetPosition()) hasReachedTargetPosition = true;
            }

            public void Despawned(){ OnDestroy(); } //Trigger Cleanup

            protected virtual void OnSelected(){ onSelected?.Invoke(); }
            protected virtual void OnDeselected(){ onDeselected?.Invoke(); }

        #endregion

        #region Queries

            public bool QueryCanSeeEntity(Entity target){ return true; }

            protected virtual bool QueryHasReachedTargetPosition(){ if (Vector2.Distance(targetPosition,transform.position) < .5f){ return true; } else return false; }

        #endregion

        #region Getters and Setters

            public Vector2 GetTargetPosition(){ return targetPosition; }

            public void SetOwner(PlayerID? playerID) => ownedObject.SetPlayerID(playerID);

            //STATICS
            public static Entity[] GetAllUnderMouse()
            {
                Entity[] toReturn;

                GameObject[] gameObjectsUnderMouse = MouseOperations.GetGameObjectsWithTriggerCollidersUnderMouse<TAG_ENTITY_Selectable>();
                    if ((gameObjectsUnderMouse == null) || (gameObjectsUnderMouse?.Length == 0)) return null;
                List<Entity> entitiesToReturn = new();
                foreach (GameObject gameObject in gameObjectsUnderMouse)
                {
                    Entity entityFound = gameObject.GetComponent<TAG_ENTITY_Selectable>().STAT_entity;
                        if (entityFound == null) continue;
                    entitiesToReturn.Add(entityFound);
                }
                toReturn = entitiesToReturn.ToArray();

                return toReturn;
            }

            public static Entity[] GetAllFriendlyUnderMouse(PlayerID? friendlyOwner)
            {
                Entity[] toReturn;

                GameObject[] gameObjectsUnderMouse = MouseOperations.GetGameObjectsWithTriggerCollidersUnderMouse<TAG_ENTITY_Selectable>();
                    if ((gameObjectsUnderMouse == null) || (gameObjectsUnderMouse?.Length == 0)) return null;
                List<Entity> entitiesToReturn = new();
                foreach (GameObject gameObject in gameObjectsUnderMouse)
                {
                    Entity entityFound = gameObject.GetComponent<TAG_ENTITY_Selectable>().STAT_entity;
                        if (entityFound == null) continue;
                        if (entityFound.owner != friendlyOwner) continue;
                    entitiesToReturn.Add(entityFound);
                }
                toReturn = entitiesToReturn.ToArray();

                return toReturn;
            }

        #endregion
    }
}