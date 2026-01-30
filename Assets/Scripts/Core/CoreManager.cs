using UnityEngine;
using System.Collections;
using System.Text;

/// <summary>
/// Центральный менеджер игры - объединяет GameManager и базовую синглтон-функциональность
/// Управляет состоянием игры: днями, здоровьем, ошибками, временем
/// </summary>
public class CoreManager : MonoBehaviour
{
    #region Singleton Pattern
    public static CoreManager Instance { get; private set; }
    
    /// <summary>
    /// Базовый метод инициализации синглтона с логированием
    /// </summary>
    protected virtual void AwakeSingleton(string managerName)
    {
        if (Instance == null)
        {
            Instance = this;
            Logger.Log($"{managerName} инициализирован", managerName);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Logger.LogWarning($"{managerName}: уничтожен дубликат", managerName);
            Destroy(gameObject);
        }
    }
    #endregion

    #region Game State
    [Header("Special Day")]
    public bool isSpecialDay = false;
    public string specialDayRuleText;
    public int specialDaysCompleted = 0;  // Количество пройденных спецдней

    [Header("Game State")]
    public int currentDay = 1;
    public int health = 100;
    public int mistakes = 0;
    public float timeLimit = 120f;
    public int mistakeDamage = 25;
    public bool isDayOver;
    public bool isGameOver;
    public int microbesPerCounterDay = 10;
    public int microbesRemaining;
    public int microbesProcessed;

    [Header("Calendar Date")]
    public int startYear = 2024;
    public int startMonth = 1;
    public int startDay = 1;
    [System.NonSerialized]
    public System.DateTime currentGameDate;

    [Header("Current State")]
    public float timeRemaining;

    [Header("Debug Settings")]
    public bool forceBugtestValues = false;

    // Статические данные для загрузки из главного меню
    public static SaveData pendingSaveData;
    #endregion

    #region Initialization
    private void Awake()
    {
        AwakeSingleton("CoreManager");
        InitializeGame();
    }

    /// <summary>
    /// Инициализация игровых параметров и применение сохраненных данных
    /// </summary>
    private void InitializeGame()
    {
        if (forceBugtestValues)
        {
            microbesPerCounterDay = 3;
            timeLimit = 15f;
            Logger.Log("Активированы тестовые значения", "CoreManager");
        }

        timeRemaining = timeLimit;
        microbesRemaining = microbesPerCounterDay;
        microbesProcessed = 0;
        isDayOver = false;
        isGameOver = false;

        // Инициализация календарной даты
        if (pendingSaveData != null && pendingSaveData.currentGameDate != default)
        {
            currentGameDate = pendingSaveData.currentGameDate;
        }
        else
        {
            currentGameDate = new System.DateTime(startYear, startMonth, startDay);
        }

        // Применяем сохраненные данные если есть
        if (pendingSaveData != null)
        {
            ApplyPendingSaveData();
        }
    }

    /// <summary>
    /// Применение сохраненных данных из главного меню
    /// </summary>
    private void ApplyPendingSaveData()
    {
        Logger.Log("Найдены ожидающие данные сохранения, применяем их", "CoreManager");
        currentDay = pendingSaveData.currentDay;
        currentGameDate = pendingSaveData.currentGameDate;
        health = pendingSaveData.health;
        mistakes = pendingSaveData.mistakes;
        timeRemaining = pendingSaveData.timeRemaining;
        isGameOver = pendingSaveData.isGameOver;
        isDayOver = pendingSaveData.isDayOver;
        microbesRemaining = pendingSaveData.microbesRemaining;
        microbesProcessed = pendingSaveData.microbesProcessed;
        
        pendingSaveData = null;
        Logger.Log($"Загружено сохранение - День {currentDay}, Дата {currentGameDate:dd.MM.yyyy}, Здоровье {health}", "CoreManager");
    }
    #endregion

    #region Game Loop
    private void Update()
    {
        if (isGameOver || isDayOver)
        {
            HandleDebugKeys();
            return;
        }

        // Проверка паузы
        if (GameUI.Instance != null && GameUI.Instance.IsPaused)
            return;

        // Обновление таймера только в дни с таймером
        if (!IsTimerDay(currentDay))
            return;

        if (!IsPlayerActiveWithMicrobe())
            return;

        if (timeRemaining <= 0f)
            return;

        UpdateTimer();
    }

    /// <summary>
    /// Обновление игрового таймера
    /// </summary>
    private void UpdateTimer()
    {
        timeRemaining -= Time.deltaTime;
        GameUI.Instance?.UpdateTime(timeRemaining);

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            GameUI.Instance?.UpdateTime(timeRemaining);
            Logger.Log("Время вышло!", "CoreManager");

            if (HasActiveMicrobe())
            {
                Logger.Log("Остался активный микроб - ждем завершения обработки", "CoreManager");
            }
            else
            {
                isDayOver = true;
                OnDayEnded();
            }
        }
    }
    #endregion

    #region Day Management
    /// <summary>
    /// Проверка, является ли день таймерным
    /// </summary>
    private bool IsTimerDay(int dayNumber) => dayNumber % 2 == 0;

    /// <summary>
    /// Публичный метод для проверки таймерного дня
    /// </summary>
    public bool IsTimerDayPublic(int dayNumber) => IsTimerDay(dayNumber);

    /// <summary>
    /// Проверка, требует ли день особого подтверждения
    /// </summary>
    private bool IsSpecialDayNeedingConfirmation(int dayNumber) => dayNumber == 3 || dayNumber == 6;

    /// <summary>
    /// Публичный метод для проверки дней, требующих подтверждения
    /// </summary>
    public static bool IsSpecialDayNeedingConfirmationPublic(int dayNumber) => 
        Instance?.IsSpecialDayNeedingConfirmation(dayNumber) ?? false;

    /// <summary>
    /// Запуск нового игрового дня
    /// </summary>
    public void StartDay(int dayNumber)
    {
        currentDay = dayNumber;
        isSpecialDay = false;
        specialDayRuleText = "";
        timeRemaining = timeLimit;
        microbesRemaining = microbesPerCounterDay;
        microbesProcessed = 0;
        isDayOver = false;

        // Увеличиваем календарную дату на 1 день
        if (dayNumber > 1)
        {
            currentGameDate = currentGameDate.AddDays(1);
        }

        if (IsSpecialDayNeedingConfirmation(dayNumber))
        {
            isSpecialDay = false;
            specialDayRuleText = "ВНИМАНИЕ: Сегодня всем микробам требуется ОСОБЫЙ ПРОПУСК";
            GameUI.Instance?.ShowSpecialDayWarning(specialDayRuleText);
            return;
        }

        UpdateDayUI();
    }

    /// <summary>
    /// Получение множителя шанса спецдокументов в спецдни
    /// </summary>
    public float GetSpecialDocumentChanceMultiplier()
    {
        if (!isSpecialDay) return 1f;
        
        // В спецдни шанс повышается в (n+1) раз, где n - количество пройденных спецдней
        int multiplier = specialDaysCompleted + 1;
        return multiplier;
    }

    /// <summary>
    /// Подтверждение специального дня
    /// </summary>
    public void ConfirmSpecialDay()
    {
        isSpecialDay = true;
        specialDaysCompleted++; // Увеличиваем счетчик пройденных спецдней
        UpdateDayUI();

        // Запуск спавна первого микроба
        if (MicrobeSystem.Instance != null)
        {
            MicrobeSystem.Instance.SpawnRandomMicrobe();
        }

        Logger.Log($"Специальный день подтвержден (пройдено спецдней: {specialDaysCompleted})", "CoreManager");
    }

    /// <summary>
    /// Обновление UI при смене дня
    /// </summary>
    private void UpdateDayUI()
    {
        GameUI.Instance?.UpdateDay(currentDay);

        if (IsTimerDay(currentDay))
        {
            GameUI.Instance?.UpdateTime(timeRemaining);
            GameUI.Instance?.UpdateMicrobeCounter(microbesProcessed);
            Logger.Log($"День {currentDay} - временной режим, лимит {timeLimit}с", "CoreManager");
        }
        else
        {
            GameUI.Instance?.UpdateMicrobeCounter(microbesRemaining);
            Logger.Log($"День {currentDay} - счетчиковый режим, лимит {microbesRemaining} микробов", "CoreManager");
        }
    }

    /// <summary>
    /// Обработка завершения дня
    /// </summary>
    private void OnDayEnded()
    {
        Logger.Log($"День {currentDay} завершён. Запускаю следующий день через 2 секунды...", "CoreManager");
        
        // Автосохранение в конце дня
        SaveManager.Instance?.AutoSaveOnDayEnd();
        
        StartCoroutine(DelayedNextDay());
    }

    /// <summary>
    /// Задержка перед следующим днем
    /// </summary>
    private IEnumerator DelayedNextDay()
    {
        yield return new WaitForSeconds(2f);
        if (!isGameOver)
        {
            StartDay(currentDay + 1);
        }
    }

    /// <summary>
    /// Получить текущую дату в формате ДД.ММ.ГГГГ
    /// </summary>
    public string GetCurrentDateString()
    {
        return currentGameDate.ToString("dd.MM.yyyy");
    }

    /// <summary>
    /// Получить текущую дату в формате ДД месяц ГГГГ
    /// </summary>
    public string GetCurrentDateStringLong()
    {
        string[] months = { "января", "февраля", "марта", "апреля", "мая", "июня", 
                          "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        return $"{currentGameDate.Day} {months[currentGameDate.Month - 1]} {currentGameDate.Year}";
    }

    /// <summary>
    /// Получить дату для документов (через день после текущей)
    /// </summary>
    public string GetDocumentIssueDate()
    {
        return currentGameDate.AddDays(1).ToString("dd.MM.yyyy");
    }

    /// <summary>
    /// Задержка перед возвратом в главное меню
    /// </summary>
    private IEnumerator DelayedReturnToMainMenu()
    {
        yield return new WaitForSeconds(3f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        Logger.Log("Переход в главное меню после проигрыша", "CoreManager");
    }
    #endregion

    #region Microbe Processing
    /// <summary>
    /// Проверка наличия активного микроба
    /// </summary>
    private bool HasActiveMicrobe() => GameLogic.Instance?.CurrentMicrobe != null;

    /// <summary>
    /// Проверка активности игрока с микробом
    /// </summary>
    private bool IsPlayerActiveWithMicrobe()
    {
        return GameLogic.Instance?.CurrentMicrobe != null 
               && GameUI.Instance?.IsPlayerInActivePhase() == true;
    }

    /// <summary>
    /// Обработка одобрения микроба
    /// </summary>
    public void ApproveMicrobe()
    {
        int heal = 10;
        if (isSpecialDay) heal *= 2;

        health = Mathf.Clamp(health + heal, 0, GetMaxHealth());
        GameUI.Instance?.UpdateScore(health);
        Logger.Log($"Микроб одобрен! Здоровье: {health}", "CoreManager");
    }

    /// <summary>
    /// Обработка отклонения микроба
    /// </summary>
    public void RejectMicrobe()
    {
        int heal = 5;
        if (isSpecialDay) heal *= 2;

        health = Mathf.Clamp(health + heal, 0, GetMaxHealth());
        GameUI.Instance?.UpdateScore(health);
        Logger.Log($"Микроб отклонен! Здоровье: {health}", "CoreManager");
    }

    /// <summary>
    /// Обработка ошибки игрока
    /// </summary>
    public void MakeMistake()
    {
        mistakes++;
        GameUI.Instance?.UpdateMistakes(mistakes);
        Logger.Log($"Ошибка! Всего: {mistakes}", "CoreManager");

        int damage = mistakeDamage;
        if (isSpecialDay) damage *= 2;

        health = Mathf.Max(0, health - damage);
        GameUI.Instance?.UpdateScore(health);

        if (health <= 0)
        {
            Logger.Log("Конец игры! Организм погиб.", "CoreManager");
            isGameOver = true;
            StartCoroutine(DelayedReturnToMainMenu());
        }
    }

    /// <summary>
    /// Обработка завершенного микроба
    /// </summary>
    public void OnMicrobeProcessed()
    {
        if (isGameOver || isDayOver)
        {
            Logger.Log("Микроб обработан, но игра окончена или день завершен", "CoreManager");
            return;
        }

        if (IsTimerDay(currentDay))
        {
            microbesProcessed = Mathf.Max(0, microbesProcessed + 1);
            GameUI.Instance?.UpdateMicrobeCounter(microbesProcessed);
            Logger.Log($"Микроб обработан (временной режим) - обработано: {microbesProcessed}", "CoreManager");
            
            if (timeRemaining <= 0f && !HasActiveMicrobe())
            {
                Logger.Log("Время вышло и микробов не осталось - завершаем день", "CoreManager");
                isDayOver = true;
                OnDayEnded();
            }
            return;
        }

        microbesRemaining = Mathf.Max(0, microbesRemaining - 1);
        GameUI.Instance?.UpdateMicrobeCounter(microbesRemaining);
        Logger.Log($"Микроб обработан (счетчиковый режим) - осталось: {microbesRemaining}", "CoreManager");

        if (microbesRemaining <= 0)
        {
            Logger.Log("Лимит бактерий на день достигнут!", "CoreManager");
            isDayOver = true;
            OnDayEnded();
        }
    }
    #endregion

    #region Utility Methods
    /// <summary>
    /// Получение максимального здоровья
    /// </summary>
    private int GetMaxHealth()
    {
        return GameUI.Instance?.maxHealth ?? 100;
    }

    /// <summary>
    /// Обработка клавиш отладки
    /// </summary>
    private void HandleDebugKeys()
    {
        // N — следующий день
        if (Input.GetKeyDown(KeyCode.N))
        {
            if (isGameOver)
            {
                Logger.LogWarning("Игра окончена, нельзя переключить день.", "CoreManager");
                return;
            }
            StartDay(currentDay + 1);
            return;
        }

        // G — принудительный Game Over
        if (Input.GetKeyDown(KeyCode.G))
        {
            Logger.Log("Принудительный Game Over (тест).", "CoreManager");
            isGameOver = true;
            return;
        }
        
        // F5 — быстрое сохранение
        if (Input.GetKeyDown(KeyCode.F5))
        {
            QuickSave();
            return;
        }
        
        // F9 — быстрая загрузка
        if (Input.GetKeyDown(KeyCode.F9))
        {
            QuickLoad();
            return;
        }
    }

    /// <summary>
    /// Быстрое сохранение
    /// </summary>
    public void QuickSave()
    {
        if (health <= 0)
        {
            Logger.LogWarning("Быстрое сохранение отменено - здоровье равно 0", "CoreManager");
            return;
        }
        
        SaveManager.Instance?.SaveGame(SaveManager.AUTO_SAVE_SLOT, $"Быстрое сохранение - День {currentDay}");
    }

    /// <summary>
    /// Быстрая загрузка
    /// </summary>
    public void QuickLoad()
    {
        SaveData saveData = SaveManager.Instance?.LoadGame(SaveManager.AUTO_SAVE_SLOT);
        if (saveData != null && !saveData.saveName.Contains("Пустой слот"))
        {
            SaveManager.Instance?.ApplySaveData(saveData);
        }
    }

    /// <summary>
    /// Сохранение в указанный слот
    /// </summary>
    public void SaveToSlot(int slotNumber)
    {
        SaveManager.Instance?.SaveGame(slotNumber);
    }

    /// <summary>
    /// Загрузка из указанного слота
    /// </summary>
    public void LoadFromSlot(int slotNumber)
    {
        SaveData saveData = SaveManager.Instance?.LoadGame(slotNumber);
        if (saveData != null)
        {
            SaveManager.Instance?.ApplySaveData(saveData);
        }
    }

    /// <summary>
    /// Полный сброс игры
    /// </summary>
    public static void ResetGame()
    {
        if (Instance == null) return;
        
        Logger.Log("Сброс игры", "CoreManager");
        Instance.currentDay = 1;
        Instance.health = 100;
        Instance.mistakes = 0;
        Instance.timeLimit = 300f;
        Instance.microbesProcessed = 0;
        
        Logger.Log("Игра сброшена до начальных значений", "CoreManager");
    }
    #endregion
}
