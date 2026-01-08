using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using System.Text;

public class InGameMenuManager : MonoBehaviour
{
    public static InGameMenuManager Instance;
    
    [Header("Menu Panels")]
    public GameObject pauseMenuPanel;
    public GameObject saveMenuPanel; // Сделано публичным для доступа из SaveMenuManager
    public GameObject settingsMenuPanel; // Сделано публичным для доступа из SaveMenuManager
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
    
    [Header("Save Slots UI")]
    public Transform saveSlotsContainer;
    public GameObject saveSlotPrefab;
    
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
    public Button backButtonSaveMenu; // Кнопка "Назад" в меню сохранений
    
    private bool isPaused = false;
    private System.Action pendingAction;
    private List<GameObject> saveSlotObjects = new List<GameObject>();
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LogManager.Log("InGameMenuManager инициализирован", "InGameMenuManager");
        }
        else
        {
            var allManagers = FindObjectsByType<InGameMenuManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int activeCount = 0;
            int inactiveCount = 0;
            
            foreach (var manager in allManagers)
            {
                if (manager.enabled)
                    activeCount++;
                else
                    inactiveCount++;
            }
            
            LogManager.LogWarning($"Найден дубликат! Всего экземпляров: {allManagers.Length} (активных компонентов: {activeCount}, неактивных: {inactiveCount})", "InGameMenuManager");
            // НЕ уничтожаем дубликаты - оставляем предупреждение
        }
    }
    
    private void Start()
    {
        HideAllMenus();
        SetupButtons();
        UpdateQuickSaveStatus();
        
        // Проверяем состояние кнопок после настройки
        StringBuilder buttonStatus = new StringBuilder();
        buttonStatus.AppendLine("=== ПРОВЕРКА СОСТОЯНИЯ КНОПОК ===");
        buttonStatus.AppendLine($"saveGameButton: {(saveGameButton != null ? $"{saveGameButton.onClick.GetPersistentEventCount()} persistent events" : "null")}");
        buttonStatus.AppendLine($"settingsButton: {(settingsButton != null ? $"{settingsButton.onClick.GetPersistentEventCount()} persistent events" : "null")}");
        
        if (saveGameButton != null && saveGameButton.onClick.GetPersistentEventCount() > 0)
        {
            for (int i = 0; i < saveGameButton.onClick.GetPersistentEventCount(); i++)
            {
                buttonStatus.AppendLine($"  saveGameButton event {i}: {saveGameButton.onClick.GetPersistentMethodName(i)}");
            }
        }
        
        if (settingsButton != null && settingsButton.onClick.GetPersistentEventCount() > 0)
        {
            for (int i = 0; i < settingsButton.onClick.GetPersistentEventCount(); i++)
            {
                buttonStatus.AppendLine($"  settingsButton event {i}: {settingsButton.onClick.GetPersistentMethodName(i)}");
            }
        }
        
        LogManager.Log(buttonStatus.ToString(), "InGameMenuManager");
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
        StringBuilder setupLog = new StringBuilder();
        setupLog.AppendLine("=== НАСТРОЙКА КНОПОК ===");
        
        // Сначала очищаем все слушатели чтобы избежать конфликтов
        if (saveGameButton != null) 
        {
            saveGameButton.onClick.RemoveAllListeners();
            saveGameButton.onClick = new Button.ButtonClickedEvent();
        }
        if (settingsButton != null) 
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick = new Button.ButtonClickedEvent();
        }
        
        // Кнопки паузы
        if (resumeButton != null) 
        {
            resumeButton.onClick.AddListener(ResumeGame);
            setupLog.AppendLine("✓ resumeButton настроен");
        }
        else
        {
            setupLog.AppendLine("✗ resumeButton равен null!");
        }
            
        if (saveGameButton != null) 
        {
            saveGameButton.onClick.AddListener(ShowSaveMenu);
            setupLog.AppendLine("✓ saveGameButton настроен на ShowSaveMenu");
        }
        else
        {
            setupLog.AppendLine("✗ saveGameButton равен null!");
        }
            
        if (loadGameButton != null) 
        {
            loadGameButton.onClick.AddListener(ShowLoadMenu);
            setupLog.AppendLine("✓ loadGameButton настроен");
        }
        else
        {
            setupLog.AppendLine("✗ loadGameButton равен null!");
        }
            
        if (settingsButton != null) 
        {
            settingsButton.onClick.AddListener(ShowSettingsMenu);
            setupLog.AppendLine("✓ settingsButton настроен на ShowSettingsMenu");
        }
        else
        {
            setupLog.AppendLine("✗ settingsButton равен null!");
        }
            
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(() => ShowConfirmation("Вернуться в главное меню? Несохранённый прогресс будет потерян.", ReturnToMainMenu));
        if (exitGameButton != null) exitGameButton.onClick.AddListener(() => ShowConfirmation("Выйти из игры? Несохранённый прогресс будет потерян.", ExitGame));
        
        // Кнопки подтверждения
        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(ConfirmAction);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(CancelConfirmation);
        
        // Кнопки быстрого сохранения
        if (quickSaveButton != null) quickSaveButton.onClick.AddListener(QuickSave);
        if (quickLoadButton != null) quickLoadButton.onClick.AddListener(QuickLoad);
        
        // Кнопки настроек и сохранений
        if (applySettingsButton != null) applySettingsButton.onClick.AddListener(ApplySettings);
        if (resetSettingsButton != null) resetSettingsButton.onClick.AddListener(ResetSettings);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(HideSettingsMenu);
        if (backButtonSaveMenu != null) backButtonSaveMenu.onClick.AddListener(HideSaveMenu);
        
        LogManager.Log(setupLog.ToString(), "InGameMenuManager");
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
        StringBuilder pauseLog = new StringBuilder();
        pauseLog.AppendLine("=== ПАУЗА ИГРЫ ===");
        
        isPaused = true;
        Time.timeScale = 0f;
        pauseLog.AppendLine($"Time.timeScale установлен в {Time.timeScale}");
        
        // Скрываем все меню КРОМЕ того что может быть уже активно
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        
        // Показываем меню паузы
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
            pauseLog.AppendLine("✓ pauseMenuPanel активирован");
        }
        else
        {
            pauseLog.AppendLine("✗ pauseMenuPanel равен null!");
        }
        
        // Обновляем статус быстрого сохранения
        UpdateQuickSaveStatus();
        
        // Показываем текущую информацию
        if (pauseTitleText != null && GameManager.Instance != null)
        {
            pauseTitleText.text = $"ПАУЗА - День {GameManager.Instance.currentDay}";
            pauseLog.AppendLine($"Заголовок обновлен: {pauseTitleText.text}");
        }
        
        LogManager.Log(pauseLog.ToString(), "InGameMenuManager");
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        HideAllMenus();
        LogManager.Log("Игра возобновлена", "InGameMenuManager");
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
        StringBuilder saveMenuLog = new StringBuilder();
        saveMenuLog.AppendLine("=== МЕНЮ СОХРАНЕНИЯ ===");
        
        // Если игра не на паузе, ставим на паузу
        if (!isPaused)
        {
            PauseGame();
            saveMenuLog.AppendLine("Игра автоматически поставлена на паузу");
        }
        
        saveMenuLog.AppendLine($"Состояние паузы: {isPaused}");
        
        // Скрываем все меню кроме паузы
        HideAllMenus();
        ShowPauseMenu(); // Показываем меню паузы как основное
        
        // Показываем меню сохранений
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(true);
            saveMenuLog.AppendLine("✓ saveMenuPanel активирован");
            
            // Создаем слоты сохранений для внутриигрового меню
            RefreshSaveSlots();
            saveMenuLog.AppendLine("Слоты сохранений обновлены");
        }
        else
        {
            saveMenuLog.AppendLine("✗ saveMenuPanel равен null!");
        }
        
        LogManager.Log(saveMenuLog.ToString(), "InGameMenuManager");
    }
    
    public void ShowLoadMenu()
    {
        // Показываем то же меню, что и для сохранения
        ShowSaveMenu();
    }
    
    public void ShowSettingsMenu()
    {
        StringBuilder settingsLog = new StringBuilder();
        settingsLog.AppendLine("=== МЕНЮ НАСТРОЕК ===");
        
        // Если игра не на паузе, ставим на паузу
        if (!isPaused)
        {
            PauseGame();
            settingsLog.AppendLine("Игра автоматически поставлена на паузу");
        }
        
        settingsLog.AppendLine($"Состояние паузы: {isPaused}");
        
        // Сначала скрываем другие меню, потом показываем нужное
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        
        // Показываем настройки ПОСЛЕ скрытия других
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(true);
            settingsLog.AppendLine("✓ settingsMenuPanel активирован");
            LoadSettingsToUI();
            settingsLog.AppendLine("Настройки загружены в UI");
        }
        else
        {
            settingsLog.AppendLine("✗ settingsMenuPanel равен null!");
        }
        
        LogManager.Log(settingsLog.ToString(), "InGameMenuManager");
    }
    
    public void ShowEncyclopedia()
    {
        StringBuilder encyclopediaLog = new StringBuilder();
        encyclopediaLog.AppendLine("=== ЭНЦИКЛОПЕДИЯ ===");
        
        // Если игра не на паузе, ставим на паузу
        if (!isPaused)
        {
            PauseGame();
            encyclopediaLog.AppendLine("Игра автоматически поставлена на паузу");
        }
        
        encyclopediaLog.AppendLine($"Состояние паузы: {isPaused}");
        
        // Скрываем все меню
        HideAllMenus();
        
        // Показываем энциклопедию через EncyclopediaManager
        if (EncyclopediaManager.Instance != null)
        {
            EncyclopediaManager.Instance.ToggleEncyclopedia();
            encyclopediaLog.AppendLine("✓ EncyclopediaManager.ToggleEncyclopedia() вызван");
        }
        else
        {
            encyclopediaLog.AppendLine("✗ EncyclopediaManager.Instance равен null!");
            Debug.LogWarning("EncyclopediaManager не найден! Убедитесь что он добавлен на сцену.");
        }
        
        LogManager.Log(encyclopediaLog.ToString(), "InGameMenuManager");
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
        StringBuilder quickSaveLog = new StringBuilder();
        quickSaveLog.AppendLine("=== БЫСТРОЕ СОХРАНЕНИЕ ===");
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuickSave();
            UpdateQuickSaveStatus();
            
            // Показываем уведомление
            if (quickSaveStatusText != null)
            {
                quickSaveStatusText.text = "Быстрое сохранение выполнено!";
                quickSaveStatusText.color = Color.green;
                quickSaveLog.AppendLine("✓ Уведомление показано");
            }
            
            quickSaveLog.AppendLine("✓ Быстрое сохранение выполнено успешно");
        }
        else
        {
            quickSaveLog.AppendLine("✗ GameManager.Instance равен null!");
        }
        
        LogManager.Log(quickSaveLog.ToString(), "InGameMenuManager");
    }
    
    public void QuickLoad()
    {
        StringBuilder quickLoadLog = new StringBuilder();
        quickLoadLog.AppendLine("=== БЫСТРАЯ ЗАГРУЗКА ===");
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuickLoad();
            
            // Показываем уведомление
            if (quickSaveStatusText != null)
            {
                quickSaveStatusText.text = "Быстрая загрузка выполнена!";
                quickSaveStatusText.color = Color.cyan;
                quickLoadLog.AppendLine("✓ Уведомление показано");
            }
            
            quickLoadLog.AppendLine("✓ Быстрая загрузка выполнена успешно");
            
            // Возобновляем игру после загрузки
            ResumeGame();
            quickLoadLog.AppendLine("✓ Игра автоматически возобновлена");
        }
        else
        {
            quickLoadLog.AppendLine("✗ GameManager.Instance равен null!");
        }
        
        LogManager.Log(quickLoadLog.ToString(), "InGameMenuManager");
    }
    
    private void UpdateQuickSaveStatus()
    {
        if (quickSaveStatusText != null && SaveManager.Instance != null)
        {
            SaveData quickSave = SaveManager.Instance.LoadGame(SaveManager.AUTO_SAVE_SLOT);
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
    
    public void LoadSettingsToUI()
    {
        if (SettingsManager.Instance == null) return;
        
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
            foreach (Resolution res in resolutions)
            {
                resolutionOptions.Add($"{res.width} x {res.height} @ {res.refreshRateRatio.value:F0}Hz");
            }
            resolutionDropdown.AddOptions(resolutionOptions);
            resolutionDropdown.value = SettingsManager.Instance.resolutionIndex;
            resolutionDropdown.onValueChanged.AddListener(SettingsManager.Instance.SetResolution);
        }
    }
    
    private void ApplySettings()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SaveSettings();
            Debug.Log("InGameMenuManager: Настройки применены и сохранены");
        }
        else
        {
            Debug.LogWarning("InGameMenuManager: SettingsManager.Instance не найден!");
        }
    }
    
    private void ResetSettings()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.ResetToDefaults();
            LoadSettingsToUI();
        }
    }
    
    public void HideSettingsMenu()
    {
        Debug.Log("HideSettingsMenu вызван");
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(false);
            Debug.Log("settingsMenuPanel.SetActive(false) выполнен");
        }
        else
        {
            LogManager.LogError("settingsMenuPanel равен null!", "InGameMenuManager");
        }
        
        // Показываем меню паузы если игра на паузе
        if (isPaused)
        {
            Debug.Log("Игра на паузе, показываем меню паузы");
            ShowPauseMenu();
        }
        else
        {
            Debug.Log("Игра не на паузе, возобновляем");
            ResumeGame();
        }
    }
    
    public void HideSaveMenu()
    {
        Debug.Log("HideSaveMenu вызван");
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(false);
            Debug.Log("saveMenuPanel.SetActive(false) выполнен");
        }
        else
        {
            LogManager.LogError("saveMenuPanel равен null!", "InGameMenuManager");
        }
        
        // Очищаем слоты при закрытии меню
        ClearSaveSlots();
        
        // Показываем меню паузы если игра на паузе
        if (isPaused)
        {
            Debug.Log("Игра на паузе, показываем меню паузы");
            ShowPauseMenu();
        }
        else
        {
            Debug.Log("Игра не на паузе, возобновляем");
            ResumeGame();
        }
    }
    
    private void ClearSaveSlots()
    {
        // Очищаем созданные слоты
        foreach (Transform child in saveSlotsContainer)
        {
            if (child != null)
            {
                Destroy(child.gameObject);
            }
        }
        saveSlotObjects.Clear();
    }
    
    private void CreateSaveSlotUI(SaveData saveData, int displaySlotNumber, int actualSlotNumber)
    {
        if (saveSlotPrefab == null || saveSlotsContainer == null) 
        {
            Debug.LogError("saveSlotPrefab или saveSlotsContainer равен null!");
            return;
        }
        
        GameObject slotObject = Instantiate(saveSlotPrefab, saveSlotsContainer);
        saveSlotObjects.Add(slotObject);
        
        // Находим компоненты префаба
        TextMeshProUGUI titleText = null;
        TextMeshProUGUI infoText = null;
        Button saveButton = null;
        Button actionButton = null;
        
        // Ищем title (текст заголовка)
        RectTransform titleTransform = slotObject.transform.Find("Panel/title") as RectTransform;
        if (titleTransform != null)
            titleText = titleTransform.GetComponent<TextMeshProUGUI>();
        
        // Ищем additionalinfo (дополнительная информация)
        RectTransform infoTransform = slotObject.transform.Find("Panel/additionalinfo") as RectTransform;
        if (infoTransform != null)
            infoText = infoTransform.GetComponent<TextMeshProUGUI>();
        
        // Ищем кнопку save (сохранить/загрузить)
        RectTransform saveButtonTransform = slotObject.transform.Find("Panel/GameObject/save") as RectTransform;
        if (saveButtonTransform != null)
            saveButton = saveButtonTransform.GetComponent<Button>();
        
        // Ищем кнопку action2 (действие)
        RectTransform actionButtonTransform = slotObject.transform.Find("Panel/GameObject/action2") as RectTransform;
        if (actionButtonTransform != null)
            actionButton = actionButtonTransform.GetComponent<Button>();
        
        // Настраиваем текст
        if (titleText != null)
        {
            titleText.text = $"СЛОТ {displaySlotNumber}";
        }
        
        if (infoText != null)
        {
            if (saveData.saveName.Contains("Пустой слот"))
            {
                infoText.text = "Пустой слот";
                if (saveButton != null) saveButton.interactable = false;
                if (actionButton != null) actionButton.interactable = false;
            }
            else
            {
                infoText.text = $"День {saveData.currentDay}\n{saveData.saveName}\n{saveData.saveTime:yyyy-MM-dd HH:mm}";
                if (saveButton != null) saveButton.interactable = true;
                if (actionButton != null) actionButton.interactable = true;
            }
        }
        
        // Настраиваем кнопки для внутриигрового меню
        if (saveButton != null)
        {
            saveButton.onClick.RemoveAllListeners();
            saveButton.onClick.AddListener(() => LoadFromSlot(actualSlotNumber));
            var buttonText = saveButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null) buttonText.text = "Загрузить";
        }
        
        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(() => SaveToSlot(actualSlotNumber));
            var buttonText = actionButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null) buttonText.text = "Сохранить";
        }
    }
    
    private void LoadFromSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            SaveData saveData = SaveManager.Instance.LoadGame(slotNumber);
            if (saveData != null && !saveData.saveName.Contains("Пустой слот"))
            {
                SaveManager.Instance.ApplySaveData(saveData);
                
                // Проверяем здоровье после загрузки
                if (GameManager.Instance != null && GameManager.Instance.health <= 0)
                {
                    Debug.LogWarning("InGameMenuManager: Загрузка сохранения с 0 HP, возвращаем в главное меню");
                    SceneManager.LoadScene("MainMenu");
                    return;
                }
                
                HideSaveMenu();
                ResumeGame(); // Возобновляем игру после загрузки
                Debug.Log($"InGameMenuManager: Сохранение из слота {slotNumber} загружено");
            }
            else
            {
                Debug.LogError($"InGameMenuManager: Не удалось загрузить сохранение из слота {slotNumber}");
            }
        }
    }
    
    private void SaveToSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            bool success = SaveManager.Instance.SaveGame(slotNumber);
            if (success)
            {
                Debug.Log($"InGameMenuManager: Игра сохранена в слот {slotNumber}");
                // Обновляем отображение слотов
                RefreshSaveSlots();
            }
            else
            {
                Debug.LogError($"InGameMenuManager: Не удалось сохранить игру в слот {slotNumber}");
            }
        }
    }
    
    private void RefreshSaveSlots()
    {
        // Очищаем существующие слоты
        ClearSaveSlots();
        
        if (SaveManager.Instance == null) return;
        
        // Получаем все обычные сохранения (без автосохранения)
        List<SaveData> saves = SaveManager.Instance.GetAllSaves();
        
        // Создаем UI для каждого слота с правильной нумерацией
        for (int i = 0; i < saves.Count && i < SaveManager.Instance.maxSaveSlots; i++)
        {
            // displaySlotNumber = i + 1 (для пользователя), actualSlotNumber = i + 2 (фактический слот)
            CreateSaveSlotUI(saves[i], i + 1, i + 2);
        }
    }
}
