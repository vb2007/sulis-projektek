using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Pages;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Infrastructure
{
    /// <summary>
    /// Base for every UI fixture: one browser per fixture (per browser type), a fresh page load per test,
    /// and a screenshot when a test fails.
    /// </summary>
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
            // Reloading resets the JavaScript state (motor / kamion objects) between tests.
            Driver.Navigate().GoToUrl(TestSettings.SiteUrl);
            Page = new MainPage(Driver);
        }

        [TearDown]
        public void CleanUp()
        {
            // An open alert would make the screenshot (and the next navigation) throw, so close it first.
            Driver.DismissAlertIfPresent();

            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                SaveScreenshot();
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
            catch (WebDriverException e)
            {
                // Never let a failed screenshot hide the real test failure.
                TestContext.Progress.WriteLine($"Screenshot failed: {e.Message}");
            }
        }
    }
}
