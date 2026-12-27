using System;
using ManaChess.Core;
using Unity.Netcode;
using UnityEngine;

[Serializable]
public class NetworkGameManager : NetworkBehaviour
{
    IGameNetworkHandler networkHandler;

    public static event Action OnHostDisconnected;
    public static event Action<ulong> OnClientDisconnected;

    public override void OnNetworkSpawn()
    {
        NetworkManager.OnClientDisconnectCallback += HandleClientDisconnected;
    }

    public override void OnNetworkDespawn()
    {
        NetworkManager.OnClientDisconnectCallback -= HandleClientDisconnected;
    }

    void OnApplicationQuit()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }
    }

    // --- Game Functions ---
    public void Initialize(IGameNetworkHandler handler)
    {
        networkHandler = handler;
    }

    public void RequestMove(MoveCommand command)
    {
        RequestMoveRpc(MoveCommandNetData.FromCommand(command));
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    void RequestMoveRpc(MoveCommandNetData netData)
    {
        NotifyClientsToMoveClientRpc(netData);
    }

    [ClientRpc]
    void NotifyClientsToMoveClientRpc(MoveCommandNetData netData)
    {
        networkHandler.ApplyMove(netData.ToCommand());
    }

    // --- Reconnect Functions ---
    void HandleClientDisconnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsListening || NetworkManager.Singleton.ShutdownInProgress)
        {
            return;
        }
        
        if (NetworkManager.Singleton.IsHost && clientId != NetworkManager.Singleton.LocalClientId)
        {
            Debug.Log("you are host and the client disconnected.");
            OnClientDisconnected?.Invoke(clientId);
            return;
        }

        if (!NetworkManager.Singleton.IsHost && (clientId == NetworkManager.ServerClientId || clientId == NetworkManager.Singleton.LocalClientId))
        {
            Debug.Log("wsp");
            OnHostDisconnected?.Invoke();
        }
    }
}
