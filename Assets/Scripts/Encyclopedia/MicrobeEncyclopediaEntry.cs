using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Microbe Entry", menuName = "Microbe Game/Encyclopedia/Microbe Entry")]
public class MicrobeEncyclopediaEntry : ScriptableObject
{
    [Header("Basic Information")]
    public string microbeName;
    public MicrobeType type;
    public string scientificName;
    [TextArea(3, 5)]
    public string description;
    
    [Header("Discovery")]
    public bool isDiscovered = false;
    public int discoveryDay = -1;
    public int timesEncountered = 0;
    
    [Header("Detailed Information")]
    [TextArea(3, 5)]
    public string characteristics;
    [TextArea(3, 5)]
    public string behavior;
    [TextArea(3, 5)]
    public string dangerLevel;
    [TextArea(3, 5)]
    public string habitat;
    
    [Header("Visual Information")]
    public Sprite encyclopediaSprite;
    public Sprite detailedIllustration;
    
    [Header("Gameplay Tips")]
    [TextArea(2, 4)]
    public string identificationTips;
    [TextArea(2, 4)]
    public string documentRequirements;
    
    [Header("Auxiliary Facts")]
    [TextArea(2, 3)]
    public string[] auxiliaryFacts = new string[3];
    public bool[] factsUnlocked = new bool[3];
    
    [Header("Dialogue Sound")]
    public AudioClip dialogueBeepSound;
    [Range(0.1f, 2f)]
    public float dialogueBeepPitch = 1f;
    [Range(0.1f, 1f)]
    public float dialogueBeepVolume = 0.5f;
    
    [Header("Generative Properties")]
    public bool isGenerative = false;
    public GenerativeMicrobeData generativeData;
    
    [Header("Statistics")]
    public int timesApproved;
    public int timesRejected;
    public int mistakesMade;
    
    public void Discover(int day)
    {
        if (!isDiscovered)
        {
            isDiscovered = true;
            discoveryDay = day;
        }
        timesEncountered++;
        
        // Прогрессивная разблокировка фактов
        UnlockFacts();
    }
    
    public void UnlockFacts()
    {
        // Факт 1: открывается после первой встречи
        if (!factsUnlocked[0] && timesEncountered >= 1)
        {
            factsUnlocked[0] = true;
        }
        
        // Факт 2: открывается после 3 встреч
        if (!factsUnlocked[1] && timesEncountered >= 3)
        {
            factsUnlocked[1] = true;
        }
        
        // Факт 3: открывается после 5 встреч
        if (!factsUnlocked[2] && timesEncountered >= 5)
        {
            factsUnlocked[2] = true;
        }
    }
    
    public int GetUnlockedFactsCount()
    {
        int count = 0;
        foreach (bool unlocked in factsUnlocked)
        {
            if (unlocked) count++;
        }
        return count;
    }
    
    public float GetFactsProgress()
    {
        return (float)GetUnlockedFactsCount() / factsUnlocked.Length;
    }
    
    public void RecordDecision(bool approved, bool wasMistake)
    {
        if (approved)
            timesApproved++;
        else
            timesRejected++;
            
        if (wasMistake)
            mistakesMade++;
    }
    
    public float GetDiscoveryProgress()
    {
        return isDiscovered ? 1f : (timesEncountered > 0 ? 0.5f : 0f);
    }
    
    public string GetStatusText()
    {
        if (!isDiscovered)
            return timesEncountered > 0 ? "???" : "Не обнаружен";
        return "Обнаружен";
    }
}
