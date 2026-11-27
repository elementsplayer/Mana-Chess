using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] PlayerProfile playerProfile;

    [SerializeField] Button profileBtn;
    [SerializeField] Button quitBtn;

    void Start()
    {
        profileBtn.onClick.AddListener(playerProfile.TransitionToProfileUI);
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
