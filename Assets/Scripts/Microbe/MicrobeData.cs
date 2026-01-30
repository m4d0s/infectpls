using UnityEngine;
using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Строка диалога
/// </summary>
[Serializable]
public class DialogueLine
{
    public string text;
    public DialogueMood mood;
    public float delay = 0f;
    public AudioClip customSound;
}

/// <summary>
/// Настроение диалога
/// </summary>
public enum DialogueMood
{
    Neutral,
    Friendly,
    Nervous,
    Angry,
    Suspicious,
    Happy,
    Sad,
    Evil
}

/// <summary>
/// Тип микроба
/// </summary>
public enum MicrobeType
{
    Bacteria,
    Virus,
    Fungus,
    Parasite
}

[CreateAssetMenu(fileName = "New Microbe", menuName = "Microbe Game/Microbe Type")]
public class MicrobeData : ScriptableObject
{
    [Header("Names")]
    public string scientificName;
    public string realName;
    public string realDNA; // Добавлено для совместимости
    public MicrobeType type = MicrobeType.Bacteria; // Для совместимости
    
    // Для обратной совместимости
    public string microbeName => realName ?? "Unknown";
    
    [Header("Generative Name Lists")]
    public List<string> generativeNamePrefixes = new List<string> { "Микро", "Бакте", "Виро", "Фунго", "Парази" };
    public List<string> generativeNameSuffixes = new List<string> { "трон", "кс", "фил", "тор", "завр" };
    
    [Header("Appearance")]
    public Color color = Color.white;
    public int minLimbCount = 4;
    public int maxLimbCount = 4;
    public bool hasMembrane = true;
    public float scale = 1.0f;
    public float minScale = 0.7f;
    public float maxScale = 1.3f;
    
    [Header("Eye Types")]
    public EyeType normalEyeType = EyeType.Normal;
    
    [Header("Life Parameters")]
    public int minLifeYears = 1;
    public int maxLifeYears = 100;
    public int currentAge = 25;
    public float minMovementSpeed = 1f;
    public float maxMovementSpeed = 100f;
    
    [Header("Photos")]
    public Sprite normalPhoto;
    public List<Sprite> wrongPhotos = new List<Sprite>();
    
    // Для обратной совместимости
    public Sprite passportPhoto => generatedPhoto ?? normalPhoto;
    
    [Header("Document Chances")]
    public float wrongPhotoChance = 0.1f;
    public float wrongLimbChance = 0.1f;
    public float wrongMembraneChance = 0.05f;
    public float abnormalEyeChance = 0.1f;
    public float fakeVaccineChance = 0.1f;
    public float fakeSpecialPassChance = 0.1f;
    
    [Header("Passport Content")]
    public string passportName;
    public string passportID;
    public string passportDNA;
    public string passportBirthDate;
    public int passportLimbCount;
    public bool passportHasMembrane;
    
    // Для обратной совместимости
    public int limbCount => generatedLimbCount > 0 ? generatedLimbCount : passportLimbCount;
    
    [Header("Signature Data")]
    public string dnaSignature; // ДНК сигнатура для документов
    public string nameSignature; // Имя сигнатура для документов
    
    [Header("Vaccine Certificate Content")]
    public string vaccineCertificateTitle = "Справка о вакцинации";
    public string vaccineCertificateText;
    public string vaccineCertificateBirthDate;
    public string vaccineCertificateSignature;
    public string vaccineCertificateIssueDate;
    
    [Header("Special Pass Content")]
    public string specialPassTitle = "Специальный документ безопасности";
    public string specialPassText;
    public string specialPassSignature;
    public string specialPassIssueDate;
    
    [Header("Document Dialogues")]
    public List<DialogueLine> passportDialogues;
    public List<DialogueLine> vaccineDialogues;
    public List<DialogueLine> specialPassDialogues;
    
    [Header("Missing Document Dialogues")]
    public List<DialogueLine> missingVaccineDialogues;
    public List<DialogueLine> missingSpecialPassDialogues;
    
    [Header("Action Dialogues")]
    public List<DialogueLine> approvalDialogues;
    public List<DialogueLine> rejectionDialogues;
    public List<DialogueLine> questionDialogues;
    
    [Header("Gameplay")]
    public int minAttackDamage = 0;
    public int maxAttackDamage = 50;
    public int minHealAmount = 0;
    public int maxHealAmount = 50;
    
    [Header("Facts")]
    [TextArea(3, 5)]
    public string[] facts = new string[3];
    
    [Header("Danger Assessment")]
    [TextArea(3, 5)]
    public string dangerAssessment;
    
    [Header("Required Documents")]
    public bool needsPassport = true;
    public bool needsVaccineCertificate = false;
    public bool needsSpecialPass = false;
    
    [Header("Flags")]
    public bool isDangerous = false;
    public bool hasVaccineCertificate;
    public bool hasSpecialPass;
    public bool hasFakeVaccineCertificate;
    public bool hasFakeSpecialPass;
    
    // Для обратной совместимости
    public bool hasForgedDocuments => hasFakeVaccineCertificate || hasFakeSpecialPass;
    
    [Header("Legacy Compatibility")]
    public bool isTestMicrobe = false;
    [TextArea(3, 10)]
    public string testDescription;
    
    // Generated properties
    public string generatedRealName { get; private set; }
    public EyeType generatedEyeType { get; private set; }
    public int generatedLimbCount { get; private set; }
    public bool generatedHasMembrane { get; private set; }
    public float generatedScale { get; private set; }
    public Sprite generatedPhoto { get; private set; }
    public string generatedBirthDate { get; private set; }
    public float generatedMovementSpeed { get; private set; }
    
    // Для обратной совместимости
    public float movementSpeed => generatedMovementSpeed > 0 ? generatedMovementSpeed : minMovementSpeed;
    public float size => generatedScale > 0 ? generatedScale : scale;
    public bool isAggressive => isDangerous;
    
    public void GenerateMicrobe()
    {
        Debug.Log($"=== GenerateMicrobe начат для {realName} ===");
        
        GenerateName();
        Debug.Log($"После GenerateName: {generatedRealName}");
        
        GenerateEyeType();
        
        // Генерация параметров внешности
        if (UnityEngine.Random.value < wrongLimbChance)
        {
            generatedLimbCount = UnityEngine.Random.Range(1, 21);
        }
        else
        {
            generatedLimbCount = UnityEngine.Random.Range(minLimbCount, maxLimbCount + 1);
        }
        
        if (UnityEngine.Random.value < wrongMembraneChance)
        {
            generatedHasMembrane = !hasMembrane;
        }
        else
        {
            generatedHasMembrane = hasMembrane;
        }
        
        // Gaussian distribution for scale
        float u1 = UnityEngine.Random.value;
        float u2 = UnityEngine.Random.value;
        float randStdNormal = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);
        generatedScale = Mathf.Clamp(scale + randStdNormal * 0.2f, minScale, maxScale);
        
        GeneratePhoto();
        Debug.Log($"После GeneratePhoto: generatedPhoto = {(generatedPhoto != null ? generatedPhoto.name : "NULL")}");
        
        GenerateBirthDate();
        GenerateDNA(); // Добавляем генерацию ДНК
        GenerateMovementSpeed();
        GenerateDocumentFalseness();
        GenerateSignatures();
        GenerateDocumentContent();
        GenerateDialogues(); // Добавляем генерацию диалогов
        GenerateFacts();
        GenerateMissingDocumentDialogues();
        
        Debug.Log($"=== GenerateMicrobe завершен для {generatedRealName} ===");
        Debug.Log($"Фото: {(generatedPhoto != null ? generatedPhoto.name : "NULL")}");
        Debug.Log($"ДНК: {realDNA}");
        Debug.Log($"Диалогов паспорта: {passportDialogues?.Count ?? 0}");
    }
    
    /// <summary>
    /// Генерация ДНК кода
    /// </summary>
    private void GenerateDNA()
    {
        // Генерируем ДНК код на основе типа микроба
        string prefix = type switch
        {
            MicrobeType.Bacteria => "BAC",
            MicrobeType.Virus => "VIR",
            MicrobeType.Fungus => "FUN",
            MicrobeType.Parasite => "PAR",
            _ => "UNK"
        };
        
        // Генерируем случайную числовую часть
        string numbers = $"{UnityEngine.Random.Range(1000, 9999)}-{UnityEngine.Random.Range(100, 999)}";
        
        realDNA = $"{prefix}-{numbers}";
        Debug.Log($"Сгенерировано ДНК: {realDNA}");
    }
    
    /// <summary>
    /// Генерация диалогов из шаблонов
    /// </summary>
    private void GenerateDialogues()
    {
        Debug.Log("GenerateDialogues: проверяем диалоги");
        
        // Генерируем только если диалогов нет
        if (passportDialogues == null || passportDialogues.Count == 0)
        {
            Debug.Log("Генерируем диалоги паспорта");
            passportDialogues = new List<DialogueLine>();
            string[] passportTexts = {
                "Здравствуйте, вот мои документы.",
                "Проверьте мой паспорт, пожалуйста.",
                "Все документы в порядке.",
                "Можете проверить мои данные.",
                "Вот мой паспорт для проверки."
            };
            
            foreach (string text in passportTexts)
            {
                passportDialogues.Add(new DialogueLine 
                { 
                    text = text, 
                    mood = isDangerous ? DialogueMood.Suspicious : DialogueMood.Neutral 
                });
            }
        }
        else
        {
            Debug.Log($"Диалоги паспорта уже есть: {passportDialogues.Count}");
        }
        
        if (vaccineDialogues == null || vaccineDialogues.Count == 0)
        {
            Debug.Log("Генерируем диалоги вакцины");
            vaccineDialogues = new List<DialogueLine>();
            string[] vaccineTexts = {
                "У меня есть справка о вакцинации.",
                "Вот моя вакцинная справка.",
                "Я привит согласно требованиям.",
                "Справка о вакцинации в порядке.",
                "Можете проверить мою прививку."
            };
            
            foreach (string text in vaccineTexts)
            {
                vaccineDialogues.Add(new DialogueLine 
                { 
                    text = text, 
                    mood = isDangerous ? DialogueMood.Nervous : DialogueMood.Neutral 
                });
            }
        }
        else
        {
            Debug.Log($"Диалоги вакцины уже есть: {vaccineDialogues.Count}");
        }
        
        if (specialPassDialogues == null || specialPassDialogues.Count == 0)
        {
            Debug.Log("Генерируем диалоги пропуска");
            specialPassDialogues = new List<DialogueLine>();
            string[] passTexts = {
                "У меня есть специальный пропуск.",
                "Вот мой спецпропуск.",
                "Пропуск оформлен правильно.",
                "Можете проверить мой пропуск.",
                "Специальный пропуск в наличии."
            };
            
            foreach (string text in passTexts)
            {
                specialPassDialogues.Add(new DialogueLine 
                { 
                    text = text, 
                    mood = isDangerous ? DialogueMood.Angry : DialogueMood.Neutral 
                });
            }
        }
        else
        {
            Debug.Log($"Диалоги пропуска уже есть: {specialPassDialogues.Count}");
        }
        
        Debug.Log($"GenerateDialogues: итогово диалогов - паспорт:{passportDialogues.Count}, вакцина:{vaccineDialogues.Count}, пропуск:{specialPassDialogues.Count}");
    }
    
    private void GenerateName()
    {
        if (generativeNamePrefixes.Count > 0 && generativeNameSuffixes.Count > 0)
        {
            string prefix = generativeNamePrefixes[UnityEngine.Random.Range(0, generativeNamePrefixes.Count)];
            string suffix = generativeNameSuffixes[UnityEngine.Random.Range(0, generativeNameSuffixes.Count)];
            generatedRealName = prefix + suffix;
        }
        else
        {
            generatedRealName = realName;
        }
    }
    
    private void GenerateEyeType()
    {
        if (UnityEngine.Random.value < abnormalEyeChance)
        {
            generatedEyeType = (EyeType)UnityEngine.Random.Range(1, System.Enum.GetValues(typeof(EyeType)).Length);
        }
        else
        {
            generatedEyeType = normalEyeType;
        }
    }
    
    private void GeneratePhoto()
    {
        Debug.Log($"GeneratePhoto для {realName}:");
        Debug.Log($"  normalPhoto: {(normalPhoto != null ? normalPhoto.name : "NULL")}");
        Debug.Log($"  wrongPhotos.Count: {wrongPhotos?.Count ?? 0}");
        Debug.Log($"  wrongPhotoChance: {wrongPhotoChance}");
        
        if (UnityEngine.Random.value < wrongPhotoChance && wrongPhotos != null && wrongPhotos.Count > 0)
        {
            generatedPhoto = wrongPhotos[UnityEngine.Random.Range(0, wrongPhotos.Count)];
            Debug.Log($"Выбрано wrongPhoto: {generatedPhoto.name}");
        }
        else
        {
            generatedPhoto = normalPhoto;
            Debug.Log($"Выбрано normalPhoto: {(generatedPhoto != null ? generatedPhoto.name : "NULL")}");
        }
    }
    
    private void GenerateBirthDate()
    {
        // Gaussian distribution for birth date
        float u1 = UnityEngine.Random.value;
        float u2 = UnityEngine.Random.value;
        float randStdNormal = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);
        int age = Mathf.RoundToInt(Mathf.Clamp(currentAge + randStdNormal * 10f, minLifeYears, maxLifeYears));
        int birthYear = 2024 - age;
        generatedBirthDate = $"{UnityEngine.Random.Range(1, 29):D2}.{UnityEngine.Random.Range(1, 13):D2}.{birthYear}";
    }
    
    private void GenerateMovementSpeed()
    {
        // Inverse root function for age-based speed
        float ageFactor = Mathf.Sqrt(1f / (currentAge / 25f));
        generatedMovementSpeed = Mathf.Lerp(minMovementSpeed, maxMovementSpeed, ageFactor);
    }
    
    private void GenerateDocumentFalseness()
    {
        hasFakeVaccineCertificate = UnityEngine.Random.value < fakeVaccineChance;
        hasFakeSpecialPass = UnityEngine.Random.value < fakeSpecialPassChance;
    }
    
    private void GenerateSignatures()
    {
        // Генерация ДНК сигнатуры (используем актуальный ДНК код)
        dnaSignature = realDNA ?? passportDNA ?? "DNA-" + UnityEngine.Random.Range(1000, 9999);
        
        // Генерация имени сигнатуры (используем реальное имя)
        nameSignature = realName ?? generatedRealName ?? "UNKNOWN";
    }
    
    /// <summary>
    /// Генерация контента документов с использованием шаблонов
    /// </summary>
    public void GenerateDocumentContent()
    {
        // Дата выдачи документов (генерируем на день позже чем дата рождения)
        System.DateTime birthDate = System.DateTime.Parse(generatedBirthDate);
        string issueDate = birthDate.AddDays(1).ToString("dd.MM.yyyy");
        
        // Генерация паспортных данных
        passportBirthDate = generatedBirthDate;
        passportHasMembrane = generatedHasMembrane;
        
        // Генерация текста справки о вакцинации с использованием шаблона
        vaccineCertificateBirthDate = generatedBirthDate;
        vaccineCertificateIssueDate = issueDate;
        vaccineCertificateText = GenerateVaccineCertificateText(issueDate);
        
        // Генерация текста специального пропуска с использованием шаблона
        specialPassIssueDate = issueDate;
        specialPassText = GenerateSpecialPassText(issueDate);
    }
    
    /// <summary>
    /// Генерация текста справки о вакцинации на основе шаблона
    /// </summary>
    private string GenerateVaccineCertificateText(string issueDate)
    {
        var template = new System.Text.StringBuilder();
        template.AppendLine("Справка о вакцинации");
        template.AppendLine($"Имя: {nameSignature}");
        template.AppendLine($"Дата рождения: {generatedBirthDate}");
        template.AppendLine($"Научное имя: {scientificName}");
        template.AppendLine($"Дата выдачи: {issueDate}");
        
        // Добавляем характеристики в зависимости от поддельности
        if (hasFakeVaccineCertificate)
        {
            // Поддельная справка - возможны ошибки в данных
            if (UnityEngine.Random.value < 0.5f)
            {
                template.AppendLine($"Тип глаз: {generatedEyeType}");
            }
            if (UnityEngine.Random.value < 0.3f)
            {
                template.AppendLine($"Наличие мембраны: {(generatedHasMembrane ? "Отсутствует" : "Присутствует")}"); // Инвертировано
            }
            if (UnityEngine.Random.value < 0.4f)
            {
                template.AppendLine($"Количество конечностей: {generatedLimbCount + UnityEngine.Random.Range(-2, 3)}"); // Неверное количество
            }
            template.AppendLine($"Статус: Вакцинирован (подделка)");
        }
        else
        {
            // Настоящая справка - точные данные
            template.AppendLine($"Тип глаз: {generatedEyeType}");
            template.AppendLine($"Наличие мембраны: {(generatedHasMembrane ? "Присутствует" : "Отсутствует")}");
            template.AppendLine($"Количество конечностей: {generatedLimbCount}");
            template.AppendLine($"Статус: Вакцинирован");
        }
        
        return template.ToString();
    }
    
    /// <summary>
    /// Генерация текста специального пропуска на основе шаблона
    /// </summary>
    private string GenerateSpecialPassText(string issueDate)
    {
        var template = new System.Text.StringBuilder();
        template.AppendLine("Специальный документ безопасности");
        template.AppendLine($"Выдан: {nameSignature}");
        template.AppendLine($"Дата выдачи: {issueDate}");
        
        if (hasFakeSpecialPass)
        {
            // Поддельный пропуск - возможные расхождения
            template.AppendLine($"Разрешение: {(UnityEngine.Random.value < 0.5f ? "Работа с пищевыми продуктами" : "Доступ к критическим системам")}");
            template.AppendLine($"Статус: Активен (подделка)");
        }
        else
        {
            // Настоящий пропуск - точные данные
            string permission = type switch
            {
                MicrobeType.Bacteria => "Работа с пищевыми продуктами",
                MicrobeType.Virus => "Научные исследования",
                MicrobeType.Fungus => "Экологическая деятельность",
                MicrobeType.Parasite => "Медицинские процедуры",
                _ => "Общая деятельность"
            };
            template.AppendLine($"Разрешение: {permission}");
            template.AppendLine($"Статус: Активен");
        }
        
        return template.ToString();
    }
    
    public void ResetToDefaults()
    {
        scale = 1.0f;
        minLimbCount = 4;
        maxLimbCount = 4;
        hasMembrane = true;
        currentAge = 25;
        minMovementSpeed = 1f;
        maxMovementSpeed = 100f;
        
        // Сброс шансов документов
        wrongPhotoChance = 0.1f;
        wrongLimbChance = 0.1f;
        wrongMembraneChance = 0.05f;
        abnormalEyeChance = 0.1f;
        fakeVaccineChance = 0.1f;
        fakeSpecialPassChance = 0.1f;
    }
    
    public int GetAttackDamage()
    {
        return UnityEngine.Random.Range(minAttackDamage, maxAttackDamage + 1);
    }
    
    public int GetHealAmount()
    {
        return UnityEngine.Random.Range(minHealAmount, maxHealAmount + 1);
    }
    
    public string GetFactForEncounter(int encounterCount)
    {
        int factIndex = (encounterCount - 1) / 4; // ((n+1)^2 - 1) formula simplified
        if (factIndex >= 0 && factIndex < facts.Length && !string.IsNullOrEmpty(facts[factIndex]))
        {
            return facts[factIndex];
        }
        return "Нет дополнительной информации";
    }
    
    // Методы для совместимости
    public bool ValidateData()
    {
        if (string.IsNullOrEmpty(realName))
        {
            Debug.LogWarning("MicrobeData: Имя микроба пустое");
            return false;
        }

        if (string.IsNullOrEmpty(passportDNA) || passportDNA.Length < 4)
        {
            Debug.LogWarning("MicrobeData: Некорректный паспортный DNA");
            return false;
        }

        return true;
    }

    public string GetDangerLevel()
    {
        if (isDangerous) return "Высокий";
        if (hasForgedDocuments) return "Средний";
        return "Низкий";
    }

    public string GetIdentificationTips()
    {
        var tips = new System.Text.StringBuilder();
        
        if (isDangerous)
            tips.AppendLine("⚠️ Опасный микроб - требует особого внимания");
        
        if (hasForgedDocuments)
            tips.AppendLine("🔍 Проверьте документы на подлинность");
        
        if (needsVaccineCertificate)
            tips.AppendLine("💉 Требуется сертификат вакцинации");
        
        if (needsSpecialPass)
            tips.AppendLine("🎫 Нужен специальный пропуск");
        
        if (passportDNA != realDNA && !string.IsNullOrEmpty(realDNA))
            tips.AppendLine("🧬 DNA в паспорте не совпадает с реальным");
        
        return tips.ToString();
    }

    public string GetDocumentRequirements()
    {
        var requirements = new System.Text.StringBuilder();
        
        if (needsPassport)
            requirements.AppendLine("✅ Паспорт обязателен");
        
        if (needsVaccineCertificate)
            requirements.AppendLine("💉 Сертификат вакцинации");
        
        if (needsSpecialPass)
            requirements.AppendLine("🎫 Специальный пропуск");
        
        if (hasForgedDocuments)
            requirements.AppendLine("📄 Дополнительный документ (возможно поддельный)");
        
        return requirements.ToString();
    }

    public string GetRussianTypeDescription()
    {
        switch (type)
        {
            case MicrobeType.Bacteria: return "Бактериальный организм";
            case MicrobeType.Virus: return "Вирусный агент";
            case MicrobeType.Fungus: return "Грибковый микроорганизм";
            case MicrobeType.Parasite: return "Паразитический организм";
            default: return "Неизвестный тип";
        }
    }
    
    /// <summary>
    /// Генерация фактов о микробе
    /// </summary>
    private void GenerateFacts()
    {
        facts = new string[3];
        
        // Базовый факт
        facts[0] = type switch
        {
            MicrobeType.Bacteria => $"Эта {GetRussianTypeDescription().ToLower()} относится к прокариотическим организмам и не имеет ядра. Клеточная стенка содержит пептидогликан.",
            MicrobeType.Virus => $"Этот {GetRussianTypeDescription().ToLower()} является неклеточной формой жизни и может размножаться только в живых клетках.",
            MicrobeType.Fungus => $"Этот {GetRussianTypeDescription().ToLower()} является эукариотическим организмом с клеточной стенкой из хитина.",
            MicrobeType.Parasite => $"Этот {GetRussianTypeDescription().ToLower()} обитает за счёт хозяина и может вызывать различные заболевания.",
            _ => "Этот микроорганизм требует дальнейшего изучения."
        };
        
        // Поведенческий факт
        facts[1] = type switch
        {
            MicrobeType.Bacteria => isDangerous 
                ? "Выделяет токсины, нарушающие работу клеток хозяина"
                : "Участвует в пищеварении и синтезе витаминов",
            MicrobeType.Virus => isDangerous 
                ? "Активно реплицируется в клетках, вызывая их разрушение"
                : "Может оставаться в организме в латентном состоянии",
            MicrobeType.Fungus => isDangerous 
                ? "Вызывает воспалительные реакции и аллергии"
                : "Симбиотически взаимодействует с организмом хозяина",
            MicrobeType.Parasite => isDangerous 
                ? "Имеет сложный жизненный цикл со сменой хозяев"
                : "Выделяет ферменты, облегчающие пищеварение хозяина",
            _ => "Требует особые условия для культивирования и исследования"
        };
        
        // Факт о среде обитания
        facts[2] = type switch
        {
            MicrobeType.Bacteria => "Предпочитает тёплую влажную среду с pH 6.5-7.5",
            MicrobeType.Virus => "Сохраняет активность при температуре 36-37°C",
            MicrobeType.Fungus => "Хорошо развивается в условиях повышенной влажности",
            MicrobeType.Parasite => "Требует наличия промежуточного или окончательного хозяина",
            _ => "Адаптируется к различным условиям окружающей среды"
        };
    }
    
    /// <summary>
    /// Генерация диалогов для отсутствующих документов
    /// </summary>
    private void GenerateMissingDocumentDialogues()
    {
        // Генерируем диалоги отсутствия вакцинного сертификата
        if (missingVaccineDialogues == null || missingVaccineDialogues.Count == 0)
        {
            missingVaccineDialogues = new List<DialogueLine>();
            
            string[] vaccineExcuses = type switch
            {
                MicrobeType.Bacteria => new[]
                {
                    "Я только что приехал, не успел сделать прививку.",
                    "У меня медицинский отвод от вакцинации.",
                    "Потерял справку, нужно время на восстановление.",
                    "Вакцина у меня есть, но она дома.",
                    "Я против прививок по религиозным убеждениям."
                },
                MicrobeType.Virus => new[]
                {
                    "Я вирус, мне не нужны прививки.",
                    "Вакцина против меня ещё не изобретена.",
                    "Я постоянно мутирую, вакцина не действует.",
                    "Прививка сделана, но я всё равно прошёл.",
                    "Я в инкубационном периоде, не contagious."
                },
                MicrobeType.Fungus => new[]
                {
                    "Я грибок, мне не нужна вакцинация.",
                    "У меня природный иммунитет ко всему.",
                    "Противогрибковые препараты лучше вакцины.",
                    "Я симбионт, а не патоген.",
                    "Медицинская справка у проверяющего."
                },
                MicrobeType.Parasite => new[]
                {
                    "Я паразит, живу за счёт хозяина.",
                    "Вакцинация бесполезна против меня.",
                    "Я слишком мал для вакцинации.",
                    "У меня иммунитет к вакцинам.",
                    "Я в стадии ремиссии, не опасен."
                },
                _ => new[]
                {
                    "У меня нет справки о вакцинации.",
                    "Я не успел сделать прививку.",
                    "Потерял медицинские документы.",
                    "Имею медицинский отвод.",
                    "Вакцинация не требуется."
                }
            };
            
            foreach (var excuse in vaccineExcuses)
            {
                missingVaccineDialogues.Add(new DialogueLine 
                { 
                    text = excuse, 
                    mood = isDangerous ? DialogueMood.Suspicious : DialogueMood.Neutral 
                });
            }
        }
        
        // Генерируем диалоги отсутствия спецпропуска
        if (missingSpecialPassDialogues == null || missingSpecialPassDialogues.Count == 0)
        {
            missingSpecialPassDialogues = new List<DialogueLine>();
            
            string[] passExcuses = type switch
            {
                MicrobeType.Bacteria => new[]
                {
                    "Я обычный гражданин, спецпропуск не нужен.",
                    "Пропуск на оформлении, ждите 2-3 дня.",
                    "У меня разрешение на временное пребывание.",
                    "Я работаю в другой организации.",
                    "Спецпропуск утерян, заявляю об этом."
                },
                MicrobeType.Virus => new[]
                {
                    "Я вирус, мне не нужен пропуск.",
                    "Прохожу по специальному разрешению.",
                    "Я в карантине, пропуск не требуется.",
                    "Документы на проверке в лаборатории.",
                    "Я слишком мал для пропуска."
                },
                MicrobeType.Fungus => new[]
                {
                    "Я грибок, расту где хочу.",
                    "Пропуск не нужен для грибов.",
                    "Я часть экосистемы, не гражданин.",
                    "У меня природное право на жизнь.",
                    "Пропуск съел слизень."
                },
                MicrobeType.Parasite => new[]
                {
                    "Я живу за счёт хозяина, пропуск не нужен.",
                    "Хозяин имеет пропуск, я с ним.",
                    "Я паразит, не подчиняюсь законам.",
                    "Нахожусь внутри организма, пропуск не виден.",
                    "Документы утеряны в пищеварительной системе."
                },
                _ => new[]
                {
                    "У меня нет специального пропуска.",
                    "Пропуск на оформлении.",
                    "Я не знаю что такое спецпропуск.",
                    "Документы у проверяющего.",
                    "Пропуск не требуется для моей работы."
                }
            };
            
            foreach (var excuse in passExcuses)
            {
                missingSpecialPassDialogues.Add(new DialogueLine 
                { 
                    text = excuse, 
                    mood = isDangerous ? DialogueMood.Nervous : DialogueMood.Neutral 
                });
            }
        }
    }

    #if UNITY_EDITOR
    [ContextMenu("Clear All Data")]
    public void ClearAllData()
    {
        ResetToDefaults();
        
        // Очистка списков
        if (passportDialogues != null)
            passportDialogues.Clear();
        if (vaccineDialogues != null)
            vaccineDialogues.Clear();
        if (specialPassDialogues != null)
            specialPassDialogues.Clear();
        if (approvalDialogues != null)
            approvalDialogues.Clear();
        if (rejectionDialogues != null)
            rejectionDialogues.Clear();
        if (questionDialogues != null)
            questionDialogues.Clear();
        
        // Очистка генерированных данных
        realName = "";
        scientificName = "";
        
        EditorUtility.SetDirty(this);
        Debug.Log("Все данные MicrobeData очищены");
    }
    #endif
}

public enum EyeType
{
    Normal,
    Narrowed,
    Red
}
