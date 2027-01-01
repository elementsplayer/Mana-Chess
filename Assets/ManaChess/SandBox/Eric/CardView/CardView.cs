using System;
using ManaChess.Core;
using ManaChess.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Draws one card, either face up with its name or as a card back.
    /// 画出一张卡，正面显示名字，或只显示卡背。
    /// </summary>
    public sealed class CardView : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image frame;

        private static Color FrameColorOf(CardType type)
        {
            switch (type)
            {
                case CardType.Ability:
                    return Color.wheat;
                
                case CardType.Tactic:
                    return Color.darkRed;
                
                default:
                    throw new ArgumentException($"Unknown card type {type}");
            }
        }

        public void ShowFront(CardData card)
        {
            label.text = card.Name;
            background.color = ColorOf(card.Rarity);
            frame.color = FrameColorOf(card.Type);
        }

        public void ShowBack()
        {
            label.text = string.Empty;
            background.color = Color.gray2;
            frame.color = Color.white;
        }

        private static Color ColorOf(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Common:
                    return Color.darkSeaGreen;
                
                case Rarity.Rare:
                    return Color.lightSkyBlue;
                
                case Rarity.Epic:
                    return Color.mediumPurple;
                
                case Rarity.Legendary:
                    return Color.goldenRod;
                
                default:
                    throw new ArgumentException($"Unknown rarity {rarity}");
            }
        }
    }
}