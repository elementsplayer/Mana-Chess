using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Presentation
{
    public class GameHudManager : MonoBehaviour
    {
        [SerializeField] ModalWindowManager modalWindowManager;        
        [SerializeField] SettingsUI settingsUI;

        [SerializeField] Button settingsBtn;

        void Start()
        {
            settingsBtn.onClick.AddListener(OpenSettings);
            NetworkGameManager.OnPlayerDisconnected += settingsUI.InGameReturnToMainMenu;
        }

        void OpenSettings()
        {
            modalWindowManager.ToggleModalWindow();
            settingsUI.gameObject.SetActive(true);
        }
    }
}
