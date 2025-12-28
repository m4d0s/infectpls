using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Microbe Generation Template", menuName = "Microbe Game/Microbe Generation Template")]
public class MicrobeGenerationTemplate : ScriptableObject
{
    [Header("Base Settings")]
    public string templateName;
    public MicrobeType baseType;
    public Sprite baseAppearance;
    public Color baseColor = Color.white;
    
    [Header("Name Generation")]
    public List<string> possibleNames = new List<string>();
    public List<string> namePrefixes = new List<string>();
    public List<string> nameSuffixes = new List<string>();
    public bool useRandomNameGeneration = true;
    
    [Header("Characteristic Ranges")]
    [Range(0, 10)]
    public int minLimbCount = 2;
    [Range(0, 10)]
    public int maxLimbCount = 8;
    public bool randomizeMembrane = true;
    public bool randomizeColor = true;
    public List<Color> possibleColors = new List<Color>();
    
    [Header("Document Probability")]
    [Range(0f, 1f)]
    public float passportProbability = 1f;
    [Range(0f, 1f)]
    public float vaccineCertificateProbability = 0.3f;
    [Range(0f, 1f)]
    public float specialPassProbability = 0.1f;
    [Range(0f, 1f)]
    public float extraFakeDocumentProbability = 0.05f;
    
    [Header("Special Traits")]
    public List<string> possibleTraits = new List<string>();
    [Range(0, 3)]
    public int minTraits = 0;
    [Range(0, 5)]
    public int maxTraits = 2;
    
    [Header("Danger Level")]
    [Range(0f, 1f)]
    public float dangerousProbability = 0.2f;
    [Range(0f, 1f)]
    public float forgedDocumentsProbability = 0.1f;
    
    [Header("DNA Generation")]
    public List<string> dnaPrefixes = new List<string>();
    public List<string> dnaMidParts = new List<string>();
    public List<string> dnaSuffixes = new List<string>();
    public int dnaLength = 12;
    
    [Header("Dialogue Variations")]
    public List<string> greetingPhrases = new List<string>();
    public List<string> documentRequestPhrases = new List<string>();
    public List<string> rejectionPhrases = new List<string>();
    public List<string> approvalPhrases = new List<string>();
    public List<string> questioningPhrases = new List<string>();
    
    [Header("Ranking System")]
    public bool enableRanking = true;
    public RankingCriteria rankingCriteria;
    
    [System.Serializable]
    public class RankingCriteria
    {
        [Range(0f, 1f)]
        public float documentsWeight = 0.3f;
        [Range(0f, 1f)]
        public float traitsWeight = 0.2f;
        [Range(0f, 1f)]
        public float dangerWeight = 0.4f;
        [Range(0f, 1f)]
        public float appearanceWeight = 0.1f;
    }
}
