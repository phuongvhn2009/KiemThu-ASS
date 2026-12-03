namespace QuanLySanBai.Tests.Config;

public class TestConfig
{
    public string BaseUrl { get; set; } = "";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 30;
    public bool Headless { get; set; } = true;
    public int WindowWidth { get; set; } = 1440;
    public int WindowHeight { get; set; } = 1000;
    public string? UserLoginOverride { get; set; }
    public string? UserPasswordOverride { get; set; }
}
