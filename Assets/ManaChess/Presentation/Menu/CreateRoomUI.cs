using UnityEngine;
using Unity.Services.Multiplayer;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using Unity.Netcode;
using UnityEngine.SceneManagement;
using ManaChess.Core;
using ManaChess.Infrastructure;
using UnityEditorInternal;

public class CreateRoomUI : MonoBehaviour, ILobbyNetworkEvents
{
    [SerializeField] ToastManager toastManager;
    [SerializeField] LobbyNetworkManager lobbyNetworkManager;
    [SerializeField] GameObject mainMenuWrapper;
    [SerializeField] GameObject multiplayerWrapper;
    [SerializeField] GameObject playerListPanel;

    [SerializeField] TMP_InputField roomNameField;
    [SerializeField] TMP_InputField roomCodeField;
    [SerializeField] Button createRoomBtn;
    [SerializeField] Button copyCodeBtn;
    [SerializeField] TMP_Text copyCodeBtnLabel;
    [SerializeField] Toggle privateRoomToggle;
    [SerializeField] TMP_Text playerNameText;
    [SerializeField] Button kickPlayerBtn;
    [SerializeField] Button startGameBtn;
    [SerializeField] Button returnBtn;

    ISession session;
    string roomName;
    bool isRoomPrivate = true;
    string roomEmptyText = "Room is not created.";
    string secondPlayerId;
    string playerRemovedId;
    // CanvasGroup canvasGroup;

    //--- Basic Functions ---
    void Start()
    {
        lobbyNetworkManager.Initialize(this);

        createRoomBtn.onClick.AddListener(CreateRoom);
        copyCodeBtn.onClick.AddListener(CopyCode);
        returnBtn.onClick.AddListener(ReturnToMainMenu);
        kickPlayerBtn.onClick.AddListener(RemovePlayer);
        roomNameField.onEndEdit.AddListener((text) =>
        {
            roomName = text;
        });
        privateRoomToggle.onValueChanged.AddListener((value) =>
        {
            isRoomPrivate = value;
        });
        startGameBtn.onClick.AddListener(StartGame);

        // canvasGroup = gameObject.GetComponent<CanvasGroup>();
    }

    public void TransitionToHostGame()
    {
        multiplayerWrapper.SetActive(true);
        gameObject.SetActive(true);
        playerListPanel.SetActive(true);
        mainMenuWrapper.SetActive(false);
    }

    async void ReturnToMainMenu()
    {
        if (session != null)
        {
            await session.AsHost().DeleteAsync();
            session = null;
   
            toastManager.ShowToast("Success", "Left the room.");
        }

        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
        }

        multiplayerWrapper.SetActive(false);
        gameObject.SetActive(false);
        playerListPanel.SetActive(false);
        mainMenuWrapper.SetActive(true);
        roomNameField.text = string.Empty;
        roomNameField.interactable = true;
        roomCodeField.text = string.Empty;
        createRoomBtn.interactable = true;
        copyCodeBtn.interactable = false;
        privateRoomToggle.isOn = true;
        playerNameText.text = roomEmptyText;
        startGameBtn.interactable = false;
        kickPlayerBtn.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (session != null)
        {
            session.PlayerJoined -= HandlePlayerJoined;
            session.PlayerHasLeft -= HandlePlayerLeft;                 
        }
    }

    //--- Host Room functions ---
    async void CreateRoom()
    {
        if (string.IsNullOrEmpty(roomName))
        {
            toastManager.ShowToast("Error", "Invalid room name.");
            return;
        }

        CanvasGroup createRoomUICanvasGroup = gameObject.GetComponent<CanvasGroup>();
        CanvasGroup playerListPanelCanvasGroup = playerListPanel.GetComponent<CanvasGroup>();

        createRoomUICanvasGroup.blocksRaycasts = false;
        playerListPanelCanvasGroup.blocksRaycasts = false;
        await CreateSession(roomName, isRoomPrivate);
        toastManager.ShowToast("Success", "Created room.");

        session.PlayerJoined += HandlePlayerJoined;
        session.PlayerHasLeft += HandlePlayerLeft;

        UpdatePlayerList(session);

        createRoomUICanvasGroup.blocksRaycasts = true;
        playerListPanelCanvasGroup.blocksRaycasts = true;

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
            IsPrivate = IsPrivate,
            PlayerProperties = mainMenuWrapper.GetComponent<MainMenuManager>().PlayerPropertyHelper()
        }.WithRelayNetwork();

        session = await MultiplayerService.Instance.CreateSessionAsync(options);
        // Debug.Log($"Session {session.Id} created. Join code: {session.Code} Session Name: {session.Name} Is Private: {session.IsPrivate}");
    }

    async void CopyCode()
    {
        string code = roomCodeField.text;
        GUIUtility.systemCopyBuffer = code;

        toastManager.ShowToast("Success", $"{code} copied to clipboard.");

        SwitchCopyState(false, "COPIED");
        await Task.Delay(3000);
        SwitchCopyState(true, "COPY");
    }

    void SwitchCopyState(bool isInteractable, string labelText)
    {
        copyCodeBtn.interactable = isInteractable;
        copyCodeBtnLabel.text = labelText;
    }

    public void UpdatePlayerList(ISession session)
    {
        playerNameText.text = "";

        foreach(var player in session.Players)
        {
            string displayName = player.Properties["PlayerName"].Value;

            playerNameText.text += $"{displayName}\n";
        }

        if (session.Players.Count == 2 && session.IsHost)
        {
            kickPlayerBtn.gameObject.SetActive(true);            
        }
        else
        {
            kickPlayerBtn.gameObject.SetActive(false);
        }
    }

    async void RemovePlayer()
    {
        playerRemovedId = secondPlayerId;
        await session.AsHost().RemovePlayerAsync(secondPlayerId);
        toastManager.ShowToast("Success", "Removed player from room.");
        UpdatePlayerList(session);

        await Task.Delay(300);
        UpdatePlayerList(session);
    }

    void StartGame()
    {
        NetworkManager.Singleton.SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }

    //--- Events Handler ---
    void HandlePlayerJoined(string playerId)
    {
        secondPlayerId = playerId;
    }

    void HandlePlayerLeft(string playerId)
    {
        if (playerRemovedId != secondPlayerId)
        {
            toastManager.ShowToast("Warning", "Player has left the room.");            
        }

        secondPlayerId = string.Empty;
        playerRemovedId = string.Empty;

        UpdatePlayerList(session);  
        lobbyNetworkManager.NotifyPlayerListLoadedServerRpc(false);
    }

    public void HandleClientLoadedPlayerList(bool canStart)
    {
        startGameBtn.interactable = canStart;
        UpdatePlayerList(session);
    }
}