namespace ManaChess.Core
{
    
    /// <summary>
    /// black and white team
    /// 黑白两方
    /// </summary>
    
    public enum Team
    {
        White = 0,
        Black = 1
    }
    
    /// <summary>
    /// Type of piece
    /// 棋种
    /// </summary>
    public enum PieceType
    {
        Pawn = 0,
        Knight = 1,
        Bishop = 2,
        Rook = 3,
        Queen = 4,
        King = 5
    }
    
    /// <summary>
    /// Card rarity
    /// 卡牌稀有度
    /// </summary>
    public enum Rarity
    {
        Common = 0,
        Rare = 1,
        Epic = 2,
        Legendary = 3
    }
    
    /// <summary>
    /// Ability cards target a piece， tactic cards change global rules
    /// Ability 卡作用于棋子；Tactic 卡改变全局规则。
    /// </summary>
    
    public enum CardType
    {
        Ability = 0,  
        Tactic = 1
    }
    
    /// <summary>
    ///  Move kind
    /// 移动方式
    /// </summary>
    
    public enum MoveKind
    {
        Normal = 0, 
        Capture = 1, 
        Castle = 2, 
        EnPassant = 3
    }
    
    /// <summary>
    ///  Game current result
    /// 游戏当前状态
    /// </summary>
     
    public enum GameResult
    {
        Ongoing = 0,
        WhiteWins = 1,
        BlackWins = 2,
        Draw = 3
    }
    
    /// <summary>
    /// Why the game ended
    /// 比赛结束的原因
    /// </summary>
    public enum GameEndReason
    {
        KingCaptured = 0,
        Checkmate = 1,
        Stalemate = 2,
        Resign = 3
    }
}