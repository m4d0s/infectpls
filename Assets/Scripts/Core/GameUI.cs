using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// UI менеджер игровой сцены - управляет интерфейсом во время игры
/// </summary>
public class GameUI : MonoBehaviour
{
    #region Singleton Pattern
    public static GameUI Instance { get; private set; }

    private void Awake()
    {
        Debug.Log("GameUI Awake called");
        
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("GameUI инициализирован", "GameUI");
            DontDestroyOnLoad(gameObject);
            Debug.Log("GameUI Instance set successfully");
        }
        else
        {
            Logger.LogWarning("GameUI: уничтожен дубликат", "GameUI");
            Debug.Log("GameUI duplicate destroyed");
            Destroy(gameObject);
        }
    }
    #endregion

    #region UI References
    [Header("Game Info Panel")]
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI mistakesText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI microbeCounterText;
    public Slider healthSlider;
    public int maxHealth = 100;

    [Header("Action Buttons")]
    public Button encyclopediaButton;
    public Button documentsButton;
    public Button checkDNAButton;
    public Button askQuestionButton;
    public Button pauseButton;  // Основная кнопка паузы

    [Header("DNA Check Display")]
    public TextMeshProUGUI realDNAText;

    [Header("Menu Panels")]
    public GameObject gamePanel;
    public GameObject savesMenuPanel;
    public GameObject settingsMenuPanel;
    public GameObject encyclopediaPanel;

    [Header("Back Buttons")]
    public Button savesBackButton;
    public Button settingsBackButton;
    public Button documentsBackButton;
    public Button encyclopediaBackButton;
    
    [Header("Document Panels")]
    public GameObject documentsPanel;
    public GameObject passportPanel;
    public GameObject vaccineCertificatePanel;
    public GameObject specialPassPanel;
    
    [Header("Passport Content")]
    public Image passportPhoto;
    public TextMeshProUGUI passportName;
    public TextMeshProUGUI passportID;
    public TextMeshProUGUI passportDNA;
    public TextMeshProUGUI passportBirthDate;
    public TextMeshProUGUI passportLimbCount;
    public TextMeshProUGUI passportHasMembrane;
    


    

    [Header("Document Photos")]
    public Image microbeDisplayPhoto;
    
    [Header("Vaccine Certificate Content")]
    public TextMeshProUGUI vaccineCertificateTitle;
    public TextMeshProUGUI vaccineCertificateText;
    public TextMeshProUGUI vaccineCertificateBirthDate;
    public TextMeshProUGUI vaccineCertificateSignature;
    
    [Header("Special Pass Content")]
    public TextMeshProUGUI specialPassTitle;
    public TextMeshProUGUI specialPassText;
    public TextMeshProUGUI specialPassSignature;
    
    [Header("Document Buttons")]
    public Button passportButton;
    public Button vaccineCertificateButton;
    public Button specialPassButton;

    [Header("Dialogue Panel")]
    // Удалено - используется только в GameLogic для избежания дублирования

    [Header("Player Response")]
    public GameObject playerResponsePanel;
    public Button approveButton;
    public Button rejectButton;
    
    // Текущий микроб для UI
    private MicrobeController currentMicrobe;
    
    // Публичное свойство для проверки паузы
    public bool IsPaused => isPaused;

    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;
    public Button pauseContinueButton;
    public Button pauseSavesButton;
    public Button pauseSettingsButton;
    public Button pauseExitButton;

    [Header("Display Warning/Game Over Panel")]
    public GameObject displayWarningPanel;
    public TextMeshProUGUI displayWarningText;
    public Button displayWarningConfirmButton;

    // Внутренние переменные
    private bool isPaused = false;
    
    // Состояние документов
    private bool passportVisible = false;
    private bool vaccineCertificateVisible = false;
    private bool specialPassVisible = false;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeUI();
        HideAllPanels();
        UpdateGameInfo();
        
        // Скрываем дисплей при старте
        if (microbeDisplayPhoto != null)
        {
            microbeDisplayPhoto.gameObject.SetActive(false);
        }
    }
    
    /// <summary>
    /// Установка текущего микроба
    /// </summary>
    public void SetCurrentMicrobe(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        
        if (microbe != null && microbeDisplayPhoto != null)
        {
            Sprite photo = microbe.data.generatedPhoto ?? microbe.data.normalPhoto;
            if (photo != null)
            {
                microbeDisplayPhoto.sprite = photo;
                microbeDisplayPhoto.gameObject.SetActive(true);
            }
        }
        
        // Сбрасываем документы
        HideAllDocuments();
        
        // Проверяем состояние кнопок документов
        Debug.Log($"Состояние кнопок документов:");
        Debug.Log($"  passportButton: {(passportButton != null ? "назначена" : "NULL")}, active: {passportButton?.gameObject.activeInHierarchy}");
        Debug.Log($"  vaccineCertificateButton: {(vaccineCertificateButton != null ? "назначена" : "NULL")}, active: {vaccineCertificateButton?.gameObject.activeInHierarchy}");
        Debug.Log($"  specialPassButton: {(specialPassButton != null ? "назначена" : "NULL")}, active: {specialPassButton?.gameObject.activeInHierarchy}");
        
        // Активируем кнопки документов если они неактивны
        if (passportButton != null && !passportButton.gameObject.activeInHierarchy)
        {
            passportButton.gameObject.SetActive(true);
            Debug.Log("Активирована кнопка паспорта");
        }
        if (vaccineCertificateButton != null && !vaccineCertificateButton.gameObject.activeInHierarchy)
        {
            vaccineCertificateButton.gameObject.SetActive(true);
            Debug.Log("Активирована кнопка вакцины");
        }
        if (specialPassButton != null && !specialPassButton.gameObject.activeInHierarchy)
        {
            specialPassButton.gameObject.SetActive(true);
            Debug.Log("Активирована кнопка пропуска");
        }
        
        // Запускаем диалог
        if (microbe != null && GameLogic.Instance != null)
        {
            microbe.StartDialogue();
        }
    }
    
    /// <summary>
    /// Получение текущего микроба
    /// </summary>
    public MicrobeController GetCurrentMicrobe()
    {
        return currentMicrobe;
    }

    private void Update()
    {
        // Проверка нажатия ESC для паузы
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC key pressed - calling TogglePause");
            TogglePause();
        }
    }

    /// <summary>
    /// Инициализация UI
    /// </summary>
    private void InitializeUI()
    {
        Debug.Log("InitializeUI called");
        
        // Настройка кнопок меню (из pause menu)
        if (pauseContinueButton != null) 
        {
            pauseContinueButton.onClick.AddListener(TogglePause);
            Debug.Log("pauseContinueButton assigned");
        }
        else
        {
            Debug.LogError("pauseContinueButton is NULL!");
        }
        
        if (pauseSavesButton != null) 
        {
            pauseSavesButton.onClick.AddListener(OnSavesClicked);
            Debug.Log("pauseSavesButton assigned");
        }
        else
        {
            Debug.LogError("pauseSavesButton is NULL!");
        }
        
        if (pauseSettingsButton != null) 
        {
            pauseSettingsButton.onClick.AddListener(OnSettingsClicked);
            Debug.Log("pauseSettingsButton assigned");
        }
        else
        {
            Debug.LogError("pauseSettingsButton is NULL!");
        }
        
        if (pauseExitButton != null) 
        {
            pauseExitButton.onClick.AddListener(() => {
                Debug.Log("pauseExitButton нажата!");
                ExitToMenu();
            });
            Debug.Log("pauseExitButton assigned");
        }
        else
        {
            Debug.LogError("pauseExitButton is NULL!");
        }

        // Настройка кнопок действий
        if (encyclopediaButton != null) encyclopediaButton.onClick.AddListener(OnEncyclopediaButtonClicked);
        if (documentsButton != null) documentsButton.onClick.AddListener(OnDocumentsButtonClicked);
        if (checkDNAButton != null) checkDNAButton.onClick.AddListener(OnCheckDNAButtonClicked);
        if (askQuestionButton != null) askQuestionButton.onClick.AddListener(OnAskQuestionButtonClicked);
        if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);

        // Настройка кнопок игрока

        if (approveButton != null) approveButton.onClick.AddListener(OnApproveClicked);
        if (rejectButton != null) rejectButton.onClick.AddListener(OnRejectClicked);

        // Настройка кнопок документов
        if (passportButton != null) passportButton.onClick.AddListener(OnPassportButtonClicked);
        if (vaccineCertificateButton != null) vaccineCertificateButton.onClick.AddListener(OnVaccineCertificateButtonClicked);
        if (specialPassButton != null) specialPassButton.onClick.AddListener(OnSpecialPassButtonClicked);

        // Настройка кнопок предупреждения/GameOver
        if (displayWarningConfirmButton != null) displayWarningConfirmButton.onClick.AddListener(OnDisplayWarningConfirmed);

        // Настройка кнопок возврата
        if (savesBackButton != null) savesBackButton.onClick.AddListener(() => OnBackButtonClicked(gamePanel, savesMenuPanel));
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(() => OnBackButtonClicked(gamePanel, settingsMenuPanel));
        if (documentsBackButton != null) documentsBackButton.onClick.AddListener(() => OnBackButtonClicked(gamePanel, documentsPanel));
        if (encyclopediaBackButton != null) encyclopediaBackButton.onClick.AddListener(() => OnBackButtonClicked(gamePanel, encyclopediaPanel));

        // Настройка health slider
        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }

        Logger.Log("UI инициализирован", "GameUI");
    }

    /// <summary>
    /// Скрытие всех панелей
    /// </summary>
    private void HideAllPanels()
    {
        if (documentsPanel != null) documentsPanel.SetActive(false);
        if (playerResponsePanel != null) playerResponsePanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (displayWarningPanel != null) displayWarningPanel.SetActive(false);
        if (savesMenuPanel != null) savesMenuPanel.SetActive(false);
        if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        if (encyclopediaPanel != null) encyclopediaPanel.SetActive(false);
        
        // Дисплей НЕ скрываем - он всегда активен
    }
    #endregion

    #region Game Info Updates
    /// <summary>
    /// Обновление информации об игре
    /// </summary>
    public void UpdateGameInfo()
    {
        if (CoreManager.Instance != null)
        {
            UpdateDay(CoreManager.Instance.currentDay);
            UpdateScore(CoreManager.Instance.health);
            UpdateMistakes(CoreManager.Instance.mistakes);
            
            if (CoreManager.Instance.IsTimerDayPublic(CoreManager.Instance.currentDay))
            {
                UpdateTime(CoreManager.Instance.timeRemaining);
                UpdateMicrobeCounter(CoreManager.Instance.microbesProcessed);
            }
            else
            {
                UpdateMicrobeCounter(CoreManager.Instance.microbesRemaining);
            }
        }
    }

    /// <summary>
    /// Обновление дня
    /// </summary>
    public void UpdateDay(int day)
    {
        if (dayText != null)
        {
            string dateString = CoreManager.Instance?.GetCurrentDateStringLong() ?? "";
            dayText.text = $"День {day}\n({dateString})";
        }
    }

    /// <summary>
    /// Обновление здоровья
    /// </summary>
    public void UpdateScore(int health)
    {
        if (healthText != null)
            healthText.text = $"{health}";
        
        if (healthSlider != null)
            healthSlider.value = health;
    }

    /// <summary>
    /// Обновление ошибок
    /// </summary>
    public void UpdateMistakes(int mistakes)
    {
        if (mistakesText != null)
            mistakesText.text = $"Ошибки: {mistakes}";
    }

    /// <summary>
    /// Обновление времени
    /// </summary>
    public void UpdateTime(float time)
    {
        if (timeText != null)
            timeText.text = $"Время: {time:F1}с";
    }

    /// <summary>
    /// Обновление счетчика микробов
    /// </summary>
    public void UpdateMicrobeCounter(int count)
    {
        if (microbeCounterText != null)
        {
            string text = CoreManager.Instance?.IsTimerDayPublic(CoreManager.Instance.currentDay) == true 
                ? $"Обработано: {count}" 
                : $"Микробы: {count}";
            microbeCounterText.text = text;
        }
    }
    #endregion

    #region Documents Display
    /// <summary>
    /// Показ документов микроба
    /// </summary>
    public void ShowDocuments(MicrobeData microbeData)
    {
        if (documentsPanel == null) return;

        documentsPanel.SetActive(true);

        // Фото в паспорте с вероятностью ошибки
        if (passportPhoto != null)
        {
            Sprite photo = UnityEngine.Random.value < microbeData.wrongPhotoChance && microbeData.wrongPhotos.Count > 0
                ? microbeData.wrongPhotos[UnityEngine.Random.Range(0, microbeData.wrongPhotos.Count)]
                : microbeData.generatedPhoto ?? microbeData.normalPhoto;
                
            if (photo != null)
            {
                passportPhoto.sprite = photo;
                passportPhoto.gameObject.SetActive(true);
            }
        }

        // Установка полей паспорта
        if (passportName != null) passportName.text = microbeData.passportName ?? "Нет данных";
        if (passportID != null) passportID.text = microbeData.passportID ?? "Нет данных";
        if (passportDNA != null) passportDNA.text = microbeData.passportDNA ?? "Нет данных";
        if (passportBirthDate != null) passportBirthDate.text = microbeData.passportBirthDate ?? "Нет данных";
        if (passportLimbCount != null) passportLimbCount.text = $"количество лимб: {microbeData.passportLimbCount}";
        if (passportHasMembrane != null) passportHasMembrane.text = $"наличие мембраны: {(microbeData.passportHasMembrane ? "присутствует" : "отсутствует")}";
        
        // Фото в паспорте с вероятностью ошибки
        if (passportPhoto != null)
        {
            Sprite photo = UnityEngine.Random.value < microbeData.wrongPhotoChance && microbeData.wrongPhotos.Count > 0
                ? microbeData.wrongPhotos[UnityEngine.Random.Range(0, microbeData.wrongPhotos.Count)]
                : microbeData.generatedPhoto ?? microbeData.normalPhoto;
                
            if (photo != null)
            {
                passportPhoto.sprite = photo;
                passportPhoto.gameObject.SetActive(true);
            }
        }

        Logger.LogUIAction("Показаны документы", microbeData.realName ?? "Unknown");
        
        // Уведомляем GameLogic о просмотре паспорта
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.OnPassportViewed();
        }

        // Кнопки документов всегда видны для запроса
    }

    /// <summary>
    /// Показ справки о вакцинации
    /// </summary>
    public void ShowVaccineCertificate(MicrobeData microbeData)
    {
        if (vaccineCertificatePanel == null) return;
        
        vaccineCertificatePanel.SetActive(true);
        
        if (vaccineCertificateTitle != null)
            vaccineCertificateTitle.text = microbeData.vaccineCertificateTitle ?? "Справка о вакцинации";
            
        if (vaccineCertificateText != null)
            vaccineCertificateText.text = microbeData.vaccineCertificateText ?? "Нет данных";
            
        if (vaccineCertificateBirthDate != null)
            vaccineCertificateBirthDate.text = microbeData.vaccineCertificateBirthDate ?? "Нет данных";
            
        if (vaccineCertificateSignature != null)
            vaccineCertificateSignature.text = microbeData.vaccineCertificateSignature ?? "Нет данных";
    }
    
    /// <summary>
    /// Показ специального документа
    /// </summary>
    public void ShowSpecialPass(MicrobeData microbeData)
    {
        if (specialPassPanel == null) return;
        
        specialPassPanel.SetActive(true);
        
        if (specialPassTitle != null)
            specialPassTitle.text = microbeData.specialPassTitle ?? "Специальный документ безопасности";
            
        if (specialPassText != null)
            specialPassText.text = microbeData.specialPassText ?? "Нет данных";
            
        if (specialPassSignature != null)
            specialPassSignature.text = microbeData.specialPassSignature ?? "Нет данных";
    }
    #endregion

    #region Dialogue System
    // Удалено - используется только в GameLogic для избежания дублирования
    #endregion

    #region Player Response
    /// <summary>
    /// Показ опций игрока
    /// </summary>
    public void ShowPlayerResponseOptions(MicrobeController microbe)
    {
        if (playerResponsePanel != null)
        {
            playerResponsePanel.SetActive(true);
        }
    }

    /// <summary>
    /// Обработка одобрения
    /// </summary>
    private void OnApproveClicked()
    {
        // Проверяем, что все документы скрыты перед принятием решения
        if (!AreAllDocumentsHidden())
        {
            Logger.LogWarning("Нельзя принять микроба, пока документы не скрыты", "GameUI");
            return;
        }
        
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.ApproveCurrentMicrobe();
        }
        HidePlayerResponse();
    }

    /// <summary>
    /// Обработка отклонения
    /// </summary>
    private void OnRejectClicked()
    {
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.RejectCurrentMicrobe();
        }
        HidePlayerResponse();
        HideAllDocuments(); // При отклонении скрываем документы
    }

    /// <summary>
    /// Скрытие опций игрока
    /// </summary>
    public void HidePlayerResponse()
    {
        if (playerResponsePanel != null)
            playerResponsePanel.SetActive(false);
    }

    /// <summary>
    /// Проверка активности игрока
    /// </summary>
    public bool IsPlayerInActivePhase()
    {
        return playerResponsePanel != null && playerResponsePanel.activeInHierarchy;
    }
    #endregion

    #region Pause Menu
    /// <summary>
    /// Переключение паузы
    /// </summary>
    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        Debug.Log($"TogglePause called: isPaused={isPaused}, Time.timeScale={Time.timeScale}");
        
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(isPaused);
            Debug.Log($"pauseMenuPanel.SetActive({isPaused}) - panel was {(isPaused ? "shown" : "hidden")}");
        }
        else
        {
            Debug.LogError("pauseMenuPanel is NULL! Панель паузы не назначена в инспекторе.");
        }

        Logger.LogUIAction(isPaused ? "Пауза" : "Продолжение");
    }

    /// <summary>
    /// Показ меню сохранений
    /// </summary>
    private void OnSavesClicked()
    {
        Debug.Log("OnSavesClicked вызван");
        Time.timeScale = 0f; // Freeze game
        
        if (SaveManager.Instance != null)
        {
            Debug.Log("SaveManager.Instance найден");
            SaveManager.Instance.ShowSaveMenu(gamePanel, savesMenuPanel, savesBackButton);
            Debug.Log("ShowSaveMenu вызван");
        }
        else
        {
            Debug.LogError("SaveManager.Instance не найден! Добавьте SaveManager на сцену.");
            Logger.LogError("SaveManager не найден", "GameUI");
        }
    }

    /// <summary>
    /// Показ настроек
    /// </summary>
    private void OnSettingsClicked()
    {
        Time.timeScale = 0f; // Freeze game
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.ShowSettingsMenu(gamePanel, settingsMenuPanel, settingsBackButton);
        }
    }
    
    /// <summary>
    /// Обработка клика на кнопку возврата
    /// </summary>
    private void OnBackButtonClicked(GameObject showPanel, GameObject hidePanel)
    {
        if (hidePanel != null)
            hidePanel.SetActive(false);
        if (showPanel != null)
            showPanel.SetActive(true);
        
        Time.timeScale = 1f; // Unfreeze game
        Logger.LogUIAction($"Возврат к панели {showPanel.name}");
    }

    /// <summary>
    /// Выход в главное меню
    /// </summary>
    private void ExitToMenu()
    {
        Debug.Log("ExitToMenu вызван");
        
        // Восстанавливаем время
        Time.timeScale = 1f;
        Debug.Log("Time.timeScale восстановлен до 1f");
        
        // Проверяем доступные сцены
        int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        Debug.Log($"Доступно сцен в билде: {sceneCount}");
        
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            Debug.Log($"Сцена {i}: {sceneName} (путь: {scenePath})");
        }
        
        // Проверяем существует ли сцена MainMenu
        bool sceneExists = false;
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (sceneName == "MainMenu")
            {
                sceneExists = true;
                Debug.Log("Сцена MainMenu найдена в билде");
                break;
            }
        }
        
        if (!sceneExists)
        {
            Debug.LogError("Сцена MainMenu не найдена в билде! Добавьте её в Build Settings.");
            Logger.LogError("Сцена MainMenu не найдена в билде", "GameUI");
            return;
        }
        
        // Загружаем главное меню
        Debug.Log("Загружаем сцену MainMenu...");
        Logger.LogUIAction("Выход в главное меню");
        
        try
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            Debug.Log("SceneManager.LoadScene вызван успешно");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка при загрузке сцены MainMenu: {e.Message}");
            Logger.LogError($"Ошибка загрузки сцены: {e.Message}", "GameUI");
        }
    }

    /// <summary>
    /// Обработка клика на кнопку энциклопедии
    /// </summary>
    private void OnEncyclopediaButtonClicked()
    {
        ToggleEncyclopedia();
        Logger.LogUIAction("Энциклопедия открыта");
    }

    /// <summary>
    /// Обработка клика на кнопку проверки ДНК
    /// </summary>
    private void OnCheckDNAButtonClicked()
    {
        if (currentMicrobe != null)
        {
            MicrobeData microbeData = currentMicrobe.data;
            ShowRealDNA(microbeData);
            Logger.LogUIAction("Проверка ДНК выполнена");
        }
        else
        {
            Logger.LogWarning("Нет текущего микроба для проверки ДНК", "GameUI");
        }
    }

    /// <summary>
    /// Показать реальную ДНК в текстблоке
    /// </summary>
    public void ShowRealDNA(MicrobeData microbeData)
    {
        if (realDNAText != null)
        {
            string realDNA = microbeData.realDNA ?? "Неизвестно";
            string passportDNA = microbeData.passportDNA ?? "Неизвестно";
            
            realDNAText.text = $"Реальная ДНК: {realDNA}";
        }
    }

    /// <summary>
    /// Обработка клика на кнопку вопроса микробу
    /// </summary>
    private void OnAskQuestionButtonClicked()
    {
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.AskMicrobeQuestion();
            Logger.LogUIAction("Задан вопрос микробу");
        }
        else
        {
            Logger.LogWarning("GameLogic.Instance не найден", "GameUI");
        }
    }

    /// <summary>
    /// Обработка клика на кнопку документов
    /// </summary>
    private void OnDocumentsButtonClicked()
    {
        // Показываем документы текущего микроба если он есть
        if (currentMicrobe != null)
        {
            MicrobeData microbeData = currentMicrobe.data;
            ShowDocuments(microbeData);
            Logger.LogUIAction("Документы открыты");
        }
        else
        {
            Logger.LogWarning("Нет текущего микроба для показа документов", "GameUI");
        }
    }

    /// <summary>
    /// Переключение энциклопедии
    /// </summary>
    private void ToggleEncyclopedia()
    {
        if (EncyclopediaSystem.Instance != null)
        {
            EncyclopediaSystem.Instance.ToggleEncyclopedia();
        }
    }
    #endregion

    #region Special Day
    /// <summary>
    /// Показ предупреждения о специальном дне
    /// </summary>
    public void ShowSpecialDayWarning(string warningText)
    {
        if (displayWarningPanel != null && displayWarningText != null)
        {
            displayWarningText.text = warningText;
            displayWarningPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Показ Game Over
    /// </summary>
    public void ShowGameOver()
    {
        if (displayWarningPanel != null && displayWarningText != null)
        {
            displayWarningText.text = $"Игра окончена! Прожито дней: {CoreManager.Instance?.currentDay ?? 0}";
            displayWarningPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Обработка подтверждения специального дня
    /// </summary>
    private void OnDisplayWarningConfirmed()
    {
        if (CoreManager.Instance != null)
        {
            if (CoreManager.Instance.isGameOver)
            {
                // Если игра окончена, выходим в меню
                ExitToMenu();
            }
            else
            {
                CoreManager.Instance.ConfirmSpecialDay();
            }
        }

        if (displayWarningPanel != null)
            displayWarningPanel.SetActive(false);
    }
    #endregion

    #region Game Over
    #endregion

    #region Document Management
    /// <summary>
    /// Обработка клика на кнопку паспорта
    /// </summary>
    private void OnPassportButtonClicked()
    {
        // Паспорт всегда есть, просто показываем его
        ShowPassportWithDialogue();
    }
    
    /// <summary>
    /// Показ паспорта с диалогом
    /// </summary>
    private void ShowPassportWithDialogue()
    {
        if (currentMicrobe == null) return;
        
        // Проигрываем диалог перед показом документа
        if (GameLogic.Instance != null && currentMicrobe.data.passportDialogues != null && currentMicrobe.data.passportDialogues.Count > 0)
        {
            GameLogic.Instance.StartDialogue(currentMicrobe.data, currentMicrobe.data.passportDialogues, () => {
                // После завершения диалога показываем паспорт
                ShowPassport(currentMicrobe.data);
            });
        }
        else
        {
            // Если диалогов нет, просто показываем паспорт
            ShowPassport(currentMicrobe.data);
        }
    }
    
    /// <summary>
    /// Показ паспорта
    /// </summary>
    private void ShowPassport(MicrobeData microbeData)
    {
        passportVisible = !passportVisible;
        if (passportPanel != null) 
        {
            passportPanel.SetActive(passportVisible);
            if (passportVisible)
            {
                // Загрузка данных паспорта
                if (passportName != null)
                    passportName.text = microbeData.passportName ?? "Нет данных";

                if (passportID != null)
                    passportID.text = microbeData.passportID ?? "Нет данных";

                if (passportDNA != null)
                    passportDNA.text = microbeData.passportDNA ?? "Нет данных";
                    
                if (passportBirthDate != null)
                    passportBirthDate.text = microbeData.passportBirthDate ?? "Нет данных";
                    
                if (passportLimbCount != null)
                    passportLimbCount.text = $"количество лимб: {microbeData.passportLimbCount}";
                    
                if (passportHasMembrane != null)
                    passportHasMembrane.text = $"наличие мембраны: {(microbeData.passportHasMembrane ? "присутствует" : "отсутствует")}";
                
                // Установка фото в паспорте с вероятностью получить неверное изображение
                if (passportPhoto != null)
                {
                    Sprite photoToShow;
                    // Если есть ошибочные фото и срабатывает шанс - используем ошибочное
                    if (UnityEngine.Random.value < microbeData.wrongPhotoChance && microbeData.wrongPhotos.Count > 0)
                    {
                        photoToShow = microbeData.wrongPhotos[UnityEngine.Random.Range(0, microbeData.wrongPhotos.Count)];
                    }
                    else
                    {
                        // Используем обычное фото (generatedPhoto или normalPhoto)
                        photoToShow = microbeData.generatedPhoto ?? microbeData.normalPhoto;
                    }
                    
                    if (photoToShow != null)
                    {
                        passportPhoto.sprite = photoToShow;
                        passportPhoto.gameObject.SetActive(true);
                    }
                }
            }
        }
        
        Logger.LogUIAction($"Паспорт {(passportVisible ? "показан" : "скрыт")}");
    }

    /// <summary>
    /// Обработка клика на кнопку вакцинного сертификата
    /// </summary>
    private void OnVaccineCertificateButtonClicked()
    {
        if (currentMicrobe == null) return;
        
        if (currentMicrobe.data.hasVaccineCertificate)
        {
            ShowVaccineCertificate(currentMicrobe.data);
        }
        else
        {
            // Показываем диалог отсутствия справки
            if (currentMicrobe.data.missingVaccineDialogues != null && currentMicrobe.data.missingVaccineDialogues.Count > 0)
            {
                DialogueLine randomDialogue = currentMicrobe.data.missingVaccineDialogues[UnityEngine.Random.Range(0, currentMicrobe.data.missingVaccineDialogues.Count)];
                List<DialogueLine> dialogueList = new List<DialogueLine> { randomDialogue };
                GameLogic.Instance.StartDialogue(currentMicrobe.data, dialogueList);
            }
            else
            {
                // Базовый диалог если отсутствуют специфичные
                DialogueLine dialogue = new DialogueLine 
                { 
                    text = "У меня нет справки о вакцинации.", 
                    mood = DialogueMood.Neutral 
                };
                List<DialogueLine> dialogueList = new List<DialogueLine> { dialogue };
                GameLogic.Instance.StartDialogue(currentMicrobe.data, dialogueList);
            }
        }
    }
    
    /// <summary>
    /// Показ вакцинного сертификата с диалогом
    /// </summary>
    private void ShowVaccineCertificateWithDialogue()
    {
        if (currentMicrobe == null) return;
        
        // Выбираем нужные диалоги
        List<DialogueLine> dialogues = currentMicrobe.data.hasFakeVaccineCertificate 
            ? currentMicrobe.data.vaccineDialogues 
            : currentMicrobe.data.vaccineDialogues;
        
        // Проигрываем диалог перед показом документа
        if (GameLogic.Instance != null && dialogues != null && dialogues.Count > 0)
        {
            GameLogic.Instance.StartDialogue(currentMicrobe.data, dialogues, () => {
                // После завершения диалога показываем сертификат
                ToggleVaccineCertificate(currentMicrobe.data);
            });
        }
        else
        {
            // Если диалогов нет, просто показываем сертификат
            ToggleVaccineCertificate(currentMicrobe.data);
        }
    }
    
    /// <summary>
    /// Переключение видимости вакцинного сертификата
    /// </summary>
    private void ToggleVaccineCertificate(MicrobeData microbeData)
    {
        vaccineCertificateVisible = !vaccineCertificateVisible;
        if (vaccineCertificatePanel != null) 
        {
            vaccineCertificatePanel.SetActive(vaccineCertificateVisible);
            if (vaccineCertificateVisible)
            {
                LoadVaccineCertificateData(microbeData);
            }
        }
        
        Logger.LogUIAction($"Сертификат вакцинации {(vaccineCertificateVisible ? "показан" : "скрыт")}");
    }
    
    /// <summary>
    /// Загрузка данных вакцинного сертификата
    /// </summary>
    private void LoadVaccineCertificateData(MicrobeData microbeData)
    {
        if (vaccineCertificateTitle != null)
            vaccineCertificateTitle.text = microbeData.vaccineCertificateTitle ?? "Справка о вакцинации";
            
        if (vaccineCertificateText != null)
            vaccineCertificateText.text = microbeData.vaccineCertificateText ?? "Нет данных";
            
        if (vaccineCertificateBirthDate != null)
            vaccineCertificateBirthDate.text = microbeData.vaccineCertificateBirthDate ?? "Нет данных";
            
        if (vaccineCertificateSignature != null)
            vaccineCertificateSignature.text = microbeData.vaccineCertificateSignature ?? "Нет данных";
    }

    /// <summary>
    /// Обработка клика на кнопку спецпропуска
    /// </summary>
    private void OnSpecialPassButtonClicked()
    {
        if (currentMicrobe == null) return;
        
        if (currentMicrobe.data.hasSpecialPass)
        {
            ShowSpecialPass(currentMicrobe.data);
        }
        else
        {
            // Показываем диалог отсутствия пропуска
            if (currentMicrobe.data.missingSpecialPassDialogues != null && currentMicrobe.data.missingSpecialPassDialogues.Count > 0)
            {
                DialogueLine randomDialogue = currentMicrobe.data.missingSpecialPassDialogues[UnityEngine.Random.Range(0, currentMicrobe.data.missingSpecialPassDialogues.Count)];
                List<DialogueLine> dialogueList = new List<DialogueLine> { randomDialogue };
                GameLogic.Instance.StartDialogue(currentMicrobe.data, dialogueList);
            }
            else
            {
                // Базовый диалог если отсутствуют специфичные
                DialogueLine dialogue = new DialogueLine 
                { 
                    text = "У меня нет специального пропуска.", 
                    mood = DialogueMood.Neutral 
                };
                List<DialogueLine> dialogueList = new List<DialogueLine> { dialogue };
                GameLogic.Instance.StartDialogue(currentMicrobe.data, dialogueList);
            }
        }
    }
    
    /// <summary>
    /// Показ спецпропуска с диалогом
    /// </summary>
    private void ShowSpecialPassWithDialogue()
    {
        if (currentMicrobe == null) return;
        
        // Выбираем нужные диалоги
        List<DialogueLine> dialogues = currentMicrobe.data.hasFakeSpecialPass 
            ? currentMicrobe.data.specialPassDialogues 
            : currentMicrobe.data.specialPassDialogues;
        
        // Проигрываем диалог перед показом документа
        if (GameLogic.Instance != null && dialogues != null && dialogues.Count > 0)
        {
            GameLogic.Instance.StartDialogue(currentMicrobe.data, dialogues, () => {
                // После завершения диалога показываем спецпропуск
                ToggleSpecialPass(currentMicrobe.data);
            });
        }
        else
        {
            // Если диалогов нет, просто показываем спецпропуск
            ToggleSpecialPass(currentMicrobe.data);
        }
    }
    
    /// <summary>
    /// Переключение видимости спецпропуска
    /// </summary>
    private void ToggleSpecialPass(MicrobeData microbeData)
    {
        specialPassVisible = !specialPassVisible;
        if (specialPassPanel != null) 
        {
            specialPassPanel.SetActive(specialPassVisible);
            if (specialPassVisible)
            {
                LoadSpecialPassData(microbeData);
            }
        }
        
        Logger.LogUIAction($"Специальный пропуск {(specialPassVisible ? "показан" : "скрыт")}");
    }
    
    /// <summary>
    /// Загрузка данных спецпропуска
    /// </summary>
    private void LoadSpecialPassData(MicrobeData microbeData)
    {
        if (specialPassTitle != null)
            specialPassTitle.text = microbeData.specialPassTitle ?? "Специальный документ безопасности";
            
        if (specialPassText != null)
            specialPassText.text = microbeData.specialPassText ?? "Нет данных";
            
        if (specialPassSignature != null)
            specialPassSignature.text = microbeData.specialPassSignature ?? "Нет данных";
    }
    
    /// <summary>
    /// Проигрывание диалога отсутствия документа
    /// </summary>
    private void PlayMissingDocumentDialog(string documentType)
    {
        if (currentMicrobe == null || GameLogic.Instance == null) return;
        
        List<DialogueLine> missingDialogues = new List<DialogueLine>();
        
        switch (documentType)
        {
            case "vaccine":
                // Используем диалоги из данных микроба или стандартные
                if (currentMicrobe.data.missingVaccineDialogues != null && currentMicrobe.data.missingVaccineDialogues.Count > 0)
                {
                    missingDialogues = currentMicrobe.data.missingVaccineDialogues;
                }
                else
                {
                    missingDialogues.Add(new DialogueLine 
                    { 
                        text = "У меня нет справки о вакцинации. Я не проходил вакцинацию.", 
                        mood = DialogueMood.Neutral 
                    });
                }
                break;
            case "specialPass":
                // Используем диалоги из данных микроба или стандартные
                if (currentMicrobe.data.missingSpecialPassDialogues != null && currentMicrobe.data.missingSpecialPassDialogues.Count > 0)
                {
                    missingDialogues = currentMicrobe.data.missingSpecialPassDialogues;
                }
                else
                {
                    missingDialogues.Add(new DialogueLine 
                    { 
                        text = "У меня нет специального пропуска. Я не работаю в защищенных зонах.", 
                        mood = DialogueMood.Neutral 
                    });
                }
                break;
        }
        
        GameLogic.Instance.StartDialogue(currentMicrobe.data, missingDialogues);
    }

    /// <summary>
    /// Скрытие документов
    /// </summary>
    public void HideDocuments()
    {
        HideAllDocuments();
    }

    /// <summary>
    /// Скрытие всех документов при принятии решения
    /// </summary>
    public void HideAllDocuments()
    {
        passportVisible = false;
        vaccineCertificateVisible = false;
        specialPassVisible = false;
        
        // Скрываем все панели документов
        if (passportPanel != null) passportPanel.SetActive(false);
        if (vaccineCertificatePanel != null) vaccineCertificatePanel.SetActive(false);
        if (specialPassPanel != null) specialPassPanel.SetActive(false);
        
        Logger.LogUIAction("Все документы скрыты");
    }

    /// <summary>
    /// Проверка, что все документы скрыты
    /// </summary>
    private bool AreAllDocumentsHidden()
    {
        return !passportVisible && !vaccineCertificateVisible && !specialPassVisible;
    }

    /// <summary>
    /// Показ документа микроба
    /// </summary>
    public void ShowMicrobeDocument(MicrobeData microbe)
    {
        if (microbe == null) return;

        // Сбрасываем состояние документов и скрываем все
        HideAllDocuments();

        // Заполняем данные документов
        if (passportPhoto != null && microbe.passportPhoto != null)
        {
            passportPhoto.sprite = microbe.passportPhoto;
        }

        if (passportName != null)
        {
            passportName.text = microbe.passportName;
        }

        if (passportID != null)
        {
            passportID.text = microbe.passportID;
        }

        if (passportDNA != null)
        {
            passportDNA.text = microbe.passportDNA;
        }
        
        if (passportBirthDate != null)
        {
            passportBirthDate.text = microbe.passportBirthDate;
        }
        
        if (passportLimbCount != null)
        {
            passportLimbCount.text = $"количество лимб: {microbe.passportLimbCount}";
        }
        
        // Добавить отображение наличия мембраны
        if (passportHasMembrane != null)
        {
            passportHasMembrane.text = $"наличие мембраны: {(microbe.passportHasMembrane ? "присутствует" : "отсутствует")}";
        }

        Logger.LogUIAction($"Документы микроба {microbe.realName ?? "Unknown"} загружены (скрыты по умолчанию)");
    }
    #endregion
}
