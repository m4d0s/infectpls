using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class MicrobeGenerator : MonoBehaviour
{
    [Header("Generation Templates")]
    public List<MicrobeGenerationTemplate> generationTemplates;
    
    [Header("Default Settings")]
    public MicrobeGenerationTemplate defaultTemplate;
    
    private static MicrobeGenerator _instance;
    public static MicrobeGenerator Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<MicrobeGenerator>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("MicrobeGenerator");
                    _instance = go.AddComponent<MicrobeGenerator>();
                }
            }
            return _instance;
        }
    }
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    public MicrobeData GenerateMicrobe(MicrobeGenerationTemplate template = null)
    {
        if (template == null)
        {
            template = defaultTemplate;
            if (template == null && generationTemplates.Count > 0)
            {
                template = generationTemplates[Random.Range(0, generationTemplates.Count)];
            }
            if (template == null)
            {
                Debug.LogError("MicrobeGenerator: No template available for generation");
                return null;
            }
        }
        
        MicrobeData newMicrobe = ScriptableObject.CreateInstance<MicrobeData>();
        newMicrobe.microbeName = GenerateName(template);
        newMicrobe.type = template.baseType;
        newMicrobe.appearance = template.baseAppearance;
        newMicrobe.worldSprite = template.baseAppearance;
        
        // Generate appearance characteristics
        newMicrobe.limbCount = Random.Range(template.minLimbCount, template.maxLimbCount + 1);
        newMicrobe.hasMembrane = template.randomizeMembrane ? Random.value > 0.5f : true;
        newMicrobe.color = template.randomizeColor ? GenerateColor(template) : template.baseColor;
        
        // Generate DNA
        newMicrobe.passportDNA = GenerateDNA(template);
        newMicrobe.realDNA = GenerateDNA(template);
        
        // Generate document requirements
        newMicrobe.needsPassport = Random.value < template.passportProbability;
        newMicrobe.needsVaccineCertificate = Random.value < template.vaccineCertificateProbability;
        newMicrobe.needsSpecialPass = Random.value < template.specialPassProbability;
        
        // Generate document possession
        newMicrobe.hasVaccineCertificate = newMicrobe.needsVaccineCertificate && Random.value > 0.3f;
        newMicrobe.hasSpecialPass = newMicrobe.needsSpecialPass && Random.value > 0.5f;
        newMicrobe.hasExtraFakeDocument = Random.value < template.extraFakeDocumentProbability;
        
        // Generate flags
        newMicrobe.isDangerous = Random.value < template.dangerousProbability;
        newMicrobe.hasForgedDocuments = Random.value < template.forgedDocumentsProbability;
        
        // Generate personal details
        newMicrobe.passportName = newMicrobe.microbeName;
        newMicrobe.passportID = GenerateID();
        
        // Generate traits
        List<string> selectedTraits = GenerateTraits(template);
        // Store traits in test description for now
        newMicrobe.testDescription = string.Join(", ", selectedTraits);
        
        // Generate dialogues
        newMicrobe.greetingDialogues = GenerateDialogueList(template.greetingPhrases);
        newMicrobe.whenAskedForDocuments = GenerateDialogueList(template.documentRequestPhrases);
        newMicrobe.whenRejected = GenerateDialogueList(template.rejectionPhrases);
        newMicrobe.whenApproved = GenerateDialogueList(template.approvalPhrases);
        newMicrobe.whenQuestioned = GenerateDialogueList(template.questioningPhrases);
        
        return newMicrobe;
    }
    
    private string GenerateName(MicrobeGenerationTemplate template)
    {
        if (!template.useRandomNameGeneration && template.possibleNames.Count > 0)
        {
            return template.possibleNames[Random.Range(0, template.possibleNames.Count)];
        }
        
        string name = "";
        
        if (template.namePrefixes.Count > 0 && Random.value > 0.5f)
        {
            name += template.namePrefixes[Random.Range(0, template.namePrefixes.Count)] + " ";
        }
        
        if (template.possibleNames.Count > 0)
        {
            name += template.possibleNames[Random.Range(0, template.possibleNames.Count)];
        }
        else
        {
            // Fallback to generated names
            string[] baseNames = { "Alpha", "Beta", "Gamma", "Delta", "Epsilon", "Zeta", "Eta", "Theta" };
            name += baseNames[Random.Range(0, baseNames.Length)];
        }
        
        if (template.nameSuffixes.Count > 0 && Random.value > 0.7f)
        {
            name += " " + template.nameSuffixes[Random.Range(0, template.nameSuffixes.Count)];
        }
        
        return name.Trim();
    }
    
    private Color GenerateColor(MicrobeGenerationTemplate template)
    {
        if (template.possibleColors.Count > 0)
        {
            return template.possibleColors[Random.Range(0, template.possibleColors.Count)];
        }
        
        // Generate random color with good visibility
        return new Color(
            Random.Range(0.3f, 1f),
            Random.Range(0.3f, 1f),
            Random.Range(0.3f, 1f),
            1f
        );
    }
    
    private string GenerateDNA(MicrobeGenerationTemplate template)
    {
        string dna = "";
        
        if (template.dnaPrefixes.Count > 0)
        {
            dna += template.dnaPrefixes[Random.Range(0, template.dnaPrefixes.Count)];
        }
        
        if (template.dnaMidParts.Count > 0)
        {
            for (int i = 0; i < 2; i++)
            {
                dna += template.dnaMidParts[Random.Range(0, template.dnaMidParts.Count)];
            }
        }
        
        if (template.dnaSuffixes.Count > 0)
        {
            dna += template.dnaSuffixes[Random.Range(0, template.dnaSuffixes.Count)];
        }
        
        // Fill with random characters if too short
        while (dna.Length < template.dnaLength)
        {
            dna += Random.Range(0, 10).ToString();
        }
        
        return dna.Substring(0, template.dnaLength);
    }
    
    private string GenerateID()
    {
        return "ID-" + Random.Range(1000, 9999).ToString() + "-" + Random.Range(10, 99).ToString();
    }
    
    private List<string> GenerateTraits(MicrobeGenerationTemplate template)
    {
        List<string> traits = new List<string>();
        int traitCount = Random.Range(template.minTraits, template.maxTraits + 1);
        
        if (template.possibleTraits.Count == 0) return traits;
        
        List<string> availableTraits = new List<string>(template.possibleTraits);
        
        for (int i = 0; i < traitCount && availableTraits.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableTraits.Count);
            traits.Add(availableTraits[randomIndex]);
            availableTraits.RemoveAt(randomIndex);
        }
        
        return traits;
    }
    
    private List<DialogueLine> GenerateDialogueList(List<string> phrases)
    {
        List<DialogueLine> dialogues = new List<DialogueLine>();
        
        if (phrases.Count == 0) return dialogues;
        
        foreach (string phrase in phrases)
        {
            if (!string.IsNullOrEmpty(phrase))
            {
                dialogues.Add(new DialogueLine 
                { 
                    text = phrase, 
                    mood = GetRandomMood() 
                });
            }
        }
        
        return dialogues;
    }
    
    private DialogueMood GetRandomMood()
    {
        return (DialogueMood)Random.Range(0, System.Enum.GetValues(typeof(DialogueMood)).Length);
    }
    
    public float CalculateMicrobeRank(MicrobeData microbe, MicrobeGenerationTemplate template)
    {
        if (!template.enableRanking) return 0f;
        
        float rank = 0f;
        var criteria = template.rankingCriteria;
        
        // Documents score
        float documentScore = 0f;
        if (microbe.needsPassport && microbe.hasVaccineCertificate) documentScore += 0.33f;
        if (microbe.needsVaccineCertificate && microbe.hasVaccineCertificate) documentScore += 0.33f;
        if (microbe.needsSpecialPass && microbe.hasSpecialPass) documentScore += 0.34f;
        rank += documentScore * criteria.documentsWeight;
        
        // Traits score
        float traitsScore = microbe.testDescription.Split(',').Length / 5f; // Normalize to 0-1
        rank += traitsScore * criteria.traitsWeight;
        
        // Danger score
        float dangerScore = microbe.isDangerous ? 1f : 0f;
        rank += dangerScore * criteria.dangerWeight;
        
        // Appearance score
        float appearanceScore = (microbe.limbCount / 10f) * 0.5f + (microbe.hasMembrane ? 0.5f : 0f);
        rank += appearanceScore * criteria.appearanceWeight;
        
        return Mathf.Clamp01(rank);
    }
}
