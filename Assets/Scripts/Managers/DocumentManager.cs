using UnityEngine;
using System.Collections.Generic; // Добавляем эту строку!

public class DocumentManager : MonoBehaviour
{
    public static DocumentManager Instance;

    private MicrobeController currentMicrobe;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("DocumentManager: Awake() - установлен как Instance");
        }
        else
        {
            Debug.Log("DocumentManager: Уничтожен дубликат");
            Destroy(gameObject);
        }
    }

    public MicrobeController CurrentMicrobe => currentMicrobe;

    public void SetCurrentMicrobe(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        Debug.Log($"DocumentManager: установлен текущий микроб {microbe.data.microbeName}");
    }

    public void ApproveCurrentMicrobe()
    {
        ProcessDecision(true);
    }

    public void RejectCurrentMicrobe()
    {
        ProcessDecision(false);
    }

    private void ProcessDecision(bool approved)
    {
        if (currentMicrobe == null)
        {
            Debug.LogWarning("DocumentManager: Нет текущего микроба для решения!");
            return;
        }

        bool dnaValid = CheckDNA(currentMicrobe.data);
        {
            GameManager.Instance.MakeMistake();
        }

        // Сначала сбрасываем микроб, потом вызываем обработку
        currentMicrobe.OnDecisionMade(approved);
        currentMicrobe = null;
        UIManager.Instance.HideDocuments();
        
        // Вызываем OnMicrobeProcessed только если игра не окончена
        if (GameManager.Instance != null && !GameManager.Instance.isGameOver && !GameManager.Instance.isDayOver)
        {
            GameManager.Instance.OnMicrobeProcessed();
        }
        else
        {
            Debug.Log("DocumentManager: Игра окончена или день завершен, обработка микроба пропущена");
        }
    }

    public bool CheckDNA(MicrobeData data)
    {
        if (string.IsNullOrEmpty(data.passportDNA) || string.IsNullOrEmpty(data.realDNA))
        {
            Debug.Log("DNA отсутствует");
            return false;
        }

        bool match = data.passportDNA == data.realDNA;
        Debug.Log(match ? "DNA совпадает" : "DNA НЕ совпадает");
        return match;
    }

    public bool CheckDocuments(MicrobeData data)
    {
        List<string> errors = new List<string>();

        // СПЕШЛ-ДЕНЬ: всем нужен особый пропуск
        if (GameManager.Instance.isSpecialDay && !data.hasSpecialPass)
        {
            errors.Add("Нет особого пропуска (спешл-день)");
        }


        if (data.needsPassport)
        {
            if (string.IsNullOrEmpty(data.passportName))
                errors.Add("Отсутствует имя в паспорте");
            if (string.IsNullOrEmpty(data.passportID))
                errors.Add("Отсутствует ID в паспорте");
            if (data.passportPhoto == null)
                errors.Add("Отсутствует фото в паспорте");
        }

        if (data.needsVaccineCertificate && !data.hasVaccineCertificate)
            errors.Add("Отсутствует справка о вакцинации");

        if (data.needsSpecialPass && !data.hasSpecialPass)
            errors.Add("Отсутствует особый пропуск");

        if (data.hasExtraFakeDocument)
            errors.Add("Обнаружен поддельный документ");

        if (errors.Count > 0)
        {
            Debug.Log($"ПРОВЕРКА НЕ ПРОЙДЕНА. Ошибки: {string.Join(", ", errors)}");
            return false;
        }
        else
        {
            Debug.Log("ПРОВЕРКА ПРОЙДЕНА УСПЕШНО");
            return true;
        }
    }

    private void Update()
    {
        // Ищем зависимости, если они еще не установлены
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void DebugCurrentMicrobeInfo()
    {
        if (currentMicrobe != null)
        {
            Debug.Log($"=== ИНФО О МИКРОБЕ ===");
            Debug.Log($"Имя: {currentMicrobe.data.microbeName}");
            Debug.Log($"Тип: {currentMicrobe.data.type}");
            Debug.Log($"Опасен: {currentMicrobe.data.isDangerous}");
            Debug.Log($"Нужна справка: {currentMicrobe.data.needsVaccineCertificate}");
            Debug.Log($"Есть справка: {currentMicrobe.data.hasVaccineCertificate}");
            Debug.Log($"Поддельные доки: {currentMicrobe.data.hasForgedDocuments}");
            Debug.Log($"DNA паспорта: {currentMicrobe.data.passportDNA}");
            Debug.Log($"DNA реальный: {currentMicrobe.data.realDNA}");
        }
    }
}
