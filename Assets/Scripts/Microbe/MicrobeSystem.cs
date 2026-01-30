using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Объединенная система микробов - объединяет MicrobeSpawner, MicrobeController и MicrobeGenerator
/// Управляет созданием, поведением и spawning микробов
/// </summary>
public class MicrobeSystem : MonoBehaviour
{
    #region Singleton Pattern
    public static MicrobeSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Logger.Log("MicrobeSystem инициализирован", "MicrobeSystem");
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Logger.LogWarning("MicrobeSystem: уничтожен дубликат", "MicrobeSystem");
            Destroy(gameObject);
        }
    }
    #endregion

    #region Spawner Settings
    [Header("Spawn Settings")]
    public GameObject microbePrefab;
    public MicrobeData[] possibleMicrobes;
    public float spawnInterval = 2f;
    
    [Header("Generation Settings")]
    public bool useGenerationSystem = false;
    public GenerativeMicrobeData generationTemplate;
    public bool preferGeneratedMicrobes = false;
    public float generatedMicrobeProbability = 0.0f;

    private bool hasLoggedMissingGameLogic;
    #endregion

    #region Initialization
    private void Start()
    {
        InitializeDisplay();
        StartCoroutine(SpawnMicrobes());
    }

    /// <summary>
    /// Инициализация дисплея
    /// </summary>
    private void InitializeDisplay()
    {
        // Проверяем наличие микробов и префаба
        if (possibleMicrobes == null || possibleMicrobes.Length == 0)
        {
            Logger.LogError("possibleMicrobes не назначены! Добавьте MicrobeData в инспекторе.", "MicrobeSystem");
        }
        
        if (microbePrefab == null)
        {
            Logger.LogWarning("microbePrefab не назначен! Создаем базовый префаб.", "MicrobeSystem");
            CreateDefaultPrefab();
        }
    }

    /// <summary>
    /// Создание стандартного спрайта
    /// </summary>
    private Sprite CreateDefaultSprite()
    {
        // Создаем простую текстуру
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
    }

    /// <summary>
    /// Создание базового префаба микроба
    /// </summary>
    private void CreateDefaultPrefab()
    {
        // Создаем новый GameObject
        GameObject prefab = new GameObject("DefaultMicrobe");
        
        // Добавляем SpriteRenderer
        SpriteRenderer renderer = prefab.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateDefaultSprite();
        renderer.sortingOrder = 1;
        
        // Добавляем MicrobeController
        MicrobeController controller = prefab.AddComponent<MicrobeController>();
        
        // Добавляем Collider для взаимодействия
        BoxCollider2D collider = prefab.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = Vector2.one;
        
        microbePrefab = prefab;
        
        Logger.Log("Создан базовый префаб микроба", "MicrobeSystem");
    }
    #endregion

    #region Spawning System
    /// <summary>
    /// Основной корутин спавнинга микробов
    /// </summary>
    private IEnumerator SpawnMicrobes()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // Проверка на паузу
            if (GameUI.Instance != null && GameUI.Instance.IsPaused)
                continue;

            if (CoreManager.Instance != null && (CoreManager.Instance.isGameOver || CoreManager.Instance.isDayOver))
                continue;

            // Проверка специального дня
            if (CoreManager.Instance != null && CoreManager.IsSpecialDayNeedingConfirmationPublic(CoreManager.Instance.currentDay) && !CoreManager.Instance.isSpecialDay)
            {
                continue;
            }

            if (GameLogic.Instance == null)
            {
                if (!hasLoggedMissingGameLogic)
                {
                    hasLoggedMissingGameLogic = true;
                    Logger.LogError("GameLogic.Instance == null. Добавьте объект с GameLogic в сцену.", "MicrobeSystem");
                }
                continue;
            }

            if (GameLogic.Instance.CurrentMicrobe == null)
            {
                SpawnRandomMicrobe();
            }
        }
    }

    /// <summary>
    /// Спавн случайного микроба
    /// </summary>
    public void SpawnRandomMicrobe()
    {
        StartCoroutine(SpawnMicrobeWithDelay());
    }

    /// <summary>
    /// Спавн микроба с задержкой
    /// </summary>
    private IEnumerator SpawnMicrobeWithDelay()
    {
        yield return new WaitForSeconds(1f);
        
        MicrobeData microbeData = GetMicrobeData();
        if (microbeData == null) yield break;

        // Создаем контроллер микроба
        CreateMicrobeController(microbeData);
    }

    /// <summary>
    /// Создание контроллера микроба
    /// </summary>
    private void CreateMicrobeController(MicrobeData microbeData)
    {
        if (microbePrefab != null)
        {
            GameObject newMicrobe = Instantiate(microbePrefab, Vector3.zero, Quaternion.identity);
            newMicrobe.SetActive(false); // Скрываем объект
            
            MicrobeController controller = newMicrobe.GetComponent<MicrobeController>();
            if (controller != null)
            {
                controller.Initialize(microbeData);
                
                if (GameLogic.Instance != null)
                {
                    GameLogic.Instance.SetCurrentMicrobe(controller);
                }
                
                if (GameUI.Instance != null)
                {
                    GameUI.Instance.SetCurrentMicrobe(controller);
                }
            }
            else
            {
                Destroy(newMicrobe);
                Logger.LogError("Не найден компонент MicrobeController на префабе", "MicrobeSystem");
            }
        }
        else
        {
            Logger.LogError("MicrobeSpawner: microbePrefab не назначен", "MicrobeSystem");
        }
    }

    /// <summary>
    /// Получение данных микроба
    /// </summary>
    private MicrobeData GetMicrobeData()
    {
        if (possibleMicrobes != null && possibleMicrobes.Length > 0)
        {
            int randomIndex = Random.Range(0, possibleMicrobes.Length);
            MicrobeData templateData = possibleMicrobes[randomIndex];
            
            if (templateData != null)
            {
                // Создаем новый микроб на основе шаблона
                MicrobeData newMicrobeData = ScriptableObject.CreateInstance<MicrobeData>();
                
                // Копируем базовые поля
                newMicrobeData.type = templateData.type;
                newMicrobeData.scientificName = templateData.scientificName;
                newMicrobeData.realName = templateData.realName;
                newMicrobeData.isDangerous = templateData.isDangerous;
                
                // Копируем поля фото
                newMicrobeData.normalPhoto = templateData.normalPhoto;
                newMicrobeData.wrongPhotos = new List<Sprite>(templateData.wrongPhotos);
                
                // Копируем диалоги из шаблона
                newMicrobeData.passportDialogues = new List<DialogueLine>(templateData.passportDialogues ?? new List<DialogueLine>());
                newMicrobeData.vaccineDialogues = new List<DialogueLine>(templateData.vaccineDialogues ?? new List<DialogueLine>());
                newMicrobeData.specialPassDialogues = new List<DialogueLine>(templateData.specialPassDialogues ?? new List<DialogueLine>());
                
                // Генерируем уникальные данные
                newMicrobeData.GenerateMicrobe();
                
                Debug.Log($"Создан новый микроб на основе шаблона {templateData.realName}: {newMicrobeData.realName}");
                return newMicrobeData;
            }
        }
        
        Logger.LogError("MicrobeSpawner: нет доступных микробов-шаблонов", "MicrobeSystem");
        return null;
    }
    
    /// <summary>
    /// Обновление списка возможных микробов
    /// </summary>
    public void UpdatePossibleMicrobes(MicrobeData[] newMicrobes)
    {
        possibleMicrobes = newMicrobes;
        Logger.Log($"Обновлен список микробов: {newMicrobes?.Length ?? 0} штук", "MicrobeSystem");
    }
    #endregion
}
