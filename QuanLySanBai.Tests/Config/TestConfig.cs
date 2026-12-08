namespace QuanLySanBai.Tests.Config;

public class TestConfig
{
    public string BaseUrl { get; set; } = "";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 30;
    public bool Headless { get; set; } = false;
    public int WindowWidth { get; set; } = 1440;
    public int WindowHeight { get; set; } = 1000;
    public string? UserLoginOverride { get; set; }
    public string? UserPasswordOverride { get; set; }
    public bool CaptureScreenshotOnPass { get; set; } = true;
    public string AdminLogin { get; set; } = "0991111101";
    public string AdminPassword { get; set; } = "BEF35744806EF34D5CA8952Fa!";
    public string OwnerLogin { get; set; } = "0991111102";
    public string OwnerPassword { get; set; } = "489649B39EBE62A35706A523a!";
    public string CustomerLogin { get; set; } = "0991111103";
    public string CustomerPassword { get; set; } = "FDFA6A71E713FB94B527C660a!";
    public string? GeminiApiKey { get; set; }
    public string GeminiModel { get; set; } = "gemini-2.5-flash";
    public string DataSource { get; set; } = "Json";
    public string? SqlServerConnectionString { get; set; }
}
