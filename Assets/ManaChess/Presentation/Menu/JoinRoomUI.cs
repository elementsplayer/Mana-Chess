using System;
using System.Threading.Tasks;
using ManaChess.Infrastructure;
using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class JoinRoomUI : MonoBehaviour
{
    [SerializeField] GameObject mainMenuWrapper;
    [SerializeField] GameObject multiplayerWrapper;
    [SerializeField] CreateRoomUI createRoomUI;
    [SerializeField] GameObject playerListPanel;
    [SerializeField] ToastManager toastManager;
    [SerializeField] LobbyNetworkManager lobbyNetworkManager;

    [SerializeField] TMP_InputField roomCodeField;
    [SerializeField] Button joinRoomByCodeBtn;
    [SerializeField] GameObject availableRoomsContainer;
    [SerializeField] Button refreshBtn;
    [SerializeField] Button joinRoomPanelReturnBtn;
    [SerializeField] GameObject roomContainerPrefab;
    [SerializeField] Button startGameBtn;
    [SerializeField] Button quitRoomBtn;
    [SerializeField] Button playerListPanelReturnBtn;
    [SerializeField] TMP_Text playerNameText;

    string joinCode;
    ISession session;
    JoinSessionOptions joinOptions = new JoinSessionOptions();
    string roomEmptyText = "Room is not created.";
    bool isKickedOut = false;
    CanvasGroup canvasGroup;

    //--- General Functions ---
    void Start()
    {
        joinRoomByCodeBtn.onClick.AddListener(JoinRoomByCode);
        refreshBtn.onClick.AddListener(UpdateRoomList);
        joinRoomPanelReturnBtn.onClick.AddListener(ReturnToMainMenu);
        playerListPanelReturnBtn.onClick.AddListener(ReturnToMainMenu);
        quitRoomBtn.onClick.AddListener(ReturnToJoinRoom);
        roomCodeField.onEndEdit.AddListener((value) =>
        {
            joinCode = value;
        });

        joinOptions = new JoinSessionOptions
        {
          PlayerProperties = mainMenuWrapper.GetComponent<MainMenuManager>().PlayerPropertyHelper()  
        };
        canvasGroup = gameObject.GetComponent<CanvasGroup>();

        UpdateRoomList();
    }

    public void TransitionToJoinRoom()
    {
        multiplayerWrapper.SetActive(true);
        gameObject.SetActive(true);
        mainMenuWrapper.SetActive(false);
    }

    async void ReturnToMainMenu()
    {
        await QuitSession();

        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
        }

        gameObject.SetActive(false);
        multiplayerWrapper.SetActive(false);
        mainMenuWrapper.SetActive(true);
    }

    async void ReturnToJoinRoom()
    {
        await QuitSession();

        gameObject.SetActive(true);
    }

    async Task QuitSession()
    {
        if (session != null)
        {
            session.RemovedFromSession -= HandleRemovedFromSession;              
        }

        if (!isKickedOut && session != null)
        {
            await session.LeaveAsync();
            toastManager.ShowToast("Success", "Left the room.");            
        }

        session = null;
        isKickedOut = false;
        playerListPanel.SetActive(false);
        startGameBtn.gameObject.SetActive(true);
        quitRoomBtn.gameObject.SetActive(false);
        playerNameText.text = roomEmptyText;
    }

    void OnDestroy()
    {
        if (session != null)
        {
            session.RemovedFromSession -= HandleRemovedFromSession;               
        }
    }
    

    //--- Join Room Functions ---
    async void JoinRoomByCode()
    {
        canvasGroup.blocksRaycasts = false;

        try
        {
            session = await MultiplayerService.Instance.JoinSessionByCodeAsync(joinCode, joinOptions);
            OnJoinRoom();       
        }
        catch (Exception)
        {
            toastManager.ShowToast("Error", "Room not found.");
            roomCodeField.text = string.Empty;
        }
        finally
        {
            canvasGroup.blocksRaycasts = true;            
        }
    }

    async void JoinRoomByBrowsing(string id)
    {
        canvasGroup.blocksRaycasts = false;

        try
        {
            session = await MultiplayerService.Instance.JoinSessionByIdAsync(id, joinOptions);    
            OnJoinRoom();      
        }
        catch (Exception)
        {
            toastManager.ShowToast("Error", "Room not found.");
        }
        finally
        {
            canvasGroup.blocksRaycasts = true;            
        }
    }

    void OnJoinRoom()
    {
        if (toastManager != null)
        {
            toastManager.ShowToast("Success", $"Joined room {session.Name}");            
        }

        gameObject.SetActive(false);
        playerListPanel.SetActive(true);
        startGameBtn.gameObject.SetActive(false);
        quitRoomBtn.gameObject.SetActive(true);

        createRoomUI.UpdatePlayerList(session);
        lobbyNetworkManager.NotifyPlayerListLoadedServerRpc(true);

        session.RemovedFromSession += HandleRemovedFromSession;
    }

    async void UpdateRoomList()
    {
        foreach (Transform child in availableRoomsContainer.transform)
        {
            Destroy(child.gameObject);
        }

        var queryOptions = new QuerySessionsOptions
        {
          Count = 10  
        };
        var results = await MultiplayerService.Instance.QuerySessionsAsync(queryOptions);

        if (results.Sessions.Count == 0)
        {
            toastManager.ShowToast("Warning", "No public room available.");
            return;
        }

        foreach (var session in results.Sessions)
        {
            GameObject roomContainer = Instantiate(roomContainerPrefab, availableRoomsContainer.transform);

            Transform roonName = roomContainer.transform.GetChild(0);
            roonName.GetComponent<TextMeshProUGUI>().text = session.Name;

            Transform joinRoom = roomContainer.transform.GetChild(2);
            Button joinRoomBtn = joinRoom.GetComponent<Button>();
            joinRoomBtn.onClick.AddListener(() => JoinRoomByBrowsing(session.Id));
        }
    }

    void HandleRemovedFromSession()
    {
        toastManager.ShowToast("Warning", "You were removed from the room by the host.");
        isKickedOut = true;
        ReturnToJoinRoom();
    }
}