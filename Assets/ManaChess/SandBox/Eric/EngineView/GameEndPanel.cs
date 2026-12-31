using System;
using ManaChess.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Holds the resign, draw and restart buttons and reports which one was pressed.
    /// 管理认输、和棋、重新开始的按钮，并回报按了哪一个。
    /// </summary>
    public sealed class GameEndPanel : MonoBehaviour
    {
        [SerializeField] private Button whiteResignButton;
        [SerializeField] private Button blackResignButton;
        [SerializeField] private Button drawButton;
        [SerializeField] private Button restartButton;

        public void Initialize(Action<Team> onResign, Action onDraw, Action onRestart)
        {
            whiteResignButton.onClick.AddListener(() => onResign(Team.White));
            blackResignButton.onClick.AddListener(() => onResign(Team.Black));
            drawButton.onClick.AddListener(() => onDraw());
            restartButton.onClick.AddListener(() => onRestart());
        }

        public void ShowDraw(bool visible)
        {
            drawButton.gameObject.SetActive(visible);
        }
    }
}