using UnityEngine;
using UnityEngine.EventSystems;

namespace ManaChess.Sandbox
{
    /// <summary>
    /// Slides a hand into view while the pointer is over it and tucks it away afterwards.
    /// 鼠标移到手牌上时滑出来，离开后缩回去。
    /// </summary>
    public sealed class CardSlide : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private RectTransform body;
        [SerializeField] private float speed = 800f;

        private float raisedY;
        private float targetY;

        public void SetRaise(float y)
        {
            raisedY = y;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            targetY = raisedY;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetY = 0f;
        }

        private void Update()
        {
            Vector2 position = body.anchoredPosition;
            position.y = Mathf.MoveTowards(position.y, targetY, speed * Time.unscaledDeltaTime);
            body.anchoredPosition = position;
        }
    }
}