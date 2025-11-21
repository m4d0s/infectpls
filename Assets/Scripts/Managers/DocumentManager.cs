using UnityEngine;
using System.Collections.Generic;

public class DocumentManager : MonoBehaviour
{
    public static DocumentManager Instance;
    
    private MicrobeController currentMicrobe;
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    
    public void SetCurrentMicrobe(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        Debug.Log($"DocumentManager: установлен текущий микроб {microbe.data.microbeName}");
    }
    
    public void ApproveCurrentMicrobe()
    {
        if (currentMicrobe != null)
        {
            Debug.Log($"Одобряем микроба: {currentMicrobe.data.microbeName}");
            
            // ВРЕМЕННО: всегда считаем решение правильным для теста
            bool isDecisionCorrect = true;
            
            if (isDecisionCorrect)
            {
                GameManager.Instance.ApproveMicrobe();
            }
            else
            {
                GameManager.Instance.MakeMistake();
            }
            
            currentMicrobe.OnDecisionMade(true);
            currentMicrobe = null;
            UIManager.Instance.HideDocuments();
        }
        else
        {
            Debug.LogError("Нет текущего микроба для одобрения!");
        }
    }

    public void RejectCurrentMicrobe()
    {
        if (currentMicrobe != null)
        {
            Debug.Log($"Отклоняем микроба: {currentMicrobe.data.microbeName}");
            
            // ВРЕМЕННО: всегда считаем решение правильным для теста  
            bool isDecisionCorrect = true;
            
            if (isDecisionCorrect)
            {
                GameManager.Instance.RejectMicrobe();
            }
            else
            {
                GameManager.Instance.MakeMistake();
            }
            
            currentMicrobe.OnDecisionMade(false);
            currentMicrobe = null;
            UIManager.Instance.HideDocuments();
        }
        else
        {
            Debug.LogError("Нет текущего микроба для отклонения!");
        }
    }
    
    private bool CheckDocuments()
    {
        // Базовая проверка - всегда true для теста
        // TODO: Реализовать настоящую проверку документов
        return true;
    }

    public bool CheckDocuments(MicrobeData data)
    {
        List<string> errors = new List<string>();
        
        // Проверка паспорта
        if (data.needsPassport)
        {
            if (string.IsNullOrEmpty(data.passportName))
                errors.Add("Отсутствует имя в паспорте");
                
            if (string.IsNullOrEmpty(data.passportID))
                errors.Add("Отсутствует ID в паспорте");
                
            if (data.passportPhoto == null)
                errors.Add("Отсутствует фото в паспорте");
        }
        
        // Проверка справки о вакцинации
        if (data.needsVaccineCertificate && !data.hasVaccineCertificate)
            errors.Add("Отсутствует справка о вакцинации");
            
        // Проверка особого пропуска
        if (data.needsSpecialPass && !data.hasSpecialPass)
            errors.Add("Отсутствует особый пропуск");
            
        // Проверка на лишние документы
        if (data.hasExtraFakeDocument)
            errors.Add("Обнаружен поддельный документ");
            
        // Логируем результат проверки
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
        }
    }
}