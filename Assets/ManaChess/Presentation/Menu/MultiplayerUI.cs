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

    [SerializeField] TMP_InputField roomNameField;
    [SerializeField] TMP_InputField roomCodeField;
    [SerializeField] Button createRoomBtn;
    [SerializeField] Button copyCodeBtn;
    [SerializeField] TMP_Text copyCodeBtnLabel;
    [SerializeField] Toggle privateRoomToggle;

    ISession session;
    string roomName;
    bool isRoomPrivate = true;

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
        roomNameField.onEndEdit.AddListener((text) =>
        {
            roomName = text;
        });
        privateRoomToggle.onValueChanged.AddListener((value) =>
        {
            isRoomPrivate = value;
        });
    }

    async void CreateRoom()
    {
        if (string.IsNullOrEmpty(roomName))
        {
            Debug.Log("Invalid room name.");
            return;
        }

        await CreateSession(roomName, isRoomPrivate);

        roomNameField.interactable = false;
        createRoomBtn.interactable = true;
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
}