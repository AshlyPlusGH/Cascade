using UnityEngine;
using NaughtyAttributes;
using PurrNet;
using System.Linq.Expressions;
using System;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Shadowhulk
{
    [RequireComponent(typeof(PURRNET_NetworkObject))]
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}
        private static bool STATIC_debug = true;
            private static void STATIC_Log(string contents){ if (STATIC_debug){ Debug.Log(contents + " at Game Manager "); }}

        [Space(10)] 

        [SerializeField] private PURRNET_NetworkObject INSTANCE_ownedObject;

        //Pointers
        static GameManager instance => FindAnyObjectByType<GameManager>();
            static PURRNET_NetworkObject ownedObject => instance.INSTANCE_ownedObject;
            static NetworkManager networkManager => ownedObject.networkManager;
            protected static void UpdateNetwork(Expression<Action> expr){ ownedObject.UpdateNetwork(expr,instance.GetType().ToString()); }

        private static PlayerID? owner => ownedObject.owner;

        void Reset(){ FindReferences(); }
            public void FindReferences()
            {
                if (INSTANCE_ownedObject == null) INSTANCE_ownedObject = GetComponent<PURRNET_NetworkObject>();
            }

        #region Functions

            [Button]
            /*NETWORKED*/ public static async void StartGame(bool isSource = true)
            {
                    STATIC_Log("Starting Game!");
                /*1-NETWORK UPDATE STORE*/ Expression<Action> expr = () => StartGame(false);
                /*2-NETWORK UPDATE FIRE*/ if (isSource) UpdateNetwork(expr);
                
                await new WaitUntil(() => (Player.localPlayer?.owner != null)); //Allow Local Player to Spawn

                //Generate Map
                //Deploy Ships
                //  TEMP
                CAMERA.PanTo(Player.localPlayer.transform.position);
                Ship.SpawnShip(Player.localPlayer.owner,Player.localPlayer.transform.position);
                //Assign Missions
                Player.localPlayer.AssignObjective(
                    new Objective(
                        "Destroy All Enemy Ships", //Name
                        new(){ENUM_ObjectiveTag.Primary} //Tags
                    )
                );

                Objective scanAllStations = new Objective(
                    "Scan All Stations", //Name
                    new(){ENUM_ObjectiveTag.Primary} //Tags
                );
                Player.localPlayer.AssignObjective(scanAllStations);
                    Player.localPlayer.AssignObjective(
                        new Objective(
                            "Scan Station 1", //Name
                            new(){ENUM_ObjectiveTag.Secondary}, //Tags
                            scanAllStations
                        )
                    );
                    Player.localPlayer.AssignObjective(
                        new Objective(
                            "Scan Station 2", //Name
                            new(){ENUM_ObjectiveTag.Secondary}, //Tags
                            scanAllStations
                        )
                    );
                    Player.localPlayer.AssignObjective(
                        new Objective(
                            "Scan Station 3", //Name
                            new(){ENUM_ObjectiveTag.Secondary}, //Tags
                            scanAllStations
                        )
                    );
                //Enable Input
                PLAYER_Input.Enable();
            }

            [Button]
            public static void TryEndGame()
            {
                    STATIC_Log("Trying to End Game!");
                    //Not all Players Finished Game
                    foreach (var player in FindObjectsByType<Player>()) if (!player.STAT_isLoser && !player.STAT_isWinner){ return; }
                EndGame();
            }
            [Button]
            /*NETWORKED*/ public static async void EndGame(bool isSource = true) //SERVERWIDE CALL //SERVERSIDE FUNCTION ONLY
            {
                    STATIC_Log("Ending Game!");
                /*1-NETWORK UPDATE STORE*/ Expression<Action> expr = () => EndGame(false);
                /*2-NETWORK UPDATE FIRE*/ if (isSource) UpdateNetwork(expr);

                //GAME IS OVER
                //AWAIT GAME OVER UI
                //SEND CLIENTS TO MENU
                    if (!ownedObject.isServer)
                    {
                        networkManager.StopClient();
                        if (Player.localPlayer.STAT_isWinner){}
                        SceneManager.LoadScene("menu");
                        return;
                    }
                //AWAIT BOOTED ALL CLIENTS
                await new WaitUntil(() => ((networkManager.playerCount <= 1)));
                //SEND HOST TO MENU
                    networkManager.StopClient();
                    networkManager.StopServer();
                    SceneManager.LoadScene("menu");
            }

        #endregion

        #region Back End Workings



        #endregion

        #region DEBUG

            public static void DEBUG_EndGame(){ EndGame(); }

        #endregion
    }
}