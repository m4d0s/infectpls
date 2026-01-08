using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using System.Text;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    
    [Header("Save Settings")]
    public int maxSaveSlots = 8; // Обычные слоты (без учета автосохранения)
    public bool enableAutoSave = true;
    
    // Константы для новой системы слотов
    public const int AUTO_SAVE_SLOT = 1; // Слот 1 для автосохранений
    public const int QUICK_SAVE_SLOT = 1; // Тот же слот для быстрого сохранения
    
    private const string AUTO_SAVE_FILE_NAME = "autosave";
    private const string SAVE_FOLDER = "Saves";
    private const string SAVE_EXTENSION = ".json";
    
    private string savePath;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializeSaveSystem(); // Инициализируем систему сохранений
            LogManager.Log("SaveManager инициализирован", "SaveManager");
        }
        else
        {
            var allManagers = FindObjectsByType<SaveManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int activeCount = 0;
            int inactiveCount = 0;
            
            foreach (var manager in allManagers)
            {
                if (manager.enabled)
                    activeCount++;
                else
                    inactiveCount++;
            }
            
            LogManager.LogWarning($"Найден дубликат! Всего экземпляров: {allManagers.Length} (активных компонентов: {activeCount}, неактивных: {inactiveCount})", "SaveManager");
            // НЕ уничтожаем дубликаты - оставляем предупреждение
        }
    }
    
    private void InitializeSaveSystem()
    {
        savePath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
        
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            LogManager.Log($"Создана папка для сохранений: {savePath}", "SaveManager");
        }
    }
    
    private void Update()
    {
        // Убрали автосохранение по таймеру - теперь сохраняется по дням
    }
    
    public SaveData CreateSaveData()
    {
        return CreateSaveData(null);
    }
    
    public SaveData CreateSaveData(string customName)
    {
        if (GameManager.Instance == null)
        {
            LogManager.LogWarning("GameManager не найден!", "SaveManager");
            return null;
        }
        
        SaveData saveData = new SaveData();
        
        // Сохранение состояния игры
        saveData.currentDay = GameManager.Instance.currentDay;
        saveData.health = GameManager.Instance.health;
        saveData.mistakes = GameManager.Instance.mistakes;
        saveData.timeRemaining = GameManager.Instance.timeRemaining;
        saveData.isGameOver = GameManager.Instance.isGameOver;
        saveData.isDayOver = GameManager.Instance.isDayOver;
        saveData.microbesRemaining = GameManager.Instance.microbesRemaining;
        saveData.microbesProcessed = GameManager.Instance.microbesProcessed;
        saveData.isSpecialDay = GameManager.Instance.isSpecialDay;
        saveData.specialDayRuleText = GameManager.Instance.specialDayRuleText;
        
        // Установка имени сохранения
        if (!string.IsNullOrEmpty(customName))
        {
            saveData.saveName = customName;
        }
        
        // Сохранение настроек (если есть SettingsManager)
        if (SettingsManager.Instance != null)
        {
            saveData.masterVolume = SettingsManager.Instance.masterVolume;
            saveData.musicVolume = SettingsManager.Instance.musicVolume;
            saveData.sfxVolume = SettingsManager.Instance.sfxVolume;
            saveData.graphicsQuality = SettingsManager.Instance.graphicsQuality;
            saveData.fullscreen = SettingsManager.Instance.fullscreen;
            saveData.resolutionIndex = SettingsManager.Instance.resolutionIndex;
        }
        
        return saveData;
    }
    
    public bool SaveGame(int slotNumber, string customName = null)
    {
        LogManager.Log($"SaveGame(slot={slotNumber}, name={customName})", "SaveManager");
        
        // Проверяем что слот в допустимом диапазоне (1 - автосохранение, 2-maxSaveSlots+1 - обычные)
        if (slotNumber < 1 || slotNumber > maxSaveSlots + 1)
        {
            LogManager.LogError($"Неверный слот сохранения: {slotNumber}. Допустимы: 1 (автосохранение), 2-{maxSaveSlots + 1} (обычные)", "SaveManager");
            return false;
        }
        
        // Обычные слоты должны быть в диапазоне 2-maxSaveSlots+1 (слот 1 всегда доступен)
        if (slotNumber != 1 && (slotNumber < 2 || slotNumber > maxSaveSlots + 1))
        {
            LogManager.LogError($"Неверный обычный слот сохранения: {slotNumber}. Допустимы: 2-{maxSaveSlots + 1}", "SaveManager");
            return false;
        }
        
        if (!Directory.Exists(savePath))
        {
            InitializeSaveSystem();
        }

        SaveData saveData = CreateSaveData(customName);
        
        // Проверяем здоровье - не сохраняем игру с 0 HP (кроме автосохранения)
        if (slotNumber != AUTO_SAVE_SLOT && saveData.health <= 0)
        {
            LogManager.LogWarning($"Сохранение отменено - здоровье равно 0 (слот {slotNumber})", "SaveManager");
            return false;
        }
        string fileName = GetSaveFileName(slotNumber);
        string filePath = Path.Combine(savePath, fileName);

        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(filePath, json);
            
            string slotType = slotNumber == AUTO_SAVE_SLOT ? "автосохранение" : $"слот {slotNumber - 1}";
            LogManager.Log($"Игра сохранена в {slotType}: {saveData.saveName}", "SaveManager");
            return true;
        }
        catch (System.Exception e)
        {
            LogManager.LogError($"Ошибка сохранения: {e.Message}", "SaveManager");
            return false;
        }
    }
    
    private string GetSaveFileName(int slotNumber)
    {
        if (slotNumber == AUTO_SAVE_SLOT)
        {
            return $"{AUTO_SAVE_FILE_NAME}{SAVE_EXTENSION}";
        }
        return $"slot_{slotNumber}{SAVE_EXTENSION}";
    }
    
    public bool AutoSave()
    {
        if (!Directory.Exists(savePath))
        {
            InitializeSaveSystem();
        }
        
        SaveData saveData = CreateSaveData();
        if (saveData == null) 
        {
            LogManager.LogWarning("Не удалось создать SaveData для автосохранения", "SaveManager");
            return false;
        }
        
        // Проверяем здоровье - не сохраняем игру с 0 HP
        if (saveData.health <= 0)
        {
            LogManager.LogWarning("Автосохранение отменено - здоровье равно 0", "SaveManager");
            return false;
        }
        
        // Автосохранение теперь использует слот 1
        return SaveGame(AUTO_SAVE_SLOT, $"Автосохранение - День {saveData.currentDay}");
    }
    
    public void AutoSaveOnDayEnd()
    {
        if (enableAutoSave && GameManager.Instance != null)
        {
            LogManager.Log("Автосохранение в конце дня", "SaveManager");
            AutoSave();
        }
        else
        {
            LogManager.Log($"Автосохранение отключено или GameManager недоступен. enableAutoSave={enableAutoSave}, GameManager={GameManager.Instance != null}", "SaveManager");
        }
    }
    
    public SaveData LoadGame(int slotNumber)
    {
        // Проверяем что слот в допустимом диапазоне (1 - автосохранение, 2-maxSaveSlots+1 - обычные)
        if (slotNumber < 1 || slotNumber > maxSaveSlots + 1)
        {
            LogManager.LogError($"Неверный слот сохранения: {slotNumber}. Допустимы: 1 (автосохранение), 2-{maxSaveSlots + 1} (обычные)", "SaveManager");
            return null;
        }
        
        // Обычные слоты должны быть в диапазоне 2-maxSaveSlots+1 (слот 1 всегда доступен)
        if (slotNumber != 1 && (slotNumber < 2 || slotNumber > maxSaveSlots + 1))
        {
            LogManager.LogError($"Неверный обычный слот сохранения: {slotNumber}. Допустимы: 2-{maxSaveSlots + 1}", "SaveManager");
            return null;
        }
        
        if (!Directory.Exists(savePath))
        {
            LogManager.LogWarning($"Папка сохранений не существует, создаем новую: {savePath}", "SaveManager");
            InitializeSaveSystem();
        }
        
        string fileName = GetSaveFileName(slotNumber);
        string filePath = Path.Combine(savePath, fileName);
        
        return LoadSaveFromFile(filePath);
    }
    
    public SaveData LoadAutoSave()
    {
        return LoadGame(AUTO_SAVE_SLOT);
    }
    
    private SaveData LoadSaveFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            LogManager.Log($"Файл сохранения не найден: {filePath}", "SaveManager");
            return new SaveData("Пустой слот");
        }

        try
        {
            string jsonData = File.ReadAllText(filePath);
            SaveData saveData = JsonUtility.FromJson<SaveData>(jsonData);
            
            if (saveData == null)
            {
                LogManager.LogWarning($"Не удалось десериализовать сохранение из файла: {filePath}", "SaveManager");
                return new SaveData("Пустой слот");
            }
            
            LogManager.Log($"Сохранение загружено: {saveData.saveName}", "SaveManager");
            return saveData;
        }
        catch (System.Exception e)
        {
            LogManager.LogError($"Ошибка загрузки сохранения из файла {filePath}: {e.Message}", "SaveManager");
            return new SaveData("Пустой слот");
        }
    }
    
    public void ApplySaveData(SaveData saveData)
    {
        if (GameManager.Instance == null || saveData == null)
        {
            LogManager.LogWarning("GameManager или SaveData отсутствуют!", "SaveManager");
            return;
        }
        
        // Восстановление состояния игры
        GameManager.Instance.currentDay = saveData.currentDay;
        GameManager.Instance.health = saveData.health;
        GameManager.Instance.mistakes = saveData.mistakes;
        GameManager.Instance.timeRemaining = saveData.timeRemaining;
        GameManager.Instance.isGameOver = saveData.isGameOver;
        GameManager.Instance.isDayOver = saveData.isDayOver;
        GameManager.Instance.microbesRemaining = saveData.microbesRemaining;
        GameManager.Instance.microbesProcessed = saveData.microbesProcessed;
        GameManager.Instance.isSpecialDay = saveData.isSpecialDay;
        GameManager.Instance.specialDayRuleText = saveData.specialDayRuleText;
        
        // Восстановление настроек
        if (SettingsManager.Instance != null)
        {
            LogManager.Log("Применение настроек из сохранения", "SaveManager");
            SettingsManager.Instance.masterVolume = saveData.masterVolume;
            SettingsManager.Instance.musicVolume = saveData.musicVolume;
            SettingsManager.Instance.sfxVolume = saveData.sfxVolume;
            SettingsManager.Instance.graphicsQuality = saveData.graphicsQuality;
            SettingsManager.Instance.fullscreen = saveData.fullscreen;
            SettingsManager.Instance.resolutionIndex = saveData.resolutionIndex;
            
            // Применяем настройки немедленно
            SettingsManager.Instance.ApplyCurrentSettings();
        }
        
        // Обновление UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateDay(saveData.currentDay);
            UIManager.Instance.UpdateScore(saveData.health);
            UIManager.Instance.UpdateMistakes(saveData.mistakes);
            
            if (GameManager.Instance.IsTimerDayPublic(GameManager.Instance.currentDay))
            {
                UIManager.Instance.UpdateTime(GameManager.Instance.timeRemaining);
                UIManager.Instance.UpdateMicrobeCounter(GameManager.Instance.microbesProcessed);
            }
            else
            {
                UIManager.Instance.UpdateMicrobeCounter(GameManager.Instance.microbesRemaining);
            }
        }
        
        LogManager.Log($"Сохранение '{saveData.saveName}' применено", "SaveManager");
    }
    
    public List<SaveData> GetAllSaves()
    {
        List<SaveData> saves = new List<SaveData>();
        
        // Добавляем только обычные слоты (2-maxSaveSlots+1), автосохранение не показываем
        for (int i = 2; i <= maxSaveSlots + 1; i++)
        {
            SaveData save = LoadGame(i);
            if (save != null)
            {
                saves.Add(save);
            }
            else
            {
                // Добавляем пустой слот для отображения в UI
                saves.Add(new SaveData($"Пустой слот {i - 1}"));
            }
        }
        
        return saves;
    }
    
    public SaveData GetAutoSave()
    {
        return LoadAutoSave();
    }
    
    public bool DeleteSave(int slotNumber)
    {
        // Проверяем что слот в допустимом диапазоне (0 - автосохранение, 1-maxSaveSlots - обычные)
        if (slotNumber < 0 || slotNumber > maxSaveSlots)
        {
            LogManager.LogError($"Неверный слот сохранения: {slotNumber}. Допустимы: 0 (автосохранение), 1-{maxSaveSlots} (обычные)", "SaveManager");
            return false;
        }
        
        // Обычные слоты должны быть в диапазоне 1-maxSaveSlots (слот 0 всегда доступен)
        if (slotNumber != 0 && (slotNumber < 1 || slotNumber > maxSaveSlots))
        {
            LogManager.LogError($"Неверный обычный слот сохранения: {slotNumber}. Допустимы: 1-{maxSaveSlots}", "SaveManager");
            return false;
        }
        
        string fileName = GetSaveFileName(slotNumber);
        string filePath = Path.Combine(savePath, fileName);
        
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                string slotType = slotNumber == AUTO_SAVE_SLOT ? "автосохранение" : $"слот {slotNumber - 1}";
                LogManager.Log($"Сохранение в {slotType} удалено", "SaveManager");
                return true;
            }
            else
            {
                string slotType = slotNumber == AUTO_SAVE_SLOT ? "автосохранение" : $"слоте {slotNumber - 1}";
                LogManager.LogWarning($"Файл сохранения в {slotType} не найден", "SaveManager");
                return false;
            }
        }
        catch (Exception e)
        {
            LogManager.LogError($"Ошибка удаления сохранения: {e.Message}", "SaveManager");
            return false;
        }
    }
    
    public bool HasAutoSave()
    {
        string fileName = GetSaveFileName(AUTO_SAVE_SLOT);
        string filePath = Path.Combine(savePath, fileName);
        return File.Exists(filePath);
    }
    
    public void ClearAllSaves()
    {
        try
        {
            if (Directory.Exists(savePath))
            {
                string[] files = Directory.GetFiles(savePath, $"*{SAVE_EXTENSION}");
                foreach (string file in files)
                {
                    File.Delete(file);
                }
                LogManager.Log("Все сохранения удалены", "SaveManager");
            }
        }
        catch (Exception e)
        {
            LogManager.LogError($"Ошибка очистки сохранений: {e.Message}", "SaveManager");
        }
    }
}
