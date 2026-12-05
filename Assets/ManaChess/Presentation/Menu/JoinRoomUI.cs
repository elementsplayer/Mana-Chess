using System;
using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class JoinRoomUI : MonoBehaviour
{
    [SerializeField] GameObject mainMenuWrapper;
    [SerializeField] GameObject multiplayerWrapper;
    [SerializeField] TMP_InputField roomCodeField;
    [SerializeField] Button joinRoomByCodeBtn;
    [SerializeField] GameObject availableRoomsContainer;
    [SerializeField] Button refreshBtn;
    [SerializeField] Button returnBtn;
    [SerializeField] GameObject roomContainerPrefab;

    string joinCode;
    ISession session;

    //--- General Functions ---
    void Start()
    {
        joinRoomByCodeBtn.onClick.AddListener(JoinRoomByCode);
        refreshBtn.onClick.AddListener(UpdateRoomList);
        returnBtn.onClick.AddListener(ReturnToMainMenu);
        roomCodeField.onEndEdit.AddListener((value) =>
        {
            joinCode = value;
        });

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
        multiplayerWrapper.SetActive(false);
        mainMenuWrapper.SetActive(true);
        
    }

    //--- Join Room Functions ---
    async void JoinRoomByCode()
    {
        try
        {
            session = await MultiplayerService.Instance.JoinSessionByCodeAsync(joinCode);
            Debug.Log($"join room by code successful. Room Name: {session.Name}");            
        }
        catch (Exception)
        {
            Debug.Log("Error: Session not found.");
            roomCodeField.text = string.Empty;
        }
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
            Debug.Log("No public room available currently.");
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

    async void JoinRoomByBrowsing(string id)
    {
        try
        {
            session = await MultiplayerService.Instance.JoinSessionByIdAsync(id);
            Debug.Log($"join room by code successful. Room Name: {session.Name}");            
        }
        catch (Exception)
        {
            Debug.Log("Error: Session not found.");
        }
    }
}
