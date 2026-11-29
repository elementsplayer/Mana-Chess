using ManaChess.Domain;
using UnityEngine;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Wires the debug scene: creates the engine objects and hands the view its query.
    /// 负责除错场景的接线：建立引擎物件，再把 query 交给画面。
    /// </summary>
    public sealed class EngineDebugInstaller : MonoBehaviour
    {
        [SerializeField] private EngineDebugView view;

        private BoardState board;

        private void Start()
        {
            board = StandardSetup.Create();
            view.Initialize(new BoardQuery(board));
        }
    }
}