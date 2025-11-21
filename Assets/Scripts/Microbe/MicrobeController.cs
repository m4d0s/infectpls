using UnityEngine;

public class MicrobeController : MonoBehaviour
{
    public MicrobeData data;
    private Vector3 targetPosition;
    private bool isMoving = true;
    
    public void Initialize(MicrobeData microbeData)
    {
        data = microbeData;
        GetComponent<SpriteRenderer>().color = data.color;
        targetPosition = new Vector3(0, 0, 0);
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
            DialogueManager.Instance.StartDialogue(data, data.greetingDialogues, OnDialogueComplete);
        }
        else
        {
            // Если нет специального диалога, сразу показываем документы
            DocumentManager.Instance.SetCurrentMicrobe(this);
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
        Destroy(gameObject, 2f);
    }
    
    private void MoveToQuarantine()
    {
        targetPosition = new Vector3(-5, 0, 0);
        isMoving = true;
        Destroy(gameObject, 2f);
    }
}