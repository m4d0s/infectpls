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
            Debug.Log("InGameMenuManager: Awake() - установлен как Instance");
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
            
            Debug.LogWarning($"InGameMenuManager: Найден дубликат! Всего экземпляров: {allManagers.Length} (активных компонентов: {activeCount}, неактивных: {inactiveCount})");
            // НЕ уничтожаем дубликаты - оставляем предупреждение
        }
    }
    
    private void Start()
    {
        HideAllMenus();
        SetupButtons();
        UpdateQuickSaveStatus();
        
        // Проверяем состояние кнопок после настройки
        Debug.Log("=== ПРОВЕРКА СОСТОЯНИЯ КНОПОК ===");
        Debug.Log("saveGameButton.onClick.GetPersistentEventCount(): " + (saveGameButton != null ? saveGameButton.onClick.GetPersistentEventCount().ToString() : "null"));
        Debug.Log("settingsButton.onClick.GetPersistentEventCount(): " + (settingsButton != null ? settingsButton.onClick.GetPersistentEventCount().ToString() : "null"));
        
        if (saveGameButton != null && saveGameButton.onClick.GetPersistentEventCount() > 0)
        {
            for (int i = 0; i < saveGameButton.onClick.GetPersistentEventCount(); i++)
            {
                Debug.Log("saveGameButton persistent event " + i + ": " + saveGameButton.onClick.GetPersistentMethodName(i));
            }
        }
        
        if (settingsButton != null && settingsButton.onClick.GetPersistentEventCount() > 0)
        {
            for (int i = 0; i < settingsButton.onClick.GetPersistentEventCount(); i++)
            {
                Debug.Log("settingsButton persistent event " + i + ": " + settingsButton.onClick.GetPersistentMethodName(i));
            }
        }
        
        // Также проверяем количество динамических слушателей
        Debug.Log("saveGameButton dynamic listeners: " + (saveGameButton != null ? saveGameButton.onClick.GetPersistentEventCount().ToString() : "null"));
        Debug.Log("settingsButton dynamic listeners: " + (settingsButton != null ? settingsButton.onClick.GetPersistentEventCount().ToString() : "null"));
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
        Debug.Log("SetupButtons вызван");
        
        // Сначала очищаем все слушатели чтобы избежать конфликтов
        if (saveGameButton != null) 
        {
            saveGameButton.onClick.RemoveAllListeners();
            // Также очищаем постоянные события из инспектора
            saveGameButton.onClick = new Button.ButtonClickedEvent();
        }
        if (settingsButton != null) 
        {
            settingsButton.onClick.RemoveAllListeners();
            // Также очищаем постоянные события из инспектора
            settingsButton.onClick = new Button.ButtonClickedEvent();
        }
        
        // Кнопки паузы
        if (resumeButton != null) 
        {
            resumeButton.onClick.AddListener(ResumeGame);
            Debug.Log("resumeButton настроен");
        }
        else
        {
            Debug.LogError("resumeButton равен null!");
        }
            
        if (saveGameButton != null) 
        {
            saveGameButton.onClick.AddListener(ShowSaveMenu);
            Debug.Log("saveGameButton настроен на ShowSaveMenu");
        }
        else
        {
            Debug.LogError("saveGameButton равен null!");
        }
            
        if (loadGameButton != null) 
        {
            loadGameButton.onClick.AddListener(ShowLoadMenu);
            Debug.Log("loadGameButton настроен");
        }
        else
        {
            Debug.LogError("loadGameButton равен null!");
        }
            
        if (settingsButton != null) 
        {
            settingsButton.onClick.AddListener(ShowSettingsMenu);
            Debug.Log("settingsButton настроен на ShowSettingsMenu");
        }
        else
        {
            Debug.LogError("settingsButton равен null!");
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
        
        Debug.Log("SetupButtons завершен");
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
        Debug.Log("PauseGame вызван");
        isPaused = true;
        Time.timeScale = 0f;
        
        // Скрываем все меню КРОМЕ того что может быть уже активно
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        
        // Показываем меню паузы
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
            Debug.Log("pauseMenuPanel.SetActive(true) выполнен");
        }
        else
        {
            Debug.LogError("pauseMenuPanel равен null!");
        }
        
        // Обновляем статус быстрого сохранения
        UpdateQuickSaveStatus();
        
        // Показываем текущую информацию
        if (pauseTitleText != null && GameManager.Instance != null)
        {
            pauseTitleText.text = $"ПАУЗА - День {GameManager.Instance.currentDay}";
        }
        
        Debug.Log("InGameMenuManager: Игра поставлена на паузу, Time.timeScale = " + Time.timeScale);
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        HideAllMenus();
        Debug.Log("InGameMenuManager: Игра возобновлена");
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
        Debug.Log("ShowSaveMenu вызван, isPaused = " + isPaused);
        
        // Если игра не на паузе, ставим на паузу
        if (!isPaused)
        {
            PauseGame();
        }
        
        // Скрываем все меню кроме паузы
        HideAllMenus();
        ShowPauseMenu(); // Показываем меню паузы как основное
        
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(true);
            Debug.Log("saveMenuPanel.SetActive(true) выполнен");
            
            // Создаем слоты сохранений для внутриигрового меню
            RefreshSaveSlots();
        }
        else
        {
            Debug.LogError("saveMenuPanel равен null!");
        }
        
        Debug.Log("ShowSaveMenu завершен, isPaused = " + isPaused);
    }
    
    public void ShowLoadMenu()
    {
        // Показываем то же меню, что и для сохранения
        ShowSaveMenu();
    }
    
    public void ShowSettingsMenu()
    {
        Debug.Log("ShowSettingsMenu вызван, isPaused = " + isPaused);
        
        // Если игра не на паузе, ставим на паузу
        if (!isPaused)
        {
            Debug.Log("Игра не на паузе, ставим на паузу");
            PauseGame();
        }
        
        // Сначала скрываем другие меню, потом показываем нужное
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        
        // Показываем настройки ПОСЛЕ скрытия других
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(true);
            Debug.Log("settingsMenuPanel.SetActive(true) выполнен");
            LoadSettingsToUI();
        }
        else
        {
            Debug.LogError("settingsMenuPanel равен null!");
        }
        
        Debug.Log("ShowSettingsMenu завершен, isPaused = " + isPaused);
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
            Debug.LogError("settingsMenuPanel равен null!");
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
            Debug.LogError("saveMenuPanel равен null!");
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
