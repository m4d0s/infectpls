using UnityEngine;
using UnityEngine.Audio;
using System;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;
    
    [Header("Audio Settings")]
    public AudioMixer audioMixer;
    public string masterVolumeParam = "MasterVolume";
    public string musicVolumeParam = "MusicVolume";
    public string sfxVolumeParam = "SFXVolume";
    
    [Header("Default Settings")]
    public float defaultMasterVolume = 1.0f;
    public float defaultMusicVolume = 0.8f;
    public float defaultSfxVolume = 0.9f;
    public int defaultGraphicsQuality = 2;
    public bool defaultFullscreen = true;
    
    [Header("Current Settings")]
    public float masterVolume = 1.0f;
    public float musicVolume = 0.8f;
    public float sfxVolume = 0.9f;
    public int graphicsQuality = 2;
    public bool fullscreen = true;
    public int resolutionIndex = 0;
    
    private Resolution[] availableResolutions;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializeSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeSettings()
    {
        availableResolutions = Screen.resolutions;
        LoadSettings();
        ApplyCurrentSettings();
    }
    
    public void SetFullscreen(bool isFullscreen)
    {
        fullscreen = isFullscreen;
        Screen.fullScreen = fullscreen;
        Debug.Log($"Полноэкранный режим: {fullscreen}");
    }
    
    public void SetResolution(int index)
    {
        if (index >= 0 && index < availableResolutions.Length)
        {
            resolutionIndex = index;
            Resolution resolution = availableResolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, fullscreen);
            Debug.Log($"Разрешение установлено: {resolution.width}x{resolution.height} @ {resolution.refreshRateRatio.value:F0}Hz");
        }
    }
    
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        if (audioMixer != null)
        {
            audioMixer.SetFloat(masterVolumeParam, Mathf.Log10(masterVolume) * 20);
            Debug.Log($"Основная громкость: {masterVolume:F2}");
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (audioMixer != null)
        {
            audioMixer.SetFloat(musicVolumeParam, Mathf.Log10(musicVolume) * 20);
            Debug.Log($"Громкость музыки: {musicVolume:F2}");
        }
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (audioMixer != null)
        {
            audioMixer.SetFloat(sfxVolumeParam, Mathf.Log10(sfxVolume) * 20);
            Debug.Log($"Громкость эффектов: {sfxVolume:F2}");
        }
    }
    
    public void SetGraphicsQuality(int quality)
    {
        graphicsQuality = Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(graphicsQuality);
        Debug.Log($"Качество графики: {QualitySettings.names[graphicsQuality]}");
    }
    
    public void ApplyCurrentSettings()
    {
        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        SetGraphicsQuality(graphicsQuality);
        SetFullscreen(fullscreen);
        SetResolution(resolutionIndex);
    }
    
    public void ApplySettings(SaveData saveData)
    {
        SetMasterVolume(saveData.masterVolume);
        SetMusicVolume(saveData.musicVolume);
        SetSFXVolume(saveData.sfxVolume);
        SetGraphicsQuality(saveData.graphicsQuality);
        SetFullscreen(saveData.fullscreen);
        SetResolution(saveData.resolutionIndex);
    }
    
    public void ResetToDefaults()
    {
        SetMasterVolume(defaultMasterVolume);
        SetMusicVolume(defaultMusicVolume);
        SetSFXVolume(defaultSfxVolume);
        SetGraphicsQuality(defaultGraphicsQuality);
        SetFullscreen(defaultFullscreen);
        
        if (availableResolutions.Length > 0)
        {
            SetResolution(availableResolutions.Length - 1); // Самое высокое разрешение
        }
    }
    
    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("GraphicsQuality", graphicsQuality);
        PlayerPrefs.SetInt("Fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.Save();
        
        Debug.Log("Настройки сохранены");
    }
    
    public void LoadSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", defaultMasterVolume);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", defaultMusicVolume);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSfxVolume);
        graphicsQuality = PlayerPrefs.GetInt("GraphicsQuality", defaultGraphicsQuality);
        fullscreen = PlayerPrefs.GetInt("Fullscreen", defaultFullscreen ? 1 : 0) == 1;
        resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        
        Debug.Log("Настройки загружены");
    }
    
    public Resolution[] GetAvailableResolutions()
    {
        return availableResolutions;
    }
    
    public string GetResolutionString(int index)
    {
        if (index >= 0 && index < availableResolutions.Length)
        {
            Resolution res = availableResolutions[index];
            return $"{res.width} x {res.height} @ {res.refreshRateRatio.value:F0}Hz";
        }
        return "Неизвестное разрешение";
    }
    
    public string GetCurrentResolutionString()
    {
        return GetResolutionString(resolutionIndex);
    }
    
    public string GetGraphicsQualityString()
    {
        if (graphicsQuality >= 0 && graphicsQuality < QualitySettings.names.Length)
        {
            return QualitySettings.names[graphicsQuality];
        }
        return "Неизвестное качество";
    }
}
