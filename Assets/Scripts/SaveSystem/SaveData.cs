using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    public string saveName;
    public DateTime saveTime;
    public string screenshotPath;
    public int slotNumber; // Номер слота сохранения
    
    [Header("Game State")]
    public int currentDay;
    public int health;
    public int mistakes;
    public float timeRemaining;
    public bool isGameOver;
    public bool isDayOver;
    
    [Header("Day Progress")]
    public int microbesRemaining;
    public int microbesProcessed;
    public bool isSpecialDay;
    public string specialDayRuleText;
    
    [Header("Settings")]
    public float masterVolume = 1.0f;
    public float musicVolume = 0.8f;
    public float sfxVolume = 0.9f;
    public int graphicsQuality = 2;
    public bool fullscreen = true;
    public int resolutionIndex = 0;
    
    [Header("Encyclopedia Data")]
    public string encyclopediaDataJson;
    
    public SaveData()
    {
        saveTime = DateTime.Now;
        saveName = $"Save_{saveTime:yyyy-MM-dd_HH-mm-ss}";
    }
    
    public SaveData(string name) : this()
    {
        saveName = name;
    }
    
    public string GetFormattedSaveTime()
    {
        return saveTime.ToString("dd.MM.yyyy HH:mm");
    }
    
    public string GetSaveInfo()
    {
        string status = isGameOver ? "Game Over" : isDayOver ? $"Day {currentDay} Complete" : $"Day {currentDay}";
        return $"{status} - {GetFormattedSaveTime()}";
    }
}
