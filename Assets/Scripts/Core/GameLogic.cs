using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Объединенный менеджер игровой логики - объединяет DocumentManager и DialogueManager
/// Управляет диалогами, проверками документов, обработкой решений по микробам
/// </summary>
public class GameLogic : MonoBehaviour
{
    #region Singleton Pattern
    public static GameLogic Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("GameLogic инициализирован", "GameLogic");
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Logger.LogWarning("GameLogic: уничтожен дубликат", "GameLogic");
            Destroy(gameObject);
        }
    }
    #endregion

    #region Dialogue System
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI speakerName;
    
    [Header("Settings")]
    public float typingSpeed = 0.05f;
    
    // Внутренние переменные диалоговой системы
    private Queue<DialogueLine> currentDialogue;
    private System.Action onDialogueComplete;
    private bool isTyping = false;
    private string currentSentence;
    private MicrobeEncyclopediaEntry currentMicrobeEntry;
    private bool hasViewedPassport = false;
    #endregion

    #region Document System
    // Текущий микроб для обработки документов
    private MicrobeController currentMicrobe;
    
    public MicrobeController CurrentMicrobe => currentMicrobe;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeDialogueSystem();
    }

    /// <summary>
    /// Инициализация диалоговой системы
    /// </summary>
    private void InitializeDialogueSystem()
    {
        currentDialogue = new Queue<DialogueLine>();

        if (dialoguePanel == null)
        {
            Logger.LogError("dialoguePanel не назначен в инспекторе. Диалоги будут пропущены.", "GameLogic");
            return;
        }

        dialoguePanel.SetActive(false);
    }
    #endregion

    #region Dialogue System Methods
    /// <summary>
    /// Запуск диалога
    /// </summary>
    public void StartDialogue(MicrobeData microbeData, List<DialogueLine> dialogue, System.Action onComplete = null)
    {
        if (dialoguePanel == null || dialogueText == null || speakerName == null)
        {
            Logger.LogError("UI ссылки не назначены в инспекторе. Диалог пропущен.", "GameLogic");
            onComplete?.Invoke();
            return;
        }

        currentDialogue.Clear();
        onDialogueComplete = onComplete;
        dialoguePanel.SetActive(true);
        
        hasViewedPassport = false;
        
        if (speakerName != null)
        {
            string displayName = GetSpeakerDisplayName(microbeData, currentMicrobeEntry);
            speakerName.text = displayName;
            speakerName.color = microbeData.color; // Устанавливаем цвет микроба
        }
        
        foreach (DialogueLine line in dialogue)
        {
            currentDialogue.Enqueue(line);
        }
        
        DisplayNextSentence();
    }

    /// <summary>
    /// Показ следующего предложения
    /// </summary>
    public void DisplayNextSentence()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }
        
        if (currentDialogue.Count == 0)
        {
            EndDialogue();
            return;
        }
        
        DialogueLine line = currentDialogue.Dequeue();
        StartCoroutine(TypeSentence(line));
    }

    /// <summary>
    /// Печать предложения с анимацией
    /// </summary>
    private IEnumerator TypeSentence(DialogueLine line)
    {
        isTyping = true;
        currentSentence = line.text;
        dialogueText.text = "";
        SetTextColorByMood(line.mood);
        
        foreach (char letter in line.text.ToCharArray())
        {
            dialogueText.text += letter;
            
            // Разная задержка для знаков препинания
            float delay = typingSpeed;
            if (letter == '.' || letter == '!' || letter == '?' || letter == ',' || letter == ';')
            {
                delay = typingSpeed * 3f;
            }
            
            yield return new WaitForSeconds(delay);
        }
        
        isTyping = false;
    }

    /// <summary>
    /// Установка цвета текста по настроению
    /// </summary>
    private void SetTextColorByMood(DialogueMood mood)
    {
        switch (mood)
        {
            case DialogueMood.Angry: dialogueText.color = Color.red; break;
            case DialogueMood.Friendly: dialogueText.color = Color.green; break;
            case DialogueMood.Nervous: dialogueText.color = Color.yellow; break;
            case DialogueMood.Happy: dialogueText.color = Color.cyan; break;
            case DialogueMood.Suspicious: dialogueText.color = Color.magenta; break;
            case DialogueMood.Neutral: dialogueText.color = Color.black; break;
            default: dialogueText.color = Color.white; break;
        }
    }

    /// <summary>
    /// Завершение диалога
    /// </summary>
    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        onDialogueComplete?.Invoke();
        onDialogueComplete = null;
    }

    /// <summary>
    /// Получить отображаемое имя собеседника
    /// </summary>
    private string GetSpeakerDisplayName(MicrobeData microbeData, MicrobeEncyclopediaEntry entry)
    {
        if (microbeData == null) return "Unknown";
        
        // Используем сгенерированное имя для поиска в энциклопедии
        string searchName = !string.IsNullOrEmpty(microbeData.generatedRealName) 
            ? microbeData.generatedRealName 
            : microbeData.realName;
        
        // Если смотрели паспорт - показываем реальное имя шаблона
        if (hasViewedPassport)
        {
            return microbeData.realName ?? "Unknown";
        }
        
        // Если встречали ранее - научное имя с вопросиком
        if (entry != null && entry.timesEncountered > 0)
        {
            return $"{microbeData.scientificName}?";
        }
        
        // Если никогда не встречали - одни вопросики
        return "???";
    }

    /// <summary>
    /// Вызывается при просмотре паспорта
    /// </summary>
    public void OnPassportViewed()
    {
        hasViewedPassport = true;
        
        // Обновляем отображаемое имя
        if (currentMicrobe != null && speakerName != null)
        {
            string displayName = GetSpeakerDisplayName(currentMicrobe.data, currentMicrobeEntry);
            speakerName.text = displayName;
        }
    }

    /// <summary>
    /// Проверка активности диалога
    /// </summary>
    public bool IsDialogueActive()
    {
        return dialoguePanel != null && dialoguePanel.activeInHierarchy;
    }
    #endregion

    #region Document System Methods
    /// <summary>
    /// Установка текущего микроба
    /// </summary>
    public void SetCurrentMicrobe(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        Logger.Log($"Установлен текущий микроб: {microbe.data.realName}", "GameLogic");
    }

    /// <summary>
    /// Одобрение текущего микроба
    /// </summary>
    public void ApproveCurrentMicrobe()
    {
        // Игнорируем диалоги при принятии решения
        HideDialogue();
        ProcessDecision(true);
    }

    /// <summary>
    /// Отклонение текущего микроба
    /// </summary>
    public void RejectCurrentMicrobe()
    {
        // Игнорируем диалоги при принятии решения
        HideDialogue();
        ProcessDecision(false);
    }

    /// <summary>
    /// Обработка решения по микробу
    /// </summary>
    private void ProcessDecision(bool approved)
    {
        if (currentMicrobe == null)
        {
            Logger.LogWarning("Нет текущего микроба для решения!", "GameLogic");
            return;
        }

        bool dnaValid = CheckDNA(currentMicrobe.data);
        bool documentsValid = CheckDocuments(currentMicrobe.data);
        
        // Определение правильного решения
        bool shouldApprove = dnaValid && documentsValid && !currentMicrobe.data.isDangerous && !currentMicrobe.data.hasForgedDocuments;
        
        // Ошибка засчитывается если игрок принял неверное решение
        bool wasMistake = approved != shouldApprove;
        
        // Комплексный лог решения
        Logger.LogMicrobeDecision(currentMicrobe.data, dnaValid, documentsValid, approved, shouldApprove);
        
        // Проигрывание звука действия
        PlayDecisionSound(wasMistake, approved);
        
        // Обновление энциклопедии
        UpdateEncyclopedia(currentMicrobe.data, wasMistake, approved);
        
        // Применение последствий
        ApplyDecisionConsequences(wasMistake, approved);

        // Сброс микроба и обновление игры
        ResetMicrobeAfterDecision();
    }

    /// <summary>
    /// Проигрывание звука решения
    /// </summary>
    private void PlayDecisionSound(bool wasMistake, bool approved)
    {
        if (SettingsManager.Instance != null)
        {
            if (wasMistake)
            {
                SettingsManager.Instance.PlayMistakeSound();
            }
            else if (approved)
            {
                SettingsManager.Instance.PlayApproveSound();
            }
            else
            {
                SettingsManager.Instance.PlayRejectSound();
            }
        }
    }

    /// <summary>
    /// Обновление энциклопедии после решения
    /// </summary>
    private void UpdateEncyclopedia(MicrobeData microbeData, bool wasMistake, bool approved)
    {
        // Энциклопедия будет обновляться вручную через другие системы
    }

    /// <summary>
    /// Применение последствий решения
    /// </summary>
    private void ApplyDecisionConsequences(bool wasMistake, bool approved)
    {
        if (CoreManager.Instance == null) return;
        
        if (wasMistake)
        {
            CoreManager.Instance.MakeMistake();
        }
        else if (approved)
        {
            CoreManager.Instance.ApproveMicrobe();
        }
        else
        {
            CoreManager.Instance.RejectMicrobe();
        }
    }

    /// <summary>
    /// Сброс микроба после принятия решения
    /// </summary>
    private void ResetMicrobeAfterDecision()
    {
        currentMicrobe?.OnDecisionMade(currentMicrobe != null && CoreManager.Instance != null);
        currentMicrobe = null;
        
        GameUI.Instance?.HideDocuments();
        
        // Вызов OnMicrobeProcessed только если игра не окончена
        if (CoreManager.Instance != null && !CoreManager.Instance.isGameOver && !CoreManager.Instance.isDayOver)
        {
            CoreManager.Instance.OnMicrobeProcessed();
        }
        else
        {
            Logger.Log("Игра окончена или день завершен, обработка микроба пропущена", "GameLogic");
        }
    }

    /// <summary>
    /// Проверка ДНК
    /// </summary>
    public bool CheckDNA(MicrobeData data)
    {
        if (string.IsNullOrEmpty(data.passportDNA) || string.IsNullOrEmpty(data.realDNA))
        {
            Logger.Log("DNA отсутствует", "GameLogic");
            return false;
        }

        bool match = data.passportDNA == data.realDNA;
        Logger.Log($"DNA проверка: {(match ? "совпадает" : "НЕ совпадает")}", "GameLogic");
        return match;
    }

    /// <summary>
    /// Проверка документов
    /// </summary>
    public bool CheckDocuments(MicrobeData data)
    {
        List<string> errors = new List<string>();

        // СПЕШЛ-ДЕНЬ: всем нужен особый пропуск
        if (CoreManager.Instance != null && CoreManager.Instance.isSpecialDay && !data.hasSpecialPass)
        {
            errors.Add("Нет особого пропуска (спешл-день)");
        }

        if (data.needsPassport)
        {
            if (string.IsNullOrEmpty(data.passportName))
                errors.Add("Отсутствует имя в паспорте");
            if (string.IsNullOrEmpty(data.passportID))
                errors.Add("Отсутствует ID в паспорте");
            if (data.passportPhoto == null)
                errors.Add("Отсутствует фото в паспорте");
        }

        if (data.needsVaccineCertificate && !data.hasVaccineCertificate)
            errors.Add("Отсутствует справка о вакцинации");

        if (data.needsSpecialPass && !data.hasSpecialPass)
            errors.Add("Отсутствует особый пропуск");

        if (data.hasForgedDocuments)
            errors.Add("Обнаружен поддельный документ");

        // Комплексный лог проверки документов
        Logger.LogDocumentCheck(data, errors);

        return errors.Count == 0;
    }

    /// <summary>
    /// Отладочная информация о текущем микробе
    /// </summary>
    public void DebugCurrentMicrobeInfo()
    {
        if (currentMicrobe != null)
        {
            StringBuilder info = new StringBuilder();
            info.AppendLine("=== ИНФО О МИКРОБЕ ===");
            info.AppendLine($"Имя: {currentMicrobe.data.realName ?? "Unknown"}");
            info.AppendLine($"Тип: {currentMicrobe.data.type}");
            info.AppendLine($"Опасен: {currentMicrobe.data.isDangerous}");
            info.AppendLine($"Нужна справка: {currentMicrobe.data.needsVaccineCertificate}");
            info.AppendLine($"Есть справка: {currentMicrobe.data.hasVaccineCertificate}");
            info.AppendLine($"Поддельные доки: {currentMicrobe.data.hasForgedDocuments}");
            info.AppendLine($"DNA паспорта: {currentMicrobe.data.passportDNA}");
            info.AppendLine($"DNA реальный: {currentMicrobe.data.realDNA}");
            
            Logger.Log(info.ToString(), "GameLogic");
        }
    }
    #endregion

    #region Update
    private void Update()
    {
        // Поиск зависимостей если отсутствуют
        if (Instance == null) Instance = this;
        
        // Обработка клика для продолжения диалога
        if (dialoguePanel != null && dialoguePanel.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            DisplayNextSentence();
        }
    }
    #endregion

    #region Microbe Questions
    /// <summary>
    /// Скрытие диалога
    /// </summary>
    public void HideDialogue()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
        
        Logger.LogUIAction("Диалоговое окно скрыто");
    }

    /// <summary>
    /// Задать вопрос микробу
    /// </summary>
    public void AskMicrobeQuestion()
    {
        if (currentMicrobe == null)
        {
            Logger.LogWarning("Нет текущего микроба для вопроса", "GameLogic");
            return;
        }

        // Получаем случайный вопрос для микроба
        string question = GetRandomMicrobeQuestion();
        
        // Показываем диалог с вопросом
        if (dialogueText != null)
        {
            dialogueText.text = $"Вопрос к {currentMicrobe.data.realName ?? "Unknown"}:\n\n{question}";
        }
        
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }
        
        Logger.Log($"Задан вопрос микробу {currentMicrobe.data.realName ?? "Unknown"}: {question}", "GameLogic");
    }

    /// <summary>
    /// Получить случайный вопрос для микроба
    /// </summary>
    private string GetRandomMicrobeQuestion()
    {
        string[] questions = {
            "Расскажите о своей цели визита.",
            "Как долго вы планируете оставаться?",
            "Есть ли у вас какие-то особые потребности?",
            "Вы знакомы с местными правилами?",
            "Что привело вас в это место?",
            "Как вы себя чувствуете?",
            "Есть ли что-то, что нам стоит знать?",
            "Ваши документы в полном порядке?",
            "Вы проходили проверку ранее?",
            "Есть ли у вас противопоказания?"
        };
        
        return questions[Random.Range(0, questions.Length)];
    }
    #endregion
}
