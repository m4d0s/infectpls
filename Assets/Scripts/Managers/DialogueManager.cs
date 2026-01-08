using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Image speakerIcon;
    public TextMeshProUGUI speakerName;
    
    [Header("Sound Settings")]
    public AudioClip defaultBeepSound;
    [Range(0.1f, 2f)]
    public float defaultPitch = 1f;
    [Range(0.1f, 1f)]
    public float defaultVolume = 0.5f;
    [Range(0.01f, 0.2f)]
    public float characterDelay = 0.05f;
    [Range(0.05f, 0.3f)]
    public float punctuationDelay = 0.15f;
    
    [Header("Settings")]
    public float typingSpeed = 0.05f;
    
    private Queue<DialogueLine> currentDialogue;
    private System.Action onDialogueComplete;
    private bool isTyping = false;
    private string currentSentence;
    private MicrobeEncyclopediaEntry currentMicrobeEntry;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
            
        currentDialogue = new Queue<DialogueLine>();

        if (dialoguePanel == null)
        {
            LogManager.LogError("dialoguePanel не назначен в инспекторе. Диалоги будут пропущены.", "DialogueManager");
            return;
        }

        dialoguePanel.SetActive(false);
    }
    
    public void StartDialogue(MicrobeData microbeData, List<DialogueLine> dialogue, System.Action onComplete = null)
    {
        if (dialoguePanel == null || dialogueText == null || speakerName == null || speakerIcon == null)
        {
            LogManager.LogError("UI ссылки не назначены в инспекторе. Диалог пропущен.", "DialogueManager");
            onComplete?.Invoke();
            return;
        }

        currentDialogue.Clear();
        onDialogueComplete = onComplete;
        dialoguePanel.SetActive(true);
        
        // Получаем запись энциклопедии для микроба
        if (EncyclopediaManager.Instance != null)
        {
            currentMicrobeEntry = EncyclopediaManager.Instance.GetEntry(microbeData.microbeName);
        }
        
        // Настройка внешнего вида
        if (speakerName != null)
            speakerName.text = microbeData?.microbeName ?? "Unknown";
        if (speakerIcon != null)
            speakerIcon.sprite = microbeData?.dialogueIcon != null ? microbeData.dialogueIcon : microbeData?.appearance;
        
        foreach (DialogueLine line in dialogue)
        {
            currentDialogue.Enqueue(line);
        }
        
        DisplayNextSentence();
    }
    
    public void DisplayNextSentence()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }
        
        if (currentDialogue.Count == 0)
        {
            EndDialogue();
            return;
        }
        
        DialogueLine line = currentDialogue.Dequeue();
        StartCoroutine(TypeSentence(line));
    }
    
    private IEnumerator TypeSentence(DialogueLine line)
    {
        isTyping = true;
        currentSentence = line.text;
        dialogueText.text = "";
        SetTextColorByMood(line.mood);
        
        foreach (char letter in line.text.ToCharArray())
        {
            dialogueText.text += letter;
            
            // Проигрываем звук для каждого символа (кроме пробелов)
            if (letter != ' ' && letter != '\n' && letter != '\t')
            {
                PlayBeepSound();
            }
            
            // Разная задержка для знаков препинания
            float delay = characterDelay;
            if (letter == '.' || letter == '!' || letter == '?' || letter == ',' || letter == ';')
            {
                delay = punctuationDelay;
            }
            
            yield return new WaitForSeconds(delay);
        }
        
        isTyping = false;
    }
    
    private void PlayBeepSound()
    {
        AudioClip beepSound = GetBeepSound();
        float pitch = GetBeepPitch();
        float volume = GetBeepVolume();
        
        if (beepSound != null && SettingsManager.Instance != null)
        {
            SettingsManager.Instance.PlayDialogueBeep(beepSound, pitch, volume);
        }
    }
    
    private AudioClip GetBeepSound()
    {
        if (currentMicrobeEntry != null && currentMicrobeEntry.dialogueBeepSound != null)
        {
            return currentMicrobeEntry.dialogueBeepSound;
        }
        return defaultBeepSound;
    }
    
    private float GetBeepPitch()
    {
        if (currentMicrobeEntry != null)
        {
            return currentMicrobeEntry.dialogueBeepPitch;
        }
        return defaultPitch;
    }
    
    private float GetBeepVolume()
    {
        if (currentMicrobeEntry != null)
        {
            return currentMicrobeEntry.dialogueBeepVolume;
        }
        return defaultVolume;
    }
    
    public void PlaySingleBeep(MicrobeEncyclopediaEntry microbeEntry = null)
    {
        currentMicrobeEntry = microbeEntry;
        PlayBeepSound();
    }
    
    private void SetTextColorByMood(DialogueMood mood)
    {
        switch (mood)
        {
            case DialogueMood.Angry: dialogueText.color = Color.red; break;
            case DialogueMood.Friendly: dialogueText.color = Color.green; break;
            case DialogueMood.Nervous: dialogueText.color = Color.yellow; break;
            case DialogueMood.Happy: dialogueText.color = Color.cyan; break;
            case DialogueMood.Suspicious: dialogueText.color = Color.magenta; break;
            case DialogueMood.Neutral: dialogueText.color = Color.black; break;
            default: dialogueText.color = Color.white; break;
        }
    }
    
    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        onDialogueComplete?.Invoke();
        onDialogueComplete = null;
    }
    
    private void Update()
    {
        // Ищем зависимости, если они еще не установлены
        if (Instance == null)
        {
            Instance = this;
        }
        
        if (dialoguePanel != null && dialoguePanel.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            DisplayNextSentence();
        }
    }

    public bool IsDialogueActive()
    {
        return dialoguePanel != null && dialoguePanel.activeInHierarchy;
    }
}