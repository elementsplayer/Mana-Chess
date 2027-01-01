namespace ManaChess.Core
{
    public interface ILobbyNetworkEvents
    {
        void HandleClientLoadedPlayerList (bool canStart);
    }
}