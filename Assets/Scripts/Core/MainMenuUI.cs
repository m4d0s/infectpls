using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// UI менеджер главного меню - управляет интерфейсом главного меню
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    #region Singleton Pattern
    public static MainMenuUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("MainMenuUI инициализирован", "MainMenuUI");
        }
        else
        {
            Logger.LogWarning("MainMenuUI: уничтожен дубликат", "MainMenuUI");
            Destroy(gameObject);
        }
    }
    #endregion

    #region UI References
    [Header("Main Menu Buttons")]
    public Button newGameButton;
    public Button continueButton;
    public Button savesButton;
    public Button settingsButton;
    public Button exitButton;

    [Header("Continue Button")]
    public TextMeshProUGUI continueButtonText;

    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject savesMenuPanel;
    public GameObject settingsMenuPanel;

    [Header("Back Buttons")]
    public Button savesBackButton;
    public Button settingsBackButton;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeUI();
        UpdateContinueButton();
        
        // Подписываемся на события сцены для обновления кнопки продолжения
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// Инициализация UI
    /// </summary>
    private void InitializeUI()
    {
        // Основные кнопки
        if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGameClicked);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);
        if (savesButton != null) savesButton.onClick.AddListener(OnSavesClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (exitButton != null) exitButton.onClick.AddListener(OnExitClicked);

        Logger.Log("Главное меню инициализировано", "MainMenuUI");
    }

    /// <summary>
    /// Скрытие всех панелей
    /// </summary>
    private void HideAllPanels()
    {
        // Больше нет панелей для скрытия - все управляется системными менеджерами
    }
    #endregion

    #region Main Menu Actions
    /// <summary>
    /// Обработка клика на "Новая игра"
    /// </summary>
    private void OnNewGameClicked()
    {
        Logger.LogUIAction("Начало новой игры");
        
        // Сброс игры
        CoreManager.ResetGame();
        
        // Загрузка игровой сцены
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }

    /// <summary>
    /// Обработка клика на "Продолжить"
    /// </summary>
    private void OnContinueClicked()
    {
        SaveManager saveManager = SaveManager.GetInstance();
        if (saveManager != null)
        {
            SaveData autoSave = saveManager.GetAutoSave();
            if (autoSave != null && !autoSave.IsEmpty())
            {
                Logger.LogUIAction("Загрузка автосохранения");
                
                // Установка данных для загрузки
                CoreManager.pendingSaveData = autoSave;
                
                // Загрузка игровой сцены
                UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
            }
            else
            {
                Logger.LogWarning("Автосохранение не найдено", "MainMenuUI");
            }
        }
        else
        {
            Logger.LogWarning("SaveManager не найден", "MainMenuUI");
        }
    }

    /// <summary>
    /// Обработка клика на "Выход"
    /// </summary>
    private void OnExitClicked()
    {
        Logger.LogUIAction("Выход из игры");
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    /// <summary>
    /// Обработка клика на "Сохранения"
    /// </summary>
    private void OnSavesClicked()
    {
        SaveManager saveManager = SaveManager.GetInstance();
        if (saveManager != null)
        {
            Logger.LogUIAction("Открытие сохранений");
            
            // Передаем ссылки на панели и кнопку возврата
            saveManager.ShowSaveMenu(mainMenuPanel, savesMenuPanel, savesBackButton);
        }
        else
        {
            Logger.LogWarning("SaveManager не найден", "MainMenuUI");
        }
    }

    /// <summary>
    /// Обработка клика на "Настройки"
    /// </summary>
    private void OnSettingsClicked()
    {
        SettingsManager settingsManager = SettingsManager.GetInstance();
        if (settingsManager != null)
        {
            Logger.LogUIAction("Открытие настроек");
            
            // Передаем ссылки на панели и кнопку возврата
            settingsManager.ShowSettingsMenu(mainMenuPanel, settingsMenuPanel, settingsBackButton);
        }
        else
        {
            Logger.LogWarning("SettingsManager не найден", "MainMenuUI");
        }
    }
    #endregion

    #region Utility Methods
    /// <summary>
    /// Обновление кнопки продолжения
    /// </summary>
    private void UpdateContinueButton()
    {
        if (continueButton == null || continueButtonText == null) 
        {
            Logger.LogWarning("Кнопка продолжения или текст не назначены в инспекторе", "MainMenuUI");
            return;
        }

        bool hasAutoSave = false;
        string continueText = "Продолжить";

        SaveManager saveManager = SaveManager.GetInstance();
        if (saveManager != null)
        {
            SaveData autoSave = saveManager.GetAutoSave();
            hasAutoSave = autoSave != null && !autoSave.IsEmpty();
            
            if (hasAutoSave)
            {
                continueText = $"Продолжить ({autoSave.GetShortInfo()})";
                Logger.Log($"Найдено автосохранение: {autoSave.GetShortInfo()}", "MainMenuUI");
            }
            else
            {
                Logger.Log("Автосохранение не найдено", "MainMenuUI");
            }
        }
        else
        {
            Logger.LogWarning("SaveManager не найден", "MainMenuUI");
        }

        continueButtonText.text = continueText;
        continueButton.interactable = hasAutoSave;
        
        Logger.LogUIAction($"Кнопка продолжения обновлена: {continueText} (активна: {hasAutoSave})");
    }

    /// <summary>
    /// Обработчик загрузки сцены
    /// </summary>
    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Обновляем кнопку продолжения при возвращении в главное меню
        if (scene.name == "MainMenu")
        {
            // Перезагружаем сцену для очистки DontDestroyOnLoad объектов
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu")
            {
                Logger.Log("Перезагрузка главного меню для очистки DontDestroyOnLoad объектов", "MainMenuUI");
                CleanupDontDestroyOnLoadObjects();
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
                return;
            }
            
            UpdateContinueButton();
        }
    }

    /// <summary>
    /// Очистка DontDestroyOnLoad объектов перед перезагрузкой главного меню
    /// </summary>
    private void CleanupDontDestroyOnLoadObjects()
    {
        // Находим и уничтожаем все DontDestroyOnLoad объекты из игровых сцен
        GameObject[] dontDestroyObjects = GameObject.FindObjectsOfType<GameObject>();
        
        foreach (GameObject obj in dontDestroyObjects)
        {
            // Проверяем что объект не в текущей сцене (значит он DontDestroyOnLoad)
            if (obj.scene.name == "DontDestroyOnLoad")
            {
                // Проверяем что это игровой объект, а не системный
                if (obj.GetComponent<CoreManager>() != null ||
                    obj.GetComponent<GameUI>() != null ||
                    obj.GetComponent<GameLogic>() != null ||
                    obj.GetComponent<SaveManager>() != null ||
                    obj.GetComponent<SettingsManager>() != null ||
                    obj.GetComponent<MicrobeSystem>() != null ||
                    obj.GetComponent<EncyclopediaSystem>() != null)
                {
                    Logger.Log($"Уничтожение DontDestroyOnLoad объекта: {obj.name}", "MainMenuUI");
                    Destroy(obj);
                }
            }
        }
    }

    /// <summary>
    /// Отписка от событий при уничтожении
    /// </summary>
    private void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    #endregion
}
