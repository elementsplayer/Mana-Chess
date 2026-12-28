namespace ManaChess.Domain
{
    /// <summary>
    /// Whether a player may leave their own king in check.
    /// 玩家能不能让自己的王处在被将军的状态。
    /// </summary>
    public enum MoveMode
    {
        Standard = 0,
        Free = 1
    }
}