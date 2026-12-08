using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;

namespace JarmuOsztaly_VB_Test.Infrastructure
{
    /// <summary>
    /// Creates a configured WebDriver. Driver binaries are resolved by Selenium Manager automatically.
    /// </summary>
    public static class DriverFactory
    {
        public static IWebDriver Create(BrowserType browser, bool headless)
        {
            IWebDriver driver = browser switch
            {
                BrowserType.Chrome => new ChromeDriver(Configure(new ChromeOptions(), headless)),
                BrowserType.Edge => new EdgeDriver(Configure(new EdgeOptions(), headless)),
                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Unsupported browser."),
            };
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            return driver;
        }

        private static T Configure<T>(T options, bool headless) where T : ChromiumOptions
        {
            if (headless)
                options.AddArgument("--headless=new");
            options.AddArguments("--window-size=1400,900", "--disable-gpu", "--no-first-run");
            return options;
        }
    }
}
