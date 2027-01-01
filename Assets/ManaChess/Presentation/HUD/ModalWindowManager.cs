using UnityEngine;

namespace ManaChess.Presentation
{
    public class ModalWindowManager : MonoBehaviour
    {
        bool isActive = false;

        public void ToggleModalWindow()
        {
            gameObject.SetActive(!isActive);
            isActive = !isActive;
        }
    }
}
