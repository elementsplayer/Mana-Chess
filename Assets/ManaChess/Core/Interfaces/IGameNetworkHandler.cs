namespace ManaChess.Core
{
    public interface IGameNetworkHandler
    {
        void ApplyMove(MoveCommand command);
    }
}