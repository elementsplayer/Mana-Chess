using System;
using ManaChess.Core;
using Unity.Netcode;

[Serializable]
public class NetworkGameManager : NetworkBehaviour
{
    IGameNetworkHandler networkHandler;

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
}
