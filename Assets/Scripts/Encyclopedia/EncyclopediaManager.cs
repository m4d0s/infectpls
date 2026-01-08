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
    public TextMeshProUGUI[] factTexts = new TextMeshProUGUI[3];
    public Image[] factProgressBars = new Image[3];
    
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
        SetupUI();
        HideEncyclopedia(); // Изначально скрыта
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
        
        isInitialized = true;
        
        // Загружаем сохраненные данные
        LoadEncyclopediaData();
        
        // Обновляем MicrobeSpawner найденными микробами
        UpdateMicrobeSpawner();
        
        LogManager.Log($"Энциклопедия инициализирована с {entryLookup.Count} записями", "EncyclopediaManager");
    }
    
    private void LoadAllMicrobeData()
    {
        // Ищем все MicrobeData ассеты в проекте
        #if UNITY_EDITOR
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MicrobeData");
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
        #endif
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
        
        // Генерируем факты для существующего микроба
        GenerateFactsForMicrobe(entry, microbeData);
        
        allEntries.Add(entry);
        entryLookup[microbeData.microbeName] = entry;
        
        LogManager.Log($"Создана запись энциклопедии для: {microbeData.microbeName}", "EncyclopediaManager");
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
        if (generativeMicrobeTemplates.Count == 0) return null;
        
        // Выбираем шаблон на основе дня
        var template = generativeMicrobeTemplates[currentDay % generativeMicrobeTemplates.Count];
        if (template == null) return null;
        
        // Используем встроенный метод генерации
        var newMicrobe = template.GenerateMicrobeData();
        
        // Добавляем в известные микробы
        if (!knownMicrobeData.Any(m => m.microbeName == newMicrobe.microbeName))
        {
            knownMicrobeData.Add(newMicrobe);
            
            // Создаем запись энциклопедии
            CreateEntryForMicrobe(newMicrobe);
        }
        
        LogManager.Log($"Сгенерирован новый микроб: {newMicrobe.microbeName}", "EncyclopediaManager");
        return newMicrobe;
    }
    
    // === КНИЖНЫЙ UI ===
    
    public void ToggleEncyclopedia()
    {
        if (encyclopediaPanel != null)
        {
            bool isActive = encyclopediaPanel.activeSelf;
            encyclopediaPanel.SetActive(!isActive);
            
            if (!isActive)
            {
                // При открытии обновляем данные и показываем первую запись
                RefreshDiscoveredEntries();
                if (discoveredEntries.Count > 0)
                {
                    currentEntryIndex = 0;
                    DisplayCurrentEntry();
                }
            }
            else
            {
                // При закрытии возвращаем в главное меню если нужно
                ReturnToMainMenuIfNeeded();
            }
            
            // Воспроизводим звук
            if (SettingsManager.Instance != null)
                SettingsManager.Instance.PlayUIClick();
        }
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
        if (entryLookup != null)
        {
            discoveredEntries = entryLookup.Values.Where(e => e.isDiscovered).ToList();
        }
        else
        {
            discoveredEntries = new List<MicrobeEncyclopediaEntry>();
        }
    }
    
    private void DisplayCurrentEntry()
    {
        if (discoveredEntries == null || discoveredEntries.Count == 0) return;
        
        var entry = discoveredEntries[currentEntryIndex];
        if (entry == null) return;
        
        // Левая страница - основная информация
        if (microbeImage != null) 
        {
            microbeImage.sprite = entry.encyclopediaSprite;
            microbeImage.color = entry.encyclopediaSprite != null ? Color.white : Color.gray;
        }
        
        if (microbeName != null) microbeName.text = entry.microbeName;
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
        
        // Обновляем навигацию
        UpdateBookNavigation();
    }
    
    private void DisplayFacts(MicrobeEncyclopediaEntry entry)
    {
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
            
            if (i < factProgressBars.Length && factProgressBars[i] != null)
            {
                int encountersNeeded = (i + 1) * 2; // 1, 3, 5 встреч
                float progress = Mathf.Clamp01((float)entry.timesEncountered / encountersNeeded);
                factProgressBars[i].fillAmount = progress;
            }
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
        if (discoveredEntries != null && currentEntryIndex > 0)
        {
            currentEntryIndex--;
            DisplayCurrentEntry();
        }
    }
    
    public void ShowNextEntry()
    {
        if (discoveredEntries != null && currentEntryIndex < discoveredEntries.Count - 1)
        {
            currentEntryIndex++;
            DisplayCurrentEntry();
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
}
