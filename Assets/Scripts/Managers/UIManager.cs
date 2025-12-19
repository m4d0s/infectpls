using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    [Header("Main UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI mistakesText;
    public TextMeshProUGUI dayText;
    
    [Header("Document Check UI")]
    public GameObject documentPanel;
    public Image microbePhoto;
    public TextMeshProUGUI microbeNameText;
    public TextMeshProUGUI microbeTypeText;

    public Image passportDocumentIconImage;
    public Image vaccineCertificateDocumentIconImage;
    public Image specialPassDocumentIconImage;
    
    [Header("Document Action Buttons")]
    public GameObject documentActionsPanel;
    public Button askAdditionalDocumentsButton;
    public Button approveButton;
    public Button rejectButton;
    
    [Header("Player Response UI")]
    public GameObject responsePanel;
    // ЗАДАЁМ КОНКРЕТНЫЕ КНОПКИ ПОД КАЖДОЕ ДЕЙСТВИЕ
    public Button askDocumentsButton;       // "Предъявите документы"
    public Button questionAppearanceButton; // "У вас странный вид..."
    public Button approveImmediatelyButton; // "Проходите"  
    public Button rejectImmediatelyButton;  // "Отказать"
    
    private MicrobeController currentMicrobe;
    private Coroutine showButtonsCoroutine;

    [Header("Special Day UI")]
    public GameObject specialDayPanel;
    public TextMeshProUGUI specialDayText;
    public Button specialDayConfirmButton;


    [Header("DNA UI")]
    public Button checkDNAButton; // Привязать в инспекторе

    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    
    private void Start()
    {
        UpdateScore(0);
        UpdateMistakes(0);
        UpdateDay(1);
        
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        responsePanel.SetActive(false);
        
        // Настраиваем кнопки действий с документами
        askAdditionalDocumentsButton.onClick.AddListener(OnAskAdditionalDocuments);
        approveButton.onClick.AddListener(OnApproveFromDocuments);
        rejectButton.onClick.AddListener(OnRejectFromDocuments);
        
        // Настраиваем кнопки ответов игрока ОДИН РАЗ в Start
        askDocumentsButton.onClick.AddListener(OnAskForDocuments);
        questionAppearanceButton.onClick.AddListener(OnQuestionAppearance);
        approveImmediatelyButton.onClick.AddListener(OnApproveImmediately);
        rejectImmediatelyButton.onClick.AddListener(OnRejectImmediately);
        
        // Устанавливаем текст кнопок ОДИН РАЗ
        askDocumentsButton.GetComponentInChildren<TextMeshProUGUI>().text = "Предъявите документы";
        questionAppearanceButton.GetComponentInChildren<TextMeshProUGUI>().text = "У вас странный вид...";
        approveImmediatelyButton.GetComponentInChildren<TextMeshProUGUI>().text = "Проходите";
        rejectImmediatelyButton.GetComponentInChildren<TextMeshProUGUI>().text = "Отказать";
    
        checkDNAButton.onClick.AddListener(OnCheckDNA);
        checkDNAButton.GetComponentInChildren<TextMeshProUGUI>().text = "Проверить ДНК";

        specialDayPanel.SetActive(false);
        specialDayConfirmButton.onClick.AddListener(() =>
        {
            specialDayPanel.SetActive(false);
        });

    }

    private void OnCheckDNA()
    {
        responsePanel.SetActive(false);

        bool dnaMatch = DocumentManager.Instance.CheckDNA(currentMicrobe.data);

        List<DialogueLine> result = new List<DialogueLine>();

        if (dnaMatch)
        {
            result.Add(new DialogueLine {
                text = "ДНК совпадает. Нарушений не обнаружено.",
                mood = DialogueMood.Friendly
            });
        }
        else
        {
            result.Add(new DialogueLine {
                text = "ДНК НЕ совпадает! Обнаружена подмена.",
                mood = DialogueMood.Angry
            });
        }

        DialogueManager.Instance.StartDialogue(
            currentMicrobe.data,
            result,
            () => ShowPlayerResponseOptions(currentMicrobe)
        );
    }


    // ПРОСТОЙ МЕТОД ДЛЯ ПОКАЗА ВАРИАНТОВ ОТВЕТА
    public void ShowPlayerResponseOptions(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        DocumentManager.Instance.SetCurrentMicrobe(microbe);
        responsePanel.SetActive(true);
        // Больше не нужно настраивать кнопки каждый раз!
    }
    
    public void ShowSpecialDayWarning(string text)
    {
        specialDayText.text = text;
        specialDayPanel.SetActive(true);
    }


    // === ОБРАБОТЧИКИ КНОПОК ИГРОКА ===
    
    private void OnAskForDocuments()
    {
        responsePanel.SetActive(false);
        
        if (currentMicrobe.data.whenAskedForDocuments != null && currentMicrobe.data.whenAskedForDocuments.Count > 0)
        {
            DialogueManager.Instance.StartDialogue(currentMicrobe.data, currentMicrobe.data.whenAskedForDocuments, () => {
                ShowDocuments(currentMicrobe.data);
            });
        }
        else
        {
            ShowDocuments(currentMicrobe.data);
        }
    }

    private void OnQuestionAppearance()
    {
        responsePanel.SetActive(false);
        
        if (currentMicrobe.data.whenQuestioned != null && currentMicrobe.data.whenQuestioned.Count > 0)
        {
            DialogueManager.Instance.StartDialogue(currentMicrobe.data, currentMicrobe.data.whenQuestioned, () => {
                ShowPlayerResponseOptions(currentMicrobe);
            });
        }
        else
        {
            List<DialogueLine> defaultResponse = new List<DialogueLine>
            {
                new DialogueLine { text = "Это моя естественная форма!", mood = DialogueMood.Nervous }
            };
            DialogueManager.Instance.StartDialogue(currentMicrobe.data, defaultResponse, () => {
                ShowPlayerResponseOptions(currentMicrobe);
            });
        }
    }
    
    private void OnApproveImmediately()
    {
        responsePanel.SetActive(false);
        DocumentManager.Instance.ApproveCurrentMicrobe();
    }
    
    private void OnRejectImmediately()
    {
        responsePanel.SetActive(false);
        DocumentManager.Instance.RejectCurrentMicrobe();
    }

    // === МЕТОДЫ ДЛЯ ДОКУМЕНТОВ ===
    
    public void ShowDocuments(MicrobeData data)
    {
        documentPanel.SetActive(true);
        documentActionsPanel.SetActive(false);
        responsePanel.SetActive(false);

        microbePhoto.sprite = data.passportPhoto != null ? data.passportPhoto : (data.appearance != null ? data.appearance : null);
        microbeNameText.text = data.microbeName;
        microbeTypeText.text = data.type.ToString();

        if (passportDocumentIconImage != null)
        {
            passportDocumentIconImage.sprite = data.passportDocumentIcon;
            passportDocumentIconImage.gameObject.SetActive(data.needsPassport);
        }

        if (vaccineCertificateDocumentIconImage != null)
        {
            vaccineCertificateDocumentIconImage.sprite = data.vaccineCertificateDocumentIcon;
            vaccineCertificateDocumentIconImage.gameObject.SetActive(data.needsVaccineCertificate);
        }

        if (specialPassDocumentIconImage != null)
        {
            specialPassDocumentIconImage.sprite = data.specialPassDocumentIcon;
            specialPassDocumentIconImage.gameObject.SetActive(data.needsSpecialPass);
        }
        
        DocumentManager.Instance.SetCurrentMicrobe(currentMicrobe);
        
        if (showButtonsCoroutine != null)
            StopCoroutine(showButtonsCoroutine);
        showButtonsCoroutine = StartCoroutine(ShowDocumentActionsAfterDelay(2f));
    }

    private IEnumerator ShowDocumentActionsAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        documentActionsPanel.SetActive(true);
        responsePanel.SetActive(true);
    }

    
    private void OnAskAdditionalDocuments()
    {
        documentActionsPanel.SetActive(false);
        
        List<DialogueLine> response = new List<DialogueLine>
        {
            new DialogueLine { text = "Каких ещё документов? У меня есть только паспорт!", mood = DialogueMood.Nervous }
        };
        
        DialogueManager.Instance.StartDialogue(currentMicrobe.data, response, () => {
            ShowPlayerResponseOptions(currentMicrobe);
        });
    }
    
    private void OnApproveFromDocuments()
    {
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        DocumentManager.Instance.ApproveCurrentMicrobe();
    }
    
    private void OnRejectFromDocuments()
    {
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        DocumentManager.Instance.RejectCurrentMicrobe();
    }
    
    public void HideDocuments()
    {
        documentPanel.SetActive(false);
        documentActionsPanel.SetActive(false);
        responsePanel.SetActive(false);
        
        if (showButtonsCoroutine != null)
        {
            StopCoroutine(showButtonsCoroutine);
            showButtonsCoroutine = null;
        }
    }
    
    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
    
    public void UpdateMistakes(int mistakes)
    {
        mistakesText.text = $"Mistakes: {mistakes}/3";
    }
    
    public void UpdateDay(int day)
    {
        dayText.text = $"Day: {day}";
    }
}