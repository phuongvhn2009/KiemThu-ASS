namespace QuanLySanBai.Tests.AI;

public record AiActionCommand(
    string Intent,
    string? SportName,
    string? Area,
    int DaysOffset,
    bool CancelAfterHold,
    string Reasoning,
    bool UsedGeminiApi);

public record AiExecutionResult(
    string Prompt,
    AiActionCommand Command,
    bool SuccessForUserGoal,
    bool HandledGracefully,
    int OpenSlotCount,
    string Summary,
    string DetailsMarkdown,
    string? ScreenshotPath,
    string ReportMarkdownPath);
