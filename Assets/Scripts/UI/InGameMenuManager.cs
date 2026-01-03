using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class InGameMenuManager : MonoBehaviour
{
    public static InGameMenuManager Instance;
    
    [Header("Menu Panels")]
    public GameObject pauseMenuPanel;
    public GameObject saveMenuPanel;
    public GameObject settingsMenuPanel;
    public GameObject confirmationPanel;
    
    [Header("Pause Menu UI")]
    public Button resumeButton;
    public Button saveGameButton;
    public Button loadGameButton;
    public Button settingsButton;
    public Button mainMenuButton;
    public Button exitGameButton;
    public TextMeshProUGUI pauseTitleText;
    
    [Header("Confirmation UI")]
    public TextMeshProUGUI confirmationText;
    public Button confirmYesButton;
    public Button confirmNoButton;
    
    [Header("Quick Save UI")]
    public Button quickSaveButton;
    public Button quickLoadButton;
    public TextMeshProUGUI quickSaveStatusText;
    
    [Header("Settings Menu UI")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Dropdown graphicsQualityDropdown;
    public Toggle fullscreenToggle;
    public Dropdown resolutionDropdown;
    public Button applySettingsButton;
    public Button resetSettingsButton;
    public Button settingsBackButton;
    
    private bool isPaused = false;
    private System.Action pendingAction;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        HideAllMenus();
        SetupButtons();
        UpdateQuickSaveStatus();
    }
    
    private void Update()
    {
        // ESC или P для паузы
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
        
        // F5/F9 для быстрого сохранения/загрузки (даже без паузы)
        if (Input.GetKeyDown(KeyCode.F5))
        {
            QuickSave();
        }
        
        if (Input.GetKeyDown(KeyCode.F9))
        {
            QuickLoad();
        }
    }
    
    private void SetupButtons()
    {
        // Кнопки паузы
        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
        if (saveGameButton != null) saveGameButton.onClick.AddListener(ShowSaveMenu);
        if (loadGameButton != null) loadGameButton.onClick.AddListener(ShowLoadMenu);
        if (settingsButton != null) settingsButton.onClick.AddListener(ShowSettingsMenu);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => ShowConfirmation("Вернуться в главное меню? Несохранённый прогресс будет потерян.", ReturnToMainMenu));
        if (exitGameButton != null) exitGameButton.onClick.AddListener(() => ShowConfirmation("Выйти из игры? Несохранённый прогресс будет потерян.", ExitGame));
        
        // Кнопки подтверждения
        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(ConfirmAction);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(CancelConfirmation);
        
        // Кнопки быстрого сохранения
        if (quickSaveButton != null) quickSaveButton.onClick.AddListener(QuickSave);
        if (quickLoadButton != null) quickLoadButton.onClick.AddListener(QuickLoad);
        
        // Кнопки настроек
        SetupSettingsButtons();
    }
    
    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        
        HideAllMenus();
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }
        
        // Обновляем статус быстрого сохранения
        UpdateQuickSaveStatus();
        
        // Показываем текущую информацию
        if (pauseTitleText != null && GameManager.Instance != null)
        {
            pauseTitleText.text = $"ПАУЗА - День {GameManager.Instance.currentDay}";
        }
        
        Debug.Log("Игра поставлена на паузу");
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        HideAllMenus();
        Debug.Log("Игра возобновлена");
    }
    
    private void HideAllMenus()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
    }
    
    public void ShowSaveMenu()
    {
        HideAllMenus();
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(true);
            
            // Используем SaveMenuManager для отображения сохранений
            if (SaveMenuManager.Instance != null)
            {
                SaveMenuManager.Instance.RefreshSaveSlots();
            }
        }
    }
    
    public void ShowLoadMenu()
    {
        ShowSaveMenu(); // То же самое меню, но для загрузки
    }
    
    public void ShowSettingsMenu()
    {
        HideAllMenus();
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(true);
            LoadSettingsToUI();
        }
    }
    
    public void ShowConfirmation(string message, System.Action action)
    {
        HideAllMenus();
        if (confirmationPanel != null)
        {
            confirmationPanel.SetActive(true);
            if (confirmationText != null)
            {
                confirmationText.text = message;
            }
            pendingAction = action;
        }
    }
    
    private void ConfirmAction()
    {
        if (pendingAction != null)
        {
            pendingAction.Invoke();
            pendingAction = null;
        }
        HideAllMenus();
    }
    
    private void CancelConfirmation()
    {
        pendingAction = null;
        ShowPauseMenu(); // Возвращаемся в меню паузы
    }
    
    private void ShowPauseMenu()
    {
        HideAllMenus();
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }
    }
    
    public void QuickSave()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuickSave();
            UpdateQuickSaveStatus();
            
            // Показываем уведомление
            if (quickSaveStatusText != null)
            {
                quickSaveStatusText.text = "Быстрое сохранение выполнено!";
                quickSaveStatusText.color = Color.green;
            }
            
            Debug.Log("Быстрое сохранение выполнено");
        }
    }
    
    public void QuickLoad()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuickLoad();
            
            // Показываем уведомление
            if (quickSaveStatusText != null)
            {
                quickSaveStatusText.text = "Быстрая загрузка выполнена!";
                quickSaveStatusText.color = Color.cyan;
            }
            
            Debug.Log("Быстрая загрузка выполнена");
            
            // Возобновляем игру после загрузки
            ResumeGame();
        }
    }
    
    private void UpdateQuickSaveStatus()
    {
        if (quickSaveStatusText != null && SaveManager.Instance != null)
        {
            SaveData quickSave = SaveManager.Instance.LoadGame(1);
            if (quickSave != null && !quickSave.saveName.Contains("Пустой слот"))
            {
                quickSaveStatusText.text = $"Быстрое сохранение: {quickSave.GetFormattedSaveTime()}";
                quickSaveStatusText.color = Color.white;
            }
            else
            {
                quickSaveStatusText.text = "Нет быстрого сохранения";
                quickSaveStatusText.color = Color.gray;
            }
        }
    }
    
    public void SaveToCurrentSlot()
    {
        // Сохранение в текущий слот (можно расширить для системы слотов)
        QuickSave();
    }
    
    public void LoadFromCurrentSlot()
    {
        // Загрузка из текущего слота
        QuickLoad();
    }
    
    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f; // Возвращаем нормальное время
        SceneManager.LoadScene("MainMenu");
    }
    
    private void ExitGame()
    {
        Time.timeScale = 1f; // Возвращаем нормальное время
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
    
    // Методы для вызова из UI
    public void OnResumeButtonClicked() => ResumeGame();
    public void OnSaveButtonClicked() => ShowSaveMenu();
    public void OnLoadButtonClicked() => ShowLoadMenu();
    public void OnSettingsButtonClicked() => ShowSettingsMenu();
    public void OnMainMenuButtonClicked() => ShowConfirmation("Вернуться в главное меню? Несохранённый прогресс будет потерян.", ReturnToMainMenu);
    public void OnExitButtonClicked() => ShowConfirmation("Выйти из игры? Несохранённый прогресс будет потерян.", ExitGame);
    
    // Свойство для проверки состояния паузы
    public bool IsPaused => isPaused;
    
    private void OnDestroy()
    {
        // Убедимся что время возвращается к нормальному при уничтожении объекта
        if (isPaused)
        {
            Time.timeScale = 1f;
        }
    }
    
    // === Методы для настроек ===
    
    private void SetupSettingsButtons()
    {
        if (SettingsManager.Instance == null) return;
        
        // Кнопки настроек
        if (applySettingsButton != null) applySettingsButton.onClick.AddListener(ApplySettings);
        if (resetSettingsButton != null) resetSettingsButton.onClick.AddListener(ResetSettings);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(HideSettingsMenu);
    }
    
    public void LoadSettingsToUI()
    {
        if (SettingsManager.Instance == null) return;
        
        // Сначала очищаем существующие слушатели
        ClearSettingsListeners();
        
        // Загружаем текущие настройки в UI
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = SettingsManager.Instance.masterVolume;
            masterVolumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetMasterVolume);
        }
        
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = SettingsManager.Instance.musicVolume;
            musicVolumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetMusicVolume);
        }
        
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = SettingsManager.Instance.sfxVolume;
            sfxVolumeSlider.onValueChanged.AddListener(SettingsManager.Instance.SetSFXVolume);
        }
        
        if (graphicsQualityDropdown != null)
        {
            graphicsQualityDropdown.ClearOptions();
            graphicsQualityDropdown.AddOptions(new List<string>(QualitySettings.names));
            graphicsQualityDropdown.value = SettingsManager.Instance.graphicsQuality;
            graphicsQualityDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetGraphicsQuality);
        }
        
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = SettingsManager.Instance.fullscreen;
            fullscreenToggle.onValueChanged.AddListener(SettingsManager.Instance.SetFullscreen);
        }
        
        if (resolutionDropdown != null)
        {
            resolutionDropdown.ClearOptions();
            Resolution[] resolutions = SettingsManager.Instance.GetAvailableResolutions();
            List<string> resolutionOptions = new List<string>();
            
            for (int i = 0; i < resolutions.Length; i++)
            {
                resolutionOptions.Add(SettingsManager.Instance.GetResolutionString(i));
            }
            
            resolutionDropdown.AddOptions(resolutionOptions);
            resolutionDropdown.value = SettingsManager.Instance.resolutionIndex;
            resolutionDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetResolution);
        }
    }
    
    private void ClearSettingsListeners()
    {
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.RemoveAllListeners();
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.RemoveAllListeners();
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.RemoveAllListeners();
        if (graphicsQualityDropdown != null) graphicsQualityDropdown.onValueChanged.RemoveAllListeners();
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.RemoveAllListeners();
        if (resolutionDropdown != null) resolutionDropdown.onValueChanged.RemoveAllListeners();
    }
    
    private void ApplySettings()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SaveSettings();
            Debug.Log("Настройки применены и сохранены");
        }
    }
    
    private void ResetSettings()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.ResetToDefaults();
            LoadSettingsToUI();
            Debug.Log("Настройки сброшены к значениям по умолчанию");
        }
    }
    
    public void HideSettingsMenu()
    {
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(false);
        }
        ShowPauseMenu();
    }
}
