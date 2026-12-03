namespace QuanLySanBai.Tests.Data;

public record RegisterValidationCase(
    string CaseId,
    string Group,
    string HoVaTen,
    string SoDienThoai,
    string Email,
    string Password,
    string ConfirmPassword,
    string TargetField,
    string ExpectedErrorContains,
    string Description)
{
    public override string ToString() => $"{CaseId}_{Group}";
}
