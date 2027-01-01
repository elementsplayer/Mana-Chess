using ManaChess.Core;
using Unity.Netcode;

namespace ManaChess.Composition
{
    /// <summary>
    /// Minimal turn holder for the debug scenes; the real one is Jin Fong's TurnManager.
    /// 测试场景用的简易回合；正式版是 Jin Fong 的 TurnManager。
    /// </summary>
    public sealed class TurnManager : ITurnQuery
    {
        public Team CurrentTeam { get; set; } = Team.White;
        
        public Team GetLocalTeam()
        {
            if (NetworkManager.Singleton.IsHost)
            {
                return Team.White;
            }
            else
            {
                return Team.Black;
            }
        }
    }
}