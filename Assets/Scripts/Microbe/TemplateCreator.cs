using UnityEngine;
using UnityEditor;

public static class TemplateCreator
{
    [MenuItem("Assets/Create/Microbe Game/Create Bacteria Template")]
    public static void CreateBacteriaTemplate()
    {
        MicrobeGenerationTemplate template = ScriptableObject.CreateInstance<MicrobeGenerationTemplate>();
        template.templateName = "Bacteria Generation Template";
        template.baseType = MicrobeType.Bacteria;
        
        // Set up bacteria-specific settings
        template.possibleNames = MicrobeNamesAndTraits.BacteriaNames;
        template.possibleColors = MicrobeNamesAndTraits.BacteriaColors;
        template.possibleTraits = MicrobeNamesAndTraits.CommonTraits;
        
        // Name generation
        template.namePrefixes = MicrobeNamesAndTraits.NamePrefixes;
        template.nameSuffixes = MicrobeNamesAndTraits.NameSuffixes;
        template.useRandomNameGeneration = true;
        
        // Appearance ranges
        template.minLimbCount = 0;
        template.maxLimbCount = 6;
        template.randomizeMembrane = true;
        template.randomizeColor = true;
        
        // Document probabilities for bacteria
        template.passportProbability = 0.9f;
        template.vaccineCertificateProbability = 0.4f;
        template.specialPassProbability = 0.1f;
        template.extraFakeDocumentProbability = 0.05f;
        
        // Traits
        template.minTraits = 1;
        template.maxTraits = 3;
        
        // Danger levels
        template.dangerousProbability = 0.2f;
        template.forgedDocumentsProbability = 0.1f;
        
        // DNA generation
        template.dnaPrefixes = MicrobeNamesAndTraits.DnaPrefixes;
        template.dnaMidParts = MicrobeNamesAndTraits.DnaMidParts;
        template.dnaSuffixes = MicrobeNamesAndTraits.DnaSuffixes;
        template.dnaLength = 12;
        
        // Dialogues
        template.greetingPhrases = MicrobeNamesAndTraits.GreetingPhrases;
        template.documentRequestPhrases = MicrobeNamesAndTraits.DocumentRequestPhrases;
        template.rejectionPhrases = MicrobeNamesAndTraits.RejectionPhrases;
        template.approvalPhrases = MicrobeNamesAndTraits.ApprovalPhrases;
        template.questioningPhrases = MicrobeNamesAndTraits.QuestioningPhrases;
        
        // Ranking
        template.enableRanking = true;
        
        SaveTemplate(template, "BacteriaTemplate");
    }
    
    [MenuItem("Assets/Create/Microbe Game/Create Virus Template")]
    public static void CreateVirusTemplate()
    {
        MicrobeGenerationTemplate template = ScriptableObject.CreateInstance<MicrobeGenerationTemplate>();
        template.templateName = "Virus Generation Template";
        template.baseType = MicrobeType.Virus;
        
        // Set up virus-specific settings
        template.possibleNames = MicrobeNamesAndTraits.VirusNames;
        template.possibleColors = MicrobeNamesAndTraits.VirusColors;
        template.possibleTraits = MicrobeNamesAndTraits.SpecialTraits;
        
        // Name generation
        template.namePrefixes = MicrobeNamesAndTraits.NamePrefixes;
        template.nameSuffixes = MicrobeNamesAndTraits.NameSuffixes;
        template.useRandomNameGeneration = true;
        
        // Appearance ranges (viruses typically simpler)
        template.minLimbCount = 0;
        template.maxLimbCount = 2;
        template.randomizeMembrane = false; // Most viruses have capsids
        template.randomizeColor = true;
        
        // Document probabilities for viruses
        template.passportProbability = 0.8f;
        template.vaccineCertificateProbability = 0.6f; // Higher for viruses
        template.specialPassProbability = 0.15f;
        template.extraFakeDocumentProbability = 0.08f;
        
        // Traits
        template.minTraits = 2;
        template.maxTraits = 4;
        
        // Danger levels (viruses often more dangerous)
        template.dangerousProbability = 0.3f;
        template.forgedDocumentsProbability = 0.15f;
        
        // DNA generation
        template.dnaPrefixes = MicrobeNamesAndTraits.DnaPrefixes;
        template.dnaMidParts = MicrobeNamesAndTraits.DnaMidParts;
        template.dnaSuffixes = MicrobeNamesAndTraits.DnaSuffixes;
        template.dnaLength = 10; // Viruses have shorter DNA/RNA
        
        // Dialogues
        template.greetingPhrases = MicrobeNamesAndTraits.GreetingPhrases;
        template.documentRequestPhrases = MicrobeNamesAndTraits.DocumentRequestPhrases;
        template.rejectionPhrases = MicrobeNamesAndTraits.RejectionPhrases;
        template.approvalPhrases = MicrobeNamesAndTraits.ApprovalPhrases;
        template.questioningPhrases = MicrobeNamesAndTraits.QuestioningPhrases;
        
        // Ranking
        template.enableRanking = true;
        
        SaveTemplate(template, "VirusTemplate");
    }
    
    [MenuItem("Assets/Create/Microbe Game/Create Fungus Template")]
    public static void CreateFungusTemplate()
    {
        MicrobeGenerationTemplate template = ScriptableObject.CreateInstance<MicrobeGenerationTemplate>();
        template.templateName = "Fungus Generation Template";
        template.baseType = MicrobeType.Fungus;
        
        // Set up fungus-specific settings
        template.possibleNames = MicrobeNamesAndTraits.FungusNames;
        template.possibleColors = MicrobeNamesAndTraits.FungusColors;
        template.possibleTraits = MicrobeNamesAndTraits.CommonTraits;
        
        // Name generation
        template.namePrefixes = MicrobeNamesAndTraits.NamePrefixes;
        template.nameSuffixes = MicrobeNamesAndTraits.NameSuffixes;
        template.useRandomNameGeneration = true;
        
        // Appearance ranges (fungi can be complex)
        template.minLimbCount = 2;
        template.maxLimbCount = 8;
        template.randomizeMembrane = true;
        template.randomizeColor = true;
        
        // Document probabilities for fungi
        template.passportProbability = 0.7f;
        template.vaccineCertificateProbability = 0.2f;
        template.specialPassProbability = 0.05f;
        template.extraFakeDocumentProbability = 0.03f;
        
        // Traits
        template.minTraits = 1;
        template.maxTraits = 2;
        
        // Danger levels (fungi usually less dangerous)
        template.dangerousProbability = 0.15f;
        template.forgedDocumentsProbability = 0.08f;
        
        // DNA generation
        template.dnaPrefixes = MicrobeNamesAndTraits.DnaPrefixes;
        template.dnaMidParts = MicrobeNamesAndTraits.DnaMidParts;
        template.dnaSuffixes = MicrobeNamesAndTraits.DnaSuffixes;
        template.dnaLength = 14; // Fungi have longer DNA
        
        // Dialogues
        template.greetingPhrases = MicrobeNamesAndTraits.GreetingPhrases;
        template.documentRequestPhrases = MicrobeNamesAndTraits.DocumentRequestPhrases;
        template.rejectionPhrases = MicrobeNamesAndTraits.RejectionPhrases;
        template.approvalPhrases = MicrobeNamesAndTraits.ApprovalPhrases;
        template.questioningPhrases = MicrobeNamesAndTraits.QuestioningPhrases;
        
        // Ranking
        template.enableRanking = true;
        
        SaveTemplate(template, "FungusTemplate");
    }
    
    [MenuItem("Assets/Create/Microbe Game/Create Parasite Template")]
    public static void CreateParasiteTemplate()
    {
        MicrobeGenerationTemplate template = ScriptableObject.CreateInstance<MicrobeGenerationTemplate>();
        template.templateName = "Parasite Generation Template";
        template.baseType = MicrobeType.Parasite;
        
        // Set up parasite-specific settings
        template.possibleNames = MicrobeNamesAndTraits.ParasiteNames;
        template.possibleColors = MicrobeNamesAndTraits.ParasiteColors;
        template.possibleTraits = MicrobeNamesAndTraits.DangerTraits;
        
        // Name generation
        template.namePrefixes = MicrobeNamesAndTraits.NamePrefixes;
        template.nameSuffixes = MicrobeNamesAndTraits.NameSuffixes;
        template.useRandomNameGeneration = true;
        
        // Appearance ranges (parasites vary greatly)
        template.minLimbCount = 0;
        template.maxLimbCount = 10;
        template.randomizeMembrane = true;
        template.randomizeColor = true;
        
        // Document probabilities for parasites
        template.passportProbability = 0.6f;
        template.vaccineCertificateProbability = 0.3f;
        template.specialPassProbability = 0.2f;
        template.extraFakeDocumentProbability = 0.12f;
        
        // Traits
        template.minTraits = 2;
        template.maxTraits = 4;
        
        // Danger levels (parasites often dangerous)
        template.dangerousProbability = 0.4f;
        template.forgedDocumentsProbability = 0.2f;
        
        // DNA generation
        template.dnaPrefixes = MicrobeNamesAndTraits.DnaPrefixes;
        template.dnaMidParts = MicrobeNamesAndTraits.DnaMidParts;
        template.dnaSuffixes = MicrobeNamesAndTraits.DnaSuffixes;
        template.dnaLength = 16; // Parasites can have complex DNA
        
        // Dialogues
        template.greetingPhrases = MicrobeNamesAndTraits.GreetingPhrases;
        template.documentRequestPhrases = MicrobeNamesAndTraits.DocumentRequestPhrases;
        template.rejectionPhrases = MicrobeNamesAndTraits.RejectionPhrases;
        template.approvalPhrases = MicrobeNamesAndTraits.ApprovalPhrases;
        template.questioningPhrases = MicrobeNamesAndTraits.QuestioningPhrases;
        
        // Ranking
        template.enableRanking = true;
        
        SaveTemplate(template, "ParasiteTemplate");
    }
    
    private static void SaveTemplate(MicrobeGenerationTemplate template, string fileName)
    {
        string path = "Assets/SO/" + fileName + ".asset";
        
        // Ensure directory exists
        if (!System.IO.Directory.Exists("Assets/SO"))
        {
            System.IO.Directory.CreateDirectory("Assets/SO");
        }
        
        // Find unique filename
        int counter = 1;
        string originalPath = path;
        while (System.IO.File.Exists(path))
        {
            path = "Assets/SO/" + fileName + " " + counter + ".asset";
            counter++;
        }
        
        AssetDatabase.CreateAsset(template, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        // Select the new asset
        Selection.activeObject = template;
        EditorGUIUtility.PingObject(template);
        
        Debug.Log("Created new Microbe Generation Template: " + path);
    }
}
