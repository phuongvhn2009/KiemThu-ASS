namespace QuanLySanBai.Tests.Data;

public record LoginCase(
    string CaseId,
    string Group,
    string Login,
    string Password,
    bool ExpectSuccess,
    string? ExpectedErrorContains,
    string Description)
{
    public override string ToString() => $"{CaseId}_{Group}";
}
