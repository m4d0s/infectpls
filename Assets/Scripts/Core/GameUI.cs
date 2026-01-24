using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// UI менеджер игровой сцены - управляет интерфейсом во время игры
/// </summary>
public class GameUI : MonoBehaviour
{
    #region Singleton Pattern
    public static GameUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("GameUI инициализирован", "GameUI");
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Logger.LogWarning("GameUI: уничтожен дубликат", "GameUI");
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

    [Header("Game Controls")]
    public Button continueButton;
    public Button savesButton;
    public Button settingsButton;
    public Button exitToMenuButton;
    public Button encyclopediaButton;

    [Header("Menu Panels")]
    public GameObject gamePanel;
    public GameObject savesMenuPanel;
    public GameObject settingsMenuPanel;

    [Header("Back Buttons")]
    public Button savesBackButton;
    public Button settingsBackButton;

    [Header("Documents Panel")]
    public GameObject documentsPanel;
    
    [Header("Document Panels")]
    public GameObject passportPanel;
    public GameObject vaccineCertificatePanel;
    public GameObject specialPassPanel;
    
    [Header("Document Content")]
    public Image passportPhoto;
    public TextMeshProUGUI passportName;
    public TextMeshProUGUI passportID;
    public TextMeshProUGUI passportDNA;
    public Image vaccineCertificateIcon;
    public Image specialPassIcon;
    public Image fakeDocumentIcon;

    [Header("Document Buttons")]
    public Button passportButton;
    public Button vaccineCertificateButton;
    public Button specialPassButton;
    public Button askMicrobeButton;

    [Header("Dialogue Panel")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Button dialogueContinueButton;

    [Header("Player Response")]
    public GameObject playerResponsePanel;
    public Button approveButton;
    public Button rejectButton;

    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;
    public Button pauseContinueButton;
    public Button pauseSavesButton;
    public Button pauseSettingsButton;
    public Button pauseExitButton;

    [Header("Display Warning")]
    public GameObject specialDayWarningPanel;
    public TextMeshProUGUI specialDayText;
    public Button specialDayConfirmButton;

    // [Header("Game Over Panel")]
    // public GameObject gameOverPanel;
    // public TextMeshProUGUI gameOverText;
    // public Button gameOverMenuButton;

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
    }

    /// <summary>
    /// Инициализация UI
    /// </summary>
    private void InitializeUI()
    {
        // Настройка кнопок управления игрой
        if (continueButton != null) continueButton.onClick.AddListener(TogglePause);
        if (savesButton != null) savesButton.onClick.AddListener(OnSavesClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (exitToMenuButton != null) exitToMenuButton.onClick.AddListener(ExitToMenu);
        if (encyclopediaButton != null) encyclopediaButton.onClick.AddListener(ToggleEncyclopedia);

        // Настройка кнопок паузы
        if (pauseContinueButton != null) pauseContinueButton.onClick.AddListener(TogglePause);
        if (pauseSavesButton != null) pauseSavesButton.onClick.AddListener(OnSavesClicked);
        if (pauseSettingsButton != null) pauseSettingsButton.onClick.AddListener(OnSettingsClicked);
        if (pauseExitButton != null) pauseExitButton.onClick.AddListener(ExitToMenu);

        // Настройка кнопок диалога
        if (dialogueContinueButton != null) dialogueContinueButton.onClick.AddListener(OnDialogueContinue);
        if (approveButton != null) approveButton.onClick.AddListener(OnApproveClicked);
        if (rejectButton != null) rejectButton.onClick.AddListener(OnRejectClicked);

        // Настройка кнопок документов
        if (passportButton != null) passportButton.onClick.AddListener(OnPassportButtonClicked);
        if (vaccineCertificateButton != null) vaccineCertificateButton.onClick.AddListener(OnVaccineCertificateButtonClicked);
        if (specialPassButton != null) specialPassButton.onClick.AddListener(OnSpecialPassButtonClicked);
        if (askMicrobeButton != null) askMicrobeButton.onClick.AddListener(OnAskMicrobeButtonClicked);

        // Настройка кнопок специального дня
        if (specialDayConfirmButton != null) specialDayConfirmButton.onClick.AddListener(OnSpecialDayConfirmed);

        // Настройка кнопок Game Over
        if (gameOverMenuButton != null) gameOverMenuButton.onClick.AddListener(ExitToMenu);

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
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (playerResponsePanel != null) playerResponsePanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (specialDayWarningPanel != null) specialDayWarningPanel.SetActive(false);
        // if (gameOverPanel != null) gameOverPanel.SetActive(false);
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
            dayText.text = $"День {day}";
    }

    /// <summary>
    /// Обновление здоровья
    /// </summary>
    public void UpdateScore(int health)
    {
        if (healthText != null)
            healthText.text = $"Здоровье: {health}";
        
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
            if (CoreManager.Instance != null && CoreManager.Instance.IsTimerDayPublic(CoreManager.Instance.currentDay))
                microbeCounterText.text = $"Обработано: {count}";
            else
                microbeCounterText.text = $"Осталось: {count}";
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

        // Показ паспорта
        if (passportPhoto != null && microbeData.passportPhoto != null)
        {
            passportPhoto.sprite = microbeData.passportPhoto;
            passportPhoto.gameObject.SetActive(true);
        }

        if (passportName != null)
            passportName.text = microbeData.passportName ?? "Нет данных";

        if (passportID != null)
            passportID.text = microbeData.passportID ?? "Нет данных";

        if (passportDNA != null)
            passportDNA.text = microbeData.passportDNA ?? "Нет данных";

        // Показ иконок документов
        if (vaccineCertificateIcon != null)
            vaccineCertificateIcon.gameObject.SetActive(microbeData.hasVaccineCertificate);

        if (specialPassIcon != null)
            specialPassIcon.gameObject.SetActive(microbeData.hasSpecialPass);

        if (fakeDocumentIcon != null)
            fakeDocumentIcon.gameObject.SetActive(microbeData.hasExtraFakeDocument);

        Logger.LogUIAction("Показаны документы", microbeData.microbeName);
    }

    /// <summary>
    /// Скрытие документов
    /// </summary>
    public void HideDocuments()
    {
        if (documentsPanel != null)
            documentsPanel.SetActive(false);
    }
    #endregion

    #region Dialogue System
    /// <summary>
    /// Показ диалога
    /// </summary>
    public void ShowDialogue(string text)
    {
        if (dialoguePanel != null && dialogueText != null)
        {
            dialoguePanel.SetActive(true);
            dialogueText.text = text;
        }
    }

    /// <summary>
    /// Скрытие диалога
    /// </summary>
    public void HideDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    /// <summary>
    /// Обработка продолжения диалога
    /// </summary>
    private void OnDialogueContinue()
    {
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.DisplayNextSentence();
        }
    }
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

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(isPaused);

        Logger.LogUIAction(isPaused ? "Пауза" : "Продолжение");
    }

    /// <summary>
    /// Показ меню сохранений
    /// </summary>
    private void OnSavesClicked()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.ShowSaveMenu(gamePanel, savesMenuPanel, savesBackButton);
        }
    }

    /// <summary>
    /// Показ настроек
    /// </summary>
    private void OnSettingsClicked()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.ShowSettingsMenu(gamePanel, settingsMenuPanel, settingsBackButton);
        }
    }

    /// <summary>
    /// Выход в главное меню
    /// </summary>
    private void ExitToMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        Logger.LogUIAction("Выход в главное меню");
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
        if (specialDayWarningPanel != null && specialDayText != null)
        {
            specialDayText.text = warningText;
            specialDayWarningPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Обработка подтверждения специального дня
    /// </summary>
    private void OnSpecialDayConfirmed()
    {
        if (CoreManager.Instance != null)
        {
            CoreManager.Instance.ConfirmSpecialDay();
        }

        if (specialDayWarningPanel != null)
            specialDayWarningPanel.SetActive(false);
    }
    #endregion

    #region Game Over
    /// <summary>
    /// Показ Game Over
    /// </summary>
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            if (gameOverText != null && CoreManager.Instance != null)
            {
                gameOverText.text = $"Игра окончена! Прожито дней: {CoreManager.Instance.currentDay}";
            }
        }
    }
    #endregion

    #region Document Management
    /// <summary>
    /// Обработка клика на кнопку паспорта
    /// </summary>
    private void OnPassportButtonClicked()
    {
        passportVisible = !passportVisible;
        if (passportPanel != null) passportPanel.SetActive(passportVisible);
        
        // Игнорируем диалоги микроба при показе документов
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.HideDialogue();
        }
        
        Logger.LogUIAction($"Паспорт {(passportVisible ? "показан" : "скрыт")}");
    }

    /// <summary>
    /// Обработка клика на кнопку вакцинного сертификата
    /// </summary>
    private void OnVaccineCertificateButtonClicked()
    {
        vaccineCertificateVisible = !vaccineCertificateVisible;
        if (vaccineCertificatePanel != null) vaccineCertificatePanel.SetActive(vaccineCertificateVisible);
        
        // Игнорируем диалоги микроба при показе документов
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.HideDialogue();
        }
        
        Logger.LogUIAction($"Вакцинный сертификат {(vaccineCertificateVisible ? "показан" : "скрыт")}");
    }

    /// <summary>
    /// Обработка клика на кнопку спецпропуска
    /// </summary>
    private void OnSpecialPassButtonClicked()
    {
        specialPassVisible = !specialPassVisible;
        if (specialPassPanel != null) specialPassPanel.SetActive(specialPassVisible);
        
        // Игнорируем диалоги микроба при показе документов
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.HideDialogue();
        }
        
        Logger.LogUIAction($"Спецпропуск {(specialPassVisible ? "показан" : "скрыт")}");
    }

    /// <summary>
    /// Обработка клика на кнопку "Задать вопрос микробу"
    /// </summary>
    private void OnAskMicrobeButtonClicked()
    {
        // Игнорируем диалоги микроба при вопросе
        if (GameLogic.Instance != null)
        {
            GameLogic.Instance.HideDialogue();
            GameLogic.Instance.AskMicrobeQuestion();
        }
        
        Logger.LogUIAction("Запрос вопроса микробу");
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

        // Показываем поддельные документы всегда
        if (fakeDocumentIcon != null && microbe.hasForgedDocuments)
        {
            fakeDocumentIcon.gameObject.SetActive(true);
        }

        Logger.LogUIAction($"Документы микроба {microbe.microbeName} загружены (скрыты по умолчанию)");
    }
    #endregion

    #region Properties
    /// <summary>
    /// Проверка на паузу
    /// </summary>
    public bool IsPaused => isPaused;
    #endregion
}
