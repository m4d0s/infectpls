using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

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

    private bool IsTimerDay(int dayNumber)
    {
        return dayNumber % 2 == 0;
    }
    
    // Публичный метод для доступа из других классов
    public bool IsTimerDayPublic(int dayNumber)
    {
        return IsTimerDay(dayNumber);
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
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        if (forceBugtestValues)
        {
            microbesPerCounterDay = 3;
            timeLimit = 15f;
        }

        timeRemaining = timeLimit;
        microbesRemaining = microbesPerCounterDay;
        microbesProcessed = 0;
        isDayOver = false;
        isGameOver = false;
    }

    private void Update()
    {
        if (UIManager.Instance == null)
            return;

        if (isGameOver || isDayOver)
        {
            HandleDebugKeys();
            return;
        }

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
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        #endif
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
            
            // Автосохранение при завершении игры
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.AutoSave();
                Debug.Log("Автосохранение выполнено при завершении игры");
            }
            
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

        if (dayNumber == 3 || dayNumber == 6)
        {
            // Только помечаем, что день особый, но не активируем правила до подтверждения
            isSpecialDay = false;
            specialDayRuleText = "ВНИМАНИЕ: Сегодня всем микробам требуется ОСОБЫЙ ПРОПУСК";
            UIManager.Instance.ShowSpecialDayWarning(specialDayRuleText);
            return; // Не начинаем день, пока игрок не подтвердит
        }

        UIManager.Instance.UpdateDay(dayNumber);

        if (IsTimerDay(dayNumber))
        {
            UIManager.Instance.UpdateTime(timeRemaining);
            UIManager.Instance.UpdateMicrobeCounter(microbesProcessed);
        }
        else
        {
            UIManager.Instance.UpdateMicrobeCounter(microbesRemaining);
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
    }

    public void OnMicrobeProcessed()
    {
        if (UIManager.Instance == null)
            return;

        if (isGameOver || isDayOver)
            return;

        if (IsTimerDay(currentDay))
        {
            microbesProcessed = Mathf.Max(0, microbesProcessed + 1);
            UIManager.Instance.UpdateMicrobeCounter(microbesProcessed);
        }
        else
        {
            microbesRemaining = Mathf.Max(0, microbesRemaining - 1);
            UIManager.Instance.UpdateMicrobeCounter(microbesRemaining);

            if (microbesRemaining <= 0)
            {
                Debug.Log("Лимит бактерий на день достигнут!");
                isDayOver = true;
                OnDayEnded();
                return;
            }
        }

        // Проверяем, не закончилось ли время и нет ли активных микробов
        if (IsTimerDay(currentDay) && timeRemaining <= 0f && !HasActiveMicrobe())
        {
            Debug.Log("Время вышло и микробов не осталось - завершаем день");
            isDayOver = true;
            OnDayEnded();
        }
    }
    
    // Методы для быстрого сохранения/загрузки
    public void QuickSave()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame(1, $"QuickSave_{System.DateTime.Now:HH-mm-ss}");
        }
    }
    
    public void QuickLoad()
    {
        if (SaveManager.Instance != null)
        {
            SaveData saveData = SaveManager.Instance.LoadGame(1);
            if (saveData != null)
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