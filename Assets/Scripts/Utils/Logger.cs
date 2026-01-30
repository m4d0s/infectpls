using UnityEngine;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Уровни логирования
/// </summary>
public enum LogLevel
{
    Log = 0,
    Warning = 1,
    Error = 2
}

/// <summary>
/// Улучшенная система логирования - объединяет и улучшает LogManager
/// Предоставляет централизованное логирование с различными уровнями и категориями
/// </summary>
public static class Logger
{
    #region Configuration
    private static StringBuilder logBuffer = new StringBuilder();
    private static bool needsHeader = true;
    private static bool enableFileLogging = true;
    private static bool enableConsoleLogging = true;
    private static LogLevel minLogLevel = LogLevel.Log;
    #endregion

    #region Main Logging Methods
    /// <summary>
    /// Основной метод логирования с поддержкой разных уровней
    /// </summary>
    public static void Log(string message, string category = "System", LogLevel level = LogLevel.Log)
    {
        if (level < minLogLevel) return;
        
        string timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
        string levelPrefix = GetLevelPrefix(level);
        string formattedMessage = $"[{timestamp}] [{category}] {levelPrefix} {message}";
        
        // Добавление в буфер
        if (enableFileLogging)
        {
            if (needsHeader)
            {
                logBuffer.AppendLine("=== КОМПЛЕКСНЫЙ ЛОГ ИГРЫ ===");
                needsHeader = false;
            }
            logBuffer.AppendLine(formattedMessage);
        }
        
        // Вывод в консоль
        if (enableConsoleLogging)
        {
            switch (level)
            {
                case LogLevel.Log:
                    Debug.Log(formattedMessage);
                    break;
                case LogLevel.Warning:
                    Debug.LogWarning(formattedMessage);
                    break;
                case LogLevel.Error:
                    Debug.LogError(formattedMessage);
                    break;
            }
        }
    }

    /// <summary>
    /// Логирование информационных сообщений
    /// </summary>
    public static void Log(string message, string category = "System")
    {
        Log(message, category, LogLevel.Log);
    }

    /// <summary>
    /// Логирование предупреждений
    /// </summary>
    public static void LogWarning(string message, string category = "System")
    {
        Log(message, category, LogLevel.Warning);
    }

    /// <summary>
    /// Логирование ошибок
    /// </summary>
    public static void LogError(string message, string category = "System")
    {
        Log(message, category, LogLevel.Error);
    }
    #endregion

    #region Specialized Logging Methods
    /// <summary>
    /// Логирование решения по микробу
    /// </summary>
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
        
        Log(microbeLog.ToString(), "GameLogic");
    }

    /// <summary>
    /// Логирование состояния игры
    /// </summary>
    public static void LogGameState(int day, int health, int mistakes, float timeRemaining = -1)
    {
        StringBuilder stateLog = new StringBuilder();
        stateLog.AppendLine("=== СОСТОЯНИЕ ИГРЫ ===");
        stateLog.AppendLine($"День: {day}");
        stateLog.AppendLine($"Здоровье: {health}");
        stateLog.AppendLine($"Ошибки: {mistakes}");
        
        if (timeRemaining >= 0)
            stateLog.AppendLine($"Время: {timeRemaining:F1}с");
            
        Log(stateLog.ToString(), "CoreManager");
    }

    /// <summary>
    /// Логирование действий UI
    /// </summary>
    public static void LogUIAction(string action, string details = "")
    {
        string message = string.IsNullOrEmpty(details) ? action : $"{action} - {details}";
        Log(message, "GameUI");
    }

    /// <summary>
    /// Логирование проверки документов
    /// </summary>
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
        
        Log(docLog.ToString(), "GameLogic");
    }

    /// <summary>
    /// Логирование производительности
    /// </summary>
    public static void LogPerformance(string operation, float duration)
    {
        Log($"[PERF] {operation}: {duration:F3}ms", "Performance");
    }

    /// <summary>
    /// Логирование событий сохранения/загрузки
    /// </summary>
    public static void LogSaveOperation(string operation, string slot, bool success)
    {
        string status = success ? "✓" : "✗";
        Log($"{status} {operation} - Слот: {slot}", "SaveManager");
    }

    /// <summary>
    /// Логирование аудио событий
    /// </summary>
    public static void LogAudioEvent(string audioEvent, string clipName = "")
    {
        string message = string.IsNullOrEmpty(clipName) ? audioEvent : $"{audioEvent} - {clipName}";
        Log(message, "Audio");
    }

    /// <summary>
    /// Логирование событий энциклопедии
    /// </summary>
    public static void LogEncyclopediaEvent(string eventName, string microbeName = "")
    {
        string message = string.IsNullOrEmpty(microbeName) ? eventName : $"{eventName} - {microbeName}";
        Log(message, "Encyclopedia");
    }
    #endregion

    #region Utility Methods
    /// <summary>
    /// Получение префикса уровня логирования
    /// </summary>
    private static string GetLevelPrefix(LogLevel level)
    {
        switch (level)
        {
            case LogLevel.Warning:
                return "⚠️";
            case LogLevel.Error:
                return "❌";
            default:
                return "";
        }
    }

    /// <summary>
    /// Получение полного лога сессии
    /// </summary>
    public static void GetFullLog()
    {
        Log("=== ПОЛНЫЙ ЛОГ СЕССИИ ===", "System");
        Debug.Log(logBuffer.ToString());
    }

    /// <summary>
    /// Очистка лога
    /// </summary>
    public static void ClearLog()
    {
        logBuffer.Clear();
        needsHeader = true;
        Log("Лог очищен", "System");
    }

    /// <summary>
    /// Сохранение лога в файл
    /// </summary>
    public static void SaveLogToFile()
    {
        try
        {
            string fileName = $"game_log_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
            string filePath = System.IO.Path.Combine(Application.persistentDataPath, fileName);
            
            System.IO.File.WriteAllText(filePath, logBuffer.ToString());
            Log($"Лог сохранен в файл: {filePath}", "System");
        }
        catch (System.Exception e)
        {
            LogError($"Не удалось сохранить лог в файл: {e.Message}", "System");
        }
    }

    /// <summary>
    /// Настройка параметров логирования
    /// </summary>
    public static void ConfigureLogging(bool fileLogging = true, bool consoleLogging = true, LogLevel minLevel = LogLevel.Log)
    {
        enableFileLogging = fileLogging;
        enableConsoleLogging = consoleLogging;
        minLogLevel = minLevel;
        
        Log($"Логирование сконфигурировано: File={fileLogging}, Console={consoleLogging}, MinLevel={minLevel}", "System");
    }

    /// <summary>
    /// Создание отчета об ошибках
    /// </summary>
    public static string GenerateErrorReport()
    {
        StringBuilder report = new StringBuilder();
        report.AppendLine("=== ОТЧЕТ ОБ ОШИБКАХ ===");
        report.AppendLine($"Время генерации: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine();
        
        // Поиск ошибок в логе
        string[] logLines = logBuffer.ToString().Split('\n');
        int errorCount = 0;
        int warningCount = 0;
        
        foreach (string line in logLines)
        {
            if (line.Contains("❌"))
            {
                report.AppendLine($"ОШИБКА: {line}");
                errorCount++;
            }
            else if (line.Contains("⚠️"))
            {
                report.AppendLine($"ПРЕДУПРЕЖДЕНИЕ: {line}");
                warningCount++;
            }
        }
        
        report.AppendLine();
        report.AppendLine($"Всего ошибок: {errorCount}");
        report.AppendLine($"Всего предупреждений: {warningCount}");
        
        return report.ToString();
    }

    /// <summary>
    /// Получение статистики логирования
    /// </summary>
    public static string GetLoggingStatistics()
    {
        string[] logLines = logBuffer.ToString().Split('\n');
        int totalLines = logLines.Length;
        int errorCount = 0;
        int warningCount = 0;
        
        foreach (string line in logLines)
        {
            if (line.Contains("❌")) errorCount++;
            else if (line.Contains("⚠️")) warningCount++;
        }
        
        return $"Статистика логирования: Всего записей: {totalLines}, Ошибок: {errorCount}, Предупреждений: {warningCount}";
    }
    #endregion
}

/// <summary>
/// Расширение для удобного логирования MonoBehaviour
/// </summary>
public static class MonoBehaviourLoggerExtensions
{
    /// <summary>
    /// Логирование с именем компонента
    /// </summary>
    public static void LogComponent(this MonoBehaviour behaviour, string message, LogLevel level = LogLevel.Log)
    {
        string componentName = behaviour.GetType().Name;
        Logger.Log(message, componentName, level);
    }

    /// <summary>
    /// Логирование предупреждения с именем компонента
    /// </summary>
    public static void LogWarningComponent(this MonoBehaviour behaviour, string message)
    {
        behaviour.LogComponent(message, LogLevel.Warning);
    }

    /// <summary>
    /// Логирование ошибки с именем компонента
    /// </summary>
    public static void LogErrorComponent(this MonoBehaviour behaviour, string message)
    {
        behaviour.LogComponent(message, LogLevel.Error);
    }

    /// <summary>
    /// Логирование производительности метода
    /// </summary>
    public static void LogMethodPerformance(this MonoBehaviour behaviour, string methodName, System.Action method)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        method();
        stopwatch.Stop();
        
        Logger.LogPerformance($"{behaviour.GetType().Name}.{methodName}", stopwatch.ElapsedMilliseconds);
    }
}
