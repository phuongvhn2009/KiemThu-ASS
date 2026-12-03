using NUnit.Framework;
using OpenQA.Selenium;
using QuanLySanBai.Tests.Config;
using QuanLySanBai.Tests.Pages;

namespace QuanLySanBai.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestConfig Config = null!;
    protected CourtsPage CourtsPage = null!;
    protected LoginPage LoginPage = null!;

    [SetUp]
    public void SetUp()
    {
        Config = ConfigReader.Load();
        Driver = DriverFactory.Create(Config);
        CourtsPage = new CourtsPage(Driver, Config.TimeoutSeconds);
        LoginPage = new LoginPage(Driver, Config.TimeoutSeconds);
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            Driver?.Quit();
        }
        finally
        {
            Driver?.Dispose();
        }
    }
}
