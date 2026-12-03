using System.Text.Json;

namespace QuanLySanBai.Tests.Data;

public static class TestDataReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IEnumerable<T> LoadList<T>(string relativePath)
    {
        var fullPath = Path.Combine(AppContext.BaseDirectory, relativePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Khong tim thay file du lieu test: {fullPath}");

        var json = File.ReadAllText(fullPath);
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions)
            ?? throw new InvalidDataException($"File JSON rong hoac sai dinh dang: {relativePath}");
    }

    public static IEnumerable<LoginCase> LoadLoginCases() => LoadList<LoginCase>("Data/login-cases.json");

    public static IEnumerable<CourtSearchCase> LoadCourtSearchCases() => LoadList<CourtSearchCase>("Data/court-search-cases.json");

    public static IEnumerable<RegisterValidationCase> LoadRegisterValidationCases() => LoadList<RegisterValidationCase>("Data/register-validation-cases.json");
}
