using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game State")]
    public int currentDay = 1;
    public int score = 0;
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
        UIManager.Instance.UpdateMistakes(mistakes);
        Debug.Log("Mistake made! Total: " + mistakes);
    }
}