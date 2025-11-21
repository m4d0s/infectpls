using UnityEngine;

public class TestManager : MonoBehaviour
{
    [Header("Test Microbes")]
    public MicrobeData[] testMicrobes;
    public MicrobeController testMicrobePrefab;
    public MicrobeSpawner spawner;
    private int currentTestIndex = 0;
    
    private void Update()
    {
        // Тестовые клавиши
        if (Input.GetKeyDown(KeyCode.T))
        {
            SpawnNextTestMicrobe();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            currentTestIndex = 0;
            Debug.Log("Тест сброшен");
        }
        
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (DocumentManager.Instance != null)
                DocumentManager.Instance.DebugCurrentMicrobeInfo();
        }
    }
    
    public void SpawnNextTestMicrobe()
    {
        if (testMicrobes.Length == 0)
        {
            Debug.LogError("Нет тестовых микробов в массиве!");
            return;
        }
        
        if (currentTestIndex >= testMicrobes.Length)
        {
            Debug.Log("Все тесты завершены! Нажми R для сброса.");
            return;
        }
        
        MicrobeData testData = testMicrobes[currentTestIndex];
        Debug.Log($"\n=== ТЕСТ {currentTestIndex + 1}: {testData.microbeName} ===");
        Debug.Log($"Ожидание: {testData.testDescription}");
        
        // Спавним микроба
        MicrobeSpawner spawner = FindFirstObjectByType<MicrobeSpawner>();
        if (spawner != null && spawner.microbePrefab != null)
        {
            GameObject microbe = Instantiate(spawner.microbePrefab, 
                                            new Vector3(-8, 0, 0), Quaternion.identity);
            microbe.GetComponent<MicrobeController>().Initialize(testData);
        }
        else
        {
            Debug.LogError("MicrobeSpawner или microbePrefab не найден!");
        }
        
        currentTestIndex++;
    }
    
    // Кнопка для UI
    public void OnTestButtonClicked()
    {
        SpawnNextTestMicrobe();
    }
}