namespace QuanLySanBai.Tests.Data;

public record CourtSearchCase(
    string CaseId,
    string Group,
    string? SportName,
    string? Area,
    int? DaysOffset,
    bool ExpectResults,
    string Description)
{
    public override string ToString() => $"{CaseId}_{Group}";
}
