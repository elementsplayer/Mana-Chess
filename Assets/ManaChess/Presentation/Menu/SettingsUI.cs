using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManaChess.Presentation;
using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] GameObject mainMenuWrapper;
    [SerializeField] AudioMixer gameAudioMixer;
    [SerializeField] ToastManager toastManager;
    [SerializeField] ModalWindowManager modalWindowManager;

    [SerializeField] Button returnBtn;
    [SerializeField] Button resetBtn;
    [SerializeField] Button resumeBtn;
    [SerializeField] Button exitToDesktopBtn;

    [SerializeField] TMP_Dropdown displayModeDropdown;
    [SerializeField] TMP_Dropdown resolutionDropdown;
    [SerializeField] Slider maxFrameRateSlider;
    [SerializeField] TMP_Text maxFrameRateLabel;
    [SerializeField] Toggle vsyncToggle;

    [SerializeField] Slider masterVolSlider;
    [SerializeField] Slider musicVolSlider;
    [SerializeField] Slider sfxVolSlider;
    [SerializeField] Toggle muteToggle;
    [SerializeField] TMP_Text masterVolLabel;
    [SerializeField] TMP_Text musicVolLabel;
    [SerializeField] TMP_Text sfxVolLabel;

    PlayerDataManager playerDataManager;
    PlayerData data;
    bool isInGame = false;
    List<Resolution> resolutionList = new List<Resolution>();
    bool isVsyncEnabled;
    float masterVolValue;

    //--- Basic Features ---
    void Start()
    {
        if (gameObject.scene.name == "GameScene")
        {
            isInGame = true;
            resumeBtn.gameObject.SetActive(true);
            exitToDesktopBtn.gameObject.SetActive(true);
        }

        if (playerDataManager == null)
        {
            playerDataManager = FindAnyObjectByType<PlayerDataManager>();
        }

        masterVolSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolSlider.onValueChanged.AddListener(SetSfxVolume);
        muteToggle.onValueChanged.AddListener(SetMuted);

        displayModeDropdown.onValueChanged.AddListener(SetDisplayMode);
        resolutionDropdown.onValueChanged.AddListener(ApplyResolutions);
        maxFrameRateSlider.onValueChanged.AddListener(OnMaxFpsSliderChanged);
        vsyncToggle.onValueChanged.AddListener((value) => {
            isVsyncEnabled = value;
            data.isVsyncEnabled = value;
            maxFrameRateSlider.interactable = !value;
            OnMaxFpsSliderChanged(maxFrameRateSlider.value);
        });

        returnBtn.onClick.AddListener(ReturnToMainMenu);
        resetBtn.onClick.AddListener(ResetToDefaults);
        resumeBtn.onClick.AddListener(Resume);
        exitToDesktopBtn.onClick.AddListener(ExitToDesktop);

        LoadData();        
    }

    public void TransitionToSettingsUI()
    {
        mainMenuWrapper.SetActive(false);
        gameObject.SetActive(true);
    }

    void ReturnToMainMenu()
    {
        playerDataManager.SaveData(data);
        ShowToast("Success", "Data saved.");
        gameObject.SetActive(false);

        if (isInGame)
        {
            InGameReturnToMainMenu();
        }
        else
        {
            mainMenuWrapper.SetActive(true);            
        }
    }

    void LoadData()
    {
        data = playerDataManager.GetData();

        SetMasterVolume(data.masterVolume);
        SetMusicVolume(data.musicVolume);
        SetSfxVolume(data.sfxVolume);
        SetMuted(data.muteAllAudio);
        
        SetDisplayMode(data.displayModeIndex);
        displayModeDropdown.value = data.displayModeIndex;
        GenerateResolutions();
        vsyncToggle.isOn = data.isVsyncEnabled;
        maxFrameRateSlider.interactable = !data.isVsyncEnabled;
        OnMaxFpsSliderChanged(data.maxFrameRate);
    }

    void ResetToDefaults()
    {
        string savedName = data.playerName;
        data = new PlayerData();
        data.playerName = savedName;

        playerDataManager.SaveData(data);
        LoadData();
        ShowToast("Success", "Data reset to defaults.");
    }

    void ShowToast(string toastType, string message)
    {
        if (toastManager == null)
        {
            return;
        }

        toastManager.ShowToast(toastType, message);
    }

    // --- Ingame Settings Functions ---
    void Resume()
    {
        playerDataManager.SaveData(data);
        gameObject.SetActive(false);
        modalWindowManager.ToggleModalWindow();   
    }

    public async void InGameReturnToMainMenu()
    {     
        await LeaveSession();

        NetworkGameManager.OnPlayerDisconnected -= InGameReturnToMainMenu;
        SceneManager.LoadScene("MenuScene", LoadSceneMode.Single);
    }

    async void ExitToDesktop()
    {
        await LeaveSession();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    async Task LeaveSession()
    {
        var session = MultiplayerService.Instance.Sessions.Values.First();

        if (session.IsHost)
        {
            Debug.Log("host left and deleted session");
            await session.AsHost().DeleteAsync();
        }
        else
        {
            Debug.Log("client left the session");
        }        

        NetworkManager.Singleton.Shutdown();
    }

    //--- Audio ---
    void SetMasterVolume(float value)
    {
        masterVolValue = value;
        data.masterVolume = value;
        masterVolLabel.text = $"Master Volume: {value}%";
        masterVolSlider.SetValueWithoutNotify(value);
        ApplyMixerVolume("MasterVol", value);
    }

    void SetMusicVolume(float value)
    {
        data.musicVolume = value;
        musicVolLabel.text = $"Music Volume: {value}%";
        musicVolSlider.SetValueWithoutNotify(value);
        ApplyMixerVolume("MusicVol", value);
    }

    void SetSfxVolume(float value)
    {
        data.sfxVolume = value;
        sfxVolLabel.text = $"SFX Volume: {value}%";
        sfxVolSlider.SetValueWithoutNotify(value);
        ApplyMixerVolume("SfxVol", value);
    }

    void SetMuted(bool isMuted)
    {
        data.muteAllAudio = isMuted;
        muteToggle.isOn = isMuted;
        masterVolSlider.interactable = !isMuted;
        musicVolSlider.interactable = !isMuted;
        sfxVolSlider.interactable = !isMuted;

        if (isMuted)
        {
            ApplyMixerVolume("MasterVol", 0.0001f);  
        }
        else
        {
            ApplyMixerVolume("MasterVol", masterVolValue);  
        }

    }

    void ApplyMixerVolume(string paramName, float value)
    {
        float normalized = Mathf.Clamp(value / 100f, 0.0001f, 1f);
        float decibels = Mathf.Log10(normalized) * 20;

        gameAudioMixer.SetFloat(paramName, decibels);
    }

    //--- Display & Graphics ---
    void SetDisplayMode(int modeIndex)
    {
        switch (modeIndex)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
            case 2:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
        }

        data.displayModeIndex = modeIndex;
    }

    void GenerateResolutions()
    {
        int index = 0;
        List<string> options = new List<string>();

        resolutionDropdown.ClearOptions();

        foreach (Resolution res in Screen.resolutions)
        {
            options.Add($"{res.width} x {res.height}");
            resolutionList.Add(res);
            
            if (res.width == data.resolutionWidth && res.height == data.rersolutionHeight)
            {
                index = options.Count - 1;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = index;
        resolutionDropdown.RefreshShownValue();
    }

    void ApplyResolutions(int resIndex)
    {
        Resolution chosenResolution = resolutionList[resIndex];
        Screen.SetResolution(chosenResolution.width, chosenResolution.height, Screen.fullScreenMode);
        data.resolutionWidth = chosenResolution.width;
        data.rersolutionHeight = chosenResolution.height;
    }

    void OnMaxFpsSliderChanged(float maxFps)
    {
        int roundedFps = Mathf.RoundToInt(maxFps / 10) * 10;
        maxFrameRateSlider.SetValueWithoutNotify(roundedFps);
        data.maxFrameRate = roundedFps;

        SetMaxFrameRate(roundedFps);
    }

    void SetMaxFrameRate(int maxFps)
    {
        string labelText = $"Max Fps: {maxFps}";

        if (isVsyncEnabled)
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = -1;
            labelText = "Max Fps: Ignored";
        }
        else
        {
            QualitySettings.vSyncCount = 0;
            
            if (maxFps > 250)
            {
                Application.targetFrameRate = -1;
                labelText = "Max Fps: Unlimited";
            }
            else
            {
                Application.targetFrameRate = maxFps;
            }
        }

        maxFrameRateLabel.text = labelText;
    }
}