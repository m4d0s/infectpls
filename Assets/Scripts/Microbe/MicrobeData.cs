using UnityEngine;
using System.Collections.Generic; // Добавляем эту строку!

[CreateAssetMenu(fileName = "New Microbe", menuName = "Microbe Game/Microbe Type")]
public class MicrobeData : ScriptableObject
{
    public string microbeName;
    public MicrobeType type;

    [Header("DNA")]
    public string passportDNA;
    public string realDNA;

    
    [Header("Appearance")]
    public Color color = Color.white;
    public int limbCount = 4;
    public bool hasMembrane = true;
    public Sprite appearance;

    public Sprite worldSprite;
    public Sprite dialogueIcon;
    
    [Header("Required Documents")]
    public bool needsPassport = true;
    public bool needsVaccineCertificate = false;
    public bool needsSpecialPass = false;
    
    [Header("Flags")]
    public bool isDangerous = false;
    public bool hasForgedDocuments = false;
    
    [Header("Test Data")]
    public bool isTestMicrobe = false;
    [TextArea(3, 10)]
    public string testDescription;
    
    [Header("Document Details")]
    public Sprite passportPhoto;
    public string passportName;
    public string passportID;
    public bool hasVaccineCertificate;
    public bool hasSpecialPass;
    public bool hasExtraFakeDocument;

    public Sprite passportDocumentIcon;
    public Sprite vaccineCertificateDocumentIcon;
    public Sprite specialPassDocumentIcon;

    [Header("Dialogue System")]
    public List<DialogueLine> greetingDialogues;
    public List<DialogueLine> whenAskedForDocuments;
    public List<DialogueLine> whenRejected;
    public List<DialogueLine> whenApproved;
    public List<DialogueLine> whenQuestioned;
}

[System.Serializable]
public class DialogueLine
{
    public string text;
    public DialogueMood mood = DialogueMood.Neutral;
    public AudioClip voiceClip; // опционально
}

public enum DialogueMood
{
    Neutral,
    Friendly,
    Nervous,
    Angry,
    Suspicious,
    Happy
}

public enum MicrobeType
{
    Bacteria,
    Virus,
    Fungus,
    Parasite
}