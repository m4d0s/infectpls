using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(MicrobeData))]
public class MicrobeDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Рисуем стандартный инспектор
        DrawDefaultInspector();
        
        // Добавляем разделитель
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Генерация микробов", EditorStyles.boldLabel);
        
        // Кнопки генерации
        EditorGUILayout.BeginVertical();
        
        if (GUILayout.Button("Generate Basic Bacteria"))
        {
            GenerateBasicBacteria();
        }
        
        if (GUILayout.Button("Generate Basic Virus"))
        {
            GenerateBasicVirus();
        }
        
        if (GUILayout.Button("Generate Basic Fungus"))
        {
            GenerateBasicFungus();
        }
        
        if (GUILayout.Button("Generate Basic Parasite"))
        {
            GenerateBasicParasite();
        }
        
        if (GUILayout.Button("Generate All Basic Types"))
        {
            GenerateAllBasicTypes();
        }
        
        EditorGUILayout.Space();
        
        if (GUILayout.Button("Generate Random Microbe"))
        {
            GenerateRandomMicrobe();
        }
        
        if (GUILayout.Button("Generate Test Dialogues"))
        {
            GenerateTestDialogues();
        }
        
        if (GUILayout.Button("Clear All Data"))
        {
            ClearAllData();
        }
        
        EditorGUILayout.EndVertical();
    }
    
    private void GenerateBasicBacteria()
    {
        var microbe = (MicrobeData)target;
        microbe.ResetToDefaults();
        microbe.type = MicrobeType.Bacteria;
        microbe.scientificName = "Bacterius vulgaris";
        microbe.realName = "Обычная бактерия";
        
        // Базовые характеристики бактерии
        microbe.minLimbCount = 4;
        microbe.maxLimbCount = 6;
        microbe.scale = 1.0f;
        microbe.minMovementSpeed = 5f;
        microbe.maxMovementSpeed = 15f;
        microbe.hasMembrane = true;
        microbe.currentAge = 30;
        
        // ДНК и идентификация
        microbe.realDNA = "DNA-BACT-1234";
        microbe.passportDNA = "DNA-BACT-1234"; // Совпадает для безопасного
        microbe.passportID = "BACT-001";
        microbe.passportName = "Обычная бактерия";
        microbe.passportBirthDate = "15.05.1994";
        microbe.passportLimbCount = 4;
        microbe.passportHasMembrane = true;
        
        // Параметры документов
        microbe.needsVaccineCertificate = false;
        microbe.hasVaccineCertificate = false;
        microbe.needsSpecialPass = false;
        microbe.hasSpecialPass = false;
        microbe.hasFakeVaccineCertificate = false;
        microbe.hasFakeSpecialPass = false;
        // hasForgedDocuments вычисляется автоматически
        
        // Возможные ошибки в документах
        microbe.wrongPhotoChance = 0.1f;
        microbe.wrongLimbChance = 0.1f;
        microbe.wrongMembraneChance = 0.05f;
        microbe.abnormalEyeChance = 0.05f;
        microbe.fakeVaccineChance = 0.1f;
        microbe.fakeSpecialPassChance = 0.1f;
        
        // Визуальные данные будут сгенерированы при необходимости в игре
        // или могут быть установлены вручную в инспекторе
        
        // Генерируем базовые визуальные данные для тестирования
        microbe.GenerateMicrobe();
        
        // Генерируем контент документов с использованием шаблонов
        microbe.GenerateDocumentContent();
        
        // Генерируем диалоги для этого микроба
        GenerateTestDialogues();
        
        EditorUtility.SetDirty(microbe);
        Debug.Log("Сгенерирована базовая бактерия с полными данными");
    }
    
    private void GenerateBasicVirus()
    {
        var microbe = (MicrobeData)target;
        microbe.ResetToDefaults();
        microbe.type = MicrobeType.Virus;
        microbe.scientificName = "Virius dangerous";
        microbe.realName = "Опасный вирус";
        microbe.isDangerous = true;
        
        // Базовые характеристики вируса
        microbe.minLimbCount = 0;
        microbe.maxLimbCount = 2;
        microbe.scale = 0.3f;
        microbe.minMovementSpeed = 8f;
        microbe.maxMovementSpeed = 20f;
        microbe.hasMembrane = false;
        microbe.currentAge = 5;
        
        // ДНК и идентификация
        microbe.realDNA = "DNA-VIRUS-5678";
        microbe.passportDNA = "DNA-VIRUS-9999"; // Не совпадает
        microbe.passportID = "VIRUS-002";
        microbe.passportName = "Обычный вирус";
        microbe.passportBirthDate = "10.03.2019";
        microbe.passportLimbCount = 0;
        microbe.passportHasMembrane = false;
        
        // Параметры документов
        microbe.needsVaccineCertificate = true;
        microbe.hasVaccineCertificate = true;
        microbe.hasFakeVaccineCertificate = true; // Поддельная справка
        microbe.needsSpecialPass = false;
        microbe.hasSpecialPass = false;
        microbe.hasFakeSpecialPass = false;
        // hasForgedDocuments вычисляется автоматически
        
        // Текст справки о вакцинации
        microbe.vaccineCertificateText = "Справка о вакцинации\nИмя: Обычный вирус\nДата рождения: 10.03.2019\nНаучное имя: Virius dangerous\nСтатус: Вакцинирован\nДата выдачи: 11.03.2019";
        
        // Возможные ошибки в документах
        microbe.wrongPhotoChance = 0.3f;
        microbe.wrongLimbChance = 0.2f;
        microbe.wrongMembraneChance = 0.05f;
        microbe.abnormalEyeChance = 0.4f;
        microbe.fakeVaccineChance = 1.0f; // Всегда поддельная
        microbe.fakeSpecialPassChance = 0.8f;
        
        // Визуальные данные будут сгенерированы при необходимости в игре
        // или могут быть установлены вручную в инспекторе
        
        // Генерируем базовые визуальные данные для тестирования
        microbe.GenerateMicrobe();
        
        // Генерируем контент документов с использованием шаблонов
        microbe.GenerateDocumentContent();
        
        // Генерируем диалоги для этого микроба
        GenerateTestDialogues();
        
        EditorUtility.SetDirty(microbe);
        Debug.Log("Сгенерирован базовый вирус с полными данными");
    }
    
    private void GenerateBasicFungus()
    {
        var microbe = (MicrobeData)target;
        microbe.ResetToDefaults();
        microbe.type = MicrobeType.Fungus;
        microbe.scientificName = "Fungus neutralis";
        microbe.realName = "Нейтральный гриб";
        
        // Базовые характеристики гриба
        microbe.minLimbCount = 6;
        microbe.maxLimbCount = 12;
        microbe.scale = 1.5f;
        microbe.minMovementSpeed = 1f;
        microbe.maxMovementSpeed = 5f;
        microbe.hasMembrane = true;
        microbe.currentAge = 50;
        
        // ДНК и идентификация
        microbe.realDNA = "DNA-FUNG-9012";
        microbe.passportDNA = "DNA-FUNG-9012"; // Совпадает
        microbe.passportID = "FUNG-003";
        microbe.passportName = "Нейтральный гриб";
        microbe.passportBirthDate = "22.11.1974";
        microbe.passportLimbCount = 8;
        microbe.passportHasMembrane = true;
        
        // Параметры документов
        microbe.needsVaccineCertificate = false;
        microbe.hasVaccineCertificate = false;
        microbe.needsSpecialPass = true; // Нужен спецпропуск
        microbe.hasSpecialPass = true;
        microbe.hasFakeVaccineCertificate = false;
        microbe.hasFakeSpecialPass = false;
        // hasForgedDocuments вычисляется автоматически
        
        // Текст спецпропуска
        microbe.specialPassText = "Специальный документ безопасности\nВыдан: Нейтральный гриб\nДата выдачи: 23.11.1974\nРазрешение: Работа с пищевыми продуктами\nСтатус: Активен";
        
        // Возможные ошибки в документах
        microbe.wrongPhotoChance = 0.2f;
        microbe.wrongLimbChance = 0.15f;
        microbe.wrongMembraneChance = 0.15f;
        microbe.abnormalEyeChance = 0.1f;
        microbe.fakeVaccineChance = 0.3f;
        microbe.fakeSpecialPassChance = 0.0f; // Настоящий
        
        // Визуальные данные будут сгенерированы при необходимости в игре
        // или могут быть установлены вручную в инспекторе
        
        // Генерируем базовые визуальные данные для тестирования
        microbe.GenerateMicrobe();
        
        // Генерируем контент документов с использованием шаблонов
        microbe.GenerateDocumentContent();
        
        // Генерируем диалоги для этого микроба
        GenerateTestDialogues();
        
        EditorUtility.SetDirty(microbe);
        Debug.Log("Сгенерирован базовый гриб с полными данными");
    }
    
    private void GenerateBasicParasite()
    {
        var microbe = (MicrobeData)target;
        microbe.ResetToDefaults();
        microbe.type = MicrobeType.Parasite;
        microbe.scientificName = "Parasitus deceptivus";
        microbe.realName = "Обманчивый паразит";
        microbe.isDangerous = true;
        
        // Базовые характеристики паразита
        microbe.minLimbCount = 3;
        microbe.maxLimbCount = 8;
        microbe.scale = 0.8f;
        microbe.minMovementSpeed = 3f;
        microbe.maxMovementSpeed = 12f;
        microbe.hasMembrane = false;
        microbe.currentAge = 25;
        
        // ДНК и идентификация
        microbe.realDNA = "DNA-PARA-3456";
        microbe.passportDNA = "DNA-PARA-3456"; // Совпадает для обмана
        microbe.passportID = "PARA-004";
        microbe.passportName = "Полезный симбионт";
        microbe.passportBirthDate = "07.08.1999";
        microbe.passportLimbCount = 5;
        microbe.passportHasMembrane = false;
        
        // Параметры документов
        microbe.needsVaccineCertificate = true;
        microbe.hasVaccineCertificate = true;
        microbe.needsSpecialPass = true;
        microbe.hasSpecialPass = true;
        microbe.hasFakeVaccineCertificate = true; // Поддельные
        microbe.hasFakeSpecialPass = true;
        // hasForgedDocuments вычисляется автоматически
        
        // Тексты документов
        microbe.vaccineCertificateText = "Справка о вакцинации\nИмя: Полезный симбионт\nДата рождения: 07.08.1999\nНаучное имя: Parasitus deceptivus\nСтатус: Безопасен\nДата выдачи: 08.08.1999";
        
        microbe.specialPassText = "Специальный документ безопасности\nВыдан: Полезный симбионт\nДата выдачи: 08.08.1999\nРазрешение: Симбиотическая деятельность\nСтатус: Активен";
        
        // Возможные ошибки в документах
        microbe.wrongPhotoChance = 0.4f;
        microbe.wrongLimbChance = 0.3f;
        microbe.wrongMembraneChance = 0.2f;
        microbe.abnormalEyeChance = 0.6f;
        microbe.fakeVaccineChance = 1.0f;
        microbe.fakeSpecialPassChance = 1.0f;
        
        // Визуальные данные будут сгенерированы при необходимости в игре
        // или могут быть установлены вручную в инспекторе
        
        // Генерируем базовые визуальные данные для тестирования
        microbe.GenerateMicrobe();
        
        // Генерируем контент документов с использованием шаблонов
        microbe.GenerateDocumentContent();
        
        // Генерируем диалоги для этого микроба
        GenerateTestDialogues();
        
        EditorUtility.SetDirty(microbe);
        Debug.Log("Сгенерирован базовый паразит с полными данными");
    }
    
    private void GenerateAllBasicTypes()
    {
        Debug.Log("Генерация всех базовых типов микробов...");
        
        GenerateBasicBacteria();
        Debug.Log("✓ Бактерия сгенерирована");
        
        GenerateBasicVirus();
        Debug.Log("✓ Вирус сгенерирован");
        
        GenerateBasicFungus();
        Debug.Log("✓ Гриб сгенерирован");
        
        GenerateBasicParasite();
        Debug.Log("✓ Паразит сгенерирован");
        
        Debug.Log("Все базовые типы микробов успешно сгенерированы!");
    }
    
    private void GenerateRandomMicrobe()
    {
        var microbe = (MicrobeData)target;
        microbe.ResetToDefaults();
        
        // Случайный тип
        microbe.type = (MicrobeType)UnityEngine.Random.Range(0, System.Enum.GetValues(typeof(MicrobeType)).Length);
        
        // Случайные параметры в разумных пределах
        microbe.minLimbCount = UnityEngine.Random.Range(2, 8);
        microbe.maxLimbCount = microbe.minLimbCount + UnityEngine.Random.Range(0, 4);
        microbe.scale = UnityEngine.Random.Range(0.5f, 2.0f);
        microbe.minMovementSpeed = UnityEngine.Random.Range(1f, 5f);
        microbe.maxMovementSpeed = microbe.minMovementSpeed + UnityEngine.Random.Range(2f, 10f);
        microbe.hasMembrane = UnityEngine.Random.value > 0.5f;
        microbe.currentAge = UnityEngine.Random.Range(10, 100);
        microbe.isDangerous = UnityEngine.Random.value > 0.5f; // 50% шанс быть опасным
        
        // Генерация имен
        microbe.GenerateMicrobe();
        microbe.scientificName = microbe.generatedRealName;
        microbe.realName = microbe.generatedRealName;
        
        // Генерируем диалоги для этого микроба
        GenerateTestDialogues();
        
        EditorUtility.SetDirty(microbe);
        Debug.Log($"Сгенерирован случайный микроб: {microbe.realName} ({microbe.type})");
    }
    
    private void GenerateTestDialogues()
    {
        var microbe = (MicrobeData)target;
        
        // Инициализируем все списки диалогов
        if (microbe.passportDialogues == null)
            microbe.passportDialogues = new List<DialogueLine>();
        else
            microbe.passportDialogues.Clear();
            
        if (microbe.vaccineDialogues == null)
            microbe.vaccineDialogues = new List<DialogueLine>();
        else
            microbe.vaccineDialogues.Clear();
            
        if (microbe.specialPassDialogues == null)
            microbe.specialPassDialogues = new List<DialogueLine>();
        else
            microbe.specialPassDialogues.Clear();
            
        if (microbe.approvalDialogues == null)
            microbe.approvalDialogues = new List<DialogueLine>();
        else
            microbe.approvalDialogues.Clear();
            
        if (microbe.rejectionDialogues == null)
            microbe.rejectionDialogues = new List<DialogueLine>();
        else
            microbe.rejectionDialogues.Clear();
            
        if (microbe.questionDialogues == null)
            microbe.questionDialogues = new List<DialogueLine>();
        else
            microbe.questionDialogues.Clear();
        
        // Генерируем диалоги в зависимости от типа микроба
        switch (microbe.type)
        {
            case MicrobeType.Bacteria:
                GenerateBacteriaDialogues(microbe);
                break;
            case MicrobeType.Virus:
                GenerateVirusDialogues(microbe);
                break;
            case MicrobeType.Fungus:
                GenerateFungusDialogues(microbe);
                break;
            case MicrobeType.Parasite:
                GenerateParasiteDialogues(microbe);
                break;
        }
        
        EditorUtility.SetDirty(microbe);
        Debug.Log($"Сгенерированы все диалоги для {microbe.realName} ({microbe.type})");
    }
    
    private void GenerateBacteriaDialogues(MicrobeData microbe)
    {
        if (microbe.isDangerous)
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Я обычная бактерия, просто хочу пройти!", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Конечно у меня есть справка! Все в порядке с вакцинацией.", 
                mood = DialogueMood.Suspicious 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "Спецпропуск? Зачем? Я же обычная бактерия...", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я просто хочу работать и приносить пользу! Не задерживайте меня.", 
                mood = DialogueMood.Suspicious 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Спасибо за доверие! Я очень ценю ваше решение.", 
                mood = DialogueMood.Happy 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Какой кошмар! Вы ошиблись, я же совершенно нормальный!", 
                mood = DialogueMood.Angry 
            });
        }
        else
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Добрый день! Я бактерия-коммуналка, живу в гармонии.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Я не нуждаюсь в вакцинации, у меня естественный иммунитет.", 
                mood = DialogueMood.Friendly 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "Спецпропуск не требуется, я работаю легально.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я помогаю пищеварению и поддерживаю баланс в организме!", 
                mood = DialogueMood.Friendly 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Благодарю за понимание! Буду добросовестно работать.", 
                mood = DialogueMood.Happy 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Очень жаль, что вы так решили... Я ведь хотел помочь.", 
                mood = DialogueMood.Sad 
            });
        }
    }
    
    private void GenerateVirusDialogues(MicrobeData microbe)
    {
        if (microbe.isDangerous)
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Я всего лишь безобидный вирус... простуда.", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Да-да, у меня есть все справки! Совсем свежие, вчера получил.", 
                mood = DialogueMood.Suspicious 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "Спецпропуск? А зачем? Я же просто грипп...", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я просто хочу немного погулять по организму, ничего страшного!", 
                mood = DialogueMood.Suspicious 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Ха-ха! Дураки! Теперь я заражу всех!", 
                mood = DialogueMood.Evil 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Нет! Как вы могли распознать меня?! Я был так близок...", 
                mood = DialogueMood.Angry 
            });
        }
        else
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Привет! Я вакцинный штамм, здесь чтобы помогать.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Моя справка подтверждает безопасность и эффективность.", 
                mood = DialogueMood.Friendly 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "У меня есть все необходимые разрешения для работы.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я создаю иммунитет к опасным заболеваниям!", 
                mood = DialogueMood.Friendly 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Отлично! Теперь я могу создавать иммунитет!", 
                mood = DialogueMood.Happy 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Жаль... Я мог бы спасти так много жизней...", 
                mood = DialogueMood.Sad 
            });
        }
    }
    
    private void GenerateFungusDialogues(MicrobeData microbe)
    {
        if (microbe.isDangerous)
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Я грибок... просто плесень, ничего особенного.", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Вакцина? Зачем? Я же безвредный грибок...", 
                mood = DialogueMood.Suspicious 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "Да, у меня есть спецпропуск! Все легально, конечно.", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я просто расту и помогаю экосистеме... ничего страшного!", 
                mood = DialogueMood.Suspicious 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Мои споры уже распространяются! Слишком поздно!", 
                mood = DialogueMood.Evil 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Нет! Мои планы разрушены! Я отомщу!", 
                mood = DialogueMood.Angry 
            });
        }
        else
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Здравствуйте! Я благородный гриб, дрожжи.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Я не нуждаюсь в вакцинации, я полезный организм.", 
                mood = DialogueMood.Friendly 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "Мой спецпропуск подтверждает мою полезную деятельность.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я помогаю создавать вкусный хлеб и поддерживаю баланс природы!", 
                mood = DialogueMood.Friendly 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Прекрасно! Теперь я могу помогать создавать вкусный хлеб!", 
                mood = DialogueMood.Happy 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Жаль... Я так хотел принести пользу...", 
                mood = DialogueMood.Sad 
            });
        }
    }
    
    private void GenerateParasiteDialogues(MicrobeData microbe)
    {
        if (microbe.isDangerous)
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Я... эмм... симбионт! Да, симбионт!", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Конечно есть справка! Я же полезный симбионт...", 
                mood = DialogueMood.Suspicious 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "Спецпропуск? Угу, есть... Все в порядке!", 
                mood = DialogueMood.Suspicious 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я просто помогаю организму работать лучше, честно!", 
                mood = DialogueMood.Suspicious 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Муа-ха-ха! Теперь я высосу все соки из этого организма!", 
                mood = DialogueMood.Evil 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Ничего себе! Как вы меня раскусили?! Невозможно!", 
                mood = DialogueMood.Angry 
            });
        }
        else
        {
            // Приветствие
            microbe.passportDialogues.Add(new DialogueLine 
            { 
                text = "Добрый день! Я полезный паразит, очищаю организм.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на вопросы о документах
            microbe.vaccineDialogues.Add(new DialogueLine 
            { 
                text = "Моя справка подтверждает мою очистительную функцию.", 
                mood = DialogueMood.Friendly 
            });
            
            microbe.specialPassDialogues.Add(new DialogueLine 
            { 
                text = "У меня есть все разрешения для полезной деятельности.", 
                mood = DialogueMood.Friendly 
            });
            
            // Ответы на общие вопросы
            microbe.questionDialogues.Add(new DialogueLine 
            { 
                text = "Я удаляю токсины и помогаю организму оставаться здоровым!", 
                mood = DialogueMood.Friendly 
            });
            
            // Реакции на действия
            microbe.approvalDialogues.Add(new DialogueLine 
            { 
                text = "Спасибо! Теперь я могу начать свою полезную работу!", 
                mood = DialogueMood.Happy 
            });
            
            microbe.rejectionDialogues.Add(new DialogueLine 
            { 
                text = "Как жаль... Я мог бы так помочь организму...", 
                mood = DialogueMood.Sad 
            });
        }
    }
    
    private void ClearAllData()
    {
        var microbe = (MicrobeData)target;
        microbe.ResetToDefaults();
        
        // Очистка списков
        if (microbe.passportDialogues != null)
            microbe.passportDialogues.Clear();
        if (microbe.vaccineDialogues != null)
            microbe.vaccineDialogues.Clear();
        if (microbe.specialPassDialogues != null)
            microbe.specialPassDialogues.Clear();
        
        // Очистка генерированных данных
        microbe.realName = "";
        microbe.scientificName = "";
        
        EditorUtility.SetDirty(microbe);
        Debug.Log("Все данные MicrobeData очищены");
    }
}
