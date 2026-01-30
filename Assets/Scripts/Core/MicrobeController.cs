using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Контроллер микроба - управляет поведением отдельного микроба
/// </summary>
public class MicrobeController : MonoBehaviour
{
    [Header("Microbe Data")]
    public MicrobeData data;
    
    [Header("Visual Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // Внутренние переменные
    private Vector3 targetPosition;
    private bool isMoving = true;

    /// <summary>
    /// Инициализация микроба
    /// </summary>
    public void Initialize(MicrobeData microbeData)
    {
        data = microbeData;
        
        // Поиск SpriteRenderer
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        // Установка спрайта
        if (spriteRenderer != null && data != null)
        {
            Sprite sprite = data.generatedPhoto ?? data.normalPhoto;
            if (sprite != null)
            {
                spriteRenderer.sprite = sprite;
                Debug.Log($"Установлен спрайт для микроба {data.realName}: {sprite.name}");
            }
            else
            {
                Debug.LogWarning($"Не удалось найти спрайт для микроба {data.realName}");
            }
        }
        
        // Начальная позиция и активация
        transform.position = GetRandomSpawnPosition();
        targetPosition = GetRandomTargetPosition();
        gameObject.SetActive(true);
        
        Debug.Log($"Микроб {data?.realName} инициализирован");
    }

    private void Update()
    {
        // Проверка на паузу
        if (GameUI.Instance != null && GameUI.Instance.IsPaused)
            return;
            
        if (isMoving && data != null)
        {
            MoveToTarget();
        }
    }

    /// <summary>
    /// Движение к цели
    /// </summary>
    private void MoveToTarget()
    {
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            // Достигли цели - останавливаемся
            isMoving = false;
            Debug.Log($"Микроб {data.realName} достиг цели и остановился");
        }
        else
        {
            float speed = data.movementSpeed;
            if (speed <= 0)
            {
                speed = 5f; // Минимальная скорость если не установлена
                Debug.LogWarning($"Скорость микроба {data.realName} была 0, установлена минимальная: {speed}");
            }
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Запуск диалога
    /// </summary>
    public void StartDialogue()
    {
        if (data?.passportDialogues != null && data.passportDialogues.Count > 0)
        {
            if (GameLogic.Instance != null)
            {
                // Выбираем ОДНУ случайную строку из диалогов паспорта
                DialogueLine randomDialogue = data.passportDialogues[UnityEngine.Random.Range(0, data.passportDialogues.Count)];
                List<DialogueLine> dialogueList = new List<DialogueLine> { randomDialogue };
                
                GameLogic.Instance.StartDialogue(data, dialogueList, OnDialogueComplete);
                Debug.Log($"Запущен диалог: {randomDialogue.text}");
            }
            else
            {
                Debug.LogWarning("GameLogic.Instance не найден");
                OnDialogueComplete();
            }
        }
        else
        {
            Debug.Log("Нет диалогов у микроба, пропускаем");
            OnDialogueComplete();
        }
    }

    /// <summary>
    /// Обработчик завершения диалога
    /// </summary>
    private void OnDialogueComplete()
    {
        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowPlayerResponseOptions(this);
        }
        else
        {
            Debug.LogWarning("GameUI.Instance не найден");
        }
    }

    /// <summary>
    /// Получить случайную позицию для спавна
    /// </summary>
    private Vector3 GetRandomSpawnPosition()
    {
        // Позиции за пределами экрана
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return Vector3.zero;

        float height = mainCamera.orthographicSize;
        float width = height * mainCamera.aspect;

        int side = Random.Range(0, 4);
        Vector3 pos = Vector3.zero;

        switch (side)
        {
            case 0: // Верх
                pos = new Vector3(Random.Range(-width, width), height, 0);
                break;
            case 1: // Право
                pos = new Vector3(width, Random.Range(-height, height), 0);
                break;
            case 2: // Низ
                pos = new Vector3(Random.Range(-width, width), -height, 0);
                break;
            case 3: // Лево
                pos = new Vector3(-width, Random.Range(-height, height), 0);
                break;
        }

        return pos;
    }

    /// <summary>
    /// Получить случайную целевую позицию
    /// </summary>
    private Vector3 GetRandomTargetPosition()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return transform.position;

        float height = mainCamera.orthographicSize * 0.8f;
        float width = height * mainCamera.aspect * 0.8f;

        return new Vector3(
            Random.Range(-width, width),
            Random.Range(-height, height),
            0
        );
    }

    /// <summary>
    /// Установить движение
    /// </summary>
    public void SetMovement(bool enabled)
    {
        isMoving = enabled;
    }

    /// <summary>
    /// Получить данные микроба
    /// </summary>
    public MicrobeData GetData()
    {
        return data;
    }

    /// <summary>
    /// Обработка решения игрока
    /// </summary>
    public void OnDecisionMade(bool approved)
    {
        if (approved)
        {
            // Движение к выходу если одобрен
            MoveToExit();
        }
        else
        {
            // Движение к карантину если отклонен
            MoveToQuarantine();
        }
    }

    /// <summary>
    /// Движение к выходу
    /// </summary>
    private void MoveToExit()
    {
        targetPosition = new Vector3(5, 0, 0);
        isMoving = true;
        
        // Отключаем объект после достижения цели
        StartCoroutine(DisableAfterDelay(2f));
    }

    /// <summary>
    /// Движение к карантину
    /// </summary>
    private void MoveToQuarantine()
    {
        targetPosition = new Vector3(-5, 0, 0);
        isMoving = true;
        
        // Отключаем объект после достижения цели
        StartCoroutine(DisableAfterDelay(2f));
    }

    /// <summary>
    /// Отключение объекта через время
    /// </summary>
    private System.Collections.IEnumerator DisableAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }
}