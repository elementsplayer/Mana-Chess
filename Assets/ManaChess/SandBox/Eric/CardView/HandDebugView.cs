using System.Collections.Generic;
using ManaChess.Domain;
using UnityEngine;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Draws one hand of cards, face up for the local player and face down for the opponent.
    /// 画出一副手牌，自己的正面朝上，对方的只显示卡背。
    /// </summary>
    public sealed class HandDebugView : MonoBehaviour
    {
        [SerializeField] private CardView cardPrefab;
        [SerializeField] private Transform container;
        [SerializeField] private bool faceUp;
        [SerializeField] private float raiseY = 90f;

        private readonly List<CardView> views = new List<CardView>();

        public void Show(IReadOnlyList<CardData> cards)
        {
            while (views.Count < cards.Count)
            {
                CardView view = Instantiate(cardPrefab, container);
                view.GetComponent<CardSlide>().SetRaise(raiseY);
                views.Add(view);
            }

            for (int i = 0; i < cards.Count; i++)
            {
                if (faceUp)
                {
                    views[i].ShowFront(cards[i]);
                }
                else
                {
                    views[i].ShowBack();
                }
            }
        }
    }
}