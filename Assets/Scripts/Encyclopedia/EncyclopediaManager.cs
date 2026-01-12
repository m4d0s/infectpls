using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text;

public class EncyclopediaManager : MonoBehaviour
{
    public static EncyclopediaManager Instance;
    
    [Header("Encyclopedia Data")]
    [HideInInspector] public List<MicrobeEncyclopediaEntry> allEntries = new List<MicrobeEncyclopediaEntry>();
    [HideInInspector] public List<MicrobeData> knownMicrobeData = new List<MicrobeData>();
    public List<GenerativeMicrobeData> generativeMicrobeTemplates = new List<GenerativeMicrobeData>();
    
    [Header("Book UI")]
    public GameObject encyclopediaPanel;
    public Button closeButton;
    public Button prevButton;
    public Button nextButton;
    public TextMeshProUGUI pageInfo;
    
    [Header("Left Page - Main Info")]
    public Image microbeImage;
    public TextMeshProUGUI microbeName;
    public TextMeshProUGUI scientificName;
    public TextMeshProUGUI microbeType;
    public TextMeshProUGUI description;
    public TextMeshProUGUI dangerLevel;
    public TextMeshProUGUI discoveryStatus;
    
    [Header("Right Page - Details")]
    public TextMeshProUGUI identificationTips;
    public TextMeshProUGUI documentRequirements;
    public TextMeshProUGUI[] factTexts;
    
    [Header("Statistics")]
    public TextMeshProUGUI statisticsText;
    
    [Header("Main Menu Integration")]
    public GameObject mainMenuPanel;
    
    
    // Состояние
    private Dictionary<string, MicrobeEncyclopediaEntry> entryLookup;
    private bool isInitialized = false;
    private int currentEntryIndex = 0;
    private List<MicrobeEncyclopediaEntry> discoveredEntries;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializeEncyclopedia();
            LogManager.Log("EncyclopediaManager инициализирован", "EncyclopediaManager");
        }
        else
        {
            LogManager.Log("EncyclopediaManager: уничтожен дубликат", "EncyclopediaManager");
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Инициализируем массивы если они не установлены
        if (factTexts == null || factTexts.Length == 0)
        {
            factTexts = new TextMeshProUGUI[3];
        }
        
        SetupUI();
        
        // Гарантированно скрываем энциклопедию при старте
        if (encyclopediaPanel != null)
        {
            encyclopediaPanel.SetActive(false);
            LogManager.Log("Start: энциклопедия скрыта при старте", "EncyclopediaManager");
        }
        else
        {
            LogManager.LogWarning("Start: encyclopediaPanel равен null!", "EncyclopediaManager");
        }
    }
    
    private void SetupUI()
    {
        // Кнопки управления книгой
        if (closeButton != null)
            closeButton.onClick.AddListener(ToggleEncyclopedia);
        
        if (prevButton != null)
            prevButton.onClick.AddListener(ShowPreviousEntry);
        
        if (nextButton != null)
            nextButton.onClick.AddListener(ShowNextEntry);
    }
    
    private void InitializeEncyclopedia()
    {
        entryLookup = new Dictionary<string, MicrobeEncyclopediaEntry>();
        
        // Автоматически находим все MicrobeData в проекте
        LoadAllMicrobeData();
        
        // Инициализируем записи из списка
        foreach (var entry in allEntries)
        {
            if (entry != null && !string.IsNullOrEmpty(entry.microbeName))
            {
                entryLookup[entry.microbeName] = entry;
            }
        }
        
        // Создаем записи для известных микробов, если их нет
        foreach (var microbeData in knownMicrobeData)
        {
            if (microbeData != null && !string.IsNullOrEmpty(microbeData.microbeName))
            {
                if (!entryLookup.ContainsKey(microbeData.microbeName))
                {
                    CreateEntryForMicrobe(microbeData);
                }
            }
        }
        
        // Автоматически открываем первые 2 микроба для тестирования
        AutoDiscoverSomeMicrobes();
        
        isInitialized = true;
        
        // Загружаем сохраненные данные
        LoadEncyclopediaData();
        
        // Обновляем MicrobeSpawner найденными микробами
        UpdateMicrobeSpawner();
        
        LogManager.Log($"Энциклопедия инициализирована с {entryLookup.Count} записями", "EncyclopediaManager");
    }
    
    private void AutoDiscoverSomeMicrobes()
    {
        LogManager.Log($"AutoDiscoverSomeMicrobes: knownMicrobeData.Count = {knownMicrobeData.Count}", "EncyclopediaManager");
        
        // Открываем ВСЕ найденные микробы для тестирования
        for (int i = 0; i < knownMicrobeData.Count; i++)
        {
            var entry = entryLookup[knownMicrobeData[i].microbeName];
            if (entry != null)
            {
                entry.isDiscovered = true;
                entry.discoveryDay = 1;
                entry.timesEncountered = 1;
                entry.UnlockFacts();
                LogManager.Log($"Открыт микроб: {entry.microbeName}, isDiscovered = {entry.isDiscovered}", "EncyclopediaManager");
            }
        }
        
        LogManager.Log($"Автоматически открыты {knownMicrobeData.Count} микробов для тестирования", "EncyclopediaManager");
        
        // Добавляем генеративные варианты
        GenerateAndAddVariants();
    }
    
    private void GenerateAndAddVariants()
    {
        LogManager.Log("GenerateAndAddVariants: начинаю генерацию вариантов", "EncyclopediaManager");
        
        // Получаем MicrobeGenerator
        var generator = MicrobeGenerator.Instance;
        if (generator == null)
        {
            LogManager.LogWarning("GenerateAndAddVariants: MicrobeGenerator не найден", "EncyclopediaManager");
            return;
        }
        
        #if UNITY_EDITOR
        // Создаем папку для сгенерированных микробов если её нет
        string generatedFolderPath = "Assets/SO/Microbes/Generated";
        if (!System.IO.Directory.Exists(generatedFolderPath))
        {
            System.IO.Directory.CreateDirectory(generatedFolderPath);
            UnityEditor.AssetDatabase.Refresh();
            LogManager.Log($"GenerateAndAddVariants: создана папка {generatedFolderPath}", "EncyclopediaManager");
        }
        #endif
        
        // Генерируем 5 вариантов микробов
        for (int i = 0; i < 5; i++)
        {
            var generatedMicrobe = generator.GenerateMicrobe();
            if (generatedMicrobe != null)
            {
                #if UNITY_EDITOR
                // Сохраняем микроба как ассет
                string assetPath = $"Assets/SO/Microbes/Generated/{generatedMicrobe.microbeName.Replace(" ", "_")}.asset";
                
                // Проверяем что ассет еще не существует
                if (!System.IO.File.Exists(assetPath))
                {
                    UnityEditor.AssetDatabase.CreateAsset(generatedMicrobe, assetPath);
                    UnityEditor.AssetDatabase.SaveAssets();
                    UnityEditor.AssetDatabase.Refresh();
                    LogManager.Log($"GenerateAndAddVariants: сохранен ассет {assetPath}", "EncyclopediaManager");
                }
                else
                {
                    LogManager.Log($"GenerateAndAddVariants: ассет {assetPath} уже существует", "EncyclopediaManager");
                }
                #endif
                
                // Добавляем в список известных микробов
                if (!knownMicrobeData.Contains(generatedMicrobe))
                {
                    knownMicrobeData.Add(generatedMicrobe);
                }
                
                // Создаем запись для сгенерированного микроба
                CreateEntryForMicrobe(generatedMicrobe);
                
                // Находим созданную запись и делаем её открытой
                if (entryLookup.TryGetValue(generatedMicrobe.microbeName, out MicrobeEncyclopediaEntry entry))
                {
                    entry.isDiscovered = true;
                    entry.discoveryDay = 1;
                    entry.timesEncountered = 1;
                    entry.UnlockFacts();
                    
                    LogManager.Log($"Сгенерирован и открыт микроб: {entry.microbeName}", "EncyclopediaManager");
                }
            }
        }
        
        LogManager.Log($"GenerateAndAddVariants: завершено. Всего записей: {entryLookup.Count}", "EncyclopediaManager");
    }
    
    private void LoadAllMicrobeData()
    {
        LogManager.Log("LoadAllMicrobeData: начинаю загрузку из Assets/SO/Microbes", "EncyclopediaManager");
        
        // Загружаем все MicrobeData ассеты из папки Assets/SO/Microbes
        #if UNITY_EDITOR
        string microbesFolderPath = "Assets/SO/Microbes";
        
        // Проверяем существование папки
        if (!System.IO.Directory.Exists(microbesFolderPath))
        {
            LogManager.LogWarning($"LoadAllMicrobeData: папка {microbesFolderPath} не существует", "EncyclopediaManager");
            return;
        }
        
        // Ищем все MicrobeData ассеты в папке
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MicrobeData", new[] { microbesFolderPath });
        foreach (string guid in guids)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            MicrobeData microbeData = UnityEditor.AssetDatabase.LoadAssetAtPath<MicrobeData>(path);
            
            if (microbeData != null && !string.IsNullOrEmpty(microbeData.microbeName))
            {
                if (!knownMicrobeData.Contains(microbeData))
                {
                    knownMicrobeData.Add(microbeData);
                    LogManager.Log($"Найден микроб: {microbeData.microbeName} из {path}", "EncyclopediaManager");
                }
            }
        }
        
        LogManager.Log($"LoadAllMicrobeData: загружено {knownMicrobeData.Count} микробов из {microbesFolderPath}", "EncyclopediaManager");
        #else
        LogManager.LogWarning("LoadAllMicrobeData: загрузка ассетов доступна только в Unity Editor", "EncyclopediaManager");
        #endif
        
        // Fallback: если микробы не найдены, создаем базовые
        if (knownMicrobeData.Count == 0)
        {
            CreateFallbackMicrobes();
        }
    }
    
    private void CreateFallbackMicrobes()
    {
        LogManager.LogWarning("Микробы не найдены, создаем базовые микробы", "EncyclopediaManager");
        
        // Создаем базовые микробы программно
        var bacteria = ScriptableObject.CreateInstance<MicrobeData>();
        bacteria.microbeName = "Bacterius Basicus";
        bacteria.type = MicrobeType.Bacteria;
        bacteria.isDangerous = false;
        bacteria.needsPassport = true;
        bacteria.passportDNA = "ATCGATCG";
        bacteria.realDNA = "ATCGATCG";
        bacteria.color = Color.blue;
        bacteria.limbCount = 4;
        bacteria.hasMembrane = true;
        
        var virus = ScriptableObject.CreateInstance<MicrobeData>();
        virus.microbeName = "Virus Simplex";
        virus.type = MicrobeType.Virus;
        virus.isDangerous = true;
        virus.needsPassport = true;
        virus.needsVaccineCertificate = true;
        virus.passportDNA = "GCTAGCTA";
        virus.realDNA = "GCTAGCTA";
        virus.color = Color.red;
        virus.limbCount = 2;
        virus.hasMembrane = false;
        
        var fungus = ScriptableObject.CreateInstance<MicrobeData>();
        fungus.microbeName = "Fungus Communis";
        fungus.type = MicrobeType.Fungus;
        fungus.isDangerous = false;
        fungus.needsPassport = true;
        fungus.needsSpecialPass = false;
        fungus.passportDNA = "TAGCGATC";
        fungus.realDNA = "TAGCGATC";
        fungus.color = Color.green;
        fungus.limbCount = 6;
        fungus.hasMembrane = true;
        
        knownMicrobeData.Add(bacteria);
        knownMicrobeData.Add(virus);
        knownMicrobeData.Add(fungus);
        
        LogManager.Log($"Создано {knownMicrobeData.Count} базовых микробов", "EncyclopediaManager");
    }
    
    private void CreateEntryForMicrobe(MicrobeData microbeData)
    {
        var entry = ScriptableObject.CreateInstance<MicrobeEncyclopediaEntry>();
        entry.microbeName = microbeData.microbeName;
        entry.type = microbeData.type;
        entry.scientificName = GenerateScientificName(microbeData);
        entry.description = GenerateDescription(microbeData);
        entry.encyclopediaSprite = microbeData.dialogueIcon;
        entry.dangerLevel = microbeData.isDangerous ? "Высокий" : "Низкий";
        entry.identificationTips = GenerateIdentificationTips(microbeData);
        entry.documentRequirements = GenerateDocumentRequirements(microbeData);
        
        // Инициализируем поля которые могут отсутствовать
        entry.characteristics = GenerateCharacteristics(microbeData);
        entry.behavior = GenerateBehavior(microbeData);
        entry.habitat = GenerateHabitat(microbeData);
        
        // Генерируем факты для существующего микроба
        GenerateFactsForMicrobe(entry, microbeData);
        
        allEntries.Add(entry);
        entryLookup[microbeData.microbeName] = entry;
        
        LogManager.Log($"Создана запись энциклопедии для: {microbeData.microbeName}", "EncyclopediaManager");
    }
    
    private string GenerateCharacteristics(MicrobeData data)
    {
        StringBuilder characteristics = new StringBuilder();
        characteristics.AppendLine($"Внешний вид: {(data.hasMembrane ? "Имеет мембрану" : "Без мембраны")}");
        characteristics.AppendLine($"Конечности: {data.limbCount}");
        characteristics.AppendLine($"Цвет: {ColorToRussian(data.color)}");
        return characteristics.ToString();
    }
    
    private string GenerateBehavior(MicrobeData data)
    {
        if (data.isDangerous)
            return "Агрессивное поведение, требует особой осторожности";
        else
            return "Спокойное поведение, безопасен при контакте";
    }
    
    private string GenerateHabitat(MicrobeData data)
    {
        string[] habitats = { "Водные среды", "Почва", "Организм хозяина", "Воздух", "Поверхности" };
        return habitats[UnityEngine.Random.Range(0, habitats.Length)];
    }
    
    private string ColorToRussian(Color color)
    {
        if (color.r > 0.7f) return "Красный";
        if (color.g > 0.7f) return "Зеленый";
        if (color.b > 0.7f) return "Синий";
        if (color.r > 0.5f && color.g > 0.5f) return "Желтый";
        if (color.r > 0.5f && color.b > 0.5f) return "Фиолетовый";
        if (color.g > 0.5f && color.b > 0.5f) return "Бирюзовый";
        return "Смешанный";
    }
    
    private void GenerateFactsForMicrobe(MicrobeEncyclopediaEntry entry, MicrobeData microbeData)
    {
        entry.auxiliaryFacts[0] = GenerateBasicFact(microbeData);
        entry.auxiliaryFacts[1] = GenerateBehaviorFact(microbeData);
        entry.auxiliaryFacts[2] = GenerateAdvancedFact(microbeData);
    }
    
    private string GenerateBasicFact(MicrobeData data)
    {
        string typeInfo = GetRussianTypeDescription(data.type);
        return $"Этот {typeInfo.ToLower()} микроб относится к классу опасных организмов уровня {(data.isDangerous ? "высокого" : "низкого")}.";
    }
    
    private string GenerateBehaviorFact(MicrobeData data)
    {
        string[] behaviors = { 
            "Активен преимущественно в ночное время", 
            "Предпочитает теплую среду", 
            "Образует колонии при благоприятных условиях",
            "Выделяет токсины при стрессе"
        };
        return behaviors[UnityEngine.Random.Range(0, behaviors.Length)];
    }
    
    private string GenerateAdvancedFact(MicrobeData data)
    {
        string[] advancedFacts = {
            "Имеет устойчивость к обычным антибиотикам",
            "Способен мутировать под воздействием внешних факторов",
            "Требует особые условия для культивирования",
            "Содержит уникальные белковые структуры"
        };
        return advancedFacts[UnityEngine.Random.Range(0, advancedFacts.Length)];
    }
    
    private string GenerateScientificName(MicrobeData data)
    {
        string[] prefixes = { "Micro", "Nano", "Mega", "Ultra", "Proto" };
        string[] suffixes = { "bacter", "virus", "fungus", "parasite" };
        
        string prefix = prefixes[UnityEngine.Random.Range(0, prefixes.Length)];
        string suffix = suffixes[(int)data.type];
        
        return $"{prefix}{suffix}us {data.microbeName.ToLower()}";
    }
    
    private string GenerateDescription(MicrobeData data)
    {
        string typeDesc = GetRussianTypeDescription(data.type);
        string dangerDesc = data.isDangerous ? "опасный" : "безопасный";
        
        return $"{typeDesc} микроб. Считается {dangerDesc} для организма. Требует внимательной проверки документов.";
    }
    
    private string GetRussianTypeDescription(MicrobeType type)
    {
        switch (type)
        {
            case MicrobeType.Bacteria: return "Бактериальный";
            case MicrobeType.Virus: return "Вирусный";
            case MicrobeType.Fungus: return "Грибковый";
            default: return "Неизвестный";
        }
    }
    
    private string GenerateIdentificationTips(MicrobeData data)
    {
        StringBuilder tips = new StringBuilder();
        tips.AppendLine($"• Тип: {GetRussianTypeDescription(data.type)}");
        tips.AppendLine($"• Опасность: {(data.isDangerous ? "Высокая" : "Низкая")}");
        tips.AppendLine($"• Документы: {(data.needsPassport ? "Паспорт обязателен" : "Паспорт не требуется")}");
        return tips.ToString();
    }
    
    private string GenerateDocumentRequirements(MicrobeData data)
    {
        StringBuilder requirements = new StringBuilder();
        if (data.needsPassport) requirements.AppendLine("• Паспорт");
        if (data.needsVaccineCertificate) requirements.AppendLine("• Сертификат прививки");
        if (data.needsSpecialPass) requirements.AppendLine("• Специальный пропуск");
        
        if (requirements.Length == 0) requirements.AppendLine("• Дополнительные документы не требуются");
        
        return requirements.ToString();
    }
    
    public void OnMicrobeEncountered(MicrobeData microbeData, bool wasMistake, bool approved)
    {
        if (!isInitialized) return;
        
        string microbeName = microbeData.microbeName;
        
        if (!entryLookup.ContainsKey(microbeName))
        {
            CreateEntryForMicrobe(microbeData);
        }
        
        var entry = entryLookup[microbeName];
        if (!entry.isDiscovered)
        {
            entry.isDiscovered = true;
            entry.discoveryDay = GameManager.Instance?.currentDay ?? 1;
            
            if (wasMistake)
                entry.mistakesMade++;
            else if (approved)
                entry.timesApproved++;
                
            LogManager.Log($"Новый микроб открыт: {microbeName}", "EncyclopediaManager");
        }
        else
        {
            entry.timesEncountered++;
            UpdateFactsProgress(entry);
        }
        
        SaveEncyclopediaData();
    }
    
    private void UpdateFactsProgress(MicrobeEncyclopediaEntry entry)
    {
        // Факты уже управляются внутри MicrobeEncyclopediaEntry через метод UnlockFacts()
        entry.UnlockFacts();
    }
    
    public MicrobeData TryGenerateMicrobe(int currentDay)
    {
        // Если есть шаблоны, используем их
        if (generativeMicrobeTemplates.Count > 0)
        {
            var template = generativeMicrobeTemplates[currentDay % generativeMicrobeTemplates.Count];
            if (template != null)
            {
                var newMicrobe = template.GenerateMicrobeData();
                
                if (!knownMicrobeData.Any(m => m.microbeName == newMicrobe.microbeName))
                {
                    knownMicrobeData.Add(newMicrobe);
                    CreateEntryForMicrobe(newMicrobe);
                }
                
                LogManager.Log($"Сгенерирован новый микроб: {newMicrobe.microbeName}", "EncyclopediaManager");
                return newMicrobe;
            }
        }
        
        // Fallback: создаем генеративного микроба без шаблона
        return GenerateFallbackMicrobe(currentDay);
    }
    
    private MicrobeData GenerateFallbackMicrobe(int currentDay)
    {
        // Используем новые классы микробов
        int classIndex = UnityEngine.Random.Range(0, 5); // 5 классов
        var newMicrobe = MicrobeClasses.RandomClassSelector.CreateMicrobeFromClass(classIndex);
        
        // Добавляем в известные микробы
        if (!knownMicrobeData.Any(m => m.microbeName == newMicrobe.microbeName))
        {
            knownMicrobeData.Add(newMicrobe);
            CreateEntryForMicrobe(newMicrobe);
        }
        
        LogManager.Log($"Сгенерирован микроб из класса {classIndex}: {newMicrobe.microbeName} ({newMicrobe.type})", "EncyclopediaManager");
        return newMicrobe;
    }
    
    private string GenerateStructuredDNA()
    {
        string prefix = MicrobeNamesAndTraits.DnaPrefixes[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaPrefixes.Count)];
        string midPart = MicrobeNamesAndTraits.DnaMidParts[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaMidParts.Count)];
        string suffix = MicrobeNamesAndTraits.DnaSuffixes[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaSuffixes.Count)];
        
        return prefix + midPart + suffix;
    }
    
    public void ResetAllProgress()
    {
        LogManager.Log("ResetAllProgress: сброс всего прогресса", "EncyclopediaManager");
        
        // Сбрасываем все записи
        foreach (var entry in entryLookup.Values)
        {
            entry.isDiscovered = false;
            entry.discoveryDay = -1;
            entry.timesEncountered = 0;
            entry.timesApproved = 0;
            entry.timesRejected = 0;
            entry.mistakesMade = 0;
            entry.factsUnlocked = new bool[3];
        }
        
        // Удаляем сгенерированные ассеты
        #if UNITY_EDITOR
        string generatedFolderPath = "Assets/SO/Microbes/Generated";
        if (System.IO.Directory.Exists(generatedFolderPath))
        {
            var assetPaths = UnityEditor.AssetDatabase.FindAssets("t:MicrobeData", new[] { generatedFolderPath });
            foreach (string guid in assetPaths)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                UnityEditor.AssetDatabase.DeleteAsset(path);
            }
            UnityEditor.AssetDatabase.Refresh();
            LogManager.Log("ResetAllProgress: удалены сгенерированные ассеты", "EncyclopediaManager");
        }
        #endif
        
        // Перезагружаем микробов
        knownMicrobeData.Clear();
        entryLookup.Clear();
        LoadAllMicrobeData();
        
        // Заново открываем базовые микробы для тестирования
        AutoDiscoverSomeMicrobes();
        
        LogManager.Log("ResetAllProgress: прогресс сброшен", "EncyclopediaManager");
    }
    
    // === ОБЩИЕ МЕТОДЫ ===
    
    public void RecordMicrobeEncounter(string microbeName)
    {
        if (entryLookup.TryGetValue(microbeName, out MicrobeEncyclopediaEntry entry))
        {
            entry.Discover(GameManager.Instance != null ? GameManager.Instance.currentDay : 1);
            LogManager.Log($"RecordMicrobeEncounter: {microbeName}, всего встреч: {entry.timesEncountered}", "EncyclopediaManager");
        }
        else
        {
            LogManager.LogWarning($"RecordMicrobeEncounter: микроб {microbeName} не найден в энциклопедии", "EncyclopediaManager");
        }
    }
    
    public void RecordMicrobeDecision(string microbeName, bool approved, bool wasMistake)
    {
        if (entryLookup.TryGetValue(microbeName, out MicrobeEncyclopediaEntry entry))
        {
            entry.RecordDecision(approved, wasMistake);
            LogManager.Log($"RecordMicrobeDecision: {microbeName}, одобрено: {approved}, ошибка: {wasMistake}", "EncyclopediaManager");
        }
        else
        {
            LogManager.LogWarning($"RecordMicrobeDecision: микроб {microbeName} не найден в энциклопедии", "EncyclopediaManager");
        }
    }
    
    public MicrobeEncyclopediaEntry GetMicrobeEntry(string microbeName)
    {
        entryLookup.TryGetValue(microbeName, out MicrobeEncyclopediaEntry entry);
        return entry;
    }
    
    // === КНИЖНЫЙ UI ===
    
    public void ToggleEncyclopedia()
    {
        LogManager.Log("ToggleEncyclopedia: начало выполнения", "EncyclopediaManager");
        
        if (encyclopediaPanel != null)
        {
            LogManager.Log("ToggleEncyclopedia: encyclopediaPanel не null", "EncyclopediaManager");
            
            bool isActive = encyclopediaPanel.activeSelf;
            LogManager.Log($"ToggleEncyclopedia: encyclopediaPanel.activeSelf = {isActive}", "EncyclopediaManager");
            
            if (!isActive)
            {
                LogManager.Log("ToggleEncyclopedia: открываем энциклопедию", "EncyclopediaManager");
                
                // Скрываем главное меню при открытии энциклопедии
                if (mainMenuPanel != null)
                {
                    mainMenuPanel.SetActive(false);
                    LogManager.Log("ToggleEncyclopedia: главное меню скрыто", "EncyclopediaManager");
                }
                
                // При открытии обновляем данные
                RefreshDiscoveredEntries();
                
                LogManager.Log($"ToggleEncyclopedia: всего записей {entryLookup?.Count ?? 0}, открытых {discoveredEntries?.Count ?? 0}", "EncyclopediaManager");
                
                if (discoveredEntries != null && discoveredEntries.Count > 0)
                {
                    currentEntryIndex = 0;
                    DisplayCurrentEntry();
                }
                else if (entryLookup != null && entryLookup.Count > 0)
                {
                    // Если нет открытых, но есть записи - показываем все
                    DisplayAllEntries();
                }
                else
                {
                    // Если нет вообще записей
                    DisplayEmptyState();
                }
            }
            else
            {
                LogManager.Log("ToggleEncyclopedia: закрываем энциклопедию", "EncyclopediaManager");
                
                // Показываем главное меню при закрытии энциклопедии
                if (mainMenuPanel != null)
                {
                    mainMenuPanel.SetActive(true);
                    LogManager.Log("ToggleEncyclopedia: главное меню показано", "EncyclopediaManager");
                }
            }
            
            encyclopediaPanel.SetActive(!isActive);
            
            // Воспроизводим звук
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.PlayUIClick();
        }
        else
        {
            LogManager.Log("ToggleEncyclopedia: encyclopediaPanel равен null!", "EncyclopediaManager");
        }
    }
    
    private void DisplayAllEntries()
    {
        if (entryLookup == null || entryLookup.Count == 0)
        {
            LogManager.Log("DisplayAllEntries: нет записей для отображения", "EncyclopediaManager");
            DisplayEmptyState();
            return;
        }
        
        LogManager.Log($"DisplayAllEntries: отображаю все записи ({entryLookup.Count} штук)", "EncyclopediaManager");
        
        // Показываем ВСЕ записи, а не только первую
        discoveredEntries = entryLookup.Values.ToList();
        currentEntryIndex = 0;
        DisplayCurrentEntry();
    }
    
    private void DisplayEmptyState()
    {
        // Очищаем все поля UI
        if (microbeName != null) microbeName.text = "Нет данных";
        if (scientificName != null) scientificName.text = "";
        if (microbeType != null) microbeType.text = "";
        if (description != null) description.text = "Микробы не найдены. Проверьте настройки ассетов.";
        if (dangerLevel != null) dangerLevel.text = "";
        if (discoveryStatus != null) discoveryStatus.text = "";
        
        if (identificationTips != null) identificationTips.text = "";
        if (documentRequirements != null) documentRequirements.text = "";
        
        // Очищаем факты
        for (int i = 0; i < factTexts.Length; i++)
        {
            if (factTexts[i] != null) factTexts[i].text = "";
        }
        
        // Очищаем статистику
        if (statisticsText != null) statisticsText.text = "";
        
        if (pageInfo != null) pageInfo.text = "0 / 0";
        
        // Блокируем навигацию
        if (prevButton != null) prevButton.interactable = false;
        if (nextButton != null) nextButton.interactable = false;
    }
    
    private void ReturnToMainMenuIfNeeded()
    {
        // Если мы в главном меню, возвращаем его
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }
    
    public void HideEncyclopedia()
    {
        if (encyclopediaPanel != null)
            encyclopediaPanel.SetActive(false);
    }
    
    private void RefreshDiscoveredEntries()
    {
        LogManager.Log("RefreshDiscoveredEntries: начало выполнения", "EncyclopediaManager");
        
        if (entryLookup != null)
        {
            var allEntries = entryLookup.Values.ToList();
            LogManager.Log($"RefreshDiscoveredEntries: всего записей в entryLookup = {allEntries.Count}", "EncyclopediaManager");
            
            foreach (var entry in allEntries)
            {
                LogManager.Log($"Запись: {entry.microbeName}, isDiscovered = {entry.isDiscovered}", "EncyclopediaManager");
            }
            
            discoveredEntries = entryLookup.Values.Where(e => e.isDiscovered).ToList();
            LogManager.Log($"RefreshDiscoveredEntries: найдено {discoveredEntries.Count} открытых записей из {entryLookup.Count} всего", "EncyclopediaManager");
        }
        else
        {
            discoveredEntries = new List<MicrobeEncyclopediaEntry>();
            LogManager.Log("RefreshDiscoveredEntries: entryLookup равен null", "EncyclopediaManager");
        }
    }
    
    private void DisplayCurrentEntry()
    {
        if (discoveredEntries == null || discoveredEntries.Count == 0) return;
        
        var entry = discoveredEntries[currentEntryIndex];
        if (entry == null) return;
        
        LogManager.Log($"Отображаю запись: {entry.microbeName} (индекс: {currentEntryIndex})", "EncyclopediaManager");
        
        // Левая страница - основная информация
        if (microbeImage != null) 
        {
            microbeImage.sprite = entry.encyclopediaSprite;
            microbeImage.color = entry.encyclopediaSprite != null ? Color.white : Color.gray;
        }
        else
        {
            LogManager.LogWarning("microbeImage не установлен!", "EncyclopediaManager");
        }
        
        if (microbeName != null) 
        {
            microbeName.text = entry.microbeName;
        }
        else
        {
            LogManager.LogWarning("microbeName не установлен!", "EncyclopediaManager");
        }
        
        if (scientificName != null) scientificName.text = entry.scientificName;
        if (microbeType != null) microbeType.text = GetRussianType(entry.type);
        if (description != null) description.text = entry.description;
        if (dangerLevel != null) dangerLevel.text = entry.dangerLevel;
        if (discoveryStatus != null) discoveryStatus.text = entry.isDiscovered ? "Обнаружен" : "Не обнаружен";
        
        // Правая страница - детальная информация
        if (identificationTips != null) identificationTips.text = entry.identificationTips;
        if (documentRequirements != null) documentRequirements.text = entry.documentRequirements;
        
        // Факты с прогрессом
        DisplayFacts(entry);
        
        // Статистика
        DisplayStatistics(entry);
        
        // Обновляем навигацию
        UpdateBookNavigation();
    }
    
    private void DisplayFacts(MicrobeEncyclopediaEntry entry)
    {
        LogManager.Log($"Отображаю факты для {entry.microbeName}. factTexts.Length: {(factTexts?.Length ?? 0)}", "EncyclopediaManager");
        
        for (int i = 0; i < 3; i++)
        {
            if (i < factTexts.Length && factTexts[i] != null)
            {
                if (entry.factsUnlocked[i])
                {
                    factTexts[i].text = entry.auxiliaryFacts[i];
                    factTexts[i].color = Color.white;
                }
                else
                {
                    factTexts[i].text = "???";
                    factTexts[i].color = Color.gray;
                }
            }
            else
            {
                LogManager.LogWarning($"factTexts[{i}] не установлен!", "EncyclopediaManager");
            }
        }
    }
    
    private void DisplayStatistics(MicrobeEncyclopediaEntry entry)
    {
        if (statisticsText != null)
        {
            var stats = new StringBuilder();
            stats.Append($"<b>Статистика:</b> ");
            stats.Append($"Встречено: {entry.timesEncountered} | ");
            stats.Append($"Одобрено: {entry.timesApproved} | ");
            stats.Append($"Отклонено: {entry.timesRejected} | ");
            stats.Append($"Ошибок: {entry.mistakesMade}");
            
            if (entry.timesApproved + entry.timesRejected > 0)
            {
                float successRate = (float)entry.timesApproved / (entry.timesApproved + entry.timesRejected) * 100f;
                stats.Append($" | Точность: {successRate:F1}%");
            }
            
            statisticsText.text = stats.ToString();
        }
        else
        {
            LogManager.LogWarning("DisplayStatistics: statisticsText не установлен!", "EncyclopediaManager");
        }
    }
    
    private string GetRussianType(MicrobeType type)
    {
        switch (type)
        {
            case MicrobeType.Bacteria: return "Бактерия";
            case MicrobeType.Virus: return "Вирус";
            case MicrobeType.Fungus: return "Грибок";
            case MicrobeType.Parasite: return "Паразит";
            default: return "Неизвестно";
        }
    }
    
    private void UpdateBookNavigation()
    {
        if (prevButton != null)
            prevButton.interactable = currentEntryIndex > 0;
        
        if (nextButton != null)
            nextButton.interactable = currentEntryIndex < discoveredEntries.Count - 1;
        
        if (pageInfo != null)
            pageInfo.text = $"{currentEntryIndex + 1} / {discoveredEntries.Count}";
    }
    
    public void ShowPreviousEntry()
    {
        LogManager.Log($"Попытка перейти к предыдущей записи. Текущий индекс: {currentEntryIndex}, всего записей: {discoveredEntries?.Count ?? 0}", "EncyclopediaManager");
        
        if (discoveredEntries != null && currentEntryIndex > 0)
        {
            currentEntryIndex--;
            DisplayCurrentEntry();
            LogManager.Log($"Перешел к записи {currentEntryIndex}", "EncyclopediaManager");
        }
        else
        {
            LogManager.Log("Нельзя перейти к предыдущей записи", "EncyclopediaManager");
        }
    }
    
    public void ShowNextEntry()
    {
        LogManager.Log($"Попытка перейти к следующей записи. Текущий индекс: {currentEntryIndex}, всего записей: {discoveredEntries?.Count ?? 0}", "EncyclopediaManager");
        
        if (discoveredEntries != null && currentEntryIndex < discoveredEntries.Count - 1)
        {
            currentEntryIndex++;
            DisplayCurrentEntry();
            LogManager.Log($"Перешел к записи {currentEntryIndex}", "EncyclopediaManager");
        }
        else
        {
            LogManager.Log("Нельзя перейти к следующей записи", "EncyclopediaManager");
        }
    }
    
    public void UpdateMicrobeSpawner()
    {
        var spawner = FindFirstObjectByType<MicrobeSpawner>();
        if (spawner != null)
        {
            spawner.possibleMicrobes = knownMicrobeData.ToArray();
            LogManager.Log($"MicrobeSpawner обновлен с {knownMicrobeData.Count} микробами", "EncyclopediaManager");
        }
    }
    
    // === СОХРАНЕНИЕ/ЗАГРУЗКА ===
    
    private void SaveEncyclopediaData()
    {
        // Простое сохранение через PlayerPrefs для ключевых данных
        foreach (var entry in allEntries)
        {
            if (entry != null)
            {
                PlayerPrefs.SetString($"Encyclopedia_{entry.microbeName}_Discovered", entry.isDiscovered.ToString());
                PlayerPrefs.SetInt($"Encyclopedia_{entry.microbeName}_Day", entry.discoveryDay);
                PlayerPrefs.SetInt($"Encyclopedia_{entry.microbeName}_Encounters", entry.timesEncountered);
                PlayerPrefs.SetInt($"Encyclopedia_{entry.microbeName}_Approved", entry.timesApproved);
                PlayerPrefs.SetInt($"Encyclopedia_{entry.microbeName}_Rejected", entry.timesRejected);
                PlayerPrefs.SetInt($"Encyclopedia_{entry.microbeName}_Mistakes", entry.mistakesMade);
                
                for (int i = 0; i < 3; i++)
                {
                    PlayerPrefs.SetString($"Encyclopedia_{entry.microbeName}_Fact{i}_Unlocked", entry.factsUnlocked[i].ToString());
                }
            }
        }
        PlayerPrefs.Save();
    }
    
    private void LoadEncyclopediaData()
    {
        foreach (var entry in allEntries)
        {
            if (entry != null)
            {
                if (PlayerPrefs.HasKey($"Encyclopedia_{entry.microbeName}_Discovered"))
                {
                    entry.isDiscovered = PlayerPrefs.GetString($"Encyclopedia_{entry.microbeName}_Discovered") == "True";
                    entry.discoveryDay = PlayerPrefs.GetInt($"Encyclopedia_{entry.microbeName}_Day", -1);
                    entry.timesEncountered = PlayerPrefs.GetInt($"Encyclopedia_{entry.microbeName}_Encounters", 0);
                    entry.timesApproved = PlayerPrefs.GetInt($"Encyclopedia_{entry.microbeName}_Approved", 0);
                    entry.timesRejected = PlayerPrefs.GetInt($"Encyclopedia_{entry.microbeName}_Rejected", 0);
                    entry.mistakesMade = PlayerPrefs.GetInt($"Encyclopedia_{entry.microbeName}_Mistakes", 0);
                    
                    for (int i = 0; i < 3; i++)
                    {
                        entry.factsUnlocked[i] = PlayerPrefs.GetString($"Encyclopedia_{entry.microbeName}_Fact{i}_Unlocked") == "True";
                    }
                }
            }
        }
    }
    
    public void OnGameSave()
    {
        SaveEncyclopediaData();
    }
    
    public void OnGameLoad()
    {
        LoadEncyclopediaData();
    }
    
    public MicrobeEncyclopediaEntry GetEntry(string microbeName)
    {
        if (entryLookup != null && entryLookup.ContainsKey(microbeName))
        {
            return entryLookup[microbeName];
        }
        return null;
    }
    
    public MicrobeData GetRandomMicrobe()
    {
        if (knownMicrobeData.Count > 0)
        {
            return knownMicrobeData[UnityEngine.Random.Range(0, knownMicrobeData.Count)];
        }
        return null;
    }
    
    public List<MicrobeData> GetAllMicrobes()
    {
        return knownMicrobeData;
    }
    
    public List<MicrobeEncyclopediaEntry> GetAllEntries()
    {
        if (entryLookup != null)
        {
            return entryLookup.Values.ToList();
        }
        return new List<MicrobeEncyclopediaEntry>();
    }
}
