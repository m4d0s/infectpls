using UnityEngine;
using UnityEngine.Audio;
using System;
using System.Text;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;
    
    [Header("Audio Settings")]
    public AudioMixer audioMixer;
    public string masterVolumeParam = "Master";
    public string musicVolumeParam = "Music";
    public string sfxVolumeParam = "SFX";
    
    [Header("SFX Sounds")]
    public AudioClip uiClick;
    public AudioClip uiHover;
    public AudioClip uiError;
    public AudioClip uiSuccess;
    public AudioClip approveSound;
    public AudioClip rejectSound;
    public AudioClip mistakeSound;
    
    private AudioSource sfxSource;
    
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
            LogManager.Log("SettingsManager инициализирован", "SettingsManager");
        }
        else
        {
            var allManagers = FindObjectsByType<SettingsManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int activeCount = 0;
            int inactiveCount = 0;
            
            foreach (var manager in allManagers)
            {
                if (manager.enabled)
                    activeCount++;
                else
                    inactiveCount++;
            }
            
            LogManager.LogWarning($"Найден дубликат! Всего экземпляров: {allManagers.Length} (активных компонентов: {activeCount}, неактивных: {inactiveCount})", "SettingsManager");
            // НЕ уничтожаем дубликаты - оставляем предупреждение
        }
    }
    
    private void InitializeSettings()
    {
        availableResolutions = Screen.resolutions;
        
        // Инициализируем AudioSource для SFX
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();
        
        // Настраиваем микшер
        if (audioMixer != null)
        {
            var sfxGroup = audioMixer.FindMatchingGroups("SFX");
            if (sfxGroup.Length > 0)
                sfxSource.outputAudioMixerGroup = sfxGroup[0];
        }
        
        LoadSettings();
        ApplyCurrentSettings();
        LogManager.Log("Настройки инициализированы и применены", "SettingsManager");
    }
    
    public void SetFullscreen(bool isFullscreen)
    {
        fullscreen = isFullscreen;
        Screen.fullScreen = fullscreen;
        LogManager.Log($"Полноэкранный режим: {fullscreen}", "SettingsManager");
    }
    
    public void SetResolution(int index)
    {
        if (index >= 0 && index < availableResolutions.Length)
        {
            resolutionIndex = index;
            Resolution resolution = availableResolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, fullscreen);
            LogManager.Log($"Разрешение установлено: {resolution.width}x{resolution.height} @ {resolution.refreshRateRatio.value:F0}Hz", "SettingsManager");
        }
    }
    
    private void SetMixerVolume(string paramName, float volume)
    {
        if (audioMixer == null) return;
        
        float dBValue = Mathf.Log10(Mathf.Clamp01(volume)) * 20;
        
        // Пробуем основной параметр
        if (!audioMixer.SetFloat(paramName, dBValue))
        {
            // Если не работает, пробуем запасной вариант с "Volume" в конце
            string fallbackParam = paramName + "Volume";
            audioMixer.SetFloat(fallbackParam, dBValue);
        }
    }
    
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        SetMixerVolume(masterVolumeParam, masterVolume);
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        SetMixerVolume(musicVolumeParam, musicVolume);
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SetMixerVolume(sfxVolumeParam, sfxVolume);
    }
    
    public void SetGraphicsQuality(int quality)
    {
        graphicsQuality = Mathf.Clamp(quality, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(graphicsQuality);
        LogManager.Log($"Качество графики: {QualitySettings.names[graphicsQuality]}", "SettingsManager");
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
        
        LogManager.Log("Настройки сохранены", "SettingsManager");
    }
    
    public void LoadSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", defaultMasterVolume);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", defaultMusicVolume);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSfxVolume);
        graphicsQuality = PlayerPrefs.GetInt("GraphicsQuality", defaultGraphicsQuality);
        fullscreen = PlayerPrefs.GetInt("Fullscreen", defaultFullscreen ? 1 : 0) == 1;
        resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        
        LogManager.Log("Настройки загружены", "SettingsManager");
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
    
    #region SFX Methods
    
    public void PlayUIClick()
    {
        if (uiClick != null && sfxSource != null)
            sfxSource.PlayOneShot(uiClick);
    }
    
    public void PlayUIHover()
    {
        if (uiHover != null && sfxSource != null)
            sfxSource.PlayOneShot(uiHover);
    }
    
    public void PlayUIError()
    {
        if (uiError != null && sfxSource != null)
            sfxSource.PlayOneShot(uiError);
    }
    
    public void PlayUISuccess()
    {
        if (uiSuccess != null && sfxSource != null)
            sfxSource.PlayOneShot(uiSuccess);
    }
    
    public void PlayApproveSound()
    {
        if (approveSound != null && sfxSource != null)
            sfxSource.PlayOneShot(approveSound);
    }
    
    public void PlayRejectSound()
    {
        if (rejectSound != null && sfxSource != null)
            sfxSource.PlayOneShot(rejectSound);
    }
    
    public void PlayMistakeSound()
    {
        if (mistakeSound != null && sfxSource != null)
            sfxSource.PlayOneShot(mistakeSound);
    }
    
    public void PlayDialogueBeep(AudioClip beepClip, float pitch = 1f, float volume = 1f)
    {
        if (beepClip != null && sfxSource != null)
        {
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(beepClip, volume);
        }
    }
    
    #endregion
}
