using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Special Day")]
    public bool isSpecialDay = false;
    public string specialDayRuleText;

    
    [Header("Game State")]
    public int currentDay = 1;
    public int score = 0;
    public int mistakes = 0;
    public float timeLimit = 120f;

    public int maxMistakes = 3;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void ApproveMicrobe()
    {
        score += 10;
        UIManager.Instance.UpdateScore(score);
        Debug.Log("Microbe approved! Score: " + score);
    }
    
    public void RejectMicrobe()
    {
        score += 5;
        UIManager.Instance.UpdateScore(score);
        Debug.Log("Microbe rejected! Score: " + score);
    }
    
    public void MakeMistake()
    {
        mistakes++;
        if (isSpecialDay) mistakes++;

        UIManager.Instance.UpdateMistakes(mistakes);
        Debug.Log("Mistake made! Total: " + mistakes);

        if (mistakes >= maxMistakes)
        {
            Debug.Log("Конец игры! Организм погиб.");
            // Здесь можно вызвать метод конца дня/игры
        }
    }

    public void StartDay(int dayNumber)
    {
        currentDay = dayNumber;
        isSpecialDay = false;
        specialDayRuleText = "";

        // Пример: каждый 3-й день — спешл
        if (dayNumber == 3 || dayNumber == 6)
        {
            isSpecialDay = true;
            specialDayRuleText = "ВНИМАНИЕ: Сегодня всем микробам требуется ОСОБЫЙ ПРОПУСК";
        }

        UIManager.Instance.UpdateDay(dayNumber);

        if (isSpecialDay)
            UIManager.Instance.ShowSpecialDayWarning(specialDayRuleText);
    }

}