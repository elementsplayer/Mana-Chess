using System.Collections.Generic;
using System.Text;
using ManaChess.Application;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Shows the move history as numbered coordinate notation in the debug scene.
    /// 在除错场景中，以编号坐标记谱显示走法纪录。
    /// </summary>
    public sealed class HistoryDebugView : MonoBehaviour
    {
        [SerializeField] private TMP_Text historyLabel;
        [SerializeField] private ScrollRect scrollRect;

        // core function to show a simple log string (how they move)
        // exp. (0,0) -> (8,0) = a1a8
        public void Show(IReadOnlyList<MoveRecord> records)
        {
            var builder = new StringBuilder();

            foreach (MoveRecord record in records)
            {
                string text = MoveNotation.ToText(record.Move);
                if (record.Ply % 2 != 0)
                {
                    builder.Append($"{record.MoveNumber}. {text}");
                }
                else
                {
                    builder.Append(" ").Append(text).AppendLine();
                }
            }

            historyLabel.text = builder.ToString();
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
            {
                scrollRect.verticalNormalizedPosition = 0;
            }
        }
    }
}