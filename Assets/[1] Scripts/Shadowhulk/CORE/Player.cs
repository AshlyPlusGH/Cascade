using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using PurrNet;
using UnityEngine;

namespace Shadowhulk{
    [RequireComponent(typeof(PURRNET_NetworkObject))]
    public class Player : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        [SerializeField] private PURRNET_NetworkObject ownedObject;
            private PlayerID? owner => ownedObject.owner;

        public static Player localPlayer => GetLocalPlayer();
        
        [SerializeField] private int currentNode = -1;
        public int STAT_currentNode => currentNode;

        [SerializeField] private Objective[] objectives;
        public Objective[] STAT_objectives => objectives;

        [SerializeField] private Entity selected;
        public Entity STAT_selected => selected;
        public Ship STAT_selectedShip => selected as Ship;

        [SerializeField] private GenericDictionary<ENUM_EquipmentType,int> equipmentInventory = new();
        public GenericDictionary<ENUM_EquipmentType,int> STAT_equipmentInventory => equipmentInventory;

        [SerializeField, ReadOnly] private bool isBusy;

        public event Action onSelection;
        public event Action onDeselection;

        void Reset(){ FindReferences(); }
            public void FindReferences()
            {
                if (ownedObject == null) ownedObject = GetComponent<PURRNET_NetworkObject>();
            }

        void Update()
        {
            CheckInputs();
        }

        #region Functions
            
            //Generic
            void Ping(Vector3 location){} //Clear last ping create new ping call ships to update reference rotation if following ping
            void UseEquipment(ENUM_EquipmentType type) //Starts Use Equipment Pop Up to allow for selection of target/location if applicable else use straight away
            {
                    if (!equipmentInventory.ContainsKey(type)) return; //No Equipment Found of that type!
            }
            void Select(Entity newSelected){ selected = newSelected; onSelection?.Invoke(); }
            void Deselect(){ selected = null; onDeselection?.Invoke(); }

            //Ships
            void MoveShip(Vector3 targetPosition){}
            void MoveShipAddToQueue(Vector3 targetPosition){}
            void SetShipRelativeRotation(Quaternion relativeRotation){}
            void SetShipRotationReference(){} //Map North //Ping //Ship Front

            //Game Flow
            void CompleteObjective(Objective objective)
            {
                objective.Complete();

                //Win Check
                //if (Objective.QueryAllObjectivesComplete(objectives)) Win();
            }

        #endregion

        #region Back End Workings

            void CompleteObjectiveByName(string objectiveName)
            {
                foreach (Objective objective in objectives){ if (objective.name == objectiveName) CompleteObjective(objective); }
            }

            void CheckInputs()
            {
                    if (isBusy) return;
                //Get Inputs
                bool lMouseButtonDown = Input.GetMouseButtonDown(0);
                bool rMouseButtonDown = Input.GetMouseButtonDown(1);
                bool rotateSensorKeyDown = Input.GetKeyDown(KeyCode.R);
                bool queueActionKeyHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                bool panUpKeyHeld = Input.GetKey(KeyCode.UpArrow);
                bool panDownKeyHeld = Input.GetKey(KeyCode.DownArrow);
                bool panLeftKeyHeld = Input.GetKey(KeyCode.LeftArrow);
                bool panRightKeyHeld = Input.GetKey(KeyCode.RightArrow);
                Entity[] friendlyEntitiesUnderMouse = Entity.GetAllFriendlyUnderMouse(owner);

                //Update Operations
                //Select
                if (lMouseButtonDown)
                {
                    if ((friendlyEntitiesUnderMouse == null) || (friendlyEntitiesUnderMouse?.Length == 0)) Deselect();
                    else Select(friendlyEntitiesUnderMouse[0]);
                }
                //Give Orders
                //  Move
                if (rMouseButtonDown)
                {
                    Vector2 targetPosition = MOUSE_ClampedToNodeBorders.position;
                    if (queueActionKeyHeld) selected?.QueueMove(targetPosition);
                    else { selected?.ClearMovementQueue(); selected?.ImmediateMove(targetPosition); }
                }
                //  Rotate Sensors
                if (rotateSensorKeyDown){ if (selected != null) StartCoroutine(COROUTINE_SetSensorRotation()); }
                //Pan Camera
                //  Up
                if (panUpKeyHeld){ CAMERA.PanUp(); }
                if (panDownKeyHeld){ CAMERA.PanDown(); }
                if (panLeftKeyHeld){ CAMERA.PanLeft(); }
                if (panRightKeyHeld){ CAMERA.PanRight(); }
            }
                IEnumerator COROUTINE_SetSensorRotation()
                {
                    isBusy = true;

                        Log("Waiting For Mouse Press for Setting Sensor Rotation");
                    //Wait until Mouse Pressed
                    while (!Input.GetMouseButtonDown(0)) yield return null;

                        Log("Rotating Sensor");
                    //Rotate Sensor
                    selected.RotateSensors(Quaternion.Euler(0,0,MouseOperations.GetAngleToMouse(selected.transform.position)));

                    isBusy = false;
                        yield break;
                }

        #endregion

        #region Queries


        #endregion

        #region Getters and Setters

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