using NUnit.Framework;

namespace QuanLySanBai.Tests.Utilities;

public static class Log
{
    private static readonly object FileLock = new();
    private static string? _logFilePath;

    public static string? LogFilePath => _logFilePath;

    public static void InitFile(string reportDir)
    {
        lock (FileLock)
        {
            Directory.CreateDirectory(reportDir);
            _logFilePath = Path.Combine(reportDir, $"NhatKy_{DateTime.Now:yyyyMMdd_HHmmss_fff}.log");
        }
    }

    public static string Info(string message) => Write("INFO", message);

    public static string Error(string message) => Write("ERROR", message);

    private static string Write(string level, string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] [T{Environment.CurrentManagedThreadId:00}] {message}";
        TestContext.Progress.WriteLine(line);

        lock (FileLock)
        {
            if (!string.IsNullOrEmpty(_logFilePath))
            {
                File.AppendAllText(_logFilePath, line + Environment.NewLine);
            }
        }

        return line;
    }
}
