using UnityEngine;
using System;
using System.Collections.Generic;

// Глобальные классы для доступа из всех скриптов
#region Global Classes
#endregion

#region Save Data
/// <summary>
/// Данные сохранения игры
/// </summary>
[Serializable]
public class SaveData
{
    [Header("Basic Info")]
    public string saveName = "Новое сохранение";
    public System.DateTime saveTime = System.DateTime.Now;
    
    [Header("Game State")]
    public int currentDay = 1;
    public System.DateTime currentGameDate = new System.DateTime(2024, 1, 1);
    public int health = 100;
    public int mistakes = 0;
    public float timeRemaining = 120f;
    public bool isGameOver = false;
    public bool isDayOver = false;
    public int microbesRemaining = 10;
    public int microbesProcessed = 0;
    public bool isSpecialDay = false;
    public string specialDayRuleText = "";
    
    [Header("Settings")]
    public float masterVolume = 1.0f;
    public float musicVolume = 0.8f;
    public float sfxVolume = 0.9f;
    public int graphicsQuality = 2;
    public bool fullscreen = true;
    public int resolutionIndex = 0;

    [Header("Encyclopedia Data")]
    public EncyclopediaSaveData encyclopediaData;

    /// <summary>
    /// Конструктор для пустого слота
    /// </summary>
    public SaveData(string slotName)
    {
        saveName = slotName;
        saveTime = System.DateTime.MinValue;
    }

    /// <summary>
    /// Получение форматированного времени сохранения
    /// </summary>
    public string GetFormattedSaveTime()
    {
        if (saveTime == System.DateTime.MinValue)
            return "Нет данных";
            
        return saveTime.ToString("yyyy-MM-dd HH:mm");
    }

    /// <summary>
    /// Проверка является ли слот пустым
    /// </summary>
    public bool IsEmpty()
    {
        return saveName.Contains("Пустой слот") || saveTime == System.DateTime.MinValue;
    }

    /// <summary>
    /// Получение краткой информации о сохранении
    /// </summary>
    public string GetShortInfo()
    {
        if (IsEmpty())
            return saveName;
            
        return $"День {currentDay} - {GetFormattedSaveTime()}";
    }
}
#endregion

#region Encyclopedia Data
/// <summary>
/// Запись энциклопедии микробов
/// </summary>
[CreateAssetMenu(fileName = "New Encyclopedia Entry", menuName = "Microbe Game/Encyclopedia Entry")]
public class MicrobeEncyclopediaEntry : ScriptableObject
{
    [Header("Basic Information")]
    public string microbeName;
    public MicrobeType type;
    public string scientificName;
    [TextArea(3, 5)]
    public string description;
    public string dangerLevel = "Низкий";

    [Header("Visual")]
    public Sprite encyclopediaSprite;
    public Color entryColor = Color.white;

    [Header("Discovery")]
    public bool isDiscovered = false;
    public int discoveryDay = -1;
    public int timesEncountered = 0;
    public int timesApproved = 0;
    public int timesRejected = 0;
    public int mistakesMade = 0;

    [Header("Detailed Information")]
    [TextArea(3, 5)]
    public string identificationTips;
    [TextArea(3, 5)]
    public string documentRequirements;
    [TextArea(3, 5)]
    public string characteristics;
    [TextArea(3, 5)]
    public string behavior;
    [TextArea(3, 5)]
    public string habitat;

    [Header("Facts System")]
    public string[] auxiliaryFacts = new string[3];
    public bool[] factsUnlocked = new bool[3];

    [Header("Audio")]
    public AudioClip dialogueBeepSound;
    [Range(0.1f, 3f)]
    public float dialogueBeepPitch = 1f;
    [Range(0.1f, 1f)]
    public float dialogueBeepVolume = 0.5f;

    /// <summary>
    /// Открытие микроба
    /// </summary>
    public void Discover(int day)
    {
        if (!isDiscovered)
        {
            isDiscovered = true;
            discoveryDay = day;
            timesEncountered = 1;
            UnlockFacts();
            Logger.LogEncyclopediaEvent("Открыт новый микроб", microbeName);
        }
        else
        {
            timesEncountered++;
        }
    }

    /// <summary>
    /// Запись решения
    /// </summary>
    public void RecordDecision(bool approved, bool wasMistake)
    {
        if (approved) timesApproved++;
        else timesRejected++;
        
        if (wasMistake) mistakesMade++;
        
        // Разблокировка фактов при встречах
        UnlockFacts();
    }

    /// <summary>
    /// Разблокировка фактов
    /// </summary>
    public void UnlockFacts()
    {
        int factsToUnlock = Mathf.Min(timesEncountered / 2, 3);
        for (int i = 0; i < factsToUnlock; i++)
        {
            factsUnlocked[i] = true;
        }
    }

    /// <summary>
    /// Получение прогресса открытия
    /// </summary>
    public float GetDiscoveryProgress()
    {
        int unlockedFacts = 0;
        foreach (bool unlocked in factsUnlocked)
        {
            if (unlocked) unlockedFacts++;
        }
        
        return (float)unlockedFacts / factsUnlocked.Length;
    }

    /// <summary>
    /// Сброс прогресса
    /// </summary>
    public void ResetProgress()
    {
        isDiscovered = false;
        discoveryDay = -1;
        timesEncountered = 0;
        timesApproved = 0;
        timesRejected = 0;
        mistakesMade = 0;
        factsUnlocked = new bool[3];
    }

    /// <summary>
    /// Получение статистики
    /// </summary>
    public string GetStatistics()
    {
        return $"Встреч: {timesEncountered} | Одобрено: {timesApproved} | Отклонено: {timesRejected} | Ошибок: {mistakesMade}";
    }
}

/// <summary>
/// Данные для генерации микробов
/// </summary>
[CreateAssetMenu(fileName = "New Generative Template", menuName = "Microbe Game/Generative Template")]
public class GenerativeMicrobeData : ScriptableObject
{
    [Header("Base Properties")]
    public MicrobeType type;
    [TextArea(2, 3)]
    public string description;
    public Color color = Color.white;
    public int limbCount = 4;
    public bool hasMembrane = true;
    public float size = 1.0f;

    [Header("Document Requirements")]
    [Tooltip("Шанс, что микробу НЕ НУЖЕН данный документ (0 = всегда нужен, 1 = никогда не нужен)")]
    [Range(0f, 1f)]
    public float passportNotNeededChance = 0.05f;
    
    [Tooltip("Шанс, что микробу НЕ НУЖЕН данный документ (0 = всегда нужен, 1 = никогда не нужен)")]
    [Range(0f, 1f)]
    public float certificateNotNeededChance = 0.1f;
    
    [Tooltip("Шанс, что микробу НЕ НУЖЕН данный документ (0 = всегда нужен, 1 = никогда не нужен)")]
    [Range(0f, 1f)]
    public float passNotNeededChance = 0.08f;

    [Header("Document Generation Chances")]
    [Tooltip("Шанс, что документ будет поддельным (0 = никогда, 1 = всегда)")]
    [Range(0f, 1f)]
    public float forgedDocumentsChance = 0.2f;
    
    [Tooltip("Шанс, что требуемый документ будет отсутствовать (0 = никогда, 1 = всегда)")]
    [Range(0f, 1f)]
    public float missingDocumentChance = 0.15f;
    
    [Tooltip("Шанс, что ДНК в паспорте будет неверной (0 = никогда, 1 = всегда)")]
    [Range(0f, 1f)]
    public float fakeDNAChance = 0.3f;

    [Header("Photo Generation")]
    [Tooltip("Правильная фотография микроба")]
    public Sprite correctPhoto;
    
    [Tooltip("Фальшивые фотографии для паспорта")]
    public Sprite[] fakePhotos;
    
    [Header("Name Generation")]
    [Tooltip("Префиксы для имен микробов")]
    public string[] namePrefixes = { "Micro", "Nano", "Mega", "Ultra", "Proto", "Bio", "Cyber" };
    
    [Tooltip("Суффиксы для имен микробов")]
    public string[] nameSuffixes = { "bacter", "virus", "fungus", "parasite", "cell", "organism" };

    [Header("Behavior")]
    public bool isDangerous = false;
    public bool isAggressive = false;
    public float movementSpeed = 1.0f;

    [Header("Dialogue Templates")]
    public List<DialogueLine> greetingDialogues;
    public List<DialogueLine> whenAskedForDocuments;
    public List<DialogueLine> whenQuestioned;

    /// <summary>
    /// Генерация микроба на основе шаблона
    /// </summary>
    public MicrobeData GenerateMicrobeData()
    {
        MicrobeData newMicrobe = ScriptableObject.CreateInstance<MicrobeData>();
        
        // Копирование базовых свойств
        newMicrobe.type = type;
        newMicrobe.color = color;
        newMicrobe.minLimbCount = limbCount;
        newMicrobe.maxLimbCount = limbCount;
        newMicrobe.hasMembrane = hasMembrane;
        newMicrobe.scale = size;
        newMicrobe.isDangerous = isDangerous;
        newMicrobe.minMovementSpeed = movementSpeed;
        newMicrobe.maxMovementSpeed = movementSpeed;
        
        // Генерация имени
        newMicrobe.realName = GenerateName();
        
        // Генерация DNA
        newMicrobe.passportDNA = GenerateDNA();
        newMicrobe.realDNA = UnityEngine.Random.value < fakeDNAChance ? GenerateDNA() : newMicrobe.passportDNA;
        
        // Получение множителя для спецдокументов
        float specialDocMultiplier = 1f;
        if (CoreManager.Instance != null && CoreManager.Instance.isSpecialDay)
        {
            specialDocMultiplier = CoreManager.Instance.GetSpecialDocumentChanceMultiplier();
        }
        
        // Генерация требований к документам
        newMicrobe.needsPassport = UnityEngine.Random.value > passportNotNeededChance;
        newMicrobe.needsVaccineCertificate = UnityEngine.Random.value > certificateNotNeededChance;
        newMicrobe.needsSpecialPass = UnityEngine.Random.value > passNotNeededChance;
        
        // Генерация статуса документов с учетом множителя
        newMicrobe.hasVaccineCertificate = newMicrobe.needsVaccineCertificate ? UnityEngine.Random.value > (missingDocumentChance * specialDocMultiplier) : false;
        newMicrobe.hasSpecialPass = newMicrobe.needsSpecialPass ? UnityEngine.Random.value > (missingDocumentChance * specialDocMultiplier) : false;
        
        // Генерация паспортных данных
        if (newMicrobe.needsPassport)
        {
            newMicrobe.passportName = GeneratePassportName();
            newMicrobe.passportID = GeneratePassportID();
        }
        
        // Генерация фотографии
        GeneratePhoto(newMicrobe);
        
        // Копирование диалогов
        newMicrobe.passportDialogues = new List<DialogueLine>(greetingDialogues);
        newMicrobe.vaccineDialogues = new List<DialogueLine>(whenAskedForDocuments);
        newMicrobe.specialPassDialogues = new List<DialogueLine>(whenQuestioned);
        
        return newMicrobe;
    }
    
    /// <summary>
    /// Генерация имени микроба
    /// </summary>
    private string GenerateName()
    {
        string prefix = namePrefixes[UnityEngine.Random.Range(0, namePrefixes.Length)];
        string suffix = nameSuffixes[(int)type];
        return $"{prefix}{suffix}us {UnityEngine.Random.Range(100, 999)}";
    }
    
    /// <summary>
    /// Генерация паспортного имени
    /// </summary>
    private string GeneratePassportName()
    {
        string[] firstNames = { "Alex", "John", "Maria", "Sarah", "Mike", "Lisa", "David", "Emma" };
        string[] lastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis" };
        
        return $"{firstNames[UnityEngine.Random.Range(0, firstNames.Length)]} {lastNames[UnityEngine.Random.Range(0, lastNames.Length)]}";
    }
    
    /// <summary>
    /// Генерация паспортного ID
    /// </summary>
    private string GeneratePassportID()
    {
        return $"ID-{UnityEngine.Random.Range(100000, 999999)}";
    }
    
    /// <summary>
    /// Генерация DNA
    /// </summary>
    private string GenerateDNA()
    {
        string[] bases = { "A", "T", "G", "C" };
        string dna = "";
        
        for (int i = 0; i < 8; i++)
        {
            dna += bases[UnityEngine.Random.Range(0, bases.Length)];
        }
        
        return dna;
    }
    
    /// <summary>
    /// Генерация фотографии микроба
    /// </summary>
    private void GeneratePhoto(MicrobeData microbe)
    {
        if (correctPhoto != null && fakePhotos != null && fakePhotos.Length > 0)
        {
            // Вероятность, что фото будет фальшивым
            bool useFakePhoto = UnityEngine.Random.value < forgedDocumentsChance;
            
            if (useFakePhoto)
            {
                microbe.normalPhoto = fakePhotos[UnityEngine.Random.Range(0, fakePhotos.Length)];
            }
            else
            {
                microbe.normalPhoto = correctPhoto;
            }
        }
    }
}
#endregion

#region Configuration Data
/// <summary>
/// Конфигурация игры
/// </summary>
[CreateAssetMenu(fileName = "Game Configuration", menuName = "Microbe Game/Game Configuration")]
public class GameConfiguration : ScriptableObject
{
    [Header("Game Balance")]
    public int startingHealth = 100;
    public int mistakeDamage = 25;
    public float defaultTimeLimit = 120f;
    public int microbesPerDay = 10;
    public int specialDayInterval = 3;

    [Header("Difficulty Scaling")]
    public bool enableDifficultyScaling = true;
    public float healthBonusPerCorrectDecision = 10f;
    public float healthBonusPerWrongDecision = 5f;
    public float specialDayMultiplier = 2f;

    [Header("Audio Settings")]
    public float masterVolumeDefault = 1.0f;
    public float musicVolumeDefault = 0.8f;
    public float sfxVolumeDefault = 0.9f;

    [Header("UI Settings")]
    public float dialogueTypingSpeed = 0.05f;
    public float dialoguePunctuationDelay = 0.15f;
    public bool enableDialogueSounds = true;

    [Header("Save System")]
    public int maxSaveSlots = 8;
    public bool enableAutoSave = true;
    public bool enableQuickSave = true;

    /// <summary>
    /// Применение конфигурации к игре
    /// </summary>
    public void ApplyConfiguration()
    {
        if (CoreManager.Instance != null)
        {
            CoreManager.Instance.health = startingHealth;
            CoreManager.Instance.mistakeDamage = mistakeDamage;
            CoreManager.Instance.timeLimit = defaultTimeLimit;
            CoreManager.Instance.microbesPerCounterDay = microbesPerDay;
        }

        Logger.Log($"Конфигурация игры применена: {name}", "Configuration");
    }
}
#endregion

#region Generative Microbe Presets
/// <summary>
/// Базовый пресет для генеративных микробов
/// </summary>
public abstract class GenerativeMicrobePreset : ScriptableObject
{
    [Header("Base Properties")]
    public MicrobeType type;
    public string description;
    public Color color = Color.white;
    public int limbCount = 4;
    public bool hasMembrane = true;
    public float size = 1.0f;
    public bool isDangerous = false;
    public bool isAggressive = false;
    public float movementSpeed = 1.0f;
}

/// <summary>
/// Пресет обычных микробов
/// </summary>
[CreateAssetMenu(fileName = "Normal Microbe Preset", menuName = "Microbe Game/Normal Preset")]
public class NormalMicrobePreset : GenerativeMicrobePreset
{
    [Header("Document Requirements")]
    [Range(0f, 1f)]
    public float passportNotNeededChance = 0.02f;
    
    [Range(0f, 1f)]
    public float certificateNotNeededChance = 0.05f;
    
    [Range(0f, 1f)]
    public float passNotNeededChance = 0.03f;

    [Header("Document Generation Chances")]
    [Range(0f, 1f)]
    public float forgedDocumentsChance = 0.1f;
    
    [Range(0f, 1f)]
    public float missingDocumentChance = 0.08f;
    
    [Range(0f, 1f)]
    public float fakeDNAChance = 0.15f;
}

/// <summary>
/// Пресет опасных микробов
/// </summary>
[CreateAssetMenu(fileName = "Dangerous Microbe Preset", menuName = "Microbe Game/Dangerous Preset")]
public class DangerousMicrobePreset : GenerativeMicrobePreset
{
    [Header("Base Properties")]
    public new bool isDangerous = true;
    
    [Header("Document Requirements")]
    [Range(0f, 1f)]
    public float passportNotNeededChance = 0.01f;
    
    [Range(0f, 1f)]
    public float certificateNotNeededChance = 0.02f;
    
    [Range(0f, 1f)]
    public float passNotNeededChance = 0.015f;

    [Header("Document Generation Chances")]
    [Range(0f, 1f)]
    public float forgedDocumentsChance = 0.3f;
    
    [Range(0f, 1f)]
    public float missingDocumentChance = 0.2f;
    
    [Range(0f, 1f)]
    public float fakeDNAChance = 0.4f;
}

/// <summary>
/// Пресет микробов с поддельными документами
/// </summary>
[CreateAssetMenu(fileName = "Forged Documents Microbe Preset", menuName = "Microbe Game/Forged Documents Preset")]
public class ForgedDocumentsMicrobePreset : GenerativeMicrobePreset
{
    [Header("Document Generation Chances")]
    [Range(0f, 1f)]
    public float forgedDocumentsChance = 0.6f;
    
    [Range(0f, 1f)]
    public float missingDocumentChance = 0.3f;
    
    [Range(0f, 1f)]
    public float fakeDNAChance = 0.5f;
}

/// <summary>
/// Пресет микробов без документов
/// </summary>
[CreateAssetMenu(fileName = "No Documents Microbe Preset", menuName = "Microbe Game/No Documents Preset")]
public class NoDocumentsMicrobePreset : GenerativeMicrobePreset
{
    [Header("Document Requirements")]
    [Range(0f, 1f)]
    public float passportNotNeededChance = 0.8f;
    
    [Range(0f, 1f)]
    public float certificateNotNeededChance = 0.9f;
    
    [Range(0f, 1f)]
    public float passNotNeededChance = 0.85f;
}
#endregion

#region Validation Utilities
/// <summary>
/// Утилиты для валидации игровых данных
/// </summary>
public static class GameDataValidator
{
    /// <summary>
    /// Валидация всех данных микробов
    /// </summary>
    public static bool ValidateAllMicrobeData(MicrobeData[] microbes)
    {
        bool allValid = true;
        int validCount = 0;
        int totalCount = microbes?.Length ?? 0;

        if (microbes != null)
        {
            foreach (var microbe in microbes)
            {
                if (microbe != null && microbe.ValidateData())
                {
                    validCount++;
                }
                else
                {
                    allValid = false;
                }
            }
        }

        Logger.Log($"Валидация микробов: {validCount}/{totalCount} корректны", "Validator");
        return allValid;
    }

    /// <summary>
    /// Валидация данных сохранения
    /// </summary>
    public static bool ValidateSaveData(SaveData saveData)
    {
        if (saveData == null) return false;

        bool isValid = true;

        if (saveData.currentDay < 1)
        {
            Logger.LogWarning("Некорректный день в сохранении", "Validator");
            isValid = false;
        }

        if (saveData.health < 0 || saveData.health > 200)
        {
            Logger.LogWarning("Некорректное здоровье в сохранении", "Validator");
            isValid = false;
        }

        if (saveData.mistakes < 0)
        {
            Logger.LogWarning("Некорректное количество ошибок в сохранении", "Validator");
            isValid = false;
        }

        return isValid;
    }

    /// <summary>
    /// Проверка целостности данных
    /// </summary>
    public static bool CheckDataIntegrity()
    {
        bool integrity = true;

        // Проверка основных менеджеров
        if (CoreManager.Instance == null)
        {
            Logger.LogError("CoreManager отсутствует", "Validator");
            integrity = false;
        }

        if (GameUI.Instance == null)
        {
            Logger.LogError("GameUI отсутствует", "Validator");
            integrity = false;
        }

        if (GameLogic.Instance == null)
        {
            Logger.LogError("GameLogic отсутствует", "Validator");
            integrity = false;
        }

        if (SaveManager.Instance == null)
        {
            Logger.LogError("SaveManager отсутствует", "Validator");
            integrity = false;
        }

        if (SettingsManager.Instance == null)
        {
            Logger.LogError("SettingsManager отсутствует", "Validator");
            integrity = false;
        }

        Logger.Log($"Проверка целостности данных: {(integrity ? "Пройдена" : "Не пройдена")}", "Validator");
        return integrity;
    }
}
#endregion
