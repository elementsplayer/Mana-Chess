using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Presentation
{
    public class GameHudManager : MonoBehaviour
    {
        [SerializeField] ModalWindowManager modalWindowManager;        
        [SerializeField] SettingsUI settingsUI;
        [SerializeField] DisconnectWindowUI disconnectWindowUI;

        [SerializeField] Button settingsBtn;

        void Start()
        {
            settingsBtn.onClick.AddListener(OpenSettings);
            NetworkGameManager.OnHostDisconnected += settingsUI.InGameReturnToMainMenu;
            NetworkGameManager.OnClientDisconnected += disconnectWindowUI.OpenWindow;
        }

        void OpenSettings()
        {
            modalWindowManager.ToggleModalWindow();
            settingsUI.gameObject.SetActive(true);
        }

        // void CloseSettings()
        // {
        //     modalWindowManager.ToggleModalWindow();
        //     settingsUI.gameObject.SetActive(false);            
        // }
    }
}
