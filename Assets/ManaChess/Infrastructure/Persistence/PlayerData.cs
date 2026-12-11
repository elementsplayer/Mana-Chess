[System.Serializable]
public class PlayerData
{
    // Player Profile
    public string playerName = "Player";

    // Audio Settings
    public float masterVolume = 50f;
    public float musicVolume = 50f;
    public float sfxVolume = 50f;
    public bool muteAllAudio = false;

    // Display Settings
    public int displayModeIndex = 0;
    public int resolutionWidth = 1920;
    public int rersolutionHeight = 1080;
    public int maxFrameRate = 120;
    public bool isVsyncEnabled = true;
}