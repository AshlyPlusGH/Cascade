using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using PurrNet;
using UnityEngine;
using UnityEngine.Events;

#pragma warning disable CS0067 // Event is never used
public class PURRNET_NetworkObject : NetworkBehaviour
{
    #region DEBUG

        [SerializeField] private bool debug;
            private void Log(string contents){ if (debug){ Debug.Log(contents + " at: " + name); }}

    #endregion

    #region Variables

        //Events
        public static event Action onNetworkEstablished;
        public event Action onDespawned;

        [Space(10)]

        [SerializeField] private UnityEvent onSpawnedUnityEvent;
        [SerializeField] private UnityEvent onDespawnedUnityEvent;

        //Local Only
        [SerializeField] private List<GameObject> localOnlyChildren;
        [SerializeField] private List<MonoBehaviour> localOnlyComponents;

        //Reference Variables
        public PlayerID? host => GetHost();
        public bool isOwnerAssigned => owner.HasValue;
        public bool isOwnerLocal => owner == localPlayer;
        public bool isServerControlled => !isOwnerAssigned || (owner?.isBot == true); //If Bot or Neutral Object be Server Controlled
        public bool isLocallyControlled => isOwnerLocal || (isServer && isServerControlled);

        //Working Variables
        private Coroutine crRunning_SetPlayerID;

    #endregion

    protected override void OnSpawned(){ base.OnSpawned(); Setup(); }
    public void Setup()
    {
        //Setup Components
        if (isOwnerLocal) localOnlyComponents.ForEach(component => {component.enabled = true;});
        else localOnlyComponents.ForEach(component => {component.enabled = false;});

        //Setup GameObjects
        if (isOwnerLocal) localOnlyChildren.ForEach(child => {child.SetActive(true);});
        else localOnlyChildren.ForEach(child => {child.SetActive(false);});

        onSpawnedUnityEvent.Invoke();
    }

    protected override void OnDespawned()
    {
        base.OnDespawned();

        onDespawned?.Invoke();
        onDespawnedUnityEvent.Invoke();
    }

    #region Functions

        public void UpdateNetwork(Expression<Action> expr, string targetScriptName)
        {
            //Ensure only one Machine can send updates of this Object
                if (!isLocallyControlled){ Log("Not on Network or not Controller of this Network ID!"); return; }
            PURRNET_RPC.UpdateNetwork(expr,targetScriptName,this);
        }

    #endregion

    #region Getters and Setters
    
        [ObserversRpc(requireServer:false)]
        public void SetName(string newName){ gameObject.name = newName; }

        public void SetPlayerIDHost()
        {
                if (crRunning_SetPlayerID != null) StopCoroutine(crRunning_SetPlayerID);
            crRunning_SetPlayerID = StartCoroutine(COROUTINE_SetPlayerIDHost());
        }
            IEnumerator COROUTINE_SetPlayerIDHost()
            {
                    while (host == null) yield return null;
                SetPlayerID(host);
            }

        public void SetPlayerID(PlayerID? newPlayerID)
        {
                if (crRunning_SetPlayerID != null) StopCoroutine(crRunning_SetPlayerID);
            crRunning_SetPlayerID = StartCoroutine(COROUTINE_SetPlayerID(newPlayerID));
        }
            IEnumerator COROUTINE_SetPlayerID(PlayerID? newPlayerID)
            {
                GiveOwnership(newPlayerID, false, true);
                    while (owner != newPlayerID) yield return null;
            }

        PlayerID? GetHost()
        {
            PlayerID? toReturn = null;

            if (networkManager?.players?.Count > 0) return networkManager?.players?[0];

            return toReturn;
        }

    #endregion
}