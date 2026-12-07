using System;
using System.Linq.Expressions;
using System.Reflection;
using PurrNet;
using UnityEngine;

public class PURRNET_RPC : NetworkBehaviour
{
    static bool debug = false;

    public static PlayerID? localPlayerID => FindAnyObjectByType<NetworkBehaviour>()?.localPlayer;

    public static void UpdateNetwork(Expression<Action> expr, string targetScript, NetworkBehaviour networkID, bool updateSource = false)
    {
        MethodCallExpression call = (MethodCallExpression)expr.Body;

        string methodName = call.Method.Name;
        object[] args = new object[call.Arguments.Count];

        for (int i = 0; i < call.Arguments.Count; i++)
        {
            args[i] = Expression
                .Lambda(call.Arguments[i])
                .Compile()
                .DynamicInvoke();
        }

        if (args.Length == 0)
        {
            RPC_UPDATECLIENTS_TargetMethod(
                networkID,
                targetScript,
                methodName,
                networkID.localPlayer
            );
        }
        else
        {
            RPC_UPDATECLIENTS_TargetMethodWithArguments(
                networkID,
                targetScript,
                methodName,
                args,
                networkID.localPlayer
            );
        }
    }

    [ServerRpc]
    public static void RPC_CALLSERVER_TargetMethod(string targetScriptName, string targetMethodName, object[] args = null)
    {
        FindType(targetScriptName).GetMethod(targetMethodName)?.Invoke(null, args);
    }
    
    [ObserversRpc(requireServer:false)]
    public static void RPC_UPDATECLIENTS_TargetMethod(NetworkBehaviour networkID, string targetScriptName, string targetMethodName, PlayerID? source, bool updateSource = false)
    {
            if ((localPlayerID == source) && (!updateSource)){ if (debug){ Debug.Log("Do Not Update Source!"); } return; }
            if (networkID == null){ if (debug){ Debug.Log("Network ID Not Found!"); } return; }
            if (debug) Debug.Log($"Object: {networkID.gameObject.name}");
        Type targetScriptType = FindType(targetScriptName);
            if (targetScriptType == null){ if (debug){ Debug.Log("Script Type is Null!"); } return; }
            if (debug) Debug.Log($"Looking for component: {targetScriptType}");
            if (debug) Debug.Log($"Looking for method: {targetMethodName}");
        MonoBehaviour targetScript = networkID?.gameObject?.GetComponent(targetScriptType) as MonoBehaviour;
            if (targetScript == null){ if (debug){ Debug.Log("Target Script is Null!"); } return; }
        targetScript?.Invoke(targetMethodName,0);
    }

    [ObserversRpc(requireServer:false)]
    public static void RPC_UPDATECLIENTS_TargetMethodWithArguments(NetworkBehaviour networkID, string targetScriptName, string targetMethodName, object[] args, PlayerID? source, bool updateSource = false)
    {
            if ((localPlayerID == source) && (!updateSource)){ if (debug){ Debug.Log("Do Not Update Source!"); } return; }
            if (networkID == null){ if (debug){ Debug.Log("Network ID Not Found!"); } return; }
            if (debug) Debug.Log($"Object: {networkID.gameObject.name}");
        Type targetScriptType = FindType(targetScriptName);
            if (targetScriptType == null){ if (debug){ Debug.Log("Script Type is Null!"); } return; }
            if (debug) Debug.Log($"Looking for component: {targetScriptType}");
        MonoBehaviour targetScript = networkID?.gameObject?.GetComponent(targetScriptType) as MonoBehaviour;
            if (targetScript == null){ if (debug){ Debug.Log("Target Script is Null!"); } return; }
            if (debug) Debug.Log($"Looking for method: {targetMethodName}");
        MethodInfo targetMethod = targetScript?.GetType()?.GetMethod(targetMethodName);
        targetMethod?.Invoke(targetScript,args);
            if (targetMethod == null){ if (debug){ Debug.Log("Target Method is Null!"); } return; }
    }

    private static Type FindType(string typeName)
    {
        foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type type in asm.GetTypes())
            {
                if (type.ToString() == typeName)
                    return type;
            }
        }

        return null;
    }
}