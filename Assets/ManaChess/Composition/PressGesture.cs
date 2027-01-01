using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ManaChess.Composition
{
    /// <summary>
    /// Turns pointer input into a click or a long press; knows nothing about chess.
    /// 把滑鼠/触控输入判断成「点击」或「长按」；不认识象棋。
    /// </summary>
    public sealed class PressGesture : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float longPressSeconds = 0.3f;

        private bool isPressed;
        private bool isLongPress;
        private float pressStartTime;

        public event Action Clicked;
        public event Action LongPressStarted;
        public event Action LongPressEnded;

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            isLongPress = false;
            pressStartTime = Time.unscaledTime;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!isPressed)
            {
                return;
            }
            
            isPressed = false;
            if (isLongPress)
            {
                LongPressEnded?.Invoke();
            }
            else
            {
                Clicked?.Invoke();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isPressed)
            {
                return;
            }
            
            isPressed = false;
            if (isLongPress)
            {
                LongPressEnded?.Invoke();
            }
        }

        private void Update()
        {
            if (!isPressed || isLongPress)
            {
                return;
            }

            if (Time.unscaledTime - pressStartTime >= longPressSeconds)
            {
                isLongPress = true;
                LongPressStarted?.Invoke();
            }
        }
    }
}