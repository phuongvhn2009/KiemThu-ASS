using System.Text.Json;
using QuanLySanBai.Tests.Config;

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

    private static bool UseSqlServer(out string connectionString)
    {
        var config = ConfigReader.Load();
        if (string.Equals(config.DataSource, "SqlServer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(config.SqlServerConnectionString))
        {
            connectionString = config.SqlServerConnectionString;
            return true;
        }

        connectionString = "";
        return false;
    }

    public static IEnumerable<LoginCase> LoadLoginCases() =>
        UseSqlServer(out var conn)
            ? SqlServerDataReader.LoadLoginCases(conn)
            : LoadList<LoginCase>("Data/login-cases.json");

    public static IEnumerable<CourtSearchCase> LoadCourtSearchCases() =>
        UseSqlServer(out var conn)
            ? SqlServerDataReader.LoadCourtSearchCases(conn)
            : LoadList<CourtSearchCase>("Data/court-search-cases.json");

    public static IEnumerable<RegisterValidationCase> LoadRegisterValidationCases() =>
        UseSqlServer(out var conn)
            ? SqlServerDataReader.LoadRegisterValidationCases(conn)
            : LoadList<RegisterValidationCase>("Data/register-validation-cases.json");
}
