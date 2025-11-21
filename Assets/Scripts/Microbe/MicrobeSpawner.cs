using UnityEngine;
using System.Collections;

public class MicrobeSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject microbePrefab;
    public MicrobeData[] possibleMicrobes;
    public float spawnInterval = 5f;
    
    private void Start()
    {
        StartCoroutine(SpawnMicrobes());
    }
    
    private IEnumerator SpawnMicrobes()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            if (DocumentManager.Instance != null) // Проверяем что предыдущий микроб обработан
            {
                SpawnRandomMicrobe();
            }
        }
    }
    
    private void SpawnRandomMicrobe()
    {
        if (possibleMicrobes.Length == 0) return;
        
        int randomIndex = Random.Range(0, possibleMicrobes.Length);
        MicrobeData randomData = possibleMicrobes[randomIndex];
        
        GameObject newMicrobe = Instantiate(microbePrefab, new Vector3(-8, 0, 0), Quaternion.identity);
        MicrobeController controller = newMicrobe.GetComponent<MicrobeController>();
        controller.Initialize(randomData);
    }
}