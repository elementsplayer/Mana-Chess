using System;
using System.Collections.Generic;
using ManaChess.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Lets the player pick the promotion piece and reports the chosen move.
    /// 让玩家选择升变成哪种棋子，并回报选中的走法。
    /// </summary>
    public sealed class PromotionPanel : MonoBehaviour
    {
        [SerializeField] private Button queenButton;
        [SerializeField] private Button rookButton;
        [SerializeField] private Button bishopButton;
        [SerializeField] private Button knightButton;

        private IReadOnlyList<Move> choices = Array.Empty<Move>();
        private Action<Move> onChosen;

        private void Awake()
        {
            queenButton.onClick.AddListener(() => Choose(PieceType.Queen));
            rookButton.onClick.AddListener(() => Choose(PieceType.Rook));
            bishopButton.onClick.AddListener(() => Choose(PieceType.Bishop));
            knightButton.onClick.AddListener(() => Choose(PieceType.Knight));
        }

        public void Show(IReadOnlyList<Move> choices, Action<Move> onChosen)
        {
            this.choices = choices;
            this.onChosen = onChosen;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Choose(PieceType type)
        {
            foreach (Move move in choices)
            {
                if (move.PromoteTo == type)
                {
                    Hide();
                    onChosen?.Invoke(move);
                    return;
                }
            }
        }
    }
}