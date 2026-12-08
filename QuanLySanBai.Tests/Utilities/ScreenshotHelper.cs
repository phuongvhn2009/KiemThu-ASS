using NUnit.Framework;
using OpenQA.Selenium;

namespace QuanLySanBai.Tests.Utilities;

public static class ScreenshotHelper
{
    public static string GetArtifactsRoot()
        => Environment.GetEnvironmentVariable("TEST_ARTIFACTS")
            ?? TestContext.CurrentContext.WorkDirectory;

    public static string? Capture(IWebDriver? driver, string directory, string? fileNameWithoutExtension = null)
    {
        if (driver is not ITakesScreenshot camera) return null;

        Directory.CreateDirectory(directory);
        var rawName = string.IsNullOrWhiteSpace(fileNameWithoutExtension)
            ? TestContext.CurrentContext.Test.Name
            : fileNameWithoutExtension;
        var invalidChars = Path.GetInvalidFileNameChars();
        var safeName = string.Concat(rawName.Select(c => invalidChars.Contains(c) ? '_' : c));
        var filePath = Path.Combine(directory, $"{safeName}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.png");

        camera.GetScreenshot().SaveAsFile(filePath);
        TestContext.AddTestAttachment(filePath);
        return filePath;
    }

    public static string? CaptureSlotScan(IWebDriver? driver, string label)
    {
        var dir = Path.Combine(GetArtifactsRoot(), "slot-scans");
        var path = Capture(driver, dir, $"ScanSlot_{label}");
        if (!string.IsNullOrEmpty(path))
            Log.Info($"SLOT_SCAN_PNG={path}");
        return path;
    }
}
