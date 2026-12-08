using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Pages;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Infrastructure;

[TestFixtureSource(typeof(TestSettings), nameof(TestSettings.Browsers))]
public abstract class BaseTest(BrowserType browser)
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected MainPage Page { get; private set; } = null!;

    [OneTimeSetUp]
    public void StartBrowser()
    {
        Driver = DriverFactory.Create(browser, TestSettings.Headless);
    }

    [SetUp]
    public void OpenSite()
    {
        Driver.Navigate().GoToUrl(TestSettings.SiteUrl);
        Page = new MainPage(Driver);
    }

    [TearDown]
    public void CleanUp()
    {
        Driver.DismissAlertIfPresent();

        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            SaveScreenshot();
        }
    }

    [OneTimeTearDown]
    public void StopBrowser()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }

    private void SaveScreenshot()
    {
        try
        {
            string name = string.Concat(TestContext.CurrentContext.Test.FullName.Split(Path.GetInvalidFileNameChars()));
            string file = Path.Combine(TestSettings.ScreenshotDirectory, $"{name}.png");
            ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
            TestContext.AddTestAttachment(file, "Screenshot at failure");
        }
        catch (WebDriverException ex)
        {
            TestContext.Progress.WriteLine($"Screenshot failed: {ex.Message}");
        }
    }
}
