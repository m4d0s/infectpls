using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text;
using System.IO;

/// <summary>
/// Оптимизированная система энциклопедии - улучшенная версия EncyclopediaManager
/// Управляет записями микробов, их открытием, отображением и сохранением
/// </summary>
public class EncyclopediaSystem : MonoBehaviour
{
    #region Singleton Pattern
    public static EncyclopediaSystem Instance { get; private set; }

    private void Awake()
    {
        // Проверяем, что мы в игровой сцене
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Game")
        {
            Logger.LogWarning("EncyclopediaSystem должен использоваться только в игровой сцене", "EncyclopediaSystem");
            Destroy(gameObject);
            return;
        }

        if (Instance == null)
        {
            Instance = this;
            Logger.Log("EncyclopediaSystem инициализирован", "EncyclopediaSystem");
            DontDestroyOnLoad(gameObject);
            InitializeEncyclopedia();
        }
        else
        {
            Logger.LogWarning("EncyclopediaSystem: уничтожен дубликат", "EncyclopediaSystem");
            Destroy(gameObject);
        }
    }
    #endregion

    #region UI References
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
    #endregion

    #region Data Management
    [Header("Encyclopedia Data")]
    public List<MicrobeEncyclopediaEntry> allEntries = new List<MicrobeEncyclopediaEntry>();
    public List<MicrobeData> knownMicrobeData = new List<MicrobeData>();
    public List<GenerativeMicrobeData> generativeMicrobeTemplates = new List<GenerativeMicrobeData>();

    // Внутренние переменные
    private Dictionary<string, MicrobeEncyclopediaEntry> entryLookup;
    private bool isInitialized = false;
    private int currentEntryIndex = 0;
    private List<MicrobeEncyclopediaEntry> discoveredEntries;
    #endregion

    #region Initialization
    /// <summary>
    /// Инициализация энциклопедии
    /// </summary>
    private void InitializeEncyclopedia()
    {
        entryLookup = new Dictionary<string, MicrobeEncyclopediaEntry>();
        
        // Инициализация массивов если не установлены
        if (factTexts == null || factTexts.Length == 0)
        {
            factTexts = new TextMeshProUGUI[3];
        }
        
        // Загрузка данных микробов
        LoadAllMicrobeData();
        
        // Инициализация записей
        InitializeEntries();
        
        // Автоматическое открытие некоторых микробов для тестирования
        AutoDiscoverSomeMicrobes();
        
        isInitialized = true;
        
        // Загрузка сохраненных данных будет происходить при загрузке сохранения игры
        // LoadEncyclopediaData();
        
        // Обновление системы спавна микробов
        UpdateMicrobeSystem();
        
        // Настройка UI
        SetupUI();
        
        // Скрытие энциклопедии при старте
        if (encyclopediaPanel != null)
        {
            encyclopediaPanel.SetActive(false);
        }
        
        Logger.Log($"Энциклопедия инициализирована с {entryLookup.Count} записями", "EncyclopediaSystem");
    }

    /// <summary>
    /// Загрузка всех данных микробов
    /// </summary>
    private void LoadAllMicrobeData()
    {
        Logger.Log("Загрузка данных микробов", "EncyclopediaSystem");
        
        // Загрузка из ассетов
        #if UNITY_EDITOR
        LoadMicrobeAssets();
        #endif
        
        // Fallback: создание базовых микробов
        if (knownMicrobeData.Count == 0)
        {
            CreateFallbackMicrobes();
        }
    }

    /// <summary>
    /// Загрузка ассетов микробов
    /// </summary>
    #if UNITY_EDITOR
    private void LoadMicrobeAssets()
    {
        string microbesFolderPath = "Assets/SO/Microbes";
        
        if (!System.IO.Directory.Exists(microbesFolderPath))
        {
            Logger.LogWarning($"Папка {microbesFolderPath} не существует", "EncyclopediaSystem");
            return;
        }
        
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MicrobeData", new[] { microbesFolderPath });
        foreach (string guid in guids)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            MicrobeData microbeData = UnityEditor.AssetDatabase.LoadAssetAtPath<MicrobeData>(path);
            
            if (microbeData != null && !string.IsNullOrEmpty(microbeData.realName))
            {
                if (!knownMicrobeData.Contains(microbeData))
                {
                    knownMicrobeData.Add(microbeData);
                    Logger.Log($"Загружен микроб: {microbeData.realName}", "EncyclopediaSystem");
                }
            }
        }
        
        Logger.Log($"Загружено {knownMicrobeData.Count} микробов из ассетов", "EncyclopediaSystem");
    }
    #endif

    /// <summary>
    /// Создание базовых микробов
    /// </summary>
    private void CreateFallbackMicrobes()
    {
        Logger.LogWarning("Создание базовых микробов", "EncyclopediaSystem");
        
        var bacteria = CreateBasicMicrobe("Bacterius Basicus", MicrobeType.Bacteria, false);
        var virus = CreateBasicMicrobe("Virus Simplex", MicrobeType.Virus, true);
        var fungus = CreateBasicMicrobe("Fungus Communis", MicrobeType.Fungus, false);
        
        knownMicrobeData.Add(bacteria);
        knownMicrobeData.Add(virus);
        knownMicrobeData.Add(fungus);
        
        Logger.Log($"Создано {knownMicrobeData.Count} базовых микробов", "EncyclopediaSystem");
    }

    /// <summary>
    /// Создание базового микроба
    /// </summary>
    private MicrobeData CreateBasicMicrobe(string name, MicrobeType type, bool isDangerous)
    {
        var microbe = ScriptableObject.CreateInstance<MicrobeData>();
        microbe.realName = name;
        microbe.type = type;
        microbe.isDangerous = isDangerous;
        microbe.needsPassport = true;
        microbe.passportDNA = GenerateDNA();
        microbe.realDNA = microbe.passportDNA;
        microbe.color = type == MicrobeType.Virus ? Color.red : Color.blue;
        microbe.minLimbCount = type == MicrobeType.Virus ? 2 : 4;
        microbe.maxLimbCount = type == MicrobeType.Virus ? 2 : 4;
        microbe.hasMembrane = type != MicrobeType.Virus;
        
        return microbe;
    }

    /// <summary>
    /// Генерация DNA
    /// </summary>
    private string GenerateDNA()
    {
        string[] bases = { "A", "T", "C", "G" };
        StringBuilder dna = new StringBuilder();
        
        for (int i = 0; i < 8; i++)
        {
            dna.Append(bases[UnityEngine.Random.Range(0, bases.Length)]);
        }
        
        return dna.ToString();
    }

    /// <summary>
    /// Инициализация записей энциклопедии
    /// </summary>
    private void InitializeEntries()
    {
        // Инициализация из списка
        foreach (var entry in allEntries)
        {
            if (entry != null && !string.IsNullOrEmpty(entry.microbeName))
            {
                entryLookup[entry.microbeName] = entry;
            }
        }
        
        // Создание записей для известных микробов
        foreach (var microbeData in knownMicrobeData)
        {
            if (microbeData != null && !string.IsNullOrEmpty(microbeData.realName))
            {
                if (!entryLookup.ContainsKey(microbeData.realName))
                {
                    CreateEntryForMicrobe(microbeData);
                }
            }
        }
    }

    /// <summary>
    /// Автоматическое открытие некоторых микробов
    /// </summary>
    private void AutoDiscoverSomeMicrobes()
    {
        Logger.Log($"Автоматическое открытие микробов: {knownMicrobeData.Count}", "EncyclopediaSystem");
        
        for (int i = 0; i < knownMicrobeData.Count; i++)
        {
            var entry = entryLookup[knownMicrobeData[i].realName];
            if (entry != null)
            {
                entry.Discover(1);
                Logger.Log($"Открыт микроб: {entry.microbeName}", "EncyclopediaSystem");
            }
        }
    }

    /// <summary>
    /// Создание записи для микроба
    /// </summary>
    private void CreateEntryForMicrobe(MicrobeData microbeData)
    {
        var entry = ScriptableObject.CreateInstance<MicrobeEncyclopediaEntry>();
        entry.microbeName = !string.IsNullOrEmpty(microbeData.generatedRealName) 
            ? microbeData.generatedRealName 
            : microbeData.realName;
        entry.type = microbeData.type;
        entry.scientificName = GenerateScientificName(microbeData);
        entry.description = GenerateDescription(microbeData);
        entry.encyclopediaSprite = microbeData.generatedPhoto ?? microbeData.normalPhoto;
        entry.dangerLevel = microbeData.GetDangerLevel();
        entry.identificationTips = microbeData.GetIdentificationTips();
        entry.documentRequirements = microbeData.GetDocumentRequirements();
        
        // Инициализация дополнительных полей
        entry.characteristics = GenerateCharacteristics(microbeData);
        entry.behavior = GenerateBehavior(microbeData);
        entry.habitat = GenerateHabitat(microbeData);
        
        // Генерация фактов
        GenerateFactsForEntry(entry, microbeData);
        
        allEntries.Add(entry);
        entryLookup[microbeData.realName] = entry;
        
        Logger.Log($"Создана запись энциклопедии для: {microbeData.realName}", "EncyclopediaSystem");
    }

    /// <summary>
    /// Генерация научного имени
    /// </summary>
    private string GenerateScientificName(MicrobeData data)
    {
        string[] prefixes = { "Micro", "Nano", "Mega", "Ultra", "Proto" };
        string[] suffixes = { "bacter", "virus", "fungus", "parasite" };
        
        string prefix = prefixes[UnityEngine.Random.Range(0, prefixes.Length)];
        string suffix = suffixes[(int)data.type];
        
        return $"{prefix}{suffix}us {data.microbeName.ToLower()}";
    }

    /// <summary>
    /// Генерация описания
    /// </summary>
    private string GenerateDescription(MicrobeData data)
    {
        return data.type switch
        {
            MicrobeType.Bacteria => data.isDangerous 
                ? "Патогенная бактерия, вызывающая инфекционные заболевания. Обладает высокой скоростью размножения и устойчивостью к внешним факторам."
                : "Комменсальная бактерия, являющаяся частью нормальной микрофлоры. Участвует в пищеварении и синтезе необходимых веществ.",
            MicrobeType.Virus => data.isDangerous 
                ? "Вирусная частица с высокой контагиозностью. Вызывает острые респираторные и системные заболевания."
                : "Аттенуированный вирусный штамм, используемый для вакцинации. Формирует иммунитет без развития заболевания.",
            MicrobeType.Fungus => data.isDangerous 
                ? "Патогенный грибок, продуцирующий микотоксины. Может вызывать микозы и аллергические реакции."
                : "Дрожжевой грибок, применяемый в пищевой промышленности. Участвует в процессах брожения и ферментации.",
            MicrobeType.Parasite => data.isDangerous 
                ? "Облигатный паразит, паразитирующий в клетках хозяина. Вызывает хронические заболевания с иммунодефицитом."
                : "Факультативный симбионт, существующий в гармонии с хозяином. Оказывает положительное влияние на метаболизм.",
            _ => $"Микроб со сложными характеристиками. Требует внимательного изучения и контроля."
        };
    }

    /// <summary>
    /// Генерация характеристик
    /// </summary>
    private string GenerateCharacteristics(MicrobeData data)
    {
        StringBuilder characteristics = new StringBuilder();
        
        // Специфичные характеристики для каждого типа
        switch (data.type)
        {
            case MicrobeType.Bacteria:
                characteristics.AppendLine("Структура: Прокариотическая клетка без ядра");
                characteristics.AppendLine($"Клеточная стенка: {(data.hasMembrane ? "Грамположительная (толстая)" : "Грамотрицательная (тонкая)")}");
                characteristics.AppendLine($"Размножение: Бинарное деление каждые {20 + (int)data.movementSpeed} минут");
                break;
            case MicrobeType.Virus:
                characteristics.AppendLine("Структура: Неклеточная форма, нуклеокапсид");
                characteristics.AppendLine($"Геном: {(data.hasMembrane ? "ДНК-содержащий" : "РНК-содержащий")}");
                characteristics.AppendLine($"Размер: {data.size * 100:F0} нм");
                break;
            case MicrobeType.Fungus:
                characteristics.AppendLine("Структура: Эукариотическая клетка с ядром");
                characteristics.AppendLine("Клеточная стенка: Хитиновая");
                characteristics.AppendLine($"Форма роста: {(data.hasMembrane ? "Мициальная" : "Дрожжевая")}");
                break;
            case MicrobeType.Parasite:
                characteristics.AppendLine("Структура: Специализированная для паразитизма");
                characteristics.AppendLine($"Органы прикрепления: {data.limbCount} присосок");
                characteristics.AppendLine($"Жизненный цикл: {(data.hasMembrane ? "Сложный со сменой хозяев" : "Простой")}");
                break;
        }
        
        characteristics.AppendLine($"Окраска: {ColorToRussian(data.color)}");
        characteristics.AppendLine($"Подвижность: {(data.movementSpeed > 5 ? "Высокая" : data.movementSpeed > 2 ? "Умеренная" : "Низкая")}");
        
        return characteristics.ToString();
    }

    /// <summary>
    /// Генерация поведения
    /// </summary>
    private string GenerateBehavior(MicrobeData data)
    {
        return data.type switch
        {
            MicrobeType.Bacteria => data.isDangerous 
                ? "Выделяет экзотоксины, вызывает воспалительные реакции. Образует биопленки на поверхностях."
                : "Симбиотическое взаимодействие с хозяином. Конкурирует с патогенами за ресурсы.",
            MicrobeType.Virus => data.isDangerous 
                ? "Агрессивное инфицирование клеток. Быстрая репликация с лизисом хозяина."
                : "Избирательная инфекция ослабленных клеток. Стимуляция иммунного ответа.",
            MicrobeType.Fungus => data.isDangerous 
                ? "Инвазивный рост в тканях. Системное распространение через кровоток."
                : "Сапрофитное разложение органики. Выделение ферментов для пищеварения.",
            MicrobeType.Parasite => data.isDangerous 
                ? "Хроническое паразитирование с истощением хозяина. Механизмы иммунного уклонения."
                : "Взаимовыгодный симбиоз. Обмен метаболитами с хозяином.",
            _ => data.isDangerous ? "Опасное поведение" : "Нейтральное поведение"
        };
    }

    /// <summary>
    /// Генерация среды обитания
    /// </summary>
    private string GenerateHabitat(MicrobeData data)
    {
        return data.type switch
        {
            MicrobeType.Bacteria => data.isDangerous 
                ? "Инфицированные ткани, раны, кровь. Устойчив в больничной среде."
                : "Кишечник, кожа, слизистые оболочки. Часть нормальной микрофлоры.",
            MicrobeType.Virus => data.isDangerous 
                ? "Дыхательные пути, кровь, нервная ткань. Передается воздушно-капельным путем."
                : "Лабораторные культуры, вакцинные штаммы. Контролируемая среда.",
            MicrobeType.Fungus => data.isDangerous 
                ? "Влажные поверхности, органы дыхания. Споры в воздухе и почве."
                : "Пищевые продукты, почва, растительные остатки. Участие в круговороте веществ.",
            MicrobeType.Parasite => data.isDangerous 
                ? "Внутренние органы, кровь, лимфатическая система. Животные-переносчики."
                : "Кишечник, печень, другие органы. Постоянный контакт с хозяином.",
            _ => "Различные среды обитания в зависимости от условий"
        };
    }

    /// <summary>
    /// Конвертация цвета в русский язык
    /// </summary>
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

    /// <summary>
    /// Генерация фактов для записи
    /// </summary>
    private void GenerateFactsForEntry(MicrobeEncyclopediaEntry entry, MicrobeData microbeData)
    {
        entry.auxiliaryFacts[0] = GenerateBasicFact(microbeData);
        entry.auxiliaryFacts[1] = GenerateBehaviorFact(microbeData);
        entry.auxiliaryFacts[2] = GenerateAdvancedFact(microbeData);
    }

    /// <summary>
    /// Генерация базового факта
    /// </summary>
    private string GenerateBasicFact(MicrobeData data)
    {
        string typeInfo = data.GetRussianTypeDescription();
        
        return data.type switch
        {
            MicrobeType.Bacteria => $"Эта {typeInfo.ToLower()} относится к прокариотическим организмам и не имеет ядра. Клеточная стенка содержит пептидогликан.",
            MicrobeType.Virus => $"Этот {typeInfo.ToLower()} является неклеточной формой жизни и может размножаться только в живых клетках.",
            MicrobeType.Fungus => $"Этот {typeInfo.ToLower()} относится к эукариотическим организмам с хитиновой клеточной стенкой.",
            MicrobeType.Parasite => $"Этот {typeInfo.ToLower()} обитает за счет хозяина и может вызывать различные заболевания.",
            _ => $"Этот {typeInfo.ToLower()} микроб относится к классу организмов уровня {data.GetDangerLevel().ToLower()}."
        };
    }

    /// <summary>
    /// Генерация факта о поведении
    /// </summary>
    private string GenerateBehaviorFact(MicrobeData data)
    {
        return data.type switch
        {
            MicrobeType.Bacteria => data.isDangerous 
                ? "Выделяет экзотоксины, которые разрушают клетки хозяина"
                : "Участвует в пищеварении и синтезе витаминов в кишечнике",
            MicrobeType.Virus => data.isDangerous 
                ? "Мутирует быстро, создавая новые штаммы устойчивые к лечению"
                : "Стимулирует иммунную систему, создавая пожизненный иммунитет",
            MicrobeType.Fungus => data.isDangerous 
                ? "Выделяет микотоксины, поражающие печень и почки"
                : "Участвует в разложении органических веществ и ферментации",
            MicrobeType.Parasite => data.isDangerous 
                ? "Маскируется под клетки хозяина, избегая иммунного ответа"
                : "Существует в симбиозе с хозяином, обмениваясь питательными веществами",
            _ => "Активен преимущественно в определенных условиях среды"
        };
    }

    /// <summary>
    /// Генерация продвинутого факта
    /// </summary>
    private string GenerateAdvancedFact(MicrobeData data)
    {
        return data.type switch
        {
            MicrobeType.Bacteria => data.isDangerous 
                ? "Обладает R-плазмидами, передающими устойчивость к антибиотикам"
                : "Способен образовывать эндоспоры, выживая в экстремальных условиях",
            MicrobeType.Virus => data.isDangerous 
                ? "Содержит обратную транскриптазу для интеграции в геном хозяина"
                : "Имеет капсидный белок, распознаваемый иммунной системой",
            MicrobeType.Fungus => data.isDangerous 
                ? "Продукты жизнедеятельности являются гепатотоксичными"
                : "Синтезирует антибиотики, подавляя рост патогенных бактерий",
            MicrobeType.Parasite => data.isDangerous 
                ? "Имеет сложный жизненный цикл со сменой хозяев"
                : "Выделяет ферменты, облегчающие пищеварение хозяина",
            _ => "Требует особые условия для культивирования и исследования"
        };
    }

    /// <summary>
    /// Настройка UI
    /// </summary>
    private void SetupUI()
    {
        if (closeButton != null) closeButton.onClick.AddListener(ToggleEncyclopedia);
        if (prevButton != null) prevButton.onClick.AddListener(ShowPreviousEntry);
        if (nextButton != null) nextButton.onClick.AddListener(ShowNextEntry);
    }

    /// <summary>
    /// Обновление системы микробов
    /// </summary>
    private void UpdateMicrobeSystem()
    {
        // MicrobeSystem будет обновляться вручную
    }
    #endregion

    #region Encyclopedia Management
    /// <summary>
    /// Переключение энциклопедии
    /// </summary>
    public void ToggleEncyclopedia()
    {
        if (encyclopediaPanel != null)
        {
            bool isActive = encyclopediaPanel.activeSelf;
            
            if (!isActive)
            {
                ShowEncyclopedia();
            }
            else
            {
                HideEncyclopedia();
            }
            
            // Воспроизведение звука
            SettingsManager.Instance?.PlayUIClick();
        }
    }

    /// <summary>
    /// Показ энциклопедии
    /// </summary>
    private void ShowEncyclopedia()
    {
        encyclopediaPanel.SetActive(true);
        RefreshDiscoveredEntries();
        
        if (discoveredEntries != null && discoveredEntries.Count > 0)
        {
            currentEntryIndex = 0;
            DisplayCurrentEntry();
        }
        else
        {
            DisplayEmptyState();
        }
    }

    /// <summary>
    /// Скрытие энциклопедии
    /// </summary>
    private void HideEncyclopedia()
    {
        encyclopediaPanel.SetActive(false);
    }

    /// <summary>
    /// Обновление открытых записей
    /// </summary>
    private void RefreshDiscoveredEntries()
    {
        if (entryLookup != null)
        {
            discoveredEntries = entryLookup.Values.Where(e => e.isDiscovered).ToList();
            Logger.Log($"Найдено {discoveredEntries.Count} открытых записей из {entryLookup.Count} всего", "EncyclopediaSystem");
        }
        else
        {
            discoveredEntries = new List<MicrobeEncyclopediaEntry>();
        }
    }

    /// <summary>
    /// Показ предыдущей записи
    /// </summary>
    private void ShowPreviousEntry()
    {
        if (discoveredEntries == null || discoveredEntries.Count <= 1) return;
        
        currentEntryIndex = (currentEntryIndex - 1 + discoveredEntries.Count) % discoveredEntries.Count;
        DisplayCurrentEntry();
    }

    /// <summary>
    /// Показ следующей записи
    /// </summary>
    private void ShowNextEntry()
    {
        if (discoveredEntries == null || discoveredEntries.Count <= 1) return;
        
        currentEntryIndex = (currentEntryIndex + 1) % discoveredEntries.Count;
        DisplayCurrentEntry();
    }

    /// <summary>
    /// Отображение текущей записи
    /// </summary>
    private void DisplayCurrentEntry()
    {
        if (discoveredEntries == null || discoveredEntries.Count == 0) return;
        
        var entry = discoveredEntries[currentEntryIndex];
        if (entry == null) return;
        
        Logger.Log($"Отображаю запись: {entry.microbeName} (индекс: {currentEntryIndex})", "EncyclopediaSystem");
        
        // Левая страница - основная информация
        DisplayMainInfo(entry);
        
        // Правая страница - детальная информация
        DisplayDetailedInfo(entry);
        
        // Обновление навигации
        UpdateNavigation();
    }

    /// <summary>
    /// Отображение основной информации
    /// </summary>
    private void DisplayMainInfo(MicrobeEncyclopediaEntry entry)
    {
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
    }

    /// <summary>
    /// Отображение детальной информации
    /// </summary>
    private void DisplayDetailedInfo(MicrobeEncyclopediaEntry entry)
    {
        if (identificationTips != null) identificationTips.text = entry.identificationTips;
        if (documentRequirements != null) documentRequirements.text = entry.documentRequirements;
        
        // Факты с прогрессом
        DisplayFacts(entry);
        
        // Статистика
        DisplayStatistics(entry);
    }

    /// <summary>
    /// Отображение фактов
    /// </summary>
    private void DisplayFacts(MicrobeEncyclopediaEntry entry)
    {
        for (int i = 0; i < factTexts.Length; i++)
        {
            if (factTexts[i] != null)
            {
                if (i < entry.auxiliaryFacts.Length && entry.factsUnlocked[i])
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
        }
    }

    /// <summary>
    /// Отображение статистики
    /// </summary>
    private void DisplayStatistics(MicrobeEncyclopediaEntry entry)
    {
        if (statisticsText != null)
        {
            statisticsText.text = entry.GetStatistics();
        }
    }

    /// <summary>
    /// Отображение пустого состояния
    /// </summary>
    private void DisplayEmptyState()
    {
        if (microbeName != null) microbeName.text = "Нет данных";
        if (scientificName != null) scientificName.text = "";
        if (microbeType != null) microbeType.text = "";
        if (description != null) description.text = "Микробы не найдены. Проверьте настройки ассетов.";
        if (dangerLevel != null) dangerLevel.text = "";
        if (discoveryStatus != null) discoveryStatus.text = "";
        
        if (identificationTips != null) identificationTips.text = "";
        if (documentRequirements != null) documentRequirements.text = "";
        
        for (int i = 0; i < factTexts.Length; i++)
        {
            if (factTexts[i] != null) factTexts[i].text = "";
        }
        
        if (statisticsText != null) statisticsText.text = "";
        if (pageInfo != null) pageInfo.text = "0 / 0";
        
        if (prevButton != null) prevButton.interactable = false;
        if (nextButton != null) nextButton.interactable = false;
    }

    /// <summary>
    /// Обновление навигации
    /// </summary>
    private void UpdateNavigation()
    {
        if (pageInfo != null)
        {
            pageInfo.text = $"{currentEntryIndex + 1} / {discoveredEntries.Count}";
        }
        
        if (prevButton != null) prevButton.interactable = discoveredEntries.Count > 1;
        if (nextButton != null) nextButton.interactable = discoveredEntries.Count > 1;
    }

    /// <summary>
    /// Получение русского названия типа
    /// </summary>
    private string GetRussianType(MicrobeType type)
    {
        switch (type)
        {
            case MicrobeType.Bacteria: return "Бактериальный";
            case MicrobeType.Virus: return "Вирусный";
            case MicrobeType.Fungus: return "Грибковый";
            case MicrobeType.Parasite: return "Паразитический";
            default: return "Неизвестный";
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Обработка встречи с микробом
    /// </summary>
    public void OnMicrobeEncountered(MicrobeData microbeData, bool wasMistake, bool approved)
    {
        if (!isInitialized) return;
        
        // Используем сгенерированное имя для поиска/создания записи
        string microbeName = !string.IsNullOrEmpty(microbeData.generatedRealName) 
            ? microbeData.generatedRealName 
            : microbeData.realName;
        
        Debug.Log($"OnMicrobeEncountered: microbeName={microbeName}, generatedRealName={microbeData.generatedRealName}, realName={microbeData.realName}");
        
        if (!entryLookup.ContainsKey(microbeName))
        {
            CreateEntryForMicrobe(microbeData);
        }
        
        var entry = entryLookup[microbeName];
        entry.RecordDecision(approved, wasMistake);
        
        Logger.LogEncyclopediaEvent("Встреча с микробом", microbeName);
        
        // Сохранение будет происходить через систему сохранений игры
        // при сохранении игры
    }

    /// <summary>
    /// Получение записи микроба
    /// </summary>
    public MicrobeEncyclopediaEntry GetEntry(string microbeName)
    {
        entryLookup.TryGetValue(microbeName, out MicrobeEncyclopediaEntry entry);
        return entry;
    }

    /// <summary>
    /// Попытка генерации микроба
    /// </summary>
    public MicrobeData TryGenerateMicrobe(int currentDay)
    {
        if (generativeMicrobeTemplates.Count > 0)
        {
            var template = generativeMicrobeTemplates[currentDay % generativeMicrobeTemplates.Count];
            if (template != null)
            {
                var newMicrobe = template.GenerateMicrobeData();
                
                if (!knownMicrobeData.Any(m => m.realName == newMicrobe.realName))
                {
                    knownMicrobeData.Add(newMicrobe);
                    CreateEntryForMicrobe(newMicrobe);
                }
                
                Logger.Log($"Сгенерирован новый микроб: {newMicrobe.realName}", "EncyclopediaSystem");
                return newMicrobe;
            }
        }
        
        return null;
    }

    /// <summary>
    /// Сброс всего прогресса
    /// </summary>
    public void ResetAllProgress()
    {
        Logger.Log("Сброс всего прогресса энциклопедии", "EncyclopediaSystem");
        
        foreach (var entry in entryLookup.Values)
        {
            entry.ResetProgress();
        }
        
        // Перезагрузка микробов
        knownMicrobeData.Clear();
        entryLookup.Clear();
        LoadAllMicrobeData();
        InitializeEntries();
        AutoDiscoverSomeMicrobes();
        
        Logger.Log("Прогресс энциклопедии сброшен", "EncyclopediaSystem");
    }
    #endregion

    #region Save/Load System
    /// <summary>
    /// Сохранение данных энциклопедии в данные сохранения игры
    /// </summary>
    public void SaveEncyclopediaData(ref EncyclopediaSaveData saveData)
    {
        if (saveData == null)
        {
            saveData = new EncyclopediaSaveData();
        }

        saveData.discoveredMicrobes.Clear();
        saveData.discoveryDays.Clear();
        saveData.encounterCounts.Clear();
        saveData.approvalCounts.Clear();
        saveData.rejectionCounts.Clear();
        saveData.mistakeCounts.Clear();
        saveData.unlockedFacts.Clear();

        foreach (var entry in entryLookup.Values)
        {
            saveData.discoveredMicrobes.Add(entry.microbeName);
            saveData.discoveryDays.Add(entry.discoveryDay);
            saveData.encounterCounts.Add(entry.timesEncountered);
            saveData.approvalCounts.Add(entry.timesApproved);
            saveData.rejectionCounts.Add(entry.timesRejected);
            saveData.mistakeCounts.Add(entry.mistakesMade);
            saveData.unlockedFacts.Add(entry.factsUnlocked.ToList());
        }
        
        Logger.LogEncyclopediaEvent("Данные энциклопедии сохранены в сохранение игры");
    }

    /// <summary>
    /// Загрузка данных энциклопедии из данных сохранения игры
    /// </summary>
    public void LoadEncyclopediaData(EncyclopediaSaveData saveData)
    {
        if (saveData == null)
        {
            Logger.LogEncyclopediaEvent("Данные энциклопедии отсутствуют в сохранении");
            return;
        }

        try
        {
            // Восстановление данных
            for (int i = 0; i < saveData.discoveredMicrobes.Count; i++)
            {
                string microbeName = saveData.discoveredMicrobes[i];
                if (entryLookup.ContainsKey(microbeName))
                {
                    var entry = entryLookup[microbeName];
                    entry.isDiscovered = true;
                    entry.discoveryDay = saveData.discoveryDays[i];
                    entry.timesEncountered = saveData.encounterCounts[i];
                    entry.timesApproved = saveData.approvalCounts[i];
                    entry.timesRejected = saveData.rejectionCounts[i];
                    entry.mistakesMade = saveData.mistakeCounts[i];
                    
                    if (i < saveData.unlockedFacts.Count)
                    {
                        var facts = saveData.unlockedFacts[i];
                        for (int j = 0; j < Mathf.Min(facts.Count, entry.factsUnlocked.Length); j++)
                        {
                            entry.factsUnlocked[j] = facts[j];
                        }
                    }
                }
            }
            
            Logger.LogEncyclopediaEvent("Данные энциклопедии загружены из сохранения игры");
        }
        catch (System.Exception e)
        {
            Logger.LogError($"Ошибка загрузки энциклопедии: {e.Message}", "EncyclopediaSystem");
        }
    }

    /// <summary>
    /// Получение данных энциклопедии для сохранения
    /// </summary>
    public EncyclopediaSaveData GetEncyclopediaSaveData()
    {
        EncyclopediaSaveData saveData = new EncyclopediaSaveData();
        SaveEncyclopediaData(ref saveData);
        return saveData;
    }

    /// <summary>
    /// Применение данных энциклопедии из сохранения
    /// </summary>
    public void ApplyEncyclopediaSaveData(EncyclopediaSaveData saveData)
    {
        LoadEncyclopediaData(saveData);
    }
    #endregion
}

/// <summary>
/// Данные сохранения энциклопедии
/// </summary>
[System.Serializable]
public class EncyclopediaSaveData
{
    public List<string> discoveredMicrobes = new List<string>();
    public List<int> discoveryDays = new List<int>();
    public List<int> encounterCounts = new List<int>();
    public List<int> approvalCounts = new List<int>();
    public List<int> rejectionCounts = new List<int>();
    public List<int> mistakeCounts = new List<int>();
    public List<List<bool>> unlockedFacts = new List<List<bool>>();
}
