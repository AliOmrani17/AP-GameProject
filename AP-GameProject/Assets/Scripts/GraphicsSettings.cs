using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GraphicsSettings : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown displayDropdown;
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown vsyncDropdown;

    Resolution[] resolutions;

    void Start()
    {
        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolution = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option =
                resolutions[i].width + " x " +
                resolutions[i].height;

            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolution = i;
            }
        }

        resolutionDropdown.AddOptions(options);

        LoadSettings();

        resolutionDropdown.value = PlayerPrefs.GetInt("Resolution", currentResolution);
        resolutionDropdown.RefreshShownValue();
    }

    public void ApplySettings()
    {
        SetResolution();
        SetDisplayMode();
        SetQuality();
        SetVsync();
        SaveSettings();
    }

    void SetResolution()
    {
        Resolution resolution = resolutions[resolutionDropdown.value];
        Screen.SetResolution(resolution.width , resolution.height , Screen.fullScreenMode);
    }

    void SetDisplayMode()
    {
        switch (displayDropdown.value)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;

            case 1:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;

            case 2:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    void SetQuality()
    {
        QualitySettings.SetQualityLevel(qualityDropdown.value);
    }

    void SetVsync()
    {
        QualitySettings.vSyncCount = vsyncDropdown.value;
    }

    void SaveSettings()
    {
        PlayerPrefs.SetInt("Resolution", resolutionDropdown.value);
        PlayerPrefs.SetInt("Display", displayDropdown.value);
        PlayerPrefs.SetInt("Quality", qualityDropdown.value);
        PlayerPrefs.SetInt("VSync", vsyncDropdown.value);
        PlayerPrefs.Save();
    }

    void LoadSettings()
    {
        displayDropdown.value =
            PlayerPrefs.GetInt("Display", 0);

        qualityDropdown.value =
            PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel());

        vsyncDropdown.value =
            PlayerPrefs.GetInt("VSync", QualitySettings.vSyncCount);

        SetDisplayMode();
        SetQuality();
        SetVsync();
    }
}
