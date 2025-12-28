using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Image speakerIcon;
    public TextMeshProUGUI speakerName;
    
    [Header("Settings")]
    public float typingSpeed = 0.05f;
    
    private Queue<DialogueLine> currentDialogue;
    private System.Action onDialogueComplete;
    private bool isTyping = false;
    private string currentSentence;
    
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
            Debug.LogError("DialogueManager: dialoguePanel не назначен в инспекторе. Диалоги будут пропущены.");
            return;
        }

        dialoguePanel.SetActive(false);
    }
    
    public void StartDialogue(MicrobeData microbeData, List<DialogueLine> dialogue, System.Action onComplete = null)
    {
        if (dialoguePanel == null || dialogueText == null || speakerName == null || speakerIcon == null)
        {
            Debug.LogError("DialogueManager: UI ссылки не назначены в инспекторе. Диалог пропущен.");
            onComplete?.Invoke();
            return;
        }

        currentDialogue.Clear();
        onDialogueComplete = onComplete;
        dialoguePanel.SetActive(true);
        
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
            yield return new WaitForSeconds(typingSpeed);
        }
        
        isTyping = false;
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