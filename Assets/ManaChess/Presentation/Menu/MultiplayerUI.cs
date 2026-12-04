using UnityEngine;
using Unity.Services.Multiplayer;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using Unity.Services.Core;
using Unity.Services.Authentication;
using System;
using Unity.Netcode;

public class MultiplayerUI : MonoBehaviour
{
    [SerializeField] NetworkManager networkManagerPrefab;

    [SerializeField] GameObject mainMenuWrapper;
    [SerializeField] GameObject createRoomPanel;
    [SerializeField] Button returnBtn;
    [SerializeField] TMP_InputField roomNameField;
    [SerializeField] TMP_InputField roomCodeField;
    [SerializeField] Button createRoomBtn;
    [SerializeField] Button copyCodeBtn;
    [SerializeField] TMP_Text copyCodeBtnLabel;
    [SerializeField] Toggle privateRoomToggle;
    [SerializeField] TMP_Text playerNameText;
    [SerializeField] Button kickPlayerBtn;
    [SerializeField] Button startGameBtn;

    ISession session;
    string roomName;
    bool isRoomPrivate = true;
    string roomEmptyText = "Session is not created.";
    ulong secondPlayerID;

    //--- Basic Functions ---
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
        createRoomBtn.onClick.AddListener(CreateRoom);
        copyCodeBtn.onClick.AddListener(CopyCode);
        returnBtn.onClick.AddListener(ReturnToMainMenu);
        roomNameField.onEndEdit.AddListener((text) =>
        {
            roomName = text;
        });
        privateRoomToggle.onValueChanged.AddListener((value) =>
        {
            isRoomPrivate = value;
        });
    }

    public void TransitionToHostGame()
    {
        gameObject.SetActive(true);
        createRoomPanel.SetActive(true);
        mainMenuWrapper.SetActive(false);
    }

    async void ReturnToMainMenu()
    {
        // try to fix the little warning?
        if (session != null)
        {
            await session.LeaveAsync();
            session = null;
            Debug.Log("left session successful");
        }

        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
        }

        gameObject.SetActive(false);
        mainMenuWrapper.SetActive(true);
        roomNameField.text = string.Empty;
        roomNameField.interactable = true;
        createRoomBtn.interactable = true;
        copyCodeBtn.interactable = false;
        privateRoomToggle.isOn = true;
        playerNameText.text = roomEmptyText;
        startGameBtn.interactable = false;
    }

    //--- Host functions ---
    async void CreateRoom()
    {
        if (string.IsNullOrEmpty(roomName))
        {
            Debug.Log("Invalid room name.");
            return;
        }

        await CreateSession(roomName, isRoomPrivate);
        UpdatePlayerList();

        roomNameField.interactable = false;
        createRoomBtn.interactable = false;
        roomCodeField.text = session.Code;
        copyCodeBtn.interactable = true;
    }

    async Task CreateSession(string name, bool IsPrivate)
    {
        var options = new SessionOptions
        {
            MaxPlayers = 2,
            Name = name,
            IsPrivate = IsPrivate
        }.WithRelayNetwork();

        session = await MultiplayerService.Instance.CreateSessionAsync(options);
        Debug.Log($"Session {session.Id} created. Join code: {session.Code} Session Name: {session.Name} Is Private: {session.IsPrivate}");
    }

    async void CopyCode()
    {
        string code = roomCodeField.text;
        GUIUtility.systemCopyBuffer = code;
        Debug.Log($"Copied to clipboard: {code}");

        SwitchCopyState(false, "COPIED");
        await Task.Delay(3000);
        SwitchCopyState(true, "COPY");
    }

    void SwitchCopyState(bool isInteractable, string labelText)
    {
        copyCodeBtn.interactable = isInteractable;
        copyCodeBtnLabel.text = labelText;
    }

    void UpdatePlayerList()
    {
        playerNameText.text = "";

        foreach(var clientPair in NetworkManager.Singleton.ConnectedClients)
        {
            var clientID = clientPair.Key;
            var client = clientPair.Value;
            Player player = client.PlayerObject.GetComponent<Player>();
            string playerName = player.playerName.Value.ToString();

            Debug.Log($"client ID: {clientID} Name: {playerName}");

            playerNameText.text += $"{playerName}\n";
        }

        bool isSecondPlayerJoined = NetworkManager.Singleton.ConnectedClients.Count == 2;
        kickPlayerBtn.interactable = isSecondPlayerJoined;
        startGameBtn.interactable = isSecondPlayerJoined;
    }

    void RemovePlayer()
    {
        
    }
}