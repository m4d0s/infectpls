using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static SaveData pendingSaveData; // Данные для загрузки из главного меню

    [Header("Special Day")]
    public bool isSpecialDay = false;
    public string specialDayRuleText;

    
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

    [Header("Current State")]
    public float timeRemaining;

    [Header("Debug Settings")]
    public bool forceBugtestValues = false;

    private bool IsSpecialDayNeedingConfirmation(int dayNumber)
    {
        return dayNumber == 3 || dayNumber == 6;
    }

    private bool IsTimerDay(int dayNumber)
    {
        return dayNumber % 2 == 0;
    }
    
    // Публичный метод для доступа из других классов
    public bool IsTimerDayPublic(int dayNumber)
    {
        return IsTimerDay(dayNumber);
    }

    // Публичный метод для проверки дней, требующих подтверждения
    public bool IsSpecialDayNeedingConfirmationPublic(int dayNumber)
    {
        return IsSpecialDayNeedingConfirmation(dayNumber);
    }

    private bool HasActiveMicrobe()
    {
        return DocumentManager.Instance != null && DocumentManager.Instance.CurrentMicrobe != null;
    }

    private int GetMaxHealth()
    {
        if (UIManager.Instance != null)
            return UIManager.Instance.maxHealth;

        return 100;
    }

    private void Awake()
    {
        Debug.Log("GameManager: Awake() - инициализация");
        if (Instance == null)
        {
            Instance = this;
            if (forceBugtestValues)
            {
                microbesPerCounterDay = 3;
                timeLimit = 15f;
                Debug.Log("GameManager: Активированы тестовые значения");
            }
            Debug.Log("GameManager: Установлен как Instance");
        }
        else
        {
            Debug.Log("GameManager: Уничтожен дубликат");
            Destroy(gameObject);
        }

        timeRemaining = timeLimit;
        microbesRemaining = microbesPerCounterDay;
        microbesProcessed = 0;
        isDayOver = false;
        isGameOver = false;
        
        // Проверяем, есть ли ожидающие данные сохранения (для загрузки из главного меню)
        if (pendingSaveData != null)
        {
            Debug.Log("GameManager: Найдены ожидающие данные сохранения, применяем их");
            currentDay = pendingSaveData.currentDay;
            health = pendingSaveData.health;
            mistakes = pendingSaveData.mistakes;
            timeRemaining = pendingSaveData.timeRemaining;
            isGameOver = pendingSaveData.isGameOver;
            isDayOver = pendingSaveData.isDayOver;
            microbesRemaining = pendingSaveData.microbesRemaining;
            microbesProcessed = pendingSaveData.microbesProcessed;
            
            pendingSaveData = null; // Очищаем
            Debug.Log($"GameManager: Загружено сохранение - День {currentDay}, Здоровье {health}");
        }
    }

    private void Update()
    {
        if (UIManager.Instance == null)
        {
            Debug.LogWarning("GameManager: UIManager.Instance не найден!");
            return;
        }

        if (isGameOver || isDayOver)
        {
            HandleDebugKeys();
            return;
        }

        // Проверяем на паузу
        if (InGameMenuManager.Instance != null && InGameMenuManager.Instance.IsPaused)
            return;

        if (!IsTimerDay(currentDay))
            return;

        if (!IsPlayerActiveWithMicrobe())
            return;

        if (timeRemaining <= 0f)
            return;

        timeRemaining -= Time.deltaTime;
        UIManager.Instance.UpdateTime(timeRemaining);

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UIManager.Instance.UpdateTime(timeRemaining);
            Debug.Log("Время вышло!");

            // Не завершаем день сразу, даем игроку закончить с текущим микробом
            if (HasActiveMicrobe())
            {
                Debug.Log("Остался активный микроб - ждем завершения обработки");
            }
            else
            {
                isDayOver = true;
                OnDayEnded();
            }
        }
    }

    private bool IsPlayerActiveWithMicrobe()
    {
        // Таймер идёт только когда есть микроб И игрок в активной фазе (диалог/выбор)
        return DocumentManager.Instance != null 
               && DocumentManager.Instance.CurrentMicrobe != null 
               && UIManager.Instance != null 
               && UIManager.Instance.IsPlayerInActivePhase();
    }

    private void HandleDebugKeys()
    {
        // N — следующий день (для тестов)
        if (Input.GetKeyDown(KeyCode.N))
        {
            if (isGameOver)
            {
                Debug.LogWarning("Игра окончена, нельзя переключить день.");
                return;
            }
            StartDay(currentDay + 1);
            return;
        }

        // G — принудительно Game Over (для тестов)
        if (Input.GetKeyDown(KeyCode.G))
        {
            Debug.Log("Принудительный Game Over (тест).");
            isGameOver = true;
            return;
        }
        
        // F5 — быстрое сохранение
        if (Input.GetKeyDown(KeyCode.F5))
        {
            QuickSave();
            return;
        }
        
        // F9 — быстрое загрузка
        if (Input.GetKeyDown(KeyCode.F9))
        {
            QuickLoad();
            return;
        }
    }

    private void OnDayEnded()
    {
        Debug.Log($"День {currentDay} завершён. Запускаю следующий день через 2 секунды...");
        
        // Автосохранение в конце дня
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.AutoSaveOnDayEnd();
        }
        
        StartCoroutine(DelayedNextDay());
    }

    private IEnumerator DelayedNextDay()
    {
        yield return new WaitForSeconds(2f);
        if (!isGameOver)
        {
            StartDay(currentDay + 1);
        }
    }
    
    private IEnumerator DelayedReturnToMainMenu()
    {
        yield return new WaitForSeconds(3f);
        
        // Всегда переходим в главное меню, даже в редакторе
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        Debug.Log("Переход в главное меню после проигрыша");
    }
    
    public void ApproveMicrobe()
    {
        int heal = 10;
        if (isSpecialDay) heal *= 2;

        health = Mathf.Clamp(health + heal, 0, GetMaxHealth());
        UIManager.Instance.UpdateScore(health);
        Debug.Log("Microbe approved! Health: " + health);
    }
    
    public void RejectMicrobe()
    {
        int heal = 5;
        if (isSpecialDay) heal *= 2;

        health = Mathf.Clamp(health + heal, 0, GetMaxHealth());
        UIManager.Instance.UpdateScore(health);
        Debug.Log("Microbe rejected! Health: " + health);
    }
    
    public void MakeMistake()
    {
        mistakes++;

        UIManager.Instance.UpdateMistakes(mistakes);
        Debug.Log("Mistake made! Total: " + mistakes);

        int damage = mistakeDamage;
        if (isSpecialDay) damage *= 2;

        health = Mathf.Max(0, health - damage);
        UIManager.Instance.UpdateScore(health);

        if (health <= 0)
        {
            Debug.Log("Конец игры! Организм погиб.");
            isGameOver = true;
            
            // НЕ сохраняем игру при 0 HP - это создает софтлок
            Debug.Log("Игра завершена, сохранение не выполняется");
            
            // Переход в главное меню через 3 секунды
            StartCoroutine(DelayedReturnToMainMenu());
        }
    }

    public void StartDay(int dayNumber)
    {
        currentDay = dayNumber;
        isSpecialDay = false;
        specialDayRuleText = "";

        timeRemaining = timeLimit;

        microbesRemaining = microbesPerCounterDay;
        microbesProcessed = 0;
        isDayOver = false;

        if (IsSpecialDayNeedingConfirmation(dayNumber))
        {
            // Только помечаем, что день особый, но не активируем правила до подтверждения
            isSpecialDay = false;
            specialDayRuleText = "ВНИМАНИЕ: Сегодня всем микробам требуется ОСОБЫЙ ПРОПУСК";
            UIManager.Instance.ShowSpecialDayWarning(specialDayRuleText);
            return; // Не начинаем день, пока игрок не подтвердит
        }

        // Обновляем день в UI для обычных дней
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateDay(currentDay);
        }

        if (IsTimerDay(currentDay))
        {
            UIManager.Instance.UpdateTime(timeRemaining);
            UIManager.Instance.UpdateMicrobeCounter(microbesProcessed);
            Debug.Log($"GameManager: День {currentDay} - временной режим, лимит {timeLimit}с");
        }
        else
        {
            UIManager.Instance.UpdateMicrobeCounter(microbesRemaining);
            Debug.Log($"GameManager: День {currentDay} - счетчиковый режим, лимит {microbesRemaining} микробов");
        }
    }

    public void ConfirmSpecialDay()
    {
        isSpecialDay = true;
        UIManager.Instance.UpdateDay(currentDay);

        if (IsTimerDay(currentDay))
        {
            UIManager.Instance.UpdateTime(timeRemaining);
            UIManager.Instance.UpdateMicrobeCounter(microbesProcessed);
        }
        else
        {
            UIManager.Instance.UpdateMicrobeCounter(microbesRemaining);
        }

        // Запускаем спавн первого микроба после подтверждения специального дня
        if (DocumentManager.Instance != null && DocumentManager.Instance.CurrentMicrobe == null)
        {
            // Ищем MicrobeSpawner и просим его заспавнить микроба
            var spawner = FindFirstObjectByType<MicrobeSpawner>();
            if (spawner != null)
            {
                spawner.SpawnRandomMicrobe();
            }
        }
    }

    public void OnMicrobeProcessed()
    {
        if (UIManager.Instance == null)
        {
            Debug.LogWarning("GameManager: UIManager.Instance не найден!");
            return;
        }

        if (isGameOver || isDayOver)
        {
            Debug.Log("GameManager: Микроб обработан, но игра окончена или день завершен");
            return;
        }

        if (IsTimerDay(currentDay))
        {
            microbesProcessed = Mathf.Max(0, microbesProcessed + 1);
            UIManager.Instance.UpdateMicrobeCounter(microbesProcessed);
            Debug.Log($"GameManager: Микроб обработан (временной режим) - обработано: {microbesProcessed}");
            
            // Проверяем, не закончилось ли время и нет ли активных микробов
            if (timeRemaining <= 0f && !HasActiveMicrobe())
            {
                Debug.Log("GameManager: Время вышло и микробов не осталось - завершаем день");
                isDayOver = true;
                OnDayEnded();
            }
            return;
        }

        microbesRemaining = Mathf.Max(0, microbesRemaining - 1);
        UIManager.Instance.UpdateMicrobeCounter(microbesRemaining);
        Debug.Log($"GameManager: Микроб обработан (счетчиковый режим) - осталось: {microbesRemaining}");

        if (microbesRemaining <= 0)
        {
            Debug.Log("GameManager: Лимит бактерий на день достигнут!");
            isDayOver = true;
            OnDayEnded();
            return;
        }
    }
    
    // Методы для быстрого сохранения/загрузки
    public void QuickSave()
    {
        if (SaveManager.Instance != null)
        {
            // Проверяем здоровье - не сохраняем игру с 0 HP
            if (health <= 0)
            {
                Debug.LogWarning("GameManager: Быстрое сохранение отменено - здоровье равно 0");
                return;
            }
            
            SaveManager.Instance.SaveGame(SaveManager.AUTO_SAVE_SLOT, $"Быстрое сохранение - День {currentDay}");
        }
    }
    
    public void QuickLoad()
    {
        if (SaveManager.Instance != null)
        {
            SaveData saveData = SaveManager.Instance.LoadGame(SaveManager.AUTO_SAVE_SLOT);
            if (saveData != null && !saveData.saveName.Contains("Пустой слот"))
            {
                SaveManager.Instance.ApplySaveData(saveData);
            }
        }
    }
    
    public void SaveToSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame(slotNumber);
        }
    }
    
    public void LoadFromSlot(int slotNumber)
    {
        if (SaveManager.Instance != null)
        {
            SaveData saveData = SaveManager.Instance.LoadGame(slotNumber);
            if (saveData != null)
            {
                SaveManager.Instance.ApplySaveData(saveData);
            }
        }
    }

}