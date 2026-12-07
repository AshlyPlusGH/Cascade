using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using NaughtyAttributes;
using PurrNet;
using UnityEngine;

namespace Shadowhulk{
    [RequireComponent(typeof(PURRNET_NetworkObject))]
    public class Player : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}
            public void DEBUG_CompleteAllObjectives(){ foreach(var objective in objectives){ CompleteObjective(objective); } CompleteObjective(); }
            public void DEBUG_PlaceBouy(){ PLAYER_Input.instance.UseEquipment(ENUM_EquipmentType.SensorBouy); }

        [Space(10)]

        //Components
        [SerializeField] private PURRNET_NetworkObject ownedObject;
            protected void UpdateNetwork(Expression<Action> expr){ ownedObject.UpdateNetwork(expr,GetType().ToString()); }
            public PlayerID? owner => ownedObject.owner;

        [Space(10)]
        
        //Data
        [SerializeField, ReadOnly] private int currentNode = -1;
            public int STAT_currentNode => currentNode;

        [SerializeField, ReadOnly] private Entity selected;
            public Entity STAT_selected => selected;
            public Ship STAT_selectedShip => selected as Ship;

        [SerializeField] private List<Objective> objectives;
            public List<Objective> STAT_objectives => objectives;

        [SerializeField] private GenericDictionary<ENUM_EquipmentType,int> equipmentInventory = new();
            public GenericDictionary<ENUM_EquipmentType,int> STAT_equipmentInventory => equipmentInventory;

        [SerializeField] private Sprite mapPingSprite;
            private UI_PingTracker mapPingTracker;
            private GameObject mapPing;

        [Space(5)]

        [SerializeField, ReadOnly] private bool isWinner;
            public bool STAT_isWinner => isWinner;
        [SerializeField, ReadOnly] private bool isLoser;
            public bool STAT_isLoser => isLoser;

        public event Action onSelection;
        public event Action onDeselection;

        public static Player localPlayer => GetLocalPlayer();

        void Reset(){ FindReferences(); }
            public void FindReferences()
            {
                if (ownedObject == null) ownedObject = GetComponent<PURRNET_NetworkObject>();
            }

        void Awake(){ Setup(); }
        public void Setup()
        {
            FindReferences();

                if (ownedObject.isLocallyControlled) gameObject.name = $"[Player] {Account.username}";
        }

        #region Functions
            
            //Generic
            public void Ping(Vector3 location) //Clear last ping create new ping call ships to update reference rotation if following ping
            {
                //Cleanup Old Map Ping
                Destroy(mapPingTracker);
                Destroy(mapPing);
                //Place Ping
                mapPing = new GameObject("[Map Ping]");
                Transform toTrack = mapPing.transform;
                mapPingTracker = UI_PingTracker.New(toTrack,Color.blue,mapPingSprite);
            } 
            public void UseEquipment(ENUM_EquipmentType type){ if (QueryHasEquipment(type)) equipmentInventory[type]--; }
            public void Select(Entity newSelected){ selected?.Deselected(); selected = newSelected; onSelection?.Invoke(); selected?.Selected(); }
            public void Deselect(){ selected?.Deselected(); selected = null; onDeselection?.Invoke(); }

            //Orders
            public void OrderSelectedToMove(Vector3 targetPosition){ selected?.ClearMovementQueue(); selected?.ImmediateMove(targetPosition); }
            public void OrderSelectedToAddMoveToQueue(Vector3 targetPosition){ selected?.QueueMove(targetPosition); }
            public void OrderSelectedToRotateSensors(float targetRotationEuler){ selected?.RotateSensors(Quaternion.Euler(0,0,targetRotationEuler)); }
            void SetSelectedRelativeRotation(Quaternion relativeRotation){}
            void SetSelectedRotationReference(){} //Map North //Ping //Ship Front

            //Game Flow
            void CompleteObjective(Objective objective = null)
            {
                objective?.Complete();

                //Win Check
                if (Objective.QueryAllObjectivesComplete(objectives)) Win();
            }
            /*NETWORKED*/ public void Win(bool isSource = true)
            {
                    Log("Has Won!");
                /*1-NETWORK UPDATE STORE*/ Expression<Action> expr = () => Win(false);

                isLoser = false; isWinner = true; GameManager.TryEndGame();

                /*2-NETWORK UPDATE FIRE*/ if (isSource) UpdateNetwork(expr);
            }
            /*NETWORKED*/ public void Lose(bool isSource = true)
            {
                    Log("Has Lost!");
                /*1-NETWORK UPDATE STORE*/ Expression<Action> expr = () => Lose(false);

                isWinner = false; isLoser = true; GameManager.TryEndGame();

                /*2-NETWORK UPDATE FIRE*/ if (isSource) UpdateNetwork(expr);
            }

        #endregion

        #region Back End Workings

            void CompleteObjectiveByName(string objectiveName)
            {
                foreach (Objective objective in objectives){ if (objective.name == objectiveName) CompleteObjective(objective); }
            }

        #endregion

        #region Queries

            public bool QueryHasEquipment(ENUM_EquipmentType type){ return equipmentInventory.ContainsKey(type) && (equipmentInventory[type] > 0); }

        #endregion

        #region Getters and Setters

            public void AssignObjective(Objective newObjective){ objectives.Add(newObjective); }

            //STATICS
            public static Player GetLocalPlayer()
            {
                Player[] players = FindObjectsByType<Player>();
                    if (players.Length == 1) return players[0]; //Only one player must be local
                foreach (Player player in players) if (player.owner == player.ownedObject.localPlayer) return player;

                return null;
            }

        #endregion
    }
}