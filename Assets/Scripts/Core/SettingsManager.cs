using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using System;

/// <summary>
/// Менеджер настроек игры - управляет аудио, графикой и другими настройками
/// </summary>
public class SettingsManager : MonoBehaviour
{
    #region Singleton Pattern
    public static SettingsManager Instance { get; private set; }

    /// <summary>
    /// Получить экземпляр SettingsManager с поиском по сцене
    /// </summary>
    public static SettingsManager GetInstance()
    {
        if (Instance == null)
        {
            // Ищем SettingsManager на сцене даже если он неактивен
            Instance = FindAnyObjectByType<SettingsManager>();
            if (Instance != null)
            {
                Logger.Log("SettingsManager найден через FindAnyObjectByType", "SettingsManager");
            }
        }
        return Instance;
    }

    private void Update()
    {
        // Проверяем окончание трека для переключения на следующий
        if (backgroundMusicSource != null && !backgroundMusicSource.isPlaying && backgroundMusicTracks != null && backgroundMusicTracks.Length > 0)
        {
            PlayNextTrack();
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("SettingsManager инициализирован", "SettingsManager");
            DontDestroyOnLoad(gameObject);
            InitializeSettings();
        }
        else
        {
            Logger.LogWarning("SettingsManager: уничтожен дубликат", "SettingsManager");
            Destroy(gameObject);
        }
    }
    #endregion

    #region Audio Settings
    [Header("Audio Settings")]
    public AudioMixer audioMixer;
    public string masterVolumeParam = "MasterVolume";
    public string musicVolumeParam = "MusicVolume";
    public string sfxVolumeParam = "SFXVolume";
    
    [Header("Background Music")]
    public AudioSource backgroundMusicSource;
    public AudioClip[] backgroundMusicTracks;
    public bool shuffleMusic = true;
    private int currentTrackIndex = 0;
    
    [Header("SFX Sounds")]
    public AudioClip uiClick;
    public AudioClip uiHover;
    public AudioClip uiError;
    public AudioClip uiSuccess;
    public AudioClip approveSound;
    public AudioClip rejectSound;
    public AudioClip mistakeSound;
    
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

    private AudioSource sfxSource;
    private Resolution[] availableResolutions;
    #endregion

    #region UI Settings
    [Header("UI Settings")]
    public GameObject settingsPanel;
    
    [Header("Settings Panels")]
    public GameObject audioSettingsPanel;
    public GameObject graphicsSettingsPanel;
    public GameObject controlsSettingsPanel;
    
    [Header("Audio Settings UI")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public TextMeshProUGUI masterVolumeText;
    public TextMeshProUGUI musicVolumeText;
    public TextMeshProUGUI sfxVolumeText;
    
    [Header("Graphics Settings UI")]
    public TMP_Dropdown graphicsQualityDropdown;
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public TextMeshProUGUI graphicsQualityText;
    public TextMeshProUGUI resolutionText;
    public TextMeshProUGUI fullscreenText;
    
    [Header("Navigation Buttons")]
    public Button audioButton;
    public Button graphicsButton;
    public Button controlsButton;
    
    [Header("Controls Settings UI")]
    public TextMeshProUGUI controlsText;
    
    // Навигация между панелями
    private GameObject previousPanel;
    private GameObject currentPanel;
    private Button backButton;
    
    // Текущая активная панель настроек
    private GameObject activeSettingsPanel;
    #endregion

    #region Initialization
    /// <summary>
    /// Инициализация настроек
    /// </summary>
    private void InitializeSettings()
    {
        availableResolutions = Screen.resolutions;
        
        // Инициализация AudioSource для SFX
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();
        
        // Настройка микшера
        if (audioMixer != null)
        {
            var sfxGroup = audioMixer.FindMatchingGroups("SFX");
            if (sfxGroup.Length > 0)
                sfxSource.outputAudioMixerGroup = sfxGroup[0];
        }
        
        // Инициализация фоновой музыки
        InitializeBackgroundMusic();
        
        LoadSettings();
        ApplyCurrentSettings();
        
        Logger.Log("Настройки инициализированы", "SettingsManager");
    }

    /// <summary>
    /// Инициализация фоновой музыки
    /// </summary>
    private void InitializeBackgroundMusic()
    {
        if (backgroundMusicSource == null)
        {
            backgroundMusicSource = gameObject.AddComponent<AudioSource>();
            backgroundMusicSource.loop = false;
            backgroundMusicSource.playOnAwake = false;
        }
        
        PlayNextTrack();
    }
    #endregion

    #region Volume Control
    /// <summary>
    /// Установка громкости в микшере
    /// </summary>
    private void SetMixerVolume(string paramName, float volume)
    {
        if (audioMixer == null)
        {
            Logger.LogWarning($"AudioMixer не назначен для параметра {paramName}", "SettingsManager");
            return;
        }
        
        float dBValue = Mathf.Log10(Mathf.Clamp01(volume)) * 20;
        
        if (!audioMixer.SetFloat(paramName, dBValue))
        {
            Logger.LogError($"Не удалось установить параметр миксера: {paramName}", "SettingsManager");
        }
        else
        {
            Logger.Log($"Параметр миксера {paramName} установлен: {dBValue:F2} dB", "SettingsManager");
        }
    }

    /// <summary>
    /// Установка основной громкости
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        SetMixerVolume(masterVolumeParam, masterVolume);
        Logger.Log($"Основная громкость установлена: {masterVolume:F2}", "SettingsManager");
    }

    /// <summary>
    /// Установка громкости музыки
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        SetMixerVolume(musicVolumeParam, musicVolume);
        Logger.Log($"Громкость музыки установлена: {musicVolume:F2}", "SettingsManager");
    }

    /// <summary>
    /// Установка громкости SFX
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SetMixerVolume(sfxVolumeParam, sfxVolume);
        Logger.Log($"Громкость SFX установлена: {sfxVolume:F2}", "SettingsManager");
    }
    #endregion

    #region Graphics Settings
    /// <summary>
    /// Установка качества графики (3 уровня: 0=Низкое, 1=Среднее, 2=Высокое)
    /// </summary>
    public void SetGraphicsQuality(int quality)
    {
        graphicsQuality = Mathf.Clamp(quality, 0, 2); // Ограничиваем 3 уровнями
        QualitySettings.SetQualityLevel(graphicsQuality);
        
        Logger.Log($"Качество графики установлено: {quality}", "SettingsManager");
    }

    /// <summary>
    /// Получение названия качества
    /// </summary>
    private string GetQualityName(int quality)
    {
        switch (quality)
        {
            case 0: return "Низкое";
            case 1: return "Среднее";
            case 2: return "Высокое";
            default: return "Неизвестное";
        }
    }

    /// <summary>
    /// Установка полноэкранного режима
    /// </summary>
    public void SetFullscreen(bool isFullscreen)
    {
        fullscreen = isFullscreen;
        Screen.fullScreen = fullscreen;
        Logger.Log($"Полноэкранный режим: {fullscreen}", "SettingsManager");
    }

    /// <summary>
    /// Установка разрешения
    /// </summary>
    public void SetResolution(int index)
    {
        availableResolutions = Screen.resolutions;
        if (index >= 0 && index < availableResolutions.Length)
        {
            resolutionIndex = index;
            Resolution resolution = availableResolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, fullscreen);
            Logger.Log($"Разрешение установлено: {resolution.width}x{resolution.height} @ {resolution.refreshRateRatio.value:F0}Hz", "SettingsManager");
        }
        else
        {
            Logger.LogWarning($"Неверный индекс разрешения: {index}", "SettingsManager");
        }
    }

    /// <summary>
    /// Получение доступных разрешений
    /// </summary>
    public Resolution[] GetAvailableResolutions()
    {
        return Screen.resolutions;
    }

    /// <summary>
    /// Получение строки разрешения
    /// </summary>
    public string GetResolutionString(int index)
    {
        availableResolutions = GetAvailableResolutions();
        if (index >= 0 && index < availableResolutions.Length)
        {
            Resolution res = availableResolutions[index];
            return $"{res.width} x {res.height} @ {res.refreshRateRatio.value:F0}Hz";
        }
        return "Неизвестное разрешение";
    }

    /// <summary>
    /// Получение текущей строки разрешения
    /// </summary>
    public string GetCurrentResolutionString()
    {
        return GetResolutionString(resolutionIndex);
    }

    /// <summary>
    /// Получение строки качества графики
    /// </summary>
    public string GetGraphicsQualityString()
    {
        return GetQualityName(graphicsQuality);
    }
    #endregion

    #region Settings Management
    /// <summary>
    /// Применение текущих настроек
    /// </summary>
    public void ApplyCurrentSettings()
    {
        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        SetGraphicsQuality(graphicsQuality);
        SetFullscreen(fullscreen);
        SetResolution(resolutionIndex);
        
        Logger.Log("Текущие настройки применены", "SettingsManager");
    }

    /// <summary>
    /// Сброс настроек к значениям по умолчанию
    /// </summary>
    public void ResetToDefaults()
    {
        SetMasterVolume(defaultMasterVolume);
        SetMusicVolume(defaultMusicVolume);
        SetSFXVolume(defaultSfxVolume);
        SetGraphicsQuality(defaultGraphicsQuality);
        SetFullscreen(defaultFullscreen);
        
        // Устанавливаем разрешение по умолчанию (самое высокое)
        Resolution[] resolutions = GetAvailableResolutions();
        if (resolutions.Length > 0)
        {
            // Ищем самое высокое разрешение
            int maxResolutionIndex = 0;
            for (int i = 1; i < resolutions.Length; i++)
            {
                if (resolutions[i].width > resolutions[maxResolutionIndex].width || 
                    (resolutions[i].width == resolutions[maxResolutionIndex].width && resolutions[i].height > resolutions[maxResolutionIndex].height))
                {
                    maxResolutionIndex = i;
                }
            }
            SetResolution(maxResolutionIndex);
        }
        
        Logger.Log("Настройки сброшены к значениям по умолчанию", "SettingsManager");
    }

    /// <summary>
    /// Сохранение настроек
    /// </summary>
    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("GraphicsQuality", graphicsQuality);
        PlayerPrefs.SetInt("Fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.Save();
        
        Logger.Log("Настройки сохранены", "SettingsManager");
    }

    /// <summary>
    /// Загрузка настроек
    /// </summary>
    public void LoadSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", defaultMasterVolume);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", defaultMusicVolume);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSfxVolume);
        graphicsQuality = PlayerPrefs.GetInt("GraphicsQuality", defaultGraphicsQuality);
        fullscreen = PlayerPrefs.GetInt("Fullscreen", defaultFullscreen ? 1 : 0) == 1;
        
        // Правильно инициализируем resolutionIndex
        Resolution[] resolutions = GetAvailableResolutions();
        resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        
        // Проверяем что индекс валидный
        if (resolutionIndex >= resolutions.Length)
        {
            resolutionIndex = 0;
            Logger.LogWarning("Индекс разрешения за пределами массива, сброшен в 0", "SettingsManager");
        }
        
        // Применяем загруженные настройки
        ApplyCurrentSettings();
        
        Logger.Log("Настройки загружены", "SettingsManager");
    }
    #endregion

    #region SFX Methods
    /// <summary>
    /// Проигрывание звука клика
    /// </summary>
    public void PlayUIClick()
    {
        if (uiClick != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(uiClick);
            Logger.LogAudioEvent("UI Click", "uiClick");
        }
    }
    
    /// <summary>
    /// Проигрывание звука наведения
    /// </summary>
    public void PlayUIHover()
    {
        if (uiHover != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(uiHover);
            Logger.LogAudioEvent("UI Hover", "uiHover");
        }
    }
    
    /// <summary>
    /// Проигрывание звука ошибки
    /// </summary>
    public void PlayUIError()
    {
        if (uiError != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(uiError);
            Logger.LogAudioEvent("UI Error", "uiError");
        }
    }
    
    /// <summary>
    /// Проигрывание звука успеха
    /// </summary>
    public void PlayUISuccess()
    {
        if (uiSuccess != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(uiSuccess);
            Logger.LogAudioEvent("UI Success", "uiSuccess");
        }
    }
    
    /// <summary>
    /// Проигрывание звука одобрения
    /// </summary>
    public void PlayApproveSound()
    {
        if (approveSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(approveSound);
            Logger.LogAudioEvent("Approve", "approveSound");
        }
    }
    
    /// <summary>
    /// Проигрывание звука отклонения
    /// </summary>
    public void PlayRejectSound()
    {
        if (rejectSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(rejectSound);
            Logger.LogAudioEvent("Reject", "rejectSound");
        }
    }
    
    /// <summary>
    /// Проигрывание звука ошибки
    /// </summary>
    public void PlayMistakeSound()
    {
        if (mistakeSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(mistakeSound);
            Logger.LogAudioEvent("Mistake", "mistakeSound");
        }
    }
    
    /// <summary>
    /// Проигрывание звука диалога
    /// </summary>
    public void PlayDialogueBeep(AudioClip beepClip, float pitch = 1f, float volume = 1f)
    {
        if (beepClip != null && sfxSource != null)
        {
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(beepClip, volume);
            Logger.LogAudioEvent("Dialogue Beep", beepClip.name);
        }
    }
    #endregion

    #region Background Music
    /// <summary>
    /// Проигрывание следующего трека
    /// </summary>
    private void PlayNextTrack()
    {
        if (backgroundMusicTracks == null || backgroundMusicTracks.Length == 0)
            return;

        if (shuffleMusic)
        {
            int newIndex;
            do 
            {
                newIndex = UnityEngine.Random.Range(0, backgroundMusicTracks.Length);
            } 
            while (newIndex == currentTrackIndex && backgroundMusicTracks.Length > 1);
            
            currentTrackIndex = newIndex;
        }
        else
        {
            currentTrackIndex = (currentTrackIndex + 1) % backgroundMusicTracks.Length;
        }

        AudioClip clip = backgroundMusicTracks[currentTrackIndex];
        if (clip != null && backgroundMusicSource != null)
        {
            backgroundMusicSource.clip = clip;
            backgroundMusicSource.Play();
            
            Logger.LogAudioEvent("Background Music", clip.name);
        }
    }

    #endregion

    #region UI Management
    /// <summary>
    /// Показ меню настроек
    /// </summary>
    public void ShowSettingsMenu(GameObject previousPanel = null, GameObject settingsPanel = null, Button backButton = null)
    {
        // Сохраняем ссылки на панели для навигации
        this.previousPanel = previousPanel;
        this.currentPanel = settingsPanel;
        this.backButton = backButton;
        
        if (settingsPanel != null)
        {
            // Скрываем предыдущую панель
            if (previousPanel != null)
                previousPanel.SetActive(false);
            
            // Показываем панель настроек
            settingsPanel.SetActive(true);
            activeSettingsPanel = settingsPanel;
            
            // Показываем панель аудио по умолчанию
            ShowAudioSettingsPanel();
        }
        else if (this.settingsPanel != null)
        {
            // Скрываем предыдущую панель
            if (previousPanel != null)
                previousPanel.SetActive(false);
            
            // Показываем нашу панель настроек
            this.settingsPanel.SetActive(true);
            activeSettingsPanel = this.settingsPanel;
            
            // Показываем панель аудио по умолчанию
            ShowAudioSettingsPanel();
        }
        else
        {
            Logger.LogError("Панель настроек не установлена", "SettingsManager");
            return;
        }
        
        // Настраиваем UI элементы
        UpdateAudioSettingsUI();
        UpdateGraphicsSettingsUI();
        UpdateControlsSettingsUI();
        
        Logger.LogUIAction("Меню настроек показано");
    }

    /// <summary>
    /// Скрытие меню настроек
    /// </summary>
    public void HideSettingsMenu()
    {
        // Возвращаемся к предыдущей панели если она есть
        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
            currentPanel?.SetActive(false);
            
            previousPanel = null;
            currentPanel = null;
            activeSettingsPanel = null;
        }
        else if (activeSettingsPanel != null)
        {
            activeSettingsPanel.SetActive(false);
            activeSettingsPanel = null;
        }
        
        Logger.LogUIAction("Меню настроек скрыто");
    }
    #endregion

    #region Settings Panels Management
    /// <summary>
    /// Показ панели аудио настроек
    /// </summary>
    public void ShowAudioSettingsPanel()
    {
        HideAllSettingsPanels();
        
        if (audioSettingsPanel != null)
        {
            audioSettingsPanel.SetActive(true);
            UpdateAudioSettingsUI();
            Logger.LogUIAction("Показана панель аудио настроек");
        }
    }

    /// <summary>
    /// Показ панели графических настроек
    /// </summary>
    public void ShowGraphicsSettingsPanel()
    {
        HideAllSettingsPanels();
        
        if (graphicsSettingsPanel != null)
        {
            graphicsSettingsPanel.SetActive(true);
            UpdateGraphicsSettingsUI();
            Logger.LogUIAction("Показана панель графических настроек");
        }
    }

    /// <summary>
    /// Показ панели настроек управления
    /// </summary>
    public void ShowControlsSettingsPanel()
    {
        HideAllSettingsPanels();
        
        if (controlsSettingsPanel != null)
        {
            controlsSettingsPanel.SetActive(true);
            UpdateControlsSettingsUI();
            Logger.LogUIAction("Показана панель настроек управления");
        }
    }

    /// <summary>
    /// Скрытие всех панелей настроек
    /// </summary>
    private void HideAllSettingsPanels()
    {
        if (audioSettingsPanel != null) audioSettingsPanel.SetActive(false);
        if (graphicsSettingsPanel != null) graphicsSettingsPanel.SetActive(false);
        if (controlsSettingsPanel != null) controlsSettingsPanel.SetActive(false);
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Обновление UI аудио настроек
    /// </summary>
    private void UpdateAudioSettingsUI()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = masterVolume;
            masterVolumeSlider.onValueChanged.RemoveAllListeners();
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeSliderChanged);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = musicVolume;
            musicVolumeSlider.onValueChanged.RemoveAllListeners();
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderChanged);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = sfxVolume;
            sfxVolumeSlider.onValueChanged.RemoveAllListeners();
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeSliderChanged);
        }

        // Обновление текстов
        if (masterVolumeText != null)
            masterVolumeText.text = $"Громкость: {Mathf.RoundToInt(masterVolume * 100)}%";

        if (musicVolumeText != null)
            musicVolumeText.text = $"Музыка: {Mathf.RoundToInt(musicVolume * 100)}%";

        if (sfxVolumeText != null)
            sfxVolumeText.text = $"Эффекты: {Mathf.RoundToInt(sfxVolume * 100)}%";

        // Настройка кнопок навигации
        if (audioButton != null)
        {
            audioButton.onClick.RemoveAllListeners();
            audioButton.onClick.AddListener(ShowAudioSettingsPanel);
        }

        if (graphicsButton != null)
        {
            graphicsButton.onClick.RemoveAllListeners();
            graphicsButton.onClick.AddListener(ShowGraphicsSettingsPanel);
        }

        if (controlsButton != null)
        {
            controlsButton.onClick.RemoveAllListeners();
            controlsButton.onClick.AddListener(ShowControlsSettingsPanel);
        }

        // Настройка кнопки возврата
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackButtonClicked);
        }
    }

    /// <summary>
    /// Обновление UI графических настроек
    /// </summary>
    private void UpdateGraphicsSettingsUI()
    {
        // Настройка качества графики
        if (graphicsQualityDropdown != null)
        {
            graphicsQualityDropdown.options.Clear();
            graphicsQualityDropdown.options.Add(new TMP_Dropdown.OptionData("Низкое"));
            graphicsQualityDropdown.options.Add(new TMP_Dropdown.OptionData("Среднее"));
            graphicsQualityDropdown.options.Add(new TMP_Dropdown.OptionData("Высокое"));
            
            int qualityIndex = Mathf.Clamp(graphicsQuality, 0, 2);
            graphicsQualityDropdown.value = qualityIndex;
            graphicsQualityDropdown.onValueChanged.RemoveAllListeners();
            graphicsQualityDropdown.onValueChanged.AddListener(OnGraphicsQualityDropdownChanged);
        }

        // Настройка разрешений
        if (resolutionDropdown != null)
        {
            resolutionDropdown.options.Clear();
            Resolution[] resolutions = GetAvailableResolutions();
            
            // Используем сохраненный индекс или ищем текущее разрешение
            int currentResolutionIndex = resolutionIndex;
            bool foundCurrentResolution = false;
            
            for (int i = 0; i < resolutions.Length; i++)
            {
                string optionText = $"{resolutions[i].width} x {resolutions[i].height}";
                resolutionDropdown.options.Add(new TMP_Dropdown.OptionData(optionText));

                // Ищем текущее разрешение экрана
                if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
                {
                    currentResolutionIndex = i;
                    foundCurrentResolution = true;
                }
            }
            
            // Если текущее разрешение не найдено в списке, используем сохраненный индекс
            if (!foundCurrentResolution && currentResolutionIndex >= resolutions.Length)
            {
                currentResolutionIndex = 0;
            }
            
            resolutionDropdown.value = currentResolutionIndex;
            resolutionDropdown.onValueChanged.RemoveAllListeners();
            resolutionDropdown.onValueChanged.AddListener(OnResolutionDropdownChanged);
        }

        // Настройка полноэкранного режима
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = fullscreen;
            fullscreenToggle.onValueChanged.RemoveAllListeners();
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggleChanged);
        }
        
        // Обновляем тексты при инициализации
        UpdateGraphicsTexts();
    }

    /// <summary>
    /// Обновление UI настроек управления
    /// </summary>
    private void UpdateControlsSettingsUI()
    {
        if (controlsText != null)
        {
            controlsText.text = @"<b>УПРАВЛЕНИЕ И ИГРОВОЙ ПРОЦЕСС</b>

<b>Основное управление:</b>
• ЛКМ - Выбор микробов/взаимодействие с UI
• ESC - Открыть/закрыть меню

<b>Игровой процесс:</b>
1. <b>Цель дня:</b> Проверить указанное количество микробов
2. <b>Проверка микроба:</b> Кликнуть на микроба → изучить документы → принять решение
3. <b>Документы:</b>
   - Паспорт: базовая информация, наличие мембраны
   - Справка: научное имя, характеристики
   - Вакцина: дата рождения, особые признаки
   - Специальный пропуск: дополнительные данные
4. <b>Принятие решения:</b> Одобрить (зеленая) или отклонить (красная) кнопку

<b>Типы микробов:</b>
• <b>Обычные:</b> Стандартные микробы без особенностей
• <b>Мембранные:</b> Имеют защитную мембрану (указано в паспорте)
• <b>Опасные:</b> Могут нанести вред при ошибке

<b>Советы:</b>
• Внимательно изучайте все документы
• Сравнивайте данные в разных документах
• Ищите несоответствия в информации
• Не торопитесь с решением - время ограничено!

<b>Сохранения:</b>
• Автосохранение в конце каждого дня
• Ручное сохранение через меню
• Загрузка через главное меню";
            
            // Настраиваем автоматический размер текста
            AdjustControlsTextSize();
        }
    }

    /// <summary>
    /// Подстройка размера текста в контролах
    /// </summary>
    private void AdjustControlsTextSize()
    {
        if (controlsText == null) return;

        RectTransform textRect = controlsText.GetComponent<RectTransform>();
        if (textRect == null) return;

        // Добавляем ContentSizeFitter если нет
        ContentSizeFitter sizeFitter = controlsText.GetComponent<ContentSizeFitter>();
        if (sizeFitter == null)
        {
            sizeFitter = controlsText.gameObject.AddComponent<ContentSizeFitter>();
            sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        // Настраиваем LayoutGroup если нужно
        if (controlsSettingsPanel != null)
        {
            // Проверяем есть ли LayoutGroup на панели
            HorizontalOrVerticalLayoutGroup layoutGroup = controlsSettingsPanel.GetComponent<HorizontalOrVerticalLayoutGroup>();
            if (layoutGroup != null)
            {
                // Добавляем ContentSizeFitter на панель для автоматического размера
                ContentSizeFitter panelSizeFitter = controlsSettingsPanel.GetComponent<ContentSizeFitter>();
                if (panelSizeFitter == null)
                {
                    panelSizeFitter = controlsSettingsPanel.gameObject.AddComponent<ContentSizeFitter>();
                    panelSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                    panelSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                }
                
                Logger.Log("Добавлен ContentSizeFitter для панели контроллов", "SettingsManager");
            }
        }

        // Принудительно обновляем размеры
        UnityEngine.Canvas.ForceUpdateCanvases();
        
        Logger.Log("Размер текста контроллов обновлен", "SettingsManager");
    }
    #endregion

    #region UI Event Handlers
    /// <summary>
    /// Обработка изменения громкости основного слайдера
    /// </summary>
    private void OnMasterVolumeSliderChanged(float value)
    {
        SetMasterVolume(value);
        UpdateVolumeTexts();
        SaveSettings(); // Apply and save immediately
    }

    /// <summary>
    /// Обработка изменения громкости музыки слайдера
    /// </summary>
    private void OnMusicVolumeSliderChanged(float value)
    {
        SetMusicVolume(value);
        UpdateVolumeTexts();
        SaveSettings(); // Apply and save immediately
    }

    /// <summary>
    /// Обработка изменения громкости SFX слайдера
    /// </summary>
    private void OnSFXVolumeSliderChanged(float value)
    {
        SetSFXVolume(value);
        UpdateVolumeTexts();
        SaveSettings(); // Apply and save immediately
    }

    /// <summary>
    /// Обработка изменения качества графики dropdown
    /// </summary>
    private void OnGraphicsQualityDropdownChanged(int value)
    {
        SetGraphicsQuality(value);
        UpdateGraphicsTexts(); // Обновляем только тексты
        SaveSettings(); // Apply and save immediately
    }

    /// <summary>
    /// Обработка изменения полноэкранного режима toggle
    /// </summary>
    private void OnFullscreenToggleChanged(bool value)
    {
        SetFullscreen(value);
        UpdateGraphicsTexts(); // Обновляем только тексты
        SaveSettings(); // Apply and save immediately
    }

    /// <summary>
    /// Обработка изменения разрешения dropdown
    /// </summary>
    private void OnResolutionDropdownChanged(int value)
    {
        SetResolution(value);
        UpdateGraphicsTexts(); // Обновляем только тексты
        SaveSettings(); // Apply and save immediately
    }

    /// <summary>
    /// Обновление только текстов графики (без рекурсии)
    /// </summary>
    private void UpdateGraphicsTexts()
    {
        // Обновление текстов
        if (graphicsQualityText != null)
            graphicsQualityText.text = $"Качество: {GetQualityName(graphicsQuality)}";

        if (resolutionText != null)
            resolutionText.text = $"Разрешение: {Screen.width} x {Screen.height}";

        if (fullscreenText != null)
            fullscreenText.text = $"Полноэкранный: {(fullscreen ? "Да" : "Нет")}";
    }

    /// <summary>
    /// Обработка клика на кнопку возврата
    /// </summary>
    private void OnBackButtonClicked()
    {
        HideSettingsMenu();
        Logger.LogUIAction("Клик на кнопку возврата в меню настроек");
    }

    /// <summary>
    /// Обновление текстов при изменении громкости
    /// </summary>
    private void UpdateVolumeTexts()
    {
        if (masterVolumeText != null)
            masterVolumeText.text = $"Громкость: {Mathf.RoundToInt(masterVolume * 100)}%";

        if (musicVolumeText != null)
            musicVolumeText.text = $"Музыка: {Mathf.RoundToInt(musicVolume * 100)}%";

        if (sfxVolumeText != null)
            sfxVolumeText.text = $"SFX: {Mathf.RoundToInt(sfxVolume * 100)}%";
    }
    #endregion
}
