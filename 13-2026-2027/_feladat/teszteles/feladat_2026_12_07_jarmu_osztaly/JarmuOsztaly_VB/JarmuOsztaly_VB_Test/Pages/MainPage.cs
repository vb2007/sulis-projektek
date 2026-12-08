using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Pages
{
    /// <summary>
    /// Page object for fooldal.html: two vehicle panels side by side.
    /// </summary>
    public class MainPage(IWebDriver driver)
    {
        public const string ExpectedTitle = "Jármű osztály projekt";
        public const string InvalidInputAlert = "Hibás vagy üres paramétert adtál meg!";

        public string Title => driver.Title;

        public IReadOnlyList<string> Headings => driver.FindElements(By.TagName("h1")).Select(h => h.Text).ToList();

        public MotorPanel Motor { get; } = new(driver);

        public TruckPanel Truck { get; } = new(driver);
    }
}
