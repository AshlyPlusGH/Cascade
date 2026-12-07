using System.Collections;
using System.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Shadowhulk{
    public class PLAYER_Input : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

        [Space(10)]

        [SerializeField] private GenericDictionary<ENUM_Inputs,InputActionReference> keybinds = new();

        [SerializeField] private LayerMask deselectionLayerMask;

        [SerializeField, ReadOnly] private bool isBusy;

        public static PLAYER_Input instance => FindAnyObjectByType<PLAYER_Input>();

        private static Player player => Player.localPlayer;

        void Awake(){ Setup(); }
            public static void Setup()
            {
                SceneManager.sceneUnloaded += TriggerUnBindInputs;
                instance.BindInputs();
            }

        void Update()
        {
            if (keybinds[ENUM_Inputs.CameraPanUp].action.IsPressed()) CameraPanUp();
            if (keybinds[ENUM_Inputs.CameraPanDown].action.IsPressed()) CameraPanDown();
            if (keybinds[ENUM_Inputs.CameraPanLeft].action.IsPressed()) CameraPanLeft();
            if (keybinds[ENUM_Inputs.CameraPanRight].action.IsPressed()) CameraPanRight();
        }
        
        #region Function

            void BindInputs()
            {
                //Orders
                keybinds[ENUM_Inputs.Interact].action.performed += _ => Interact();
                keybinds[ENUM_Inputs.GiveOrder].action.performed += _ => GiveOrder();
                keybinds[ENUM_Inputs.RotateSensors].action.performed += _ => RotateSensors();
                keybinds[ENUM_Inputs.Ping].action.performed += _ => Ping();
            }
                public static void TriggerUnBindInputs(Scene last) => instance.UnBindInputs();
            void UnBindInputs()
            {
                //Orders
                keybinds[ENUM_Inputs.Interact].action.performed -= _ => Interact();
                keybinds[ENUM_Inputs.GiveOrder].action.performed -= _ => GiveOrder();
                keybinds[ENUM_Inputs.RotateSensors].action.performed -= _ => RotateSensors();
                keybinds[ENUM_Inputs.Ping].action.performed -= _ => Ping();
            }

        #endregion

        #region Inputs

            void Interact()
            {
                    if (isBusy) return;
                //Selection/Deselection
                Entity[] friendlyEntitiesUnderMouse = Entity.GetAllFriendlyUnderMouse(player.owner);
                    bool canSelect = (friendlyEntitiesUnderMouse != null) && (friendlyEntitiesUnderMouse?.Length > 0);
                    bool canDeselect = (MouseOperations.GetGameObjectUnderMouse(deselectionLayerMask)?.layer == LayerMask.NameToLayer("Deselector"))
                        && (MouseOperations.GetUIGameObjectUnderMouse() == null)
                        && (player.STAT_selected != null);
                if (canSelect) player.Select(friendlyEntitiesUnderMouse[0]);
                else if (canDeselect) player.Deselect();
            }

            void GiveOrder()
            {
                    if (isBusy) return;
                //Move Here
                Vector2 targetPosition = MOUSE_ClampedToNodeBorders.position;

                if (keybinds[ENUM_Inputs.QueueOrder].action.IsPressed()){ player.OrderSelectedToAddMoveToQueue(targetPosition); return; }
                
                player.OrderSelectedToMove(targetPosition);
            }

            void RotateSensors()
            {
                    if (isBusy) return;
                    if (player.STAT_selected == null) return;
                StartCoroutine(COROUTINE_SetSensorRotation());
            }
                IEnumerator COROUTINE_SetSensorRotation()
                {
                    isBusy = true;

                        Log("Waiting For Mouse Press for Setting Sensor Rotation");
                    //Wait until Mouse Pressed
                    while (!keybinds[ENUM_Inputs.Interact].action.IsPressed()) yield return null;

                        Log("Rotating Sensor");
                    //Rotate Sensor
                    player.OrderSelectedToRotateSensors(MouseOperations.GetAngleToMouse(player.STAT_selected.transform.position));

                    isBusy = false;
                        yield break;
                }

            void Ping(){ player.Ping(MouseOperations.mousePositionWorld); }

            public async void UseEquipment(ENUM_EquipmentType type)
            {
                    if (isBusy) return;
                    if (!player.QueryHasEquipment(type)) return;
                isBusy = true;

                //Grab Data
                GameObject equipmentPrefab = Equipment.GetEquipmentPrefab(type);

                //Find Position
                UI_Ghost.SetModeTrackMouse();
                UI_Ghost.StartPlacement(Vector2.zero,equipmentPrefab.GetComponent<SpriteRenderer>().sprite,false);
                Vector2 targetPosition = Vector2.zero;
                    if ((type == ENUM_EquipmentType.Torpedo) || (type == ENUM_EquipmentType.EMPBomb)) targetPosition = player.STAT_selected.transform.position;
                    else { while (!Input.GetMouseButtonDown(0)){ targetPosition = MOUSE_ClampedToNodeBorders.position; await Task.Yield();}}

                //Set Rotation
                UI_Ghost.SetModeTrackNone();
                UI_Ghost.SetLookAtMouse(true);
                Quaternion targetRotation = Quaternion.identity;
                    if ((type == ENUM_EquipmentType.Torpedo) || (type == ENUM_EquipmentType.EMPBomb)) targetRotation = player.STAT_selected.transform.rotation;
                    else if (type == ENUM_EquipmentType.SensorBouy){} //None Reqs.
                    else { while (!Input.GetMouseButtonDown(0)){ targetRotation = Quaternion.Euler(0,0,MouseOperations.GetAngleToMouse(targetPosition)); await Task.Yield(); }}

                //Take from Player and Place
                player.UseEquipment(type);
                Instantiate(equipmentPrefab,targetPosition,targetRotation,null);

                UI_Ghost.EndPlacement();
                player.Deselect();
                isBusy = false;
            }

            void CameraPanUp() => CAMERA.PanUp();
            void CameraPanDown() => CAMERA.PanDown();
            void CameraPanLeft() => CAMERA.PanLeft();
            void CameraPanRight() => CAMERA.PanRight();

        #endregion

        #region Functions

            public static void Enable(){ instance.enabled = true; CAMERA.EnableControls(); }
            public static void Disable(){ instance.enabled = false; CAMERA.DisableControls(); }

        #endregion
    }
}

enum ENUM_Inputs
{
    None,
    Interact,
    GiveOrder,
    QueueOrder,
    RotateSensors,
    Ping,
    CameraPanUp,
    CameraPanDown,
    CameraPanLeft,
    CameraPanRight,
}