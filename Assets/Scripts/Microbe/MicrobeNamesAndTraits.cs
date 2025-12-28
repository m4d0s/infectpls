using UnityEngine;
using System.Collections.Generic;

public static class MicrobeNamesAndTraits
{
    // Bacteria Names
    public static readonly List<string> BacteriaNames = new List<string>
    {
        "Streptococcus", "Staphylococcus", "E.coli", "Salmonella", "Bacillus",
        "Clostridium", "Lactobacillus", "Bifidobacterium", "Helicobacter", "Campylobacter",
        "Listeria", "Vibrio", "Pseudomonas", "Acinetobacter", "Enterobacter",
        "Klebsiella", "Proteus", "Serratia", "Morganella", "Providencia"
    };
    
    // Virus Names
    public static readonly List<string> VirusNames = new List<string>
    {
        "Coronavirus", "Influenza", "Rhinovirus", "Adenovirus", "Herpesvirus",
        "Papillomavirus", "Hepatitis", "HIV", "Ebola", "Marburg",
        "Hantavirus", "Rabies", "Polio", "Measles", "Mumps",
        "Rubella", "Varicella", "Norovirus", "Rotavirus", "Astrovirus"
    };
    
    // Fungus Names
    public static readonly List<string> FungusNames = new List<string>
    {
        "Candida", "Aspergillus", "Cryptococcus", "Histoplasma", "Blastomyces",
        "Coccidioides", "Paracoccidioides", "Sporothrix", "Mucor", "Rhizopus",
        "Penicillium", "Cladosporium", "Alternaria", "Fusarium", "Trichophyton",
        "Microsporum", "Epidermophyton", "Malassezia", "Pityrosporum", "Acremonium"
    };
    
    // Parasite Names
    public static readonly List<string> ParasiteNames = new List<string>
    {
        "Plasmodium", "Trypanosoma", "Leishmania", "Giardia", "Entamoeba",
        "Cryptosporidium", "Cyclospora", "Isospora", "Sarcocystis", "Toxoplasma",
        "Trichinella", "Ascaris", "Hookworm", "Tapeworm", "Fluke",
        "Schistosoma", "Fasciola", "Paragonimus", "Strongyloides", "Enterobius"
    };
    
    // Name Prefixes
    public static readonly List<string> NamePrefixes = new List<string>
    {
        "Dr.", "Prof.", "Mr.", "Mrs.", "Miss", "Sir", "Lady", "Lord",
        "Captain", "Major", "Colonel", "General", "Admiral", "Commander",
        "Agent", "Detective", "Inspector", "Officer", "Sergeant", "Lieutenant"
    };
    
    // Name Suffixes
    public static readonly List<string> NameSuffixes = new List<string>
    {
        "Jr.", "Sr.", "II", "III", "IV", "V", "Esq.", "PhD", "MD", "DDS",
        "the Great", "the Brave", "the Wise", "the Strong", "the Swift",
        "the Kind", "the Bold", "the Mighty", "the Noble", "the Just"
    };
    
    // Common Traits
    public static readonly List<string> CommonTraits = new List<string>
    {
        "Fast reproduction", "Antibiotic resistant", "High mobility", "Spore formation",
        "Biofilm producer", "Acid tolerant", "Temperature resistant", "Low oxygen requirement",
        "High mutation rate", "Dormant phase", "Colonial behavior", "Symbiotic",
        "Pathogenic", "Commensal", "Mutualistic", "Parasitic", "Predatory",
        "Photosynthetic", "Chemolithotrophic", "Heterotrophic", "Autotrophic"
    };
    
    // Special Traits
    public static readonly List<string> SpecialTraits = new List<string>
    {
        "Neurotoxin production", "Hemolysin production", "Protease secretion", "Lipase activity",
        "DNAse production", "Catalase positive", "Oxidase positive", "Coagulase positive",
        "Beta-lactamase production", "Exotoxin secretion", "Endotoxin presence", "Capsule formation",
        "Flagella motility", "Pili formation", "Fimbriae presence", "Glycocalyx production",
        "Quorum sensing", "Bioluminescence", "Magnetotaxis", "Chemotaxis", "Phototaxis"
    };
    
    // Danger Traits
    public static readonly List<string> DangerTraits = new List<string>
    {
        "Highly contagious", "Airborne transmission", "Waterborne transmission", "Vector-borne",
        "Sexually transmitted", "Zoonotic potential", "Nosocomial infection", "Opportunistic pathogen",
        "Immunocompromised host", "Drug resistance", "Multi-drug resistance", "Extensive drug resistance",
        "Pan-drug resistance", "Rapid progression", "High mortality", "Chronic infection",
        "Latent infection", "Reactivation risk", "Persistent infection", "Systemic spread"
    };
    
    // Dialogue Phrases
    public static readonly List<string> GreetingPhrases = new List<string>
    {
        "Hello, I'm here for inspection.",
        "Good day! Ready for my check-up.",
        "Hi there! I hope everything is in order.",
        "Greetings! I'm prepared for verification.",
        "Welcome! I'm ready for the process.",
        "Hello! I've been waiting for this.",
        "Good to see you! Let's get started.",
        "Hi! I'm excited to be here.",
        "Greetings! Everything should be fine.",
        "Hello! I'm looking forward to this."
    };
    
    public static readonly List<string> DocumentRequestPhrases = new List<string>
    {
        "Of course, here are my documents.",
        "I have all the necessary paperwork.",
        "Let me show you my certificates.",
        "Everything is in order, I assure you.",
        "My documents are completely valid.",
        "I've prepared everything in advance.",
        "All my papers are legitimate.",
        "You'll find everything in order.",
        "I have nothing to hide.",
        "My documentation is perfect."
    };
    
    public static readonly List<string> RejectionPhrases = new List<string>
    {
        "What? But my documents are valid!",
        "This can't be happening!",
        "There must be some mistake!",
        "I demand to speak to someone!",
        "This is outrageous!",
        "You're making a terrible error!",
        "I can't believe this!",
        "This is discrimination!",
        "I'll appeal this decision!",
        "You'll regret this!"
    };
    
    public static readonly List<string> ApprovalPhrases = new List<string>
    {
        "Thank you! I knew it would be fine.",
        "Wonderful! I appreciate your time.",
        "Great! I'm on my way now.",
        "Excellent! Have a great day!",
        "Perfect! Thanks for your help.",
        "Marvelous! I'm very grateful.",
        "Splendid! This made my day.",
        "Fantastic! I knew I was prepared.",
        "Brilliant! You're very efficient.",
        "Superb! I'll recommend this service."
    };
    
    public static readonly List<string> QuestioningPhrases = new List<string>
    {
        "Is there a problem with my papers?",
        "What seems to be the issue?",
        "Did I do something wrong?",
        "Why are you looking at me like that?",
        "Is everything alright?",
        "What's going on here?",
        "Am I in some kind of trouble?",
        "Why the extra scrutiny?",
        "What's with all the questions?",
        "Is this normal procedure?"
    };
    
    // DNA Components
    public static readonly List<string> DnaPrefixes = new List<string>
    {
        "ATG", "CGA", "TAC", "GCT", "AAC", "GTG", "CCA", "TGG",
        "AGC", "CTA", "GAT", "CAG", "TTC", "AAG", "GGT", "CCG"
    };
    
    public static readonly List<string> DnaMidParts = new List<string>
    {
        "AT", "CG", "TA", "GC", "AC", "TG", "CA", "GT",
        "AG", "CT", "GA", "TC", "AA", "GG", "CC", "TT"
    };
    
    public static readonly List<string> DnaSuffixes = new List<string>
    {
        "A", "T", "G", "C", "AA", "TT", "GG", "CC",
        "AT", "GC", "CG", "TA", "AG", "CT", "GA", "TC"
    };
    
    // Color Variations
    public static readonly List<Color> BacteriaColors = new List<Color>
    {
        Color.green, Color.yellow, Color.cyan, new Color(0.5f, 1f, 0f, 1f), // Lime
        new Color(0f, 0.8f, 0.4f, 1f), new Color(0.7f, 0.9f, 0.3f, 1f)
    };
    
    public static readonly List<Color> VirusColors = new List<Color>
    {
        Color.red, Color.magenta, new Color(1f, 0.5f, 0f, 1f), // Orange
        new Color(0.8f, 0.2f, 0.8f, 1f), new Color(1f, 0.3f, 0.3f, 1f)
    };
    
    public static readonly List<Color> FungusColors = new List<Color>
    {
        new Color(0.8f, 0.6f, 0.4f, 1f), // Brown
        new Color(0.6f, 0.4f, 0.2f, 1f), new Color(0.9f, 0.7f, 0.5f, 1f),
        new Color(0.7f, 0.5f, 0.3f, 1f), new Color(0.5f, 0.3f, 0.1f, 1f)
    };
    
    public static readonly List<Color> ParasiteColors = new List<Color>
    {
        Color.gray, new Color(0.3f, 0.3f, 0.3f, 1f), // Dark gray
        new Color(0.6f, 0.6f, 0.6f, 1f), new Color(0.4f, 0.4f, 0.4f, 1f),
        new Color(0.7f, 0.7f, 0.7f, 1f), new Color(0.2f, 0.2f, 0.2f, 1f)
    };
    
    public static List<string> GetNamesForType(MicrobeType type)
    {
        switch (type)
        {
            case MicrobeType.Bacteria: return BacteriaNames;
            case MicrobeType.Virus: return VirusNames;
            case MicrobeType.Fungus: return FungusNames;
            case MicrobeType.Parasite: return ParasiteNames;
            default: return BacteriaNames;
        }
    }
    
    public static List<Color> GetColorsForType(MicrobeType type)
    {
        switch (type)
        {
            case MicrobeType.Bacteria: return BacteriaColors;
            case MicrobeType.Virus: return VirusColors;
            case MicrobeType.Fungus: return FungusColors;
            case MicrobeType.Parasite: return ParasiteColors;
            default: return BacteriaColors;
        }
    }
    
    public static List<string> GetAllTraits()
    {
        List<string> allTraits = new List<string>();
        allTraits.AddRange(CommonTraits);
        allTraits.AddRange(SpecialTraits);
        allTraits.AddRange(DangerTraits);
        return allTraits;
    }
}
