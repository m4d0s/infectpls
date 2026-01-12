using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class SaveMenuManager : MonoBehaviour
{
    public static SaveMenuManager Instance;
    
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    // Панели для разных сцен:
    public GameObject saveMenuPanel; // Для главной сцены (если есть)
    public GameObject settingsMenuPanel; // Для главной сцены (если есть)
    // УБРАЛИ дублирующиеся панели - они есть в InGameMenuManager
    
    [Header("Save Menu UI")]
    public Transform saveSlotsContainer;
    public GameObject saveSlotPrefab;
    public Button autoSaveButton;
    public TextMeshProUGUI autoSaveButtonText;
    public Button backButton;
    public Button newGameButton;
    public Button continueButton;
    public Button lastButton; // Кнопка для загрузки последнего сохранения
    
    [Header("Grid Layout Settings")]
    public int maxSaveSlots = 8; // Максимальное количество слотов сохранения (без учета автосохранения)
    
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
    
    private List<GameObject> saveSlotObjects = new List<GameObject>();
    
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("SaveMenuManager: Awake() - установлен как Instance");
        }
        else
        {
            var allManagers = FindObjectsByType<SaveMenuManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int activeCount = 0;
            int inactiveCount = 0;
            
            foreach (var manager in allManagers)
            {
                if (manager.enabled)
                    activeCount++;
                else
                    inactiveCount++;
            }
            
            Debug.LogWarning($"SaveMenuManager: Найден дубликат! Всего экземпляров: {allManagers.Length} (активных компонентов: {activeCount}, неактивных: {inactiveCount})");
            // НЕ уничтожаем дубликаты - оставляем предупреждение
        }
    }
    
    private void Start()
    {
        InitializeButtons();
        HideAllMenus();
        
        // Показываем главное меню если мы в главной сцене
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            ShowMainMenu();
        }
    }
    
    private void InitializeButtons()
    {
        // Кнопки меню сохранений
        if (backButton != null) backButton.onClick.AddListener(HideSaveMenu);
        if (newGameButton != null) newGameButton.onClick.AddListener(StartNewGame);
        if (continueButton != null) continueButton.onClick.AddListener(LoadAutoSaveOrStartNew);
        if (lastButton != null) lastButton.onClick.AddListener(LoadLastSave);
        if (autoSaveButton != null) autoSaveButton.onClick.AddListener(LoadAutoSave);
        
        // Кнопки настроек
        if (applySettingsButton != null) applySettingsButton.onClick.AddListener(ApplySettings);
        if (resetSettingsButton != null) resetSettingsButton.onClick.AddListener(ResetSettings);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(HideSettingsMenu);
    }
    
    public void ShowSaveMenu()
    {
        // Определяем какие панели использовать в зависимости от сцены
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            // В главной сцене используем свои панели
            if (saveMenuPanel != null)
            {
                // Скрываем только основное меню, не все меню
                if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
                if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
                
                saveMenuPanel.SetActive(true);
                RefreshSaveSlots();
                UpdateAutoSaveButton();
            }
            else
            {
                Debug.LogError("SaveMenuPanel для главной сцены не найден!");
            }
        }
        else
        {
            // В игровой сцене НЕ активируем панель - это делает InGameMenuManager
            // Просто обновляем слоты
            RefreshSaveSlots();
            UpdateAutoSaveButton();
        }
    }
    
    public void ShowLoadMenu()
    {
        // Определяем какие панели использовать в зависимости от сцены
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            // В главной сцене используем свои панели
            if (saveMenuPanel != null)
            {
                // Скрываем только основное меню, не все меню
                if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
                if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
                
                saveMenuPanel.SetActive(true);
                RefreshSaveSlots();
                UpdateAutoSaveButton();
            }
            else
            {
                Debug.LogError("SaveMenuPanel для главной сцены не найден!");
            }
        }
        else
        {
            // В игровой сцене НЕ активируем панель - это делает InGameMenuManager
            // Просто обновляем слоты
            RefreshSaveSlots();
            UpdateAutoSaveButton();
        }
    }
    
    public void HideSaveMenu()
    {
        // Определяем какие панели использовать в зависимости от сцены
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            // В главной сцене используем свои панели
            if (saveMenuPanel != null)
            {
                saveMenuPanel.SetActive(false);
            }
            ShowMainMenu();
        }
        else
        {
            // В игровой сцене используем панели из InGameMenuManager
            if (InGameMenuManager.Instance != null && InGameMenuManager.Instance.saveMenuPanel != null)
            {
                InGameMenuManager.Instance.saveMenuPanel.SetActive(false);
            }
            
            // Если мы в игре, делегируем в InGameMenuManager
            if (InGameMenuManager.Instance != null)
            {
                InGameMenuManager.Instance.HideSaveMenu();
            }
        }
    }
    
    public void ShowSettingsMenu()
    {
        HideAllMenus();
        
        // Определяем какие панели использовать в зависимости от сцены
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            // В главной сцене используем свои панели
            if (settingsMenuPanel != null)
            {
                settingsMenuPanel.SetActive(true);
                LoadSettingsToUI();
            }
            else
            {
                Debug.LogError("SettingsMenuPanel для главной сцены не найден!");
            }
        }
        else
        {
            // В игровой сцене используем панели из InGameMenuManager
            if (InGameMenuManager.Instance != null && InGameMenuManager.Instance.settingsMenuPanel != null)
            {
                InGameMenuManager.Instance.settingsMenuPanel.SetActive(true);
                LoadSettingsToUI();
            }
            else
            {
                Debug.LogError("InGameMenuManager или settingsMenuPanel не найдены!");
            }
        }
    }
    
    public void HideSettingsMenu()
    {
        // Определяем какие панели использовать в зависимости от сцены
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            // В главной сцене используем свои панели
            if (settingsMenuPanel != null)
            {
                settingsMenuPanel.SetActive(false);
            }
            ShowMainMenu();
        }
        else
        {
            // В игровой сцене используем панели из InGameMenuManager
            if (InGameMenuManager.Instance != null && InGameMenuManager.Instance.settingsMenuPanel != null)
            {
                InGameMenuManager.Instance.settingsMenuPanel.SetActive(false);
            }
            
            // Если мы в игре, делегируем в InGameMenuManager
            if (InGameMenuManager.Instance != null)
            {
                InGameMenuManager.Instance.HideSettingsMenu();
            }
        }
    }
    
    public void ShowMainMenu()
    {
        HideAllMenus();
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }
    
    public void HideAllMenus() // Сделано публичным для доступа из MainMenuManager
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
    }
    
    public void RefreshSaveSlots()
    {
        // Проверяем наличие GridLayoutGroup в контейнере
        var gridLayout = saveSlotsContainer.GetComponent<UnityEngine.UI.GridLayoutGroup>();
        if (gridLayout == null)
        {
            Debug.LogWarning("У контейнера saveSlotsContainer нет GridLayoutGroup! Добавьте компонент GridLayoutGroup.");
        }
        else
        {
            Debug.Log("GridLayoutGroup найден, настройки:");
            Debug.Log($"  Padding: {gridLayout.padding}");
            Debug.Log($"  Spacing: {gridLayout.spacing}");
            Debug.Log($"  CellSize: {gridLayout.cellSize}");
        }
        
        // Полностью очищаем контейнер от всех GameObject'ов
        foreach (Transform child in saveSlotsContainer)
        {
            if (child != null)
            {
                Destroy(child.gameObject); // Уничтожаем GameObject'и
            }
        }
        saveSlotObjects.Clear();
        
        // Получаем все обычные сохранения (БЕЗ автосохранения - оно не показывается)
        List<SaveData> saves = SaveManager.Instance.GetAllSaves();
        
        // Создаем пустые слоты для всех доступных позиций
        int slotsToCreate = maxSaveSlots;
        
        Debug.Log($"Будет создано слотов: {slotsToCreate} (включая пустые)");
        
        // Сначала создаем слоты с существующими сохранениями
        for (int i = 0; i < saves.Count && i < maxSaveSlots; i++)
        {
            // displaySlotNumber = i + 1 (для пользователя), actualSlotNumber = i + 2 (фактический слот)
            CreateSaveSlotUI(saves[i], i + 1, i + 2);
        }
        
        // Создаем пустые слоты для оставшихся позиций
        for (int i = saves.Count; i < maxSaveSlots; i++)
        {
            var emptySave = new SaveData();
            emptySave.saveName = "Пустой слот";
            emptySave.slotNumber = i + 2; // actualSlotNumber
            CreateSaveSlotUI(emptySave, i + 1, i + 2);
        }
        
        Debug.Log($"Создано {saveSlotObjects.Count} слотов в контейнере");
        
        // Grid Layout сам разместит слоты, ручное размещение не нужно
    }
    
    private void CreateSaveSlotUI(SaveData saveData, int displaySlotNumber, int actualSlotNumber)
    {
        if (saveSlotPrefab == null || saveSlotsContainer == null) return;
        
        GameObject slotObject = Instantiate(saveSlotPrefab, saveSlotsContainer);
        
        // Убедимся что у созданного объекта есть RectTransform и он правильно настроен
        RectTransform slotRect = slotObject.GetComponent<RectTransform>();
        if (slotRect == null)
        {
            Debug.LogError("У префаба слота нет RectTransform!");
            return;
        }
        
        saveSlotObjects.Add(slotObject);
        
        // Новая структура префаба - ищем компоненты по правильным путям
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
        
        // Настраиваем текст с правильной нумерацией для пользователя
        if (titleText != null)
        {
            titleText.text = $"СЛОТ {displaySlotNumber}";
        }
        
        if (infoText != null)
        {
            if (saveData.saveName.Contains("Пустой слот"))
            {
                infoText.text = "Пустой слот";
                if (saveButton != null) saveButton.interactable = false; // Загрузка невозможна
                if (actionButton != null) actionButton.interactable = true; // Сохранение возможно
            }
            else
            {
                infoText.text = $"День {saveData.currentDay}\n{saveData.saveName}\n{saveData.saveTime:yyyy-MM-dd HH:mm}";
                if (saveButton != null) saveButton.interactable = true;
                if (actionButton != null) actionButton.interactable = true;
            }
        }
        
        // Настраиваем кнопки в зависимости от наличия сохранения и сцены
        bool hasSave = !saveData.saveName.Contains("Пустой слот");
        bool isMainMenu = SceneManager.GetActiveScene().name == "MainMenu";
        
        if (saveButton != null)
        {
            saveButton.onClick.RemoveAllListeners();
            
            if (hasSave)
            {
                // При наличии сохранения - загружаем
                saveButton.onClick.AddListener(() => LoadFromSlot(actualSlotNumber));
                var buttonText = saveButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null) buttonText.text = "Загрузить";
                saveButton.interactable = true;
            }
            else
            {
                // При отсутствии сохранения - не активна
                saveButton.interactable = false;
                var buttonText = saveButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null) buttonText.text = "Загрузить";
            }
        }
        
        if (actionButton != null)
        {
            actionButton.onClick.RemoveAllListeners();
            
            if (hasSave)
            {
                if (isMainMenu)
                {
                    // В главном меню - удаляем
                    actionButton.onClick.AddListener(() => DeleteSave(actualSlotNumber));
                    var buttonText = actionButton.GetComponentInChildren<TextMeshProUGUI>();
                    if (buttonText != null) buttonText.text = "Удалить";
                }
                else
                {
                    // В игре - сохраняем
                    actionButton.onClick.AddListener(() => SaveCurrentProgressToSlot(actualSlotNumber));
                    var buttonText = actionButton.GetComponentInChildren<TextMeshProUGUI>();
                    if (buttonText != null) buttonText.text = "Сохранить";
                }
                actionButton.interactable = true;
            }
            else
            {
                if(!isMainMenu){actionButton.interactable = true;}
                else{actionButton.interactable = false;}
                var buttonText = actionButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null) buttonText.text = isMainMenu ? "Удалить" : "Сохранить";
            }
        }
        
        Debug.Log($"Создан слот {displaySlotNumber} (фактический: {actualSlotNumber}), RectTransform настроен");
    }

    
    
    // УБРАЛИ ArrangeSlots - Grid Layout размещает слоты автоматически
    
    private void SaveCurrentProgressToSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            // Сохраняем текущий прогресс в указанный слот
            bool success = SaveManager.Instance.SaveGame(slotNumber);
            if (success)
            {
                Debug.Log($"SaveMenuManager: Текущий прогресс сохранен в слот {slotNumber}");
                RefreshSaveSlots(); // Обновляем отображение
            }
            else
            {
                Debug.LogError($"SaveMenuManager: Не удалось сохранить текущий прогресс в слот {slotNumber}");
            }
        }
    }
    
    private void UpdateAutoSaveButton()
    {
        if (autoSaveButton != null && autoSaveButtonText != null)
        {
            bool hasAutoSave = SaveManager.Instance.HasAutoSave();
            autoSaveButton.interactable = hasAutoSave;
            
            if (hasAutoSave)
            {
                SaveData autoSave = SaveManager.Instance.GetAutoSave();
                autoSaveButtonText.text = $"Автосохранение: {autoSave.GetFormattedSaveTime()}";
            }
            else
            {
                autoSaveButtonText.text = "Автосохранение: нет";
            }
        }
    }
    
    private void LoadFromSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            // Сначала загружаем данные сохранения
            SaveData saveData = SaveManager.Instance.LoadGame(slotNumber);
            Debug.Log($"SaveMenuManager: Загрузка слота {slotNumber}");
            
            if (saveData != null && !saveData.saveName.Contains("Пустой слот"))
            {
                // Проверяем здоровье в сохранении
                if (saveData.health <= 0)
                {
                    Debug.LogWarning("SaveMenuManager: Загрузка сохранения с 0 HP, возвращаем в главное меню");
                    SceneManager.LoadScene("MainMenu");
                    return;
                }
                
                HideSaveMenu();
                Debug.Log("SaveMenuManager: Сохранение успешно загружено");
                
                // Если в главном меню, используем статическое поле
                if (SceneManager.GetActiveScene().name == "MainMenu")
                {
                    GameManager.pendingSaveData = saveData;
                    SceneManager.LoadScene("Game");
                }
                else
                {
                    // В игре - применяем данные сразу и возобновляем игру
                    SaveManager.Instance.ApplySaveData(saveData);
                    HideAllMenus();
                    if (InGameMenuManager.Instance != null)
                    {
                        InGameMenuManager.Instance.ResumeGame();
                    }
                }
            }
            else
            {
                Debug.LogError("SaveMenuManager: Не удалось загрузить сохранение!");
            }
        }
    }
    
    public void LoadGame(int slotNumber)
    {
        SaveData saveData = SaveManager.Instance.LoadGame(slotNumber);
        if (saveData != null)
        {
            SaveManager.Instance.ApplySaveData(saveData);
            SceneManager.LoadScene("Game");
        }
    }
    
    public void SaveGame(int slotNumber)
    {
        bool success = SaveManager.Instance.SaveGame(slotNumber);
        if (success)
        {
            RefreshSaveSlots();
            UpdateSlotAfterSave(slotNumber);
        }
    }
    
    private void DeleteSave(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            bool success = SaveManager.Instance.DeleteSave(slotNumber);
            if (success)
            {
                Debug.Log($"SaveMenuManager: Слот {slotNumber} удален");
                RefreshSaveSlots();
            }
            else
            {
                Debug.LogError($"SaveMenuManager: Не удалось удалить слот {slotNumber}");
            }
        }
    }
    
    private void UpdateSlotAfterSave(int slotNumber)
    {
        // Просто обновляем все слоты после сохранения
        RefreshSaveSlots();
    }
    
    private void LoadAutoSave()
    {
        SaveData autoSave = SaveManager.Instance.LoadAutoSave();
        if (autoSave != null)
        {
            SaveManager.Instance.ApplySaveData(autoSave);
            SceneManager.LoadScene("Game");
        }
    }
    
    private void LoadAutoSaveOrStartNew()
    {
        if (SaveManager.Instance.HasAutoSave())
        {
            LoadAutoSave();
        }
        else
        {
            StartNewGame();
        }
    }
    
    private void StartNewGame()
    {
        // Сбрасываем состояние игры
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartDay(1);
        }
        SceneManager.LoadScene("Game");
    }
    
    private void LoadLastSave()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager не найден!");
            return;
        }
        
        SaveData lastSave = FindLastSave();
        if (lastSave != null)
        {
            // Проверяем здоровье в сохранении
            if (lastSave.health <= 0)
            {
                Debug.LogWarning("SaveMenuManager: Загрузка сохранения с 0 HP, возвращаем в главное меню");
                SceneManager.LoadScene("MainMenu");
                return;
            }
            
            HideSaveMenu();
            Debug.Log("SaveMenuManager: Последнее сохранение загружено");
            
            // Если в главном меню, используем статическое поле
            if (SceneManager.GetActiveScene().name == "MainMenu")
            {
                GameManager.pendingSaveData = lastSave;
                SceneManager.LoadScene("Game");
            }
            else
            {
                // В игре - применяем данные сразу и возобновляем игру
                SaveManager.Instance.ApplySaveData(lastSave);
                HideAllMenus();
                if (InGameMenuManager.Instance != null)
                {
                    InGameMenuManager.Instance.ResumeGame();
                }
            }
        }
        else
        {
            Debug.LogWarning("SaveMenuManager: Последнее сохранение не найдено!");
        }
    }
    
    private SaveData FindLastSave()
    {
        SaveData lastSave = null;
        System.DateTime lastTime = System.DateTime.MinValue;
        
        // Проверяем автосохранение (слот 1)
        SaveData autoSave = SaveManager.Instance.LoadGame(SaveManager.AUTO_SAVE_SLOT);
        if (autoSave != null && !autoSave.saveName.Contains("Пустой слот"))
        {
            lastSave = autoSave;
            lastTime = autoSave.saveTime;
        }
        
        // Проверяем обычные сохранения (слоты 2-9)
        for (int i = 2; i <= SaveManager.Instance.maxSaveSlots + 1; i++)
        {
            SaveData save = SaveManager.Instance.LoadGame(i);
            if (save != null && !save.saveName.Contains("Пустой слот") && save.saveTime > lastTime)
            {
                lastSave = save;
                lastTime = save.saveTime;
            }
        }
        
        return lastSave;
    }
    
    public void LoadSettingsToUI()
    {
        // Делегируем загрузку настроек в InGameMenuManager если он доступен
        if (InGameMenuManager.Instance != null)
        {
            InGameMenuManager.Instance.LoadSettingsToUI();
        }
        else if (SettingsManager.Instance != null)
        {
            // Fallback: прямая загрузка если InGameMenuManager недоступен (только для главного меню)
            LoadSettingsDirectly();
        }
        else
        {
            Debug.LogWarning("SettingsManager.Instance не найден!");
        }
    }
    
    private void LoadSettingsDirectly()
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
    
    private void SaveToSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            // Сохраняем в указанный слот
            bool success = SaveManager.Instance.SaveGame(slotNumber);
            if (success)
            {
                Debug.Log($"SaveMenuManager: Игра сохранена в слот {slotNumber}");
                RefreshSaveSlots();
            }
            else
            {
                Debug.LogError($"SaveMenuManager: Не удалось сохранить игру в слот {slotNumber}");
            }
        }
    }
    
    // Методы для вызова из UI кнопок
    public void OnSaveGameButtonClicked()
    {
        ShowSaveMenu();
    }
    
    public void OnLoadGameButtonClicked()
    {
        ShowSaveMenu();
    }
    
    public void OnSettingsButtonClicked()
    {
        ShowSettingsMenu();
    }
    
    public void OnQuitButtonClicked()
    {
        Application.Quit();
    }
}
