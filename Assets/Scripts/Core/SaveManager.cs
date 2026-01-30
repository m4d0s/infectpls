using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;

/// <summary>
/// Режим работы SaveManager
/// </summary>
public enum SaveManagerMode
{
    Save,      // Режим сохранения
    Load       // Режим загрузки
}

/// <summary>
/// Менеджер сохранений игры - управляет сохранением и загрузкой игры
/// </summary>
public class SaveManager : MonoBehaviour
{
    #region Singleton Pattern
    public static SaveManager Instance { get; private set; }

    /// <summary>
    /// Получить экземпляр SaveManager с поиском по сцене
    /// </summary>
    public static SaveManager GetInstance()
    {
        if (Instance == null)
        {
            // Ищем SaveManager на сцене даже если он неактивен
            Instance = FindAnyObjectByType<SaveManager>();
            if (Instance != null)
            {
                Logger.Log("SaveManager найден через FindAnyObjectByType", "SaveManager");
            }
        }
        return Instance;
    }

    private void Awake()
    {
        // Проверяем, есть ли уже экземпляр
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("SaveManager инициализирован", "SaveManager");
            DontDestroyOnLoad(gameObject);
            InitializeSaveSystem();
            
            // Подписываемся на события смены сцены
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
            
            // Устанавливаем начальный режим на основе текущей сцены
            UpdateModeFromCurrentScene();
        }
        else if (Instance != this)
        {
            // Если это другой экземпляр, уничтожаем его
            Logger.LogWarning("SaveManager: уничтожен дубликат", "SaveManager");
            Destroy(gameObject);
        }
        // Если Instance уже установлен и это тот же объект, ничего не делаем
    }

    private void Start()
    {
        // Дополнительная проверка на случай, если Awake не сработал правильно
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("SaveManager инициализирован в Start", "SaveManager");
            DontDestroyOnLoad(gameObject);
            InitializeSaveSystem();
            
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
            UpdateModeFromCurrentScene();
        }
    }

    private void OnDestroy()
    {
        // Отписываемся от событий смены сцены
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    #endregion

    #region Save Settings
    [Header("Save Settings")]
    public int maxSaveSlots = 8;
    public bool enableAutoSave = true;

    private string savePath;
    private const string SAVE_FOLDER = "Saves";
    private const string SAVE_EXTENSION = ".json";

    // Константы
    public const int AUTO_SAVE_SLOT = 1;
    public const int QUICK_SAVE_SLOT = 1;
    #endregion

    #region Scene Management
    [Header("Scene Management")]
    public SaveManagerMode currentMode = SaveManagerMode.Load;
    
    private string currentSceneName = "";
    #endregion

    #region UI Settings
    [Header("UI Settings")]
    public GameObject saveMenuPrefab;
    public GameObject saveSlotPrefab; // Префаб слота сохранения
    public Transform savesContainer; // Контейнер для слотов сохранений
    public int numberOfSaveSlots = 8; // Количество генерируемых слотов
    public Button returnToMenuButton;
    public Button autoSaveButton;
    public TextMeshProUGUI autoSaveText;
    
    // Ссылки на UI элементы префаба
    private GameObject currentSaveMenu;
    private Button[] saveButtons;
    private TextMeshProUGUI[] infoTexts;
    private Button backButton;
    
    // Навигация между панелями
    private GameObject previousPanel;
    private GameObject currentPanel;
    #endregion

    #region Initialization
    /// <summary>
    /// Инициализация системы сохранений
    /// </summary>
    private void InitializeSaveSystem()
    {
        savePath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
        
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            Logger.Log($"Создана папка для сохранений: {savePath}", "SaveManager");
        }
        
        // Настройка кнопки возврата в меню
        if (returnToMenuButton != null)
        {
            returnToMenuButton.onClick.AddListener(ReturnToMenu);
        }
        
        // Настройка кнопки автосохранения
        if (autoSaveButton != null)
        {
            autoSaveButton.onClick.AddListener(PerformAutoSave);
        }
        
        // Обновление текста автосохранения
        UpdateAutoSaveUI();
        
        Logger.Log("Система сохранений инициализирована", "SaveManager");
    }
    #endregion

    #region Save Operations
    /// <summary>
    /// Создание данных сохранения
    /// </summary>
    public SaveData CreateSaveData(string customName = null)
    {
        if (CoreManager.Instance == null)
        {
            Logger.LogWarning("CoreManager не найден!", "SaveManager");
            return null;
        }
        
        SaveData saveData = new SaveData("Сохранение");
        
        // Сохранение состояния игры
        saveData.currentDay = CoreManager.Instance.currentDay;
        saveData.currentGameDate = CoreManager.Instance.currentGameDate;
        saveData.health = CoreManager.Instance.health;
        saveData.mistakes = CoreManager.Instance.mistakes;
        saveData.timeRemaining = CoreManager.Instance.timeRemaining;
        saveData.isGameOver = CoreManager.Instance.isGameOver;
        saveData.isDayOver = CoreManager.Instance.isDayOver;
        saveData.microbesRemaining = CoreManager.Instance.microbesRemaining;
        saveData.microbesProcessed = CoreManager.Instance.microbesProcessed;
        saveData.isSpecialDay = CoreManager.Instance.isSpecialDay;
        saveData.specialDayRuleText = CoreManager.Instance.specialDayRuleText;
        
        // Установка имени сохранения
        if (!string.IsNullOrEmpty(customName))
        {
            saveData.saveName = customName;
        }
        else
        {
            saveData.saveName = $"Сохранение - День {saveData.currentDay}";
        }
        
        // Сохранение настроек
        if (SettingsManager.Instance != null)
        {
            saveData.masterVolume = SettingsManager.Instance.masterVolume;
            saveData.musicVolume = SettingsManager.Instance.musicVolume;
            saveData.sfxVolume = SettingsManager.Instance.sfxVolume;
            saveData.graphicsQuality = SettingsManager.Instance.graphicsQuality;
            saveData.fullscreen = SettingsManager.Instance.fullscreen;
            saveData.resolutionIndex = SettingsManager.Instance.resolutionIndex;
        }
        
        // Сохранение данных энциклопедии
        if (EncyclopediaSystem.Instance != null)
        {
            saveData.encyclopediaData = EncyclopediaSystem.Instance.GetEncyclopediaSaveData();
        }
        
        
        return saveData;
    }

    /// <summary>
    /// Сохранение игры
    /// </summary>
    public bool SaveGame(int slotNumber, string customName = null)
    {
        Logger.Log($"SaveGame(slot={slotNumber}, name={customName})", "SaveManager");
        
        // Проверяем, что мы в режиме сохранения
        if (!IsInSaveMode())
        {
            Logger.LogWarning("Попытка сохранения в режиме загрузки. Операция отменена.", "SaveManager");
            return false;
        }
        
        if (slotNumber < 1 || slotNumber > maxSaveSlots + 1)
        {
            Logger.LogError($"Неверный слот сохранения: {slotNumber}. Допустимы: 1 (автосохранение), 2-{maxSaveSlots + 1} (обычные)", "SaveManager");
            return false;
        }
        
        SaveData saveData = CreateSaveData(customName);
        
        if (saveData == null)
        {
            Logger.LogError("Не удалось создать SaveData", "SaveManager");
            return false;
        }
        
        // Проверка здоровья (кроме автосохранения)
        if (slotNumber != AUTO_SAVE_SLOT && saveData.health <= 0)
        {
            Logger.LogWarning($"Сохранение отменено - здоровье равно 0 (слот {slotNumber})", "SaveManager");
            return false;
        }
        
        string fileName = GetSaveFileName(slotNumber);
        string filePath = Path.Combine(savePath, fileName);
        string slotType = slotNumber == AUTO_SAVE_SLOT ? "автосохранение" : $"слот {slotNumber - 1}";

        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(filePath, json);
            
            Logger.Log($"Игра сохранена в {slotType}: {saveData.saveName}", "SaveManager");
            Logger.LogSaveOperation("Сохранение", slotType, true);
            
            // Обновляем UI автосохранения если это автосохранение
            if (slotNumber == AUTO_SAVE_SLOT)
            {
                UpdateAutoSaveUI();
            }
            
            return true;
        }
        catch (System.Exception e)
        {
            Logger.LogError($"Ошибка сохранения: {e.Message}", "SaveManager");
            Logger.LogSaveOperation("Сохранение", slotType, false);
            return false;
        }
    }

    /// <summary>
    /// Получение имени файла сохранения
    /// </summary>
    private string GetSaveFileName(int slotNumber)
    {
        if (slotNumber == AUTO_SAVE_SLOT)
        {
            return $"autosave{SAVE_EXTENSION}";
        }
        return $"slot_{slotNumber}{SAVE_EXTENSION}";
    }

    /// <summary>
    /// Автосохранение
    /// </summary>
    public bool AutoSave()
    {
        SaveData saveData = CreateSaveData();
        if (saveData == null) 
        {
            Logger.LogWarning("Не удалось создать SaveData для автосохранения", "SaveManager");
            return false;
        }
        
        if (saveData.health <= 0)
        {
            Logger.LogWarning("Автосохранение отменено - здоровье равно 0", "SaveManager");
            return false;
        }
        
        return SaveGame(AUTO_SAVE_SLOT, $"Автосохранение - День {saveData.currentDay}");
    }

    /// <summary>
    /// Автосохранение в конце дня
    /// </summary>
    public void AutoSaveOnDayEnd()
    {
        if (enableAutoSave && CoreManager.Instance != null)
        {
            Logger.Log("Автосохранение в конце дня", "SaveManager");
            AutoSave();
        }
    }

    /// <summary>
    /// Быстрое сохранение
    /// </summary>
    public bool QuickSave()
    {
        if (CoreManager.Instance != null && CoreManager.Instance.health <= 0)
        {
            Logger.LogWarning("Быстрое сохранение отменено - здоровье равно 0", "SaveManager");
            return false;
        }
        
        return SaveGame(QUICK_SAVE_SLOT, $"Быстрое сохранение - День {CoreManager.Instance.currentDay}");
    }
    #endregion

    #region Load Operations
    /// <summary>
    /// Загрузка игры
    /// </summary>
    public SaveData LoadGame(int slotNumber)
    {
        // Проверяем, что мы в режиме загрузки (или в игре для автосохранения)
        if (!IsInLoadMode() && slotNumber != AUTO_SAVE_SLOT)
        {
            Logger.LogWarning("Попытка загрузки в режиме сохранения. Операция отменена.", "SaveManager");
            return null;
        }
        
        if (slotNumber < 1 || slotNumber > maxSaveSlots + 1)
        {
            Logger.LogError($"Неверный слот сохранения: {slotNumber}. Допустимы: 1 (автосохранение), 2-{maxSaveSlots + 1} (обычные)", "SaveManager");
            return null;
        }
        
        string fileName = GetSaveFileName(slotNumber);
        string filePath = Path.Combine(savePath, fileName);
        
        return LoadSaveFromFile(filePath);
    }

    /// <summary>
    /// Загрузка сохранения из файла
    /// </summary>
    private SaveData LoadSaveFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Logger.Log($"Файл сохранения не найден: {filePath}", "SaveManager");
            return new SaveData("Пустой слот");
        }

        try
        {
            string jsonData = File.ReadAllText(filePath);
            SaveData saveData = JsonUtility.FromJson<SaveData>(jsonData);
            
            if (saveData == null)
            {
                Logger.LogWarning($"Не удалось десериализовать сохранение из файла: {filePath}", "SaveManager");
                return new SaveData("Пустой слот");
            }
            
            Logger.Log($"Сохранение загружено: {saveData.saveName}", "SaveManager");
            Logger.LogSaveOperation("Загрузка", Path.GetFileName(filePath), true);
            
            return saveData;
        }
        catch (System.Exception e)
        {
            Logger.LogError($"Ошибка загрузки сохранения из файла {filePath}: {e.Message}", "SaveManager");
            Logger.LogSaveOperation("Загрузка", Path.GetFileName(filePath), false);
            return new SaveData("Пустой слот");
        }
    }

    /// <summary>
    /// Применение данных сохранения
    /// </summary>
    public void ApplySaveData(SaveData saveData)
    {
        if (CoreManager.Instance == null || saveData == null)
        {
            Logger.LogWarning("CoreManager или SaveData отсутствуют!", "SaveManager");
            return;
        }
        
        // Восстановление состояния игры
        CoreManager.Instance.currentDay = saveData.currentDay;
        CoreManager.Instance.currentGameDate = saveData.currentGameDate;
        CoreManager.Instance.health = saveData.health;
        CoreManager.Instance.mistakes = saveData.mistakes;
        CoreManager.Instance.timeRemaining = saveData.timeRemaining;
        CoreManager.Instance.isGameOver = saveData.isGameOver;
        CoreManager.Instance.isDayOver = saveData.isDayOver;
        CoreManager.Instance.microbesRemaining = saveData.microbesRemaining;
        CoreManager.Instance.microbesProcessed = saveData.microbesProcessed;
        CoreManager.Instance.isSpecialDay = saveData.isSpecialDay;
        CoreManager.Instance.specialDayRuleText = saveData.specialDayRuleText;
        
        // Восстановление настроек
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.masterVolume = saveData.masterVolume;
            SettingsManager.Instance.musicVolume = saveData.musicVolume;
            SettingsManager.Instance.sfxVolume = saveData.sfxVolume;
            SettingsManager.Instance.graphicsQuality = saveData.graphicsQuality;
            SettingsManager.Instance.fullscreen = saveData.fullscreen;
            SettingsManager.Instance.resolutionIndex = saveData.resolutionIndex;
            
            SettingsManager.Instance.ApplyCurrentSettings();
        }
        
        // Восстановление данных энциклопедии
        if (EncyclopediaSystem.Instance != null && saveData.encyclopediaData != null)
        {
            EncyclopediaSystem.Instance.ApplyEncyclopediaSaveData(saveData.encyclopediaData);
        }
        
        // Обновление UI автосохранения
        UpdateAutoSaveUI();
        
        // Обновление UI
        if (GameUI.Instance != null)
        {
            GameUI.Instance.UpdateDay(saveData.currentDay);
            GameUI.Instance.UpdateScore(saveData.health);
            GameUI.Instance.UpdateMistakes(saveData.mistakes);
            
            if (CoreManager.Instance.IsTimerDayPublic(CoreManager.Instance.currentDay))
            {
                GameUI.Instance.UpdateTime(CoreManager.Instance.timeRemaining);
                GameUI.Instance.UpdateMicrobeCounter(CoreManager.Instance.microbesProcessed);
            }
            else
            {
                GameUI.Instance.UpdateMicrobeCounter(CoreManager.Instance.microbesRemaining);
            }
        }
        
        Logger.Log($"Сохранение '{saveData.saveName}' применено", "SaveManager");
    }

    /// <summary>
    /// Получение всех сохранений
    /// </summary>
    public List<SaveData> GetAllSaves()
    {
        List<SaveData> saves = new List<SaveData>();
        
        for (int i = 2; i <= maxSaveSlots + 1; i++)
        {
            SaveData save = LoadGame(i);
            if (save != null)
            {
                saves.Add(save);
            }
            else
            {
                saves.Add(new SaveData($"Пустой слот {i - 1}"));
            }
        }
        
        return saves;
    }

    /// <summary>
    /// Проверка наличия автосохранения
    /// </summary>
    public bool HasAutoSave()
    {
        string fileName = GetSaveFileName(AUTO_SAVE_SLOT);
        string filePath = Path.Combine(savePath, fileName);
        return File.Exists(filePath);
    }

    /// <summary>
    /// Получение данных автосохранения
    /// </summary>
    public SaveData GetAutoSave()
    {
        return LoadGame(AUTO_SAVE_SLOT);
    }
    #endregion

    #region Save Management
    /// <summary>
    /// Удаление сохранения
    /// </summary>
    public bool DeleteSave(int slotNumber)
    {
        if (slotNumber < 0 || slotNumber > maxSaveSlots)
        {
            Logger.LogError($"Неверный слот сохранения: {slotNumber}. Допустимы: 0 (автосохранение), 1-{maxSaveSlots} (обычные)", "SaveManager");
            return false;
        }
        
        string fileName = GetSaveFileName(slotNumber);
        string filePath = Path.Combine(savePath, fileName);
        
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                string slotType = slotNumber == AUTO_SAVE_SLOT ? "автосохранение" : $"слот {slotNumber - 1}";
                Logger.Log($"Сохранение в {slotType} удалено", "SaveManager");
                Logger.LogSaveOperation("Удаление", slotType, true);
                return true;
            }
            else
            {
                string slotType = slotNumber == AUTO_SAVE_SLOT ? "автосохранение" : $"слоте {slotNumber - 1}";
                Logger.LogWarning($"Файл сохранения в {slotType} не найден", "SaveManager");
                return false;
            }
        }
        catch (Exception e)
        {
            Logger.LogError($"Ошибка удаления сохранения: {e.Message}", "SaveManager");
            Logger.LogSaveOperation("Удаление", $"слот {slotNumber}", false);
            return false;
        }
    }

    /// <summary>
    /// Очистка всех сохранений
    /// </summary>
    public void ClearAllSaves()
    {
        try
        {
            if (Directory.Exists(savePath))
            {
                string[] files = Directory.GetFiles(savePath, $"*{SAVE_EXTENSION}");
                foreach (string file in files)
                {
                    File.Delete(file);
                }
                Logger.Log("Все сохранения удалены", "SaveManager");
                Logger.LogSaveOperation("Очистка", "все сохранения", true);
            }
        }
        catch (Exception e)
        {
            Logger.LogError($"Ошибка очистки сохранений: {e.Message}", "SaveManager");
            Logger.LogSaveOperation("Очистка", "все сохранения", false);
        }
    }

    /// <summary>
    /// Получение информации о сохранении
    /// </summary>
    public string GetSaveInfo(int slotNumber)
    {
        SaveData save = LoadGame(slotNumber);
        if (save == null) return "Ошибка загрузки";
        
        if (save.IsEmpty()) return "Пустой слот";
        
        return $"{save.saveName} - {save.GetFormattedSaveTime()}";
    }
    #endregion

    #region UI Management
    /// <summary>
    /// Показ меню сохранений
    /// </summary>
    public void ShowSaveMenu(GameObject previousPanel = null, GameObject savePanel = null, Button backButton = null)
    {
        Debug.Log("ShowSaveMenu вызван");
        Debug.Log($"previousPanel: {previousPanel?.name ?? "null"}");
        Debug.Log($"savePanel: {savePanel?.name ?? "null"}");
        Debug.Log($"backButton: {backButton?.name ?? "null"}");
        Debug.Log($"currentMode: {currentMode}");
        
        // Сохраняем ссылки на панели для навигации
        this.previousPanel = previousPanel;
        this.currentPanel = savePanel;
        this.backButton = backButton;
        
        if (savePanel != null)
        {
            Debug.Log("savePanel не null, скрываем предыдущую и показываем сохранения");
            // Скрываем предыдущую панель
            if (previousPanel != null)
            {
                previousPanel.SetActive(false);
                Debug.Log($"previousPanel {previousPanel.name} скрыт");
            }
            
            // Показываем панель сохранений
            savePanel.SetActive(true);
            Debug.Log($"savePanel {savePanel.name} показан");
            
            // Генерируем слоты
            Debug.Log("Вызываем GenerateSaveSlots");
            GenerateSaveSlots();
        }
        else
        {
            Logger.LogError("Панель сохранений не передана", "SaveManager");
            Debug.LogError("Панель сохранений не передана!");
            return;
        }
        
        // Обновляем состояние слотов
        UpdateSaveSlotsState();
        UpdateSaveInfo();
        
        Debug.Log("ShowSaveMenu завершен успешно");
    }

    /// <summary>
    /// Скрытие меню сохранений
    /// </summary>
    public void HideSaveMenu()
    {
        // Возвращаемся к предыдущей панели если она есть
        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
            currentPanel?.SetActive(false);
            
            previousPanel = null;
            currentPanel = null;
        }
        else if (currentSaveMenu != null)
        {
            Destroy(currentSaveMenu);
            currentSaveMenu = null;
        }
        
        // Очищаем ссылки на UI элементы
        saveButtons = null;
        infoTexts = null;
        backButton = null;
        
        Logger.LogUIAction("Меню сохранений скрыто");
    }

    /// <summary>
    /// Поиск UI элементов в префабе по именам
    /// </summary>
    private void FindUIElements()
    {
        if (currentSaveMenu == null) return;

        // Находим все кнопки с именем "load" и "save"
        Button[] allButtons = currentSaveMenu.GetComponentsInChildren<Button>(true);
        saveButtons = Array.FindAll(allButtons, btn => 
            btn.gameObject.name == "load" || btn.gameObject.name == "save");

        // Находим все тексты с именем "info"
        TextMeshProUGUI[] allTexts = currentSaveMenu.GetComponentsInChildren<TextMeshProUGUI>(true);
        infoTexts = Array.FindAll(allTexts, txt => txt.gameObject.name == "info");

        // Кнопка возврата уже передана как параметр, ищем только если не передана
        if (backButton == null)
        {
            Button[] saveMenuButtons = currentSaveMenu.GetComponentsInChildren<Button>(true);
            backButton = Array.Find(saveMenuButtons, btn => 
                btn.gameObject.name != "load" && btn.gameObject.name != "save");
        }

        Logger.Log($"Найдено UI элементов: {saveButtons?.Length ?? 0} кнопок сохранения, {infoTexts?.Length ?? 0} текстов информации", "SaveManager");
    }

    /// <summary>
    /// Генерация слотов сохранений по префабу
    /// </summary>
    private void GenerateSaveSlots()
    {
        Debug.Log("GenerateSaveSlots вызван");
        Debug.Log($"savesContainer: {savesContainer?.name ?? "null"}");
        Debug.Log($"saveSlotPrefab: {saveSlotPrefab?.name ?? "null"}");
        Debug.Log($"numberOfSaveSlots: {numberOfSaveSlots}");
        
        if (savesContainer == null || saveSlotPrefab == null)
        {
            Logger.LogWarning("Контейнер или префаб слота не назначены", "SaveManager");
            Debug.LogError("Контейнер или префаб слота не назначены!");
            return;
        }

        Debug.Log("Очищаем контейнер от старых слотов");
        // Очищаем контейнер от старых слотов
        foreach (Transform child in savesContainer)
        {
            Destroy(child.gameObject);
        }

        Debug.Log($"Генерируем {numberOfSaveSlots} новых слотов");
        // Генерируем новые слоты
        saveButtons = new Button[numberOfSaveSlots];
        infoTexts = new TextMeshProUGUI[numberOfSaveSlots];

        for (int i = 0; i < numberOfSaveSlots; i++)
        {
            Debug.Log($"Создаем слот #{i}");
            GameObject slotInstance = Instantiate(saveSlotPrefab, savesContainer);
            slotInstance.name = $"SaveSlot_{i + 2}";

            // Находим компоненты в слоте
            Button slotButton = slotInstance.GetComponentInChildren<Button>();
            TextMeshProUGUI slotText = slotInstance.GetComponentInChildren<TextMeshProUGUI>();
            
            Debug.Log($"Слот #{i}: Button={slotButton != null}, Text={slotText != null}");

            if (slotButton != null)
            {
                saveButtons[i] = slotButton;
                int slotIndex = i + 2; // Слоты начинаются с 2 (1 - автосохранение)
                
                // Добавляем обработчик в зависимости от режима
                slotButton.onClick.RemoveAllListeners();
                slotButton.onClick.AddListener(() => OnSaveSlotClicked(slotIndex));
                Debug.Log($"Добавлен обработчик для слота #{i} (индекс {slotIndex})");
            }

            if (slotText != null)
            {
                infoTexts[i] = slotText;
            }
        }

        // Подстраиваем размер контейнера под слоты
        AdjustContainerSize();
        
        Logger.Log($"Сгенерировано {numberOfSaveSlots} слотов сохранений", "SaveManager");
        Debug.Log("GenerateSaveSlots завершен успешно");
    }

    /// <summary>
    /// Подстройка размера контейнера под слоты
    /// </summary>
    private void AdjustContainerSize()
    {
        if (savesContainer == null || saveSlotPrefab == null) return;

        // Получаем размеры префаба слота
        RectTransform slotPrefabRect = saveSlotPrefab.GetComponent<RectTransform>();
        if (slotPrefabRect == null) return;

        RectTransform containerRect = savesContainer.GetComponent<RectTransform>();
        if (containerRect == null) return;

        // Получаем LayoutGroup если есть
        HorizontalOrVerticalLayoutGroup layoutGroup = savesContainer.GetComponent<HorizontalOrVerticalLayoutGroup>();
        if (layoutGroup != null)
        {
            // Если есть LayoutGroup, даем ему управлять размером
            ContentSizeFitter sizeFitter = savesContainer.GetComponent<ContentSizeFitter>();
            if (sizeFitter == null)
            {
                sizeFitter = savesContainer.gameObject.AddComponent<ContentSizeFitter>();
                sizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            Logger.Log("Добавлен ContentSizeFitter для автоматического размера контейнера", "SaveManager");
        }
        else
        {
            // Если нет LayoutGroup, рассчитываем размер вручную
            float slotWidth = slotPrefabRect.rect.width;
            float slotHeight = slotPrefabRect.rect.height;
            
            // Предполагаем вертикальное расположение слотов
            float totalHeight = slotHeight * numberOfSaveSlots;
            float totalWidth = slotWidth;
            
            // Добавляем отступы если есть
            if (layoutGroup != null)
            {
                totalHeight += layoutGroup.spacing * (numberOfSaveSlots - 1);
                totalHeight += layoutGroup.padding.top + layoutGroup.padding.bottom;
                totalWidth += layoutGroup.padding.left + layoutGroup.padding.right;
            }
            
            // Устанавливаем размер контейнера
            containerRect.sizeDelta = new Vector2(totalWidth, totalHeight);
            
            Logger.Log($"Размер контейнера установлен: {totalWidth}x{totalHeight}", "SaveManager");
        }
    }

    /// <summary>
    /// Обработка клика на слот сохранения
    /// </summary>
    private void OnSaveSlotClicked(int slotIndex)
    {
        if (IsInSaveMode())
        {
            // Режим сохранения
            SaveToSlot(slotIndex);
        }
        else if (IsInLoadMode())
        {
            // Режим загрузки
            LoadFromSlot(slotIndex);
        }
    }

    /// <summary>
    /// Обновление состояния слотов сохранений (активность кнопок)
    /// </summary>
    private void UpdateSaveSlotsState()
    {
        if (saveButtons == null || infoTexts == null) return;

        for (int i = 0; i < saveButtons.Length; i++)
        {
            int slotIndex = i + 2; // Слоты начинаются с 2 (1 - автосохранение)
            Button button = saveButtons[i];
            TextMeshProUGUI text = infoTexts[i];

            if (button != null && text != null)
            {
                SaveData saveData = LoadGame(slotIndex);
                
                if (saveData != null && !saveData.IsEmpty())
                {
                    // Слот не пустой - всегда активен
                    button.interactable = true;
                    
                    if (IsInLoadMode())
                    {
                        text.text = saveData.GetShortInfo();
                    }
                    else
                    {
                        text.text = $"{saveData.GetShortInfo()} (перезаписать)";
                    }
                }
                else
                {
                    // Слот пустой
                    if (IsInLoadMode())
                    {
                        button.interactable = false; // В режиме загрузки нельзя нажимать пустые
                        text.text = "Пустой слот";
                    }
                    else
                    {
                        button.interactable = true; // В режиме сохранения можно сохранять в любые
                        text.text = "Новый слот";
                    }
                }
            }
        }
        
        // Обновляем UI автосохранения
        UpdateAutoSaveUI();
    }

    /// <summary>
    /// Обновление информации о сохранениях
    /// </summary>
    private void UpdateSaveInfo()
    {
        if (infoTexts == null) return;

        List<SaveData> saves = GetAllSaves();

        for (int i = 0; i < infoTexts.Length && i < saves.Count; i++)
        {
            if (infoTexts[i] != null)
            {
                SaveData save = saves[i];
                infoTexts[i].text = save.GetShortInfo();
                
                // Обновляем состояние кнопок
                if (i < saveButtons?.Length)
                {
                    bool isEmpty = save.IsEmpty();
                    saveButtons[i].interactable = !isEmpty;
                    
                    // Изменение цвета для пустых слотов
                    var colors = saveButtons[i].colors;
                    colors.normalColor = isEmpty ? Color.gray : Color.white;
                    saveButtons[i].colors = colors;
                }
            }
        }
    }

    /// <summary>
    /// Возврат в главное меню
    /// </summary>
    private void ReturnToMenu()
    {
        HideSaveMenu();
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        Logger.LogUIAction("Возврат в главное меню");
    }

    /// <summary>
    /// Обработка клика на кнопку возврата
    /// </summary>
    private void OnBackButtonClicked()
    {
        HideSaveMenu();
        Logger.LogUIAction("Клик на кнопку возврата в меню сохранений");
    }

    /// <summary>
    /// Сохранение в слот
    /// </summary>
    private void SaveToSlot(int slotNumber)
    {
        if (SaveGame(slotNumber))
        {
            UpdateSaveInfo();
            UpdateSaveSlotsState(); // Обновляем состояние после сохранения
            Logger.LogUIAction($"Игра сохранена в слот {slotNumber}");
        }
    }

    /// <summary>
    /// Загрузка из слота
    /// </summary>
    private void LoadFromSlot(int slotNumber)
    {
        SaveData saveData = LoadGame(slotNumber);
        if (saveData != null && !saveData.IsEmpty())
        {
            Logger.LogUIAction($"Загрузка из слота {slotNumber}");
            
            // Установка данных для загрузки
            CoreManager.pendingSaveData = saveData;
            
            // Загрузка игровой сцены
            UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
        }
        else
        {
            Logger.LogWarning($"Попытка загрузки из пустого слота {slotNumber}", "SaveManager");
        }
    }

    /// <summary>
    /// Обновление UI автосохранения
    /// </summary>
    private void UpdateAutoSaveUI()
    {
        if (autoSaveText != null)
        {
            SaveData autoSave = GetAutoSave();
            if (autoSave != null && !autoSave.IsEmpty())
            {
                autoSaveText.text = $"Автосохранение: {autoSave.GetShortInfo()}";
            }
            else
            {
                autoSaveText.text = "Автосохранение: Нет данных";
            }
        }
    }

    /// <summary>
    /// Выполнение автосохранения
    /// </summary>
    private void PerformAutoSave()
    {
        if (AutoSave())
        {
            UpdateAutoSaveUI();
            Logger.LogUIAction("Автосохранение выполнено");
        }
        else
        {
            Logger.LogWarning("Не удалось выполнить автосохранение", "SaveManager");
        }
    }
    #endregion

    #region Scene Management
    /// <summary>
    /// Обработчик события загрузки сцены
    /// </summary>
    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        string newSceneName = scene.name;
        Logger.Log($"Загружена сцена: {newSceneName}", "SaveManager");
        
        // Если сцена изменилась, обновляем режим
        if (newSceneName != currentSceneName)
        {
            currentSceneName = newSceneName;
            UpdateModeFromCurrentScene();
            UpdateUIForCurrentMode();
        }
    }

    /// <summary>
    /// Обновление режима на основе текущей сцены
    /// </summary>
    private void UpdateModeFromCurrentScene()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        SaveManagerMode newMode;
        
        switch (sceneName)
        {
            case "MainMenu":
                newMode = SaveManagerMode.Load;
                break;
            case "Game":
                newMode = SaveManagerMode.Save;
                break;
            default:
                // По умолчанию считаем сценой главного меню
                newMode = SaveManagerMode.Load;
                break;
        }
        
        if (newMode != currentMode)
        {
            SaveManagerMode oldMode = currentMode;
            currentMode = newMode;
            Logger.Log($"Режим SaveManager изменен: {oldMode} -> {newMode}", "SaveManager");
        }
    }

    /// <summary>
    /// Обновление UI для текущего режима
    /// </summary>
    private void UpdateUIForCurrentMode()
    {
        switch (currentMode)
        {
            case SaveManagerMode.Load:
                // В главном меню показываем только загрузку
                SetSaveMenuMode(false); // false = режим загрузки
                break;
                
            case SaveManagerMode.Save:
                // В игре показываем сохранение и загрузку
                SetSaveMenuMode(true); // true = режим сохранения
                break;
        }
    }

    /// <summary>
    /// Установка режима меню сохранений
    /// </summary>
    /// <param name="isSaveMode">true - режим сохранения, false - режим загрузки</param>
    public void SetSaveMenuMode(bool isSaveMode)
    {
        if (currentSaveMenu != null)
        {
            // Здесь можно обновить UI элементы для соответствующего режима
            // Например, изменить заголовок, показать/скрыть кнопки сохранения
            Logger.LogUIAction($"Меню сохранений переключено в режим {(isSaveMode ? "сохранения" : "загрузки")}");
        }
    }

    /// <summary>
    /// Получить текущий режим работы
    /// </summary>
    public SaveManagerMode GetCurrentMode()
    {
        return currentMode;
    }

    /// <summary>
    /// Проверить, находится ли игра в режиме сохранения
    /// </summary>
    public bool IsInSaveMode()
    {
        return currentMode == SaveManagerMode.Save;
    }

    /// <summary>
    /// Проверить, находится ли игра в режиме загрузки
    /// </summary>
    public bool IsInLoadMode()
    {
        return currentMode == SaveManagerMode.Load;
    }
    #endregion
}
