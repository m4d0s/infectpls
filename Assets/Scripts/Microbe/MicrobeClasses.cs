using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// Классы микробов для энциклопедии
public static class MicrobeClasses
{
    // === КЛАСС 1: ОСНОВНЫЕ БАКТЕРИИ ===
    public static class BasicBacteria
    {
        public static string ClassName = "Основные Бактерии";
        public static string Description = "Наиболее распространенные виды бактерий, встречающиеся в повседневной жизни";
        public static MicrobeType Type = MicrobeType.Bacteria;
        public static bool IsDangerous = false;
        public static bool NeedsPassport = true;
        public static bool NeedsVaccine = false;
        public static bool NeedsSpecialPass = false;
        
        public static string GetRandomName()
        {
            var names = new string[] { "Streptococcus", "Staphylococcus", "E.coli", "Salmonella", "Bacillus" };
            return names[UnityEngine.Random.Range(0, names.Length)];
        }
        
        public static Color GetRandomColor()
        {
            var colors = new Color[] { Color.green, Color.yellow, Color.cyan };
            return colors[UnityEngine.Random.Range(0, colors.Length)];
        }
    }
    
    // === КЛАСС 2: ОПАСНЫЕ ВИРУСЫ ===
    public static class DangerousViruses
    {
        public static string ClassName = "Опасные Вирусы";
        public static string Description = "Высококонтагиозные вирусы требующие особой осторожности и дополнительных документов";
        public static MicrobeType Type = MicrobeType.Virus;
        public static bool IsDangerous = true;
        public static bool NeedsPassport = true;
        public static bool NeedsVaccine = true;
        public static bool NeedsSpecialPass = false;
        
        public static string GetRandomName()
        {
            var names = new string[] { "Coronavirus", "Influenza", "Ebola", "HIV", "Hepatitis" };
            return names[UnityEngine.Random.Range(0, names.Length)];
        }
        
        public static Color GetRandomColor()
        {
            var colors = new Color[] { Color.red, Color.magenta, new Color(1f, 0.5f, 0f, 1f) };
            return colors[UnityEngine.Random.Range(0, colors.Length)];
        }
    }
    
    // === КЛАСС 3: СИМБИОТИЧЕСКИЕ ГРИБКИ ===
    public static class SymbioticFungi
    {
        public static string ClassName = "Симбиотические Грибки";
        public static string Description = "Безопасные грибки, часто вступающие в симбиоз с другими организмами";
        public static MicrobeType Type = MicrobeType.Fungus;
        public static bool IsDangerous = false;
        public static bool NeedsPassport = true;
        public static bool NeedsVaccine = false;
        public static bool NeedsSpecialPass = false;
        
        public static string GetRandomName()
        {
            var names = new string[] { "Candida", "Aspergillus", "Penicillium", "Cladosporium", "Alternaria" };
            return names[UnityEngine.Random.Range(0, names.Length)];
        }
        
        public static Color GetRandomColor()
        {
            var colors = new Color[] { 
                new Color(0.8f, 0.6f, 0.4f, 1f), // Brown
                new Color(0.6f, 0.4f, 0.2f, 1f), // Dark brown
                new Color(0.9f, 0.7f, 0.5f, 1f)  // Light brown
            };
            return colors[UnityEngine.Random.Range(0, colors.Length)];
        }
    }
    
    // === КЛАСС 4: ПАРАЗИТИЧЕСКИЕ МИКРООРГАНИЗМЫ ===
    public static class ParasiticMicrobes
    {
        public static string ClassName = "Паразитические Микроорганизмы";
        public static string Description = "Организмы живущие за счет хозяина, часто требуют специальных пропусков";
        public static MicrobeType Type = MicrobeType.Parasite;
        public static bool IsDangerous = true;
        public static bool NeedsPassport = true;
        public static bool NeedsVaccine = true;
        public static bool NeedsSpecialPass = true;
        
        public static string GetRandomName()
        {
            var names = new string[] { "Plasmodium", "Trypanosoma", "Leishmania", "Giardia", "Toxoplasma" };
            return names[UnityEngine.Random.Range(0, names.Length)];
        }
        
        public static Color GetRandomColor()
        {
            var colors = new Color[] { Color.gray, new Color(0.3f, 0.3f, 0.3f, 1f), new Color(0.6f, 0.6f, 0.6f, 1f) };
            return colors[UnityEngine.Random.Range(0, colors.Length)];
        }
    }
    
    // === КЛАСС 5: ГЕНЕТИЧЕСКИ МОДИФИЦИРОВАННЫЕ МИКРОБЫ ===
    public static class GeneticallyModifiedMicrobes
    {
        public static string ClassName = "Генетически Модифицированные Микробы";
        public static string Description = "Лабораторные микробы с измененными свойствами, требуют особых документов";
        public static MicrobeType Type = MicrobeType.Bacteria; // Может быть любым
        public static bool IsDangerous = false; // Зависит от модификации
        public static bool NeedsPassport = true;
        public static bool NeedsVaccine = false;
        public static bool NeedsSpecialPass = true;
        
        public static string GetRandomName()
        {
            var prefixes = new string[] { "GMO-", "Bio-", "Nano-", "Syntho-", "Modi-" };
            var bases = new string[] { "Streptococcus", "E.coli", "Bacillus", "Staphylococcus", "Pseudomonas" };
            return prefixes[UnityEngine.Random.Range(0, prefixes.Length)] + bases[UnityEngine.Random.Range(0, bases.Length)];
        }
        
        public static Color GetRandomColor()
        {
            // Неоновые цвета для ГМО
            var colors = new Color[] { 
                new Color(0f, 1f, 1f, 1f), // Cyan
                new Color(1f, 0f, 1f, 1f), // Magenta
                new Color(1f, 1f, 0f, 1f), // Yellow
                new Color(0f, 1f, 1f, 1f)  // Lime
            };
            return colors[UnityEngine.Random.Range(0, colors.Length)];
        }
        
        public static MicrobeType GetRandomType()
        {
            return (MicrobeType)UnityEngine.Random.Range(0, 4);
        }
    }
    
    // === ПОЛУЧЕНИЕ СЛУЧАЙНОГО КЛАССА ===
    public static class RandomClassSelector
    {
        public static MicrobeData CreateMicrobeFromClass(int classIndex)
        {
            var microbe = ScriptableObject.CreateInstance<MicrobeData>();
            
            switch (classIndex)
            {
                case 0:
                    CreateBasicBacteria(microbe);
                    break;
                case 1:
                    CreateDangerousVirus(microbe);
                    break;
                case 2:
                    CreateSymbioticFungus(microbe);
                    break;
                case 3:
                    CreateParasiticMicrobe(microbe);
                    break;
                case 4:
                    CreateGeneticallyModified(microbe);
                    break;
                default:
                    CreateBasicBacteria(microbe);
                    break;
            }
            
            // Общие параметры для всех классов
            microbe.limbCount = UnityEngine.Random.Range(2, 5) * 2; // 2, 4, 6, 8
            microbe.hasMembrane = UnityEngine.Random.value > 0.3f;
            microbe.hasForgedDocuments = UnityEngine.Random.value > 0.8f;
            
            // Генерация DNA
            microbe.passportDNA = GenerateStructuredDNA();
            microbe.realDNA = UnityEngine.Random.value > 0.3f ? microbe.passportDNA : GenerateStructuredDNA();
            
            // Добавляем спрайты и диалоги
            AddVisualsAndDialogues(microbe);
            
            return microbe;
        }
        
        private static void AddVisualsAndDialogues(MicrobeData microbe)
        {
            // Загружаем доступные спрайты
            var availableSprites = new Sprite[]
            {
                Resources.Load<Sprite>("Sprites/2025.12.14.1"),
                Resources.Load<Sprite>("Sprites/photo_2025-12-01_22-54-14"),
                Resources.Load<Sprite>("Sprites/photo_2025-12-06_11-51-14"),
                Resources.Load<Sprite>("Sprites/photo_2025-12-06_11-51-14 (2)")
            };
            
            // Выбираем случайный спрайт если доступен
            var validSprites = availableSprites.Where(s => s != null).ToArray();
            if (validSprites.Length > 0)
            {
                microbe.appearance = validSprites[UnityEngine.Random.Range(0, validSprites.Length)];
                microbe.dialogueIcon = microbe.appearance; // Используем тот же спрайт для диалогов
            }
            
            // Добавляем базовые диалоги
            microbe.greetingDialogues = new List<DialogueLine>
            {
                new DialogueLine { text = $"Здравствуйте, я {microbe.microbeName}.", mood = DialogueMood.Neutral },
                new DialogueLine { text = "Прошу пропустить меня.", mood = DialogueMood.Friendly }
            };
            
            microbe.whenAskedForDocuments = new List<DialogueLine>
            {
                new DialogueLine { text = "Конечно, вот мои документы.", mood = DialogueMood.Neutral },
                new DialogueLine { text = "Документы в полном порядке.", mood = DialogueMood.Friendly }
            };
            
            microbe.whenRejected = new List<DialogueLine>
            {
                new DialogueLine { text = "Почему? Я же всё правильно заполнил!", mood = DialogueMood.Angry },
                new DialogueLine { text = "Пожалуйста, проверьте ещё раз.", mood = DialogueMood.Nervous }
            };
            
            microbe.whenApproved = new List<DialogueLine>
            {
                new DialogueLine { text = "Спасибо! Хорошего дня!", mood = DialogueMood.Happy },
                new DialogueLine { text = "Благодарю за пропуск.", mood = DialogueMood.Friendly }
            };
            
            microbe.whenQuestioned = new List<DialogueLine>
            {
                new DialogueLine { text = "Я не понимаю, в чём проблема?", mood = DialogueMood.Nervous },
                new DialogueLine { text = "Мои документы действительны.", mood = DialogueMood.Neutral }
            };
        }
        
        private static void CreateBasicBacteria(MicrobeData microbe)
        {
            microbe.microbeName = BasicBacteria.GetRandomName();
            microbe.type = BasicBacteria.Type;
            microbe.color = BasicBacteria.GetRandomColor();
            microbe.isDangerous = BasicBacteria.IsDangerous;
            microbe.needsPassport = BasicBacteria.NeedsPassport;
            microbe.needsVaccineCertificate = BasicBacteria.NeedsVaccine;
            microbe.needsSpecialPass = BasicBacteria.NeedsSpecialPass;
        }
        
        private static void CreateDangerousVirus(MicrobeData microbe)
        {
            microbe.microbeName = DangerousViruses.GetRandomName();
            microbe.type = DangerousViruses.Type;
            microbe.color = DangerousViruses.GetRandomColor();
            microbe.isDangerous = DangerousViruses.IsDangerous;
            microbe.needsPassport = DangerousViruses.NeedsPassport;
            microbe.needsVaccineCertificate = DangerousViruses.NeedsVaccine;
            microbe.needsSpecialPass = DangerousViruses.NeedsSpecialPass;
        }
        
        private static void CreateSymbioticFungus(MicrobeData microbe)
        {
            microbe.microbeName = SymbioticFungi.GetRandomName();
            microbe.type = SymbioticFungi.Type;
            microbe.color = SymbioticFungi.GetRandomColor();
            microbe.isDangerous = SymbioticFungi.IsDangerous;
            microbe.needsPassport = SymbioticFungi.NeedsPassport;
            microbe.needsVaccineCertificate = SymbioticFungi.NeedsVaccine;
            microbe.needsSpecialPass = SymbioticFungi.NeedsSpecialPass;
        }
        
        private static void CreateParasiticMicrobe(MicrobeData microbe)
        {
            microbe.microbeName = ParasiticMicrobes.GetRandomName();
            microbe.type = ParasiticMicrobes.Type;
            microbe.color = ParasiticMicrobes.GetRandomColor();
            microbe.isDangerous = ParasiticMicrobes.IsDangerous;
            microbe.needsPassport = ParasiticMicrobes.NeedsPassport;
            microbe.needsVaccineCertificate = ParasiticMicrobes.NeedsVaccine;
            microbe.needsSpecialPass = ParasiticMicrobes.NeedsSpecialPass;
        }
        
        private static void CreateGeneticallyModified(MicrobeData microbe)
        {
            microbe.microbeName = GeneticallyModifiedMicrobes.GetRandomName();
            microbe.type = GeneticallyModifiedMicrobes.GetRandomType();
            microbe.color = GeneticallyModifiedMicrobes.GetRandomColor();
            microbe.isDangerous = UnityEngine.Random.value > 0.5f; 
            microbe.needsPassport = GeneticallyModifiedMicrobes.NeedsPassport;
            microbe.needsVaccineCertificate = GeneticallyModifiedMicrobes.NeedsVaccine;
            microbe.needsSpecialPass = GeneticallyModifiedMicrobes.NeedsSpecialPass;
        }
        
        private static string GenerateStructuredDNA()
        {
            string prefix = MicrobeNamesAndTraits.DnaPrefixes[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaPrefixes.Count)];
            string midPart = MicrobeNamesAndTraits.DnaMidParts[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaMidParts.Count)];
            string suffix = MicrobeNamesAndTraits.DnaSuffixes[UnityEngine.Random.Range(0, MicrobeNamesAndTraits.DnaSuffixes.Count)];
            
            return prefix + midPart + suffix;
        }
    }
    
}
