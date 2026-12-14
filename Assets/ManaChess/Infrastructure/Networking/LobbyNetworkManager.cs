using ManaChess.Core;
using Unity.Netcode;

namespace ManaChess.Infrastructure
{
    public class LobbyNetworkManager : NetworkBehaviour
    {
        ILobbyNetworkEvents lobbyNetworkEvents;

        public void Initialize(ILobbyNetworkEvents events)
        {
            lobbyNetworkEvents = events;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void NotifyPlayerListLoadedServerRpc(bool canStart)
        {
            UpdateHostStartButtonServerRpc(canStart);
        }

        [Rpc(SendTo.Server)]
        void UpdateHostStartButtonServerRpc(bool canStart)
        {
            lobbyNetworkEvents.HandleClientLoadedPlayerList(canStart);
        }
    }
}
