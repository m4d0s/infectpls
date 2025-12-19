using UnityEngine;

public class MicrobeController : MonoBehaviour
{
    public MicrobeData data;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Vector3 targetPosition;
    private bool isMoving = true;
    
    public void Initialize(MicrobeData microbeData)
    {
        data = microbeData;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = data.color;
            spriteRenderer.sprite = data.worldSprite != null ? data.worldSprite : data.appearance;
        }
        targetPosition = new Vector3(0, 0, 0);
        gameObject.SetActive(true);
        isMoving = true;
    }
    
    private void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, 2f * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                isMoving = false;
                StartDialogue(); // Запускаем диалог
            }
        }
    }
    
    private void StartDialogue()
    {
        if (data.greetingDialogues != null && data.greetingDialogues.Count > 0)
        {
            // ИСПРАВЛЕНИЕ: передаем data (MicrobeData), а не this (MicrobeController)
            if (DialogueManager.Instance == null)
            {
                OnDialogueComplete();
                return;
            }

            DialogueManager.Instance.StartDialogue(data, data.greetingDialogues, OnDialogueComplete);
        }
        else
        {
            // Если нет специального диалога, сразу показываем варианты ответов игрока
            OnDialogueComplete();
        }
    }
    
    // Добавляем метод-колбек для завершения диалога
    private void OnDialogueComplete()
    {
        // После диалога показываем варианты ответов игрока
        UIManager.Instance.ShowPlayerResponseOptions(this);
    }
    
    // Вызывается когда игрок принимает решение
    public void OnDecisionMade(bool approved)
    {
        if (approved)
        {
            // Микроб проходит дальше
            MoveToExit();
        }
        else
        {
            // Микроб отправляется в карантин
            MoveToQuarantine();
        }
    }
    
    private void MoveToExit()
    {
        targetPosition = new Vector3(5, 0, 0);
        isMoving = true;
        gameObject.SetActive(false);
        // Destroy(gameObject, 2f);
    }
    
    private void MoveToQuarantine()
    {
        targetPosition = new Vector3(-5, 0, 0);
        isMoving = true;
        gameObject.SetActive(false);
        // Destroy(gameObject, 2f);
    }
}