using UnityEngine;
using System.Collections;

public class MicrobeSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject microbePrefab;
    public MicrobeData[] possibleMicrobes;
    public float spawnInterval = 5f;
    public Transform microbeSpawnPoint;
    public Vector3 fallbackSpawnPosition = new Vector3(-8f, 0f, 0f);

    private bool hasLoggedMissingDocumentManager;
    
    private void Start()
    {
        StartCoroutine(SpawnMicrobes());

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

    
    private void SpawnRandomMicrobe()
    {
        if (microbePrefab == null) return;
        if (possibleMicrobes == null || possibleMicrobes.Length == 0) return;

        if (microbePrefab.scene.IsValid())
        {
            Debug.LogError("MicrobeSpawner: microbePrefab указывает на объект СЦЕНЫ, а не на prefab asset. Создай prefab в Project и назначь его в поле microbePrefab.");
        }
        
        int randomIndex = Random.Range(0, possibleMicrobes.Length);
        MicrobeData randomData = possibleMicrobes[randomIndex];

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

        controller.Initialize(randomData);

        if (DocumentManager.Instance != null)
        {
            DocumentManager.Instance.SetCurrentMicrobe(controller);
        }
    }
}