using System.Collections;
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
            void Select(Entity newSelected){ selected = newSelected; }
            void Deselect(){ selected = null; }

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
                bool rotateSensorKeyDown = Input.GetKey(KeyCode.R);
                bool queueActionKeyHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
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
                    Vector2 targetPosition = MouseOperations.mousePositionWorld;
                    if (queueActionKeyHeld) selected?.QueueMove(targetPosition);
                    else { selected?.ClearMovementQueue(); selected?.ImmediateMove(targetPosition); }
                }
                //  Rotate Sensors
                if (rotateSensorKeyDown){ if (selected != null) StartCoroutine(COROUTINE_SetSensorRotation()); }
            }
                IEnumerator COROUTINE_SetSensorRotation()
                {
                    isBusy = true;

                        Log("Waiting For Mouse Press for Setting Sensor Rotation");
                    //Wait until Mouse Pressed
                    while (!Input.GetMouseButtonDown(0)) yield return null;

                        Log("Rotating Sensor");
                    //Rotate Sensor
                    Vector2 direction = (Vector2)MouseOperations.mousePositionWorld - (Vector2)selected.transform.position;
                    float targetAngle = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) - 90;
                    selected.RotateSensors(Quaternion.Euler(0,0,targetAngle));

                    isBusy = false;
                        yield break;
                }

        #endregion

        #region Queries


        #endregion

        #region Getters and Setters

        #endregion
    }
}