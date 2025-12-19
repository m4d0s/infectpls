using UnityEngine;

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
        int damage = 10;
        if (isSpecialDay) damage *= 2;
        if (health < 100){
            health = health + damage - health % 100;
        }
        UIManager.Instance.UpdateScore(health);
        Debug.Log("Microbe approved! Score: " + health);
    }
    
    public void RejectMicrobe()
    {
        int damage = 5;
        if (isSpecialDay) damage *= 2;
        if (health < 100){
            health = health + damage - health % 100;
        }
        UIManager.Instance.UpdateScore(health);
        Debug.Log("Microbe rejected! Score: " + health);
    }
    
    public void MakeMistake()
    {
        mistakes++;

        UIManager.Instance.UpdateMistakes(mistakes);
        Debug.Log("Mistake made! Total: " + mistakes);

        if (health <= 0)
        {
            Debug.Log("Конец игры! Организм погиб.");
        }
    }

    public void StartDay(int dayNumber)
    {
        currentDay = dayNumber;
        isSpecialDay = false;
        specialDayRuleText = "";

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