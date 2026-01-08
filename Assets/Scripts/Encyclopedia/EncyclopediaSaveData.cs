using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EncyclopediaSaveData
{
    public List<EncyclopediaEntrySaveData> entries = new List<EncyclopediaEntrySaveData>();
    public int totalDiscovered;
    public DateTime lastSaveTime;
}

[Serializable]
public class EncyclopediaEntrySaveData
{
    public string microbeName;
    public bool isDiscovered;
    public int discoveryDay;
    public int timesEncountered;
    public int timesApproved;
    public int timesRejected;
    public int mistakesMade;
    public bool[] factsUnlocked = new bool[3];
    public bool isGenerative;
    public GenerativeMicrobeSaveData generativeData;
}

[Serializable]
public class GenerativeMicrobeSaveData
{
    public string generatedColor;
    public int generatedLimbCount;
    public float generatedScale;
    public bool generatedHasMembrane;
    public string generatedPassportDNA;
    public string generatedRealDNA;
    public float generatedDangerLevel;
    public bool generatedHasForgedDocuments;
    public bool generatedNeedsPassport;
    public bool generatedNeedsVaccine;
    public bool generatedNeedsSpecialPass;
}
