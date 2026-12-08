using Microsoft.Data.SqlClient;

namespace QuanLySanBai.Tests.Data;

public static class SqlServerDataReader
{
    public static IReadOnlyList<T> Query<T>(string connectionString, string sql, Func<SqlDataReader, T> map)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("SqlServerConnectionString khong duoc de trong.", nameof(connectionString));

        var results = new List<T>();
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(map(reader));
        }

        return results;
    }

    public static IEnumerable<LoginCase> LoadLoginCases(string connectionString)
    {
        const string sql = """
            SELECT CaseId, [Group], Login, Password, ExpectSuccess, ExpectedErrorContains, Description
            FROM LoginCases
            ORDER BY CaseId
            """;

        return Query(connectionString, sql, r => new LoginCase(
            GetString(r, "CaseId"),
            GetString(r, "Group"),
            GetString(r, "Login"),
            GetString(r, "Password"),
            r.GetBoolean(r.GetOrdinal("ExpectSuccess")),
            GetNullableString(r, "ExpectedErrorContains"),
            GetString(r, "Description")));
    }

    public static IEnumerable<CourtSearchCase> LoadCourtSearchCases(string connectionString)
    {
        const string sql = """
            SELECT CaseId, [Group], SportName, Area, DaysOffset, ExpectResults, Description
            FROM CourtSearchCases
            ORDER BY CaseId
            """;

        return Query(connectionString, sql, r => new CourtSearchCase(
            GetString(r, "CaseId"),
            GetString(r, "Group"),
            GetNullableString(r, "SportName"),
            GetNullableString(r, "Area"),
            GetNullableInt(r, "DaysOffset"),
            r.GetBoolean(r.GetOrdinal("ExpectResults")),
            GetString(r, "Description")));
    }

    public static IEnumerable<RegisterValidationCase> LoadRegisterValidationCases(string connectionString)
    {
        const string sql = """
            SELECT CaseId, [Group], HoVaTen, SoDienThoai, Email, Password, ConfirmPassword, TargetField, ExpectedErrorContains, Description
            FROM RegisterValidationCases
            ORDER BY CaseId
            """;

        return Query(connectionString, sql, r => new RegisterValidationCase(
            GetString(r, "CaseId"),
            GetString(r, "Group"),
            GetString(r, "HoVaTen"),
            GetString(r, "SoDienThoai"),
            GetString(r, "Email"),
            GetString(r, "Password"),
            GetString(r, "ConfirmPassword"),
            GetString(r, "TargetField"),
            GetString(r, "ExpectedErrorContains"),
            GetString(r, "Description")));
    }

    private static string GetString(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? "" : reader.GetString(ordinal);
    }

    private static string? GetNullableString(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static int? GetNullableInt(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }
}
