using UnityEngine;
using System.Collections.Generic;
using System.Text;

public class DocumentManager : MonoBehaviour
{
    public static DocumentManager Instance;

    private MicrobeController currentMicrobe;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            LogManager.Log("DocumentManager инициализирован", "DocumentManager");
        }
        else
        {
            LogManager.Log("DocumentManager: уничтожен дубликат", "DocumentManager");
            Destroy(gameObject);
        }
    }

    public MicrobeController CurrentMicrobe => currentMicrobe;

    public void SetCurrentMicrobe(MicrobeController microbe)
    {
        currentMicrobe = microbe;
        LogManager.Log($"Установлен текущий микроб: {microbe.data.microbeName}", "DocumentManager");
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
            LogManager.LogWarning("Нет текущего микроба для решения!", "DocumentManager");
            return;
        }

        bool dnaValid = CheckDNA(currentMicrobe.data);
        bool documentsValid = CheckDocuments(currentMicrobe.data);
        
        // Определяем правильное решение
        bool shouldApprove = dnaValid && documentsValid && !currentMicrobe.data.isDangerous && !currentMicrobe.data.hasForgedDocuments;
        
        // Ошибка засчитывается если игрок принял неверное решение
        bool wasMistake = approved != shouldApprove;
        
        // Комплексный лог решения
        LogManager.LogMicrobeDecision(currentMicrobe.data, dnaValid, documentsValid, approved, shouldApprove);
        
        // Проигрываем звук действия
        if (SettingsManager.Instance != null)
        {
            if (wasMistake)
            {
                SettingsManager.Instance.PlayMistakeSound();
            }
            else if (approved)
            {
                SettingsManager.Instance.PlayApproveSound();
            }
            else
            {
                SettingsManager.Instance.PlayRejectSound();
            }
        }
        
        // Обновляем энциклопедию
        if (EncyclopediaManager.Instance != null)
        {
            EncyclopediaManager.Instance.OnMicrobeEncountered(currentMicrobe.data, wasMistake, approved);
        }
        
        if (wasMistake)
        {
            GameManager.Instance.MakeMistake();
        }
        else if (approved)
        {
            GameManager.Instance.ApproveMicrobe();
        }
        else
        {
            GameManager.Instance.RejectMicrobe();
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
            LogManager.Log("DNA отсутствует", "DocumentManager");
            return false;
        }

        bool match = data.passportDNA == data.realDNA;
        LogManager.Log($"DNA проверка: {(match ? "совпадает" : "НЕ совпадает")}", "DocumentManager");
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

        // Комплексный лог проверки документов
        LogManager.LogDocumentCheck(data, errors);

        return errors.Count == 0;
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
            StringBuilder info = new StringBuilder();
            info.AppendLine("=== ИНФО О МИКРОБЕ ===");
            info.AppendLine($"Имя: {currentMicrobe.data.microbeName}");
            info.AppendLine($"Тип: {currentMicrobe.data.type}");
            info.AppendLine($"Опасен: {currentMicrobe.data.isDangerous}");
            info.AppendLine($"Нужна справка: {currentMicrobe.data.needsVaccineCertificate}");
            info.AppendLine($"Есть справка: {currentMicrobe.data.hasVaccineCertificate}");
            info.AppendLine($"Поддельные доки: {currentMicrobe.data.hasForgedDocuments}");
            info.AppendLine($"DNA паспорта: {currentMicrobe.data.passportDNA}");
            info.AppendLine($"DNA реальный: {currentMicrobe.data.realDNA}");
            
            LogManager.Log(info.ToString(), "DocumentManager");
        }
    }
}
