using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MicrobeGenerator : MonoBehaviour
{
    [Header("Generation Templates")]
    public List<GenerativeMicrobeData> generationTemplates;
    
    [Header("Default Settings")]
    public GenerativeMicrobeData defaultTemplate;
    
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
                template = generationTemplates[Random.Range(0, generationTemplates.Count)];
            }
            if (template == null)
            {
                Debug.LogError("MicrobeGenerator: No template available for generation");
                return null;
            }
        }
        
        // Используем встроенный метод генерации
        return template.GenerateMicrobeData();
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
