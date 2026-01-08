using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Generative Microbe", menuName = "Microbe Game/Generative Microbe")]
public class GenerativeMicrobeData : ScriptableObject
{
    [Header("Generation Rules")]
    public GenerativeType generativeType;
    public float generationProbability = 0.3f;
    public int minDayToAppear = 1;
    
    [Header("Visual Generation")]
    public Color[] possibleColors;
    public int[] possibleLimbCounts = { 2, 4, 6, 8 };
    public float[] possibleScales = { 0.8f, 1.0f, 1.2f, 1.5f };
    public bool randomizeMembrane = true;
    
    [Header("Name Generation")]
    public string[] namePrefixes = { "Крипто", "Мега", "Нано", "Ультра", "Гипер" };
    public string[] nameSuffixes = { "бактер", "вирус", "гриб", "паразит" };
    public string[] nameEndings = { "ус", "ис", "ос", "ас" };
    
    [Header("DNA Generation")]
    public string[] dnaSequences = { "ATCG", "GCTA", "TAGC", "CGAT" };
    public bool randomizeDNA = true;
    
    [Header("Behavior Generation")]
    public float[] dangerLevels = { 0.1f, 0.3f, 0.5f, 0.7f, 0.9f };
    public float[] forgeryProbabilities = { 0.05f, 0.1f, 0.15f, 0.2f, 0.25f };
    public bool[] documentRequirements = { true, false };
    
    [Header("Generated Properties (Runtime)")]
    [System.NonSerialized]
    public string generatedName;
    [System.NonSerialized]
    public Color generatedColor;
    [System.NonSerialized]
    public int generatedLimbCount;
    [System.NonSerialized]
    public float generatedScale;
    [System.NonSerialized]
    public bool generatedHasMembrane;
    [System.NonSerialized]
    public string generatedPassportDNA;
    [System.NonSerialized]
    public string generatedRealDNA;
    [System.NonSerialized]
    public float generatedDangerLevel;
    [System.NonSerialized]
    public bool generatedHasForgedDocuments;
    [System.NonSerialized]
    public bool generatedNeedsPassport;
    [System.NonSerialized]
    public bool generatedNeedsVaccine;
    [System.NonSerialized]
    public bool generatedNeedsSpecialPass;
    
    public MicrobeData GenerateMicrobeData()
    {
        var microbeData = ScriptableObject.CreateInstance<MicrobeData>();
        
        // Генерация имени
        generatedName = GenerateName();
        microbeData.microbeName = generatedName;
        
        // Генерация внешности
        generatedColor = possibleColors[Random.Range(0, possibleColors.Length)];
        generatedLimbCount = possibleLimbCounts[Random.Range(0, possibleLimbCounts.Length)];
        generatedScale = possibleScales[Random.Range(0, possibleScales.Length)];
        generatedHasMembrane = randomizeMembrane ? Random.value > 0.5f : true;
        
        microbeData.color = generatedColor;
        microbeData.limbCount = generatedLimbCount;
        microbeData.hasMembrane = generatedHasMembrane;
        
        // Генерация DNA
        if (randomizeDNA)
        {
            generatedPassportDNA = GenerateDNA();
            generatedRealDNA = Random.value > 0.3f ? generatedPassportDNA : GenerateDNA();
        }
        else
        {
            generatedPassportDNA = "ATCGATCG";
            generatedRealDNA = "ATCGATCG";
        }
        
        microbeData.passportDNA = generatedPassportDNA;
        microbeData.realDNA = generatedRealDNA;
        
        // Генерация поведения
        generatedDangerLevel = dangerLevels[Random.Range(0, dangerLevels.Length)];
        generatedHasForgedDocuments = Random.value < forgeryProbabilities[Random.Range(0, forgeryProbabilities.Length)];
        
        microbeData.isDangerous = generatedDangerLevel > 0.6f;
        microbeData.hasForgedDocuments = generatedHasForgedDocuments;
        
        // Генерация требований к документам
        generatedNeedsPassport = documentRequirements[Random.Range(0, documentRequirements.Length)];
        generatedNeedsVaccine = Random.value > 0.7f;
        generatedNeedsSpecialPass = Random.value > 0.8f;
        
        microbeData.needsPassport = generatedNeedsPassport;
        microbeData.needsVaccineCertificate = generatedNeedsVaccine;
        microbeData.needsSpecialPass = generatedNeedsSpecialPass;
        
        // Установка типа
        microbeData.type = GetMicrobeType();
        
        return microbeData;
    }
    
    private string GenerateName()
    {
        string prefix = namePrefixes[Random.Range(0, namePrefixes.Length)];
        string suffix = nameSuffixes[Random.Range(0, nameSuffixes.Length)];
        string ending = nameEndings[Random.Range(0, nameEndings.Length)];
        
        return prefix + suffix + ending;
    }
    
    private string GenerateDNA()
    {
        string dna = "";
        int length = Random.Range(6, 12);
        
        for (int i = 0; i < length; i++)
        {
            string sequence = dnaSequences[Random.Range(0, dnaSequences.Length)];
            dna += sequence[Random.Range(0, sequence.Length)];
        }
        
        return dna;
    }
    
    private MicrobeType GetMicrobeType()
    {
        switch (generativeType)
        {
            case GenerativeType.Bacteria:
                return MicrobeType.Bacteria;
            case GenerativeType.Virus:
                return MicrobeType.Virus;
            case GenerativeType.Fungus:
                return MicrobeType.Fungus;
            case GenerativeType.Parasite:
                return MicrobeType.Parasite;
            case GenerativeType.Random:
                return (MicrobeType)Random.Range(0, 4);
            default:
                return MicrobeType.Bacteria;
        }
    }
    
    public bool CanAppear(int currentDay)
    {
        return currentDay >= minDayToAppear && Random.value < generationProbability;
    }
}

public enum GenerativeType
{
    Bacteria,
    Virus,
    Fungus,
    Parasite,
    Random
}
