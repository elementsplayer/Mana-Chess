using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] PlayerProfileUI playerProfileUI;
    [SerializeField] SettingsUI settingsUI;

    [SerializeField] Button profileBtn;
    [SerializeField] Button settingsBtn;
    [SerializeField] Button quitBtn;

    void Start()
    {
        profileBtn.onClick.AddListener(playerProfileUI.TransitionToProfileUI);
        settingsBtn.onClick.AddListener(settingsUI.TransitionToSettingsUI);
        quitBtn.onClick.AddListener(QuitGame);
    }

    void QuitGame()
    {
        // shutdown session & netcode
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
