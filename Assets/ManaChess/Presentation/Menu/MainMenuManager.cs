using System;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] NetworkManager networkManagerPrefab;
    [SerializeField] PlayerProfileUI playerProfileUI;
    [SerializeField] SettingsUI settingsUI;
    [SerializeField] CreateRoomUI createRoomUI;
    [SerializeField] JoinRoomUI joinRoomUI;

    [SerializeField] Button profileBtn;
    [SerializeField] Button settingsBtn;
    [SerializeField] Button quitBtn;
    [SerializeField] Button hostBtn;
    [SerializeField] Button joinBtn;

    async void Awake()
    {
        // initialize multiplayer services
        try
        {
            await UnityServices.InitializeAsync();

            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"sign in anomymously succeeded! player id: {AuthenticationService.Instance.PlayerId}");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }

        // initialize netcode services
        Instantiate(networkManagerPrefab);
    }

    void Start()
    {
        profileBtn.onClick.AddListener(playerProfileUI.TransitionToProfileUI);
        settingsBtn.onClick.AddListener(settingsUI.TransitionToSettingsUI);
        hostBtn.onClick.AddListener(createRoomUI.TransitionToHostGame);
        joinBtn.onClick.AddListener(joinRoomUI.TransitionToJoinRoom);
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
