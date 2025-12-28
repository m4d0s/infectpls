using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    
    [Header("Save Settings")]
    public int maxSaveSlots = 10;
    public bool enableAutoSave = true;
    
    private const string AUTO_SAVE_SLOT = "autosave";
    private const string SAVE_FOLDER = "Saves";
    private const string SAVE_EXTENSION = ".json";
    
    private string savePath;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializeSaveSystem();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void InitializeSaveSystem()
    {
        savePath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
        
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
            Debug.Log($"Создана папка для сохранений: {savePath}");
        }
    }
    
    private void Update()
    {
        // Убрали автосохранение по таймеру - теперь сохраняется по дням
    }
    
    public SaveData CreateSaveData()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager не найден!");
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
        if (slotNumber < 1 || slotNumber > maxSaveSlots)
        {
            Debug.LogError($"Неверный слот сохранения: {slotNumber}");
            return false;
        }
        
        SaveData saveData = CreateSaveData();
        if (saveData == null) return false;
        
        if (!string.IsNullOrEmpty(customName))
        {
            saveData.saveName = customName;
        }
        
        string fileName = $"slot_{slotNumber}{SAVE_EXTENSION}";
        string filePath = Path.Combine(savePath, fileName);
        
        try
        {
            string jsonData = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(filePath, jsonData);
            
            Debug.Log($"Игра сохранена в слот {slotNumber}: {saveData.saveName}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка сохранения: {e.Message}");
            return false;
        }
    }
    
    public bool AutoSave()
    {
        SaveData saveData = CreateSaveData();
        if (saveData == null) return false;
        
        saveData.saveName = $"Автосохранение - День {saveData.currentDay}";
        
        string fileName = $"{AUTO_SAVE_SLOT}{SAVE_EXTENSION}";
        string filePath = Path.Combine(savePath, fileName);
        
        try
        {
            string jsonData = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(filePath, jsonData);
            
            Debug.Log($"Автосохранение выполнено: День {saveData.currentDay}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка автосохранения: {e.Message}");
            return false;
        }
    }
    
    public void AutoSaveOnDayEnd()
    {
        if (enableAutoSave && GameManager.Instance != null)
        {
            AutoSave();
        }
    }
    
    public SaveData LoadGame(int slotNumber)
    {
        if (slotNumber < 1 || slotNumber > maxSaveSlots)
        {
            Debug.LogError($"Неверный слот сохранения: {slotNumber}");
            return null;
        }
        
        string fileName = $"slot_{slotNumber}{SAVE_EXTENSION}";
        string filePath = Path.Combine(savePath, fileName);
        
        return LoadSaveFromFile(filePath);
    }
    
    public SaveData LoadAutoSave()
    {
        string fileName = $"{AUTO_SAVE_SLOT}{SAVE_EXTENSION}";
        string filePath = Path.Combine(savePath, fileName);
        
        return LoadSaveFromFile(filePath);
    }
    
    private SaveData LoadSaveFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogWarning($"Файл сохранения не найден: {filePath}");
            return null;
        }
        
        try
        {
            string jsonData = File.ReadAllText(filePath);
            SaveData saveData = JsonUtility.FromJson<SaveData>(jsonData);
            
            Debug.Log($"Загрузка сохранения: {saveData.saveName}");
            return saveData;
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка загрузки сохранения: {e.Message}");
            return null;
        }
    }
    
    public void ApplySaveData(SaveData saveData)
    {
        if (GameManager.Instance == null || saveData == null)
        {
            Debug.LogError("Невозможно применить сохранение: GameManager или SaveData отсутствуют");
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
            SettingsManager.Instance.ApplySettings(saveData);
        }
        
        // Обновление UI
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(GameManager.Instance.health);
            UIManager.Instance.UpdateMistakes(GameManager.Instance.mistakes);
            UIManager.Instance.UpdateDay(GameManager.Instance.currentDay);
            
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
        
        Debug.Log($"Сохранение '{saveData.saveName}' загружено");
    }
    
    public List<SaveData> GetAllSaves()
    {
        List<SaveData> saves = new List<SaveData>();
        
        for (int i = 1; i <= maxSaveSlots; i++)
        {
            SaveData save = LoadGame(i);
            if (save != null)
            {
                saves.Add(save);
            }
            else
            {
                // Добавляем пустой слот для отображения в UI
                saves.Add(new SaveData($"Пустой слот {i}"));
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
        if (slotNumber < 1 || slotNumber > maxSaveSlots)
        {
            Debug.LogError($"Неверный слот сохранения: {slotNumber}");
            return false;
        }
        
        string fileName = $"slot_{slotNumber}{SAVE_EXTENSION}";
        string filePath = Path.Combine(savePath, fileName);
        
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log($"Сохранение в слоте {slotNumber} удалено");
                return true;
            }
            else
            {
                Debug.LogWarning($"Файл сохранения в слоте {slotNumber} не найден");
                return false;
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка удаления сохранения: {e.Message}");
            return false;
        }
    }
    
    public bool HasAutoSave()
    {
        string fileName = $"{AUTO_SAVE_SLOT}{SAVE_EXTENSION}";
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
                Debug.Log("Все сохранения удалены");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка очистки сохранений: {e.Message}");
        }
    }
}
