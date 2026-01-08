using UnityEngine;
using System.Collections;

public class MicrobeSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject microbePrefab;
    public MicrobeData[] possibleMicrobes;
    public float spawnInterval = 2f;
    public Transform microbeSpawnPoint;
    public Vector3 fallbackSpawnPosition = new Vector3(-8f, 0f, 0f);
    
    [Header("Generation Settings")]
    public bool useGenerationSystem = false;
    public GenerativeMicrobeData generationTemplate;
    public bool preferGeneratedMicrobes = true;
    public float generatedMicrobeProbability = 0.7f;

    private bool hasLoggedMissingDocumentManager;
    
    private void Start()
    {
        StartCoroutine(SpawnMicrobes());

        if (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isDayOver))
            return;

        // Проверяем, не ждем ли мы подтверждения специального дня
        if (GameManager.Instance != null && GameManager.Instance.IsSpecialDayNeedingConfirmationPublic(GameManager.Instance.currentDay) && !GameManager.Instance.isSpecialDay)
        {
            // Специальный день, ждем подтверждения
            return;
        }

        if (DocumentManager.Instance != null && DocumentManager.Instance.CurrentMicrobe == null)
        {
            SpawnRandomMicrobe();
        }
    }
    
    private IEnumerator SpawnMicrobes()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isDayOver))
                continue;

            // Проверяем, не ждем ли мы подтверждения специального дня
            if (GameManager.Instance != null && GameManager.Instance.IsSpecialDayNeedingConfirmationPublic(GameManager.Instance.currentDay) && !GameManager.Instance.isSpecialDay)
            {
                // Специальный день, ждем подтверждения
                continue;
            }

            if (DocumentManager.Instance == null)
            {
                if (!hasLoggedMissingDocumentManager)
                {
                    hasLoggedMissingDocumentManager = true;
                    Debug.LogError("MicrobeSpawner: DocumentManager.Instance == null. Добавь объект с DocumentManager в сцену.");
                }
                continue;
            }

            if (DocumentManager.Instance.CurrentMicrobe == null)
            {
                SpawnRandomMicrobe();
            }
        }
    }

    
    public void SpawnRandomMicrobe()
    {
        if (microbePrefab == null) return;

        Vector3 spawnPosition = microbeSpawnPoint != null ? microbeSpawnPoint.position : fallbackSpawnPosition;
        spawnPosition.z = 0f;
        GameObject newMicrobe = Instantiate(microbePrefab, spawnPosition, Quaternion.identity);
        MicrobeController controller = newMicrobe.GetComponent<MicrobeController>();
        if (controller == null)
        {
            Destroy(newMicrobe);
            return;
        }

        if (!controller.enabled)
        {
            controller.enabled = true;
        }

        if (newMicrobe.GetComponent<SpriteRenderer>() == null)
        {
            Debug.LogError("MicrobeSpawner: у микроба нет SpriteRenderer. Добавь SpriteRenderer на prefab микроба, иначе Initialize упадёт/микроб не будет виден.");
        }

        MicrobeData microbeData = GetMicrobeData();
        if (microbeData == null)
        {
            Destroy(newMicrobe);
            return;
        }

        controller.Initialize(microbeData);

        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.SetCurrentMicrobe(controller);
        }
    }
    
    private MicrobeData GetMicrobeData()
    {
        // Проверяем генеративных микробов
        if (EncyclopediaManager.Instance != null)
        {
            int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
            MicrobeData generatedMicrobe = EncyclopediaManager.Instance.TryGenerateMicrobe(currentDay);
            
            if (generatedMicrobe != null)
            {
                return generatedMicrobe;
            }
        }
        
        if (useGenerationSystem && MicrobeGenerator.Instance != null)
        {
            bool useGenerated = preferGeneratedMicrobes ? 
                Random.value < generatedMicrobeProbability : 
                Random.value < 0.5f;
                
            if (useGenerated)
            {
                MicrobeData generatedMicrobe = MicrobeGenerator.Instance.GenerateMicrobe(generationTemplate);
                if (generatedMicrobe != null)
                {
                    return generatedMicrobe;
                }
            }
        }
        
        // Fallback to existing system
        if (possibleMicrobes != null && possibleMicrobes.Length > 0)
        {
            int randomIndex = Random.Range(0, possibleMicrobes.Length);
            return possibleMicrobes[randomIndex];
        }
        
        Debug.LogError("MicrobeSpawner: No microbe data available");
        return null;
    }
}