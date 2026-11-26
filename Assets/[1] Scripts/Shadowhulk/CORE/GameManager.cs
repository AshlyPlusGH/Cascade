using UnityEngine;
using NaughtyAttributes;
using PurrNet;
using System.Collections.Generic;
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
        private static bool STATIC_debug = false;
            private static void STATIC_Log(string contents){ if (STATIC_debug){ Debug.Log(contents + " at Game Manager "); }}

        [Space(10)] 

        [SerializeField] private PURRNET_NetworkObject INSTANCE_ownedObject;

        //Pointers
        static GameManager instance => FindAnyObjectByType<GameManager>();
            static PURRNET_NetworkObject ownedObject => instance.INSTANCE_ownedObject;
            static NetworkManager networkManager => ownedObject.networkManager;
            static protected void UpdateNetwork(Expression<Action> expr){ ownedObject.UpdateNetwork(expr,instance.GetType().ToString()); }

        private static PlayerID? owner => ownedObject.owner;

        void Reset(){ FindReferences(); }
            public void FindReferences()
            {
                if (INSTANCE_ownedObject == null) INSTANCE_ownedObject = GetComponent<PURRNET_NetworkObject>();
            }

        #region Functions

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