using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] GameObject mainMenuWrapper;
    [SerializeField] PlayerDataManager playerDataManager;

    [SerializeField] Button returnBtn;
    [SerializeField] Button resetBtn;
    [SerializeField] TMP_Dropdown displayModeDropdown;
    [SerializeField] TMP_Dropdown resolutionDropdown;
    [SerializeField] Slider maxFrameRateScrollbar;
    [SerializeField] TMP_Text maxFrameRateLabel;
    [SerializeField] Toggle vsyncToggle;

    PlayerData data;
    List<Resolution> resolutionList = new List<Resolution>();
    bool isVsyncEnabled;

    void Start()
    {
        LoadData();

        returnBtn.onClick.AddListener(ReturnToMainMenu);
        resetBtn.onClick.AddListener(ResetToDefaults);
        displayModeDropdown.onValueChanged.AddListener(SetDisplayMode);
        resolutionDropdown.onValueChanged.AddListener(ApplyResolutions);
        maxFrameRateScrollbar.onValueChanged.AddListener(OnMaxFpsSliderChanged);

        vsyncToggle.onValueChanged.AddListener((value) => {
            isVsyncEnabled = value;
            data.isVsyncEnabled = value;
            maxFrameRateScrollbar.interactable = !value;
            OnMaxFpsSliderChanged(maxFrameRateScrollbar.value);
        });
    }

    public void TransitionToSettingsUI()
    {
        mainMenuWrapper.SetActive(false);
        gameObject.SetActive(true);
    }

    void ReturnToMainMenu()
    {
        playerDataManager.SaveData(data);

        mainMenuWrapper.SetActive(true);
        gameObject.SetActive(false);
    }

    void LoadData()
    {
        data = playerDataManager.GetData();
        SetDisplayMode(data.displayModeIndex);
        displayModeDropdown.value = data.displayModeIndex;
        GenerateResolutions();
        vsyncToggle.isOn = data.isVsyncEnabled;
        OnMaxFpsSliderChanged(data.maxFrameRate);
    }

    void ResetToDefaults()
    {
        string savedName = data.playerName;
        data = new PlayerData();
        data.playerName = savedName;

        playerDataManager.SaveData(data);
        LoadData();
    }

    // audio functions...

    //--- Display & Graphics---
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
        maxFrameRateScrollbar.SetValueWithoutNotify(roundedFps);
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