using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MicrobeGenerator : MonoBehaviour
{
    [Header("Generation Templates")]
    public List<GenerativeMicrobeData> generationTemplates;
    
    [Header("Default Settings")]
    public GenerativeMicrobeData defaultTemplate;
    
    [Header("Fallback Generation")]
    public bool enableFallbackGeneration = true;
    public float fallbackGenerationChance = 0.3f;
    
    private static MicrobeGenerator _instance;
    public static MicrobeGenerator Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MicrobeGenerator>();
                if (_instance == null)
                {
                    Debug.LogWarning("MicrobeGenerator instance not found!");
                }
            }
            return _instance;
        }
    }
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    public MicrobeData GenerateMicrobe(GenerativeMicrobeData template = null)
    {
        if (template == null)
        {
            template = defaultTemplate;
            if (template == null && generationTemplates.Count > 0)
            {
                template = generationTemplates[UnityEngine.Random.Range(0, generationTemplates.Count)];
            }
            if (template == null)
            {
                // Используем fallback генерацию если включена
                if (enableFallbackGeneration)
                {
                    return GenerateFallbackMicrobe();
                }
                Debug.LogError("MicrobeGenerator: No template available for generation");
                return null;
            }
        }
        
        // Используем встроенный метод генерации
        return template.GenerateMicrobeData();
    }
    
    private MicrobeData GenerateFallbackMicrobe()
    {
        if (!enableFallbackGeneration) return null;
        
        if (UnityEngine.Random.value > fallbackGenerationChance) return null;
        
        // Используем новые классы микробов
        int classIndex = UnityEngine.Random.Range(0, 5); // 5 классов
        var microbe = MicrobeClasses.RandomClassSelector.CreateMicrobeFromClass(classIndex);
        
        Debug.Log($"Сгенерирован микроб из класса {classIndex}: {microbe.microbeName} ({microbe.type})");
        
        return microbe;
    }
    
    private string GenerateStructuredDNA()
    {
        string prefix = MicrobeNamesAndTraits.DnaPrefixes[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaPrefixes.Count)];
        string midPart = MicrobeNamesAndTraits.DnaMidParts[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaMidParts.Count)];
        string suffix = MicrobeNamesAndTraits.DnaSuffixes[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaSuffixes.Count)];
        
        return prefix + midPart + suffix;
    }
    
    public bool ShouldGenerate(int currentDay)
    {
        // Увеличиваем шанс генерации с каждым днем
        float adjustedChance = fallbackGenerationChance + (currentDay * 0.05f);
        adjustedChance = Mathf.Clamp01(adjustedChance);
        
        return Random.value < adjustedChance;
    }
    
    public float CalculateMicrobeRank(MicrobeData microbe, GenerativeMicrobeData template)
    {
        // Простая система рейтинга на основе опасности и документов
        float rank = 0f;
        
        if (microbe.isDangerous)
            rank += 0.5f;
            
        if (microbe.needsPassport)
            rank += 0.2f;
            
        if (microbe.needsVaccineCertificate)
            rank += 0.2f;
            
        if (microbe.needsSpecialPass)
            rank += 0.1f;
            
        if (microbe.hasForgedDocuments)
            rank += 0.3f;
        
        return Mathf.Clamp01(rank);
    }
}
