using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] NetworkManager networkManagerPrefab;
    PlayerDataManager playerDataManager;
    [SerializeField] PlayerProfileUI playerProfileUI;
    [SerializeField] SettingsUI settingsUI;
    [SerializeField] CreateRoomUI createRoomUI;
    [SerializeField] JoinRoomUI joinRoomUI;

    [SerializeField] Button profileBtn;
    [SerializeField] Button settingsBtn;
    [SerializeField] Button quitBtn;
    [SerializeField] Button hostBtn;
    [SerializeField] Button joinBtn;

    PlayerData data;

    async void Awake()
    {
        // initialize multiplayer services
        try
        {
            await UnityServices.InitializeAsync();
            
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                Debug.Log($"sign in anomymously succeeded! player id: {AuthenticationService.Instance.PlayerId}");                
            }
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
        playerDataManager = FindAnyObjectByType<PlayerDataManager>();

        profileBtn.onClick.AddListener(playerProfileUI.TransitionToProfileUI);
        settingsBtn.onClick.AddListener(settingsUI.TransitionToSettingsUI);
        hostBtn.onClick.AddListener(createRoomUI.TransitionToHostGame);
        joinBtn.onClick.AddListener(joinRoomUI.TransitionToJoinRoom);
        quitBtn.onClick.AddListener(QuitGame);

        data = playerDataManager.GetData();
    }

    // void OnEnable()
    // {
    //     if (playerDataManager == null)
    //     {
    //         playerDataManager = FindAnyObjectByType<PlayerDataManager>();
    //         Debug.Log(playerDataManager == null);
    //         Debug.Log("666");
    //     }        
    // }

    void QuitGame()
    {
        // shutdown session & netcode
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public Dictionary<string, PlayerProperty> PlayerPropertyHelper()
    {
        return new Dictionary<string, PlayerProperty>
        {
            {
                "PlayerName",
                new PlayerProperty(data.playerName, VisibilityPropertyOptions.Member)
            }
        };
    }
}
