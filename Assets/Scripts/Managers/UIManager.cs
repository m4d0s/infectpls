using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    [Header("Main UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI mistakesText;
    public TextMeshProUGUI dayText;

    [Header("Health UI")]
    public Slider healthSlider;
    public int maxHealth = 100;

    [Header("Day/Time UI")]
    public int timerStartsAtDay = 5;
    private int currentDayNumber = 1;
    private float lastSecondsRemaining;
    private int lastBacteriaCounterValue;

    private bool IsTimerDay(int dayNumber)
    {
        return dayNumber % 2 == 0;
    }

    private void RefreshDayInfoText()
    {
        if (dayText == null)
            return;

        if (IsTimerDay(currentDayNumber))
        {
            float clampedSeconds = Mathf.Max(0f, lastSecondsRemaining);
            int minutes = Mathf.FloorToInt(clampedSeconds / 60f);
            float secondsTotal = clampedSeconds - minutes * 60f;
            int seconds = Mathf.FloorToInt(secondsTotal);
            int tenths = Mathf.FloorToInt((secondsTotal - seconds) * 10f);
            dayText.text = $"Day: {currentDayNumber}\nTime: {minutes:00}:{seconds:00}.{tenths:0}\nBacteria: {lastBacteriaCounterValue}";
            return;
        }

        dayText.text = $"Day: {currentDayNumber}\nBacteria: {Mathf.Max(0, lastBacteriaCounterValue)}";
    }
    
    [Header("Document Check UI")]
    public GameObject documentPanel;
    public Image microbePhoto;
    public TextMeshProUGUI microbeNameText;
    public TextMeshProUGUI microbeTypeText;

    public Image passportDocumentIconImage;
    public Image vaccineCertificateDocumentIconImage;
    public Image specialPassDocumentIconImage;
    
    [Header("Document Action Buttons")]
    public GameObject documentActionsPanel;
    public Button askAdditionalDocumentsButton;
    public Button approveButton;
    public Button rejectButton;
    public Button checkDNAButton;
    
    [Header("Player Response UI")]
    public GameObject responsePanel;
    // ЗАДАЁМ КОНКРЕТНЫЕ КНОПКИ ПОД КАЖДОЕ ДЕЙСТВИЕ
    public Button askDocumentsButton;       // "Предъявите документы"
    public Button questionAppearanceButton; // "У вас странный вид..."
    public Button approveImmediatelyButton; // "Проходите"  
    public Button rejectImmediatelyButton;  // "Отказать"
    public Button encyclopediaButton;        // "Энциклопедия"
    
    private MicrobeController currentMicrobe;
    private Coroutine showButtonsCoroutine;

    [Header("Special Day UI")]
    public GameObject specialDayPanel;
    public TextMeshProUGUI specialDayText;
    public Button specialDayConfirmButton;


    [Header("Pause UI")]
    public GameObject pauseButton;
    public Button pauseMenuButton;

    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LogManager.Log("UIManager инициализирован", "UIManager");
        }
    }
    
    private void Start()
    {
        if (GameManager.Instance != null)
        {
            UpdateScore(GameManager.Instance.health);
            UpdateMistakes(GameManager.Instance.mistakes);
            UpdateDay(GameManager.Instance.currentDay);

            if (GameManager.Instance.IsTimerDayPublic(GameManager.Instance.currentDay))
            {
                UpdateTime(GameManager.Instance.timeLimit);
                UpdateMicrobeCounter(0);
            }
            else
            {
                UpdateMicrobeCounter(GameManager.Instance.microbesPerCounterDay);
            }
        }
        else
        {
            LogManager.LogWarning("GameManager.Instance не найден!", "UIManager");
        }
        
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        responsePanel.SetActive(false);
        
        // Настраиваем кнопки действий с документами
        askAdditionalDocumentsButton.onClick.AddListener(OnAskAdditionalDocuments);
        approveButton.onClick.AddListener(OnApproveFromDocuments);
        rejectButton.onClick.AddListener(OnRejectFromDocuments);
        
        // Настраиваем кнопки ответов игрока ОДИН РАЗ в Start
        askDocumentsButton.onClick.AddListener(OnAskForDocuments);
        questionAppearanceButton.onClick.AddListener(OnQuestionAppearance);
        approveImmediatelyButton.onClick.AddListener(OnApproveImmediately);
        rejectImmediatelyButton.onClick.AddListener(OnRejectImmediately);
        encyclopediaButton.onClick.AddListener(OnEncyclopediaButton);
        
        // Устанавливаем текст кнопок ОДИН РАЗ
        askDocumentsButton.GetComponentInChildren<TextMeshProUGUI>().text = "Документы";
        questionAppearanceButton.GetComponentInChildren<TextMeshProUGUI>().text = "У вас странный вид...";
        approveImmediatelyButton.GetComponentInChildren<TextMeshProUGUI>().text = "Проходите";
        rejectImmediatelyButton.GetComponentInChildren<TextMeshProUGUI>().text = "Отказать";
        encyclopediaButton.GetComponentInChildren<TextMeshProUGUI>().text = "Энциклопедия";
    
        checkDNAButton.onClick.AddListener(OnCheckDNA);
        checkDNAButton.GetComponentInChildren<TextMeshProUGUI>().text = "Проверить ДНК";

        // Настройка кнопки паузы
        if (pauseMenuButton != null)
        {
            pauseMenuButton.onClick.AddListener(() => {
                if (InGameMenuManager.Instance != null)
                {
                    InGameMenuManager.Instance.TogglePause();
                }
                else
                {
                    LogManager.LogError("InGameMenuManager.Instance не найден!", "UIManager");
                }
            });
        }

        specialDayPanel.SetActive(false);
        specialDayConfirmButton.onClick.AddListener(() =>
        {
            specialDayPanel.SetActive(false);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ConfirmSpecialDay();
            }
        });

    }

    private void OnCheckDNA()
    {
        responsePanel.SetActive(false);

        if (DocumentManager.Instance == null || currentMicrobe?.data == null)
        {
            LogManager.LogError("DocumentManager или currentMicrobe отсутствуют!", "UIManager");
            return;
        }

        bool dnaMatch = DocumentManager.Instance.CheckDNA(currentMicrobe.data);

        List<DialogueLine> result = new List<DialogueLine>();

        if (dnaMatch)
        {
            result.Add(new DialogueLine {
                text = "ДНК совпадает. Нарушений не обнаружено.",
                mood = DialogueMood.Friendly
            });
        }
        else
        {
            result.Add(new DialogueLine {
                text = "ДНК НЕ совпадает! Обнаружена подмена.",
                mood = DialogueMood.Angry
            });
        }

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(
                currentMicrobe.data,
                result,
                () => ShowPlayerResponseOptions(currentMicrobe)
            );
        }
        else
        {
            LogManager.LogError("DialogueManager отсутствует!", "UIManager");
            ShowPlayerResponseOptions(currentMicrobe);
        }
    }


    // ПРОСТОЙ МЕТОД ДЛЯ ПОКАЗА ВАРИАНТОВ ОТВЕТА
    public void ShowPlayerResponseOptions(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.SetCurrentMicrobe(microbe);
        }
        responsePanel.SetActive(true);
        // Больше не нужно настраивать кнопки каждый раз!
    }
    
    public void ShowSpecialDayWarning(string text)
    {
        specialDayText.text = text;
        specialDayPanel.SetActive(true);
    }


    // === ОБРАБОТЧИКИ КНОПОК ИГРОКА ===
    
    private void OnAskForDocuments()
    {
        responsePanel.SetActive(false);
        
        if (currentMicrobe?.data?.whenAskedForDocuments != null && currentMicrobe.data.whenAskedForDocuments.Count > 0)
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(currentMicrobe.data, currentMicrobe.data.whenAskedForDocuments, () => {
                    ShowDocuments(currentMicrobe.data);
                });
            }
            else
            {
                ShowDocuments(currentMicrobe.data);
            }
        }
        else
        {
            ShowDocuments(currentMicrobe.data);
        }
    }

    private void OnQuestionAppearance()
    {
        responsePanel.SetActive(false);
        
        if (currentMicrobe?.data?.whenQuestioned != null && currentMicrobe.data.whenQuestioned.Count > 0)
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(currentMicrobe.data, currentMicrobe.data.whenQuestioned, () => {
                    ShowPlayerResponseOptions(currentMicrobe);
                });
            }
            else
            {
                ShowPlayerResponseOptions(currentMicrobe);
            }
        }
        else
        {
            List<DialogueLine> defaultResponse = new List<DialogueLine>
            {
                new DialogueLine { text = "Это моя естественная форма!", mood = DialogueMood.Nervous }
            };
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(currentMicrobe.data, defaultResponse, () => {
                    ShowPlayerResponseOptions(currentMicrobe);
                });
            }
            else
            {
                ShowPlayerResponseOptions(currentMicrobe);
            }
        }
    }
    
    private void OnApproveImmediately()
    {
        responsePanel.SetActive(false);
        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.ApproveCurrentMicrobe();
        }
    }
    
    private void OnRejectImmediately()
    {
        responsePanel.SetActive(false);
        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.RejectCurrentMicrobe();
        }
    }
    
    private void OnEncyclopediaButton()
    {
        LogManager.Log("UIManager: Нажата кнопка энциклопедии", "UIManager");
        
        // Показываем энциклопедию через EncyclopediaManager
        if (EncyclopediaManager.Instance != null)
        {
            EncyclopediaManager.Instance.ToggleEncyclopedia();
            
            // Воспроизводим звук открытия
            if (SettingsManager.Instance != null)
            {
                SettingsManager.Instance.PlayUIClick();
            }
        }
        else
        {
            LogManager.LogWarning("UIManager: EncyclopediaManager не найден!", "UIManager");
        }
    }

    // === МЕТОДЫ ДЛЯ ДОКУМЕНТОВ ===
    
    public void ShowDocuments(MicrobeData data)
    {
        documentPanel.SetActive(true);
        documentActionsPanel.SetActive(false);
        responsePanel.SetActive(false);

        microbePhoto.sprite = data.passportPhoto != null ? data.passportPhoto : (data.appearance != null ? data.appearance : null);
        microbeNameText.text = data.microbeName;
        microbeTypeText.text = data.type.ToString();

        if (passportDocumentIconImage != null)
        {
            passportDocumentIconImage.sprite = data.passportDocumentIcon;
            passportDocumentIconImage.gameObject.SetActive(data.needsPassport);
        }

        if (vaccineCertificateDocumentIconImage != null)
        {
            vaccineCertificateDocumentIconImage.sprite = data.vaccineCertificateDocumentIcon;
            vaccineCertificateDocumentIconImage.gameObject.SetActive(data.needsVaccineCertificate);
        }

        if (specialPassDocumentIconImage != null)
        {
            specialPassDocumentIconImage.sprite = data.specialPassDocumentIcon;
            specialPassDocumentIconImage.gameObject.SetActive(data.needsSpecialPass);
        }
        
        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.SetCurrentMicrobe(currentMicrobe);
        }
        
        if (showButtonsCoroutine != null)
            StopCoroutine(showButtonsCoroutine);
        showButtonsCoroutine = StartCoroutine(ShowDocumentActionsAfterDelay(2f));
    }

    private IEnumerator ShowDocumentActionsAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        documentActionsPanel.SetActive(true);
        responsePanel.SetActive(true);
    }

    
    private void OnAskAdditionalDocuments()
    {
        documentActionsPanel.SetActive(false);
        
        List<DialogueLine> response = new List<DialogueLine>
        {
            new DialogueLine { text = "Каких ещё документов? У меня есть только паспорт!", mood = DialogueMood.Nervous }
        };
        
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(currentMicrobe.data, response, () => {
                ShowPlayerResponseOptions(currentMicrobe);
            });
        }
        else
        {
            ShowPlayerResponseOptions(currentMicrobe);
        }
    }
    
    private void OnApproveFromDocuments()
    {
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.ApproveCurrentMicrobe();
        }
    }
    
    private void OnRejectFromDocuments()
    {
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.RejectCurrentMicrobe();
        }
    }
    
    public void HideDocuments()
    {
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        responsePanel.SetActive(false);
        
        if (showButtonsCoroutine != null)
        {
            StopCoroutine(showButtonsCoroutine);
            showButtonsCoroutine = null;
        }
    }

    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";

        if (healthSlider == null)
            healthSlider = FindFirstObjectByType<Slider>();

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = Mathf.Clamp(score, 0, maxHealth);
        }
        
        LogManager.LogUIAction("Обновлен счет", $"{score}/{maxHealth}");
    }

    public void UpdateMistakes(int mistakes)
    {
        mistakesText.text = $"Mistakes: {mistakes}";
        LogManager.LogUIAction("Обновлены ошибки", mistakes.ToString());
    }

    public void UpdateDay(int day)
    {
        currentDayNumber = day;
        RefreshDayInfoText();
        LogManager.LogUIAction("Обновлен день", day.ToString());
    }

    public void UpdateMicrobeCounter(int remaining)
    {
        lastBacteriaCounterValue = remaining;
        RefreshDayInfoText();
        LogManager.LogUIAction("Обновлен счетчик микробов", remaining.ToString());
    }

    public void UpdateTime(float secondsRemaining)
    {
        lastSecondsRemaining = secondsRemaining;
        RefreshDayInfoText();
        // Debug.Log($"UIManager: Обновлено время: {secondsRemaining:F1}с");
    }

    public bool IsPlayerInActivePhase()
    {
        // Активная фаза: диалог идёт ИЛИ панель ответов игрока активна
        return (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) 
               || (responsePanel != null && responsePanel.activeInHierarchy);
    }

    private void Update()
    {
        // Ищем зависимости, если они еще не установлены
        if (Instance == null)
        {
            Instance = this;
        }
        
        // Вызываем основную логику если нужно
        // (здесь можно добавить дополнительную логику)
    }
    
    public void SetPauseButtonActive(bool active)
    {
        if (pauseButton != null)
        {
            pauseButton.SetActive(active);
        }
    }
}