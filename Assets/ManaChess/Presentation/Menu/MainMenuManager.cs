using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] PlayerProfileUI playerProfileUI;
    [SerializeField] SettingsUI settingsUI;
    [SerializeField] MultiplayerUI multiplayerUI;

    [SerializeField] Button profileBtn;
    [SerializeField] Button settingsBtn;
    [SerializeField] Button quitBtn;
    [SerializeField] Button hostBtn;

    void Start()
    {
        profileBtn.onClick.AddListener(playerProfileUI.TransitionToProfileUI);
        settingsBtn.onClick.AddListener(settingsUI.TransitionToSettingsUI);
        hostBtn.onClick.AddListener(multiplayerUI.TransitionToHostGame);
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
