using UnityEngine;
using System.Collections.Generic;
using System.Text;

public static class LogManager
{
    private static StringBuilder logBuffer = new StringBuilder();
    private static bool needsHeader = true;
    
    public static void Log(string message, string manager = "System")
    {
        string timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
        string formattedMessage = $"[{timestamp}] [{manager}] {message}";
        
        if (needsHeader)
        {
            logBuffer.AppendLine("=== КОМПЛЕКСНЫЙ ЛОГ ИГРЫ ===");
            needsHeader = false;
        }
        
        logBuffer.AppendLine(formattedMessage);
        Debug.Log(formattedMessage);
    }
    
    public static void LogWarning(string message, string manager = "System")
    {
        string timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
        string formattedMessage = $"[{timestamp}] [{manager}] ⚠️ {message}";
        
        logBuffer.AppendLine(formattedMessage);
        Debug.LogWarning(formattedMessage);
    }
    
    public static void LogError(string message, string manager = "System")
    {
        string timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
        string formattedMessage = $"[{timestamp}] [{manager}] ❌ {message}";
        
        logBuffer.AppendLine(formattedMessage);
        Debug.LogError(formattedMessage);
    }
    
    public static void LogMicrobeDecision(MicrobeData data, bool dnaValid, bool documentsValid, bool playerDecision, bool shouldApprove)
    {
        StringBuilder microbeLog = new StringBuilder();
        microbeLog.AppendLine("=== РЕШЕНИЕ ПО МИКРОБУ ===");
        microbeLog.AppendLine($"Микроб: {data.microbeName} ({data.type})");
        microbeLog.AppendLine($"Рекомендация: {(shouldApprove ? "ОДОБРИТЬ" : "ОТКАЗАТЬ")}");
        microbeLog.AppendLine($"Решение игрока: {(playerDecision ? "ОДОБРИТЬ" : "ОТКАЗАТЬ")}");
        microbeLog.AppendLine($"Результат: {(shouldApprove == playerDecision ? "✓ ВЕРНО" : "✗ ОШИБКА")}");
        
        microbeLog.AppendLine("Проверки:");
        microbeLog.AppendLine($"  ДНК: {(dnaValid ? "✓" : "✗")}");
        microbeLog.AppendLine($"  Документы: {(documentsValid ? "✓" : "✗")}");
        microbeLog.AppendLine($"  Опасность: {(!data.isDangerous ? "✓" : "✗")}");
        microbeLog.AppendLine($"  Поддельные доки: {(!data.hasForgedDocuments ? "✓" : "✗")}");
        
        Log(microbeLog.ToString(), "DocumentManager");
    }
    
    public static void LogGameState(int day, int health, int mistakes, float timeRemaining = -1)
    {
        StringBuilder stateLog = new StringBuilder();
        stateLog.AppendLine("=== СОСТОЯНИЕ ИГРЫ ===");
        stateLog.AppendLine($"День: {day}");
        stateLog.AppendLine($"Здоровье: {health}");
        stateLog.AppendLine($"Ошибки: {mistakes}");
        
        if (timeRemaining >= 0)
            stateLog.AppendLine($"Время: {timeRemaining:F1}с");
            
        Log(stateLog.ToString(), "GameManager");
    }
    
    public static void LogUIAction(string action, string details = "")
    {
        string message = string.IsNullOrEmpty(details) ? action : $"{action} - {details}";
        Log(message, "UIManager");
    }
    
    public static void LogDocumentCheck(MicrobeData data, List<string> errors)
    {
        StringBuilder docLog = new StringBuilder();
        docLog.AppendLine($"=== ПРОВЕРКА ДОКУМЕНТОВ: {data.microbeName} ===");
        
        if (errors.Count == 0)
        {
            docLog.AppendLine("✓ Все документы в порядке");
        }
        else
        {
            docLog.AppendLine("✗ Обнаружены проблемы:");
            foreach (string error in errors)
            {
                docLog.AppendLine($"  - {error}");
            }
        }
        
        Log(docLog.ToString(), "DocumentManager");
    }
    
    public static void GetFullLog()
    {
        Log("=== ПОЛНЫЙ ЛОГ СЕССИИ ===", "System");
        Debug.Log(logBuffer.ToString());
    }
    
    public static void ClearLog()
    {
        logBuffer.Clear();
        needsHeader = true;
        Log("Лог очищен", "System");
    }
}
