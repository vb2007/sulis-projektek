using JarmuOsztaly_VB_Test.Infrastructure;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace JarmuOsztaly_VB_Test.Helpers;

public static class WaitExtensions
{
    public static string WaitForText(this IWebDriver driver, By locator, TimeSpan? timeout = null)
    {
        WebDriverWait wait = new WebDriverWait(driver, timeout ?? TestSettings.Timeout)
        {
            Message = $"Element {locator} stayed empty.",
        };
        return wait.Until(d =>
        {
            string text = d.FindElement(locator).Text;
            return text.Length > 0 ? text : null;
        });
    }

    public static void WaitForEmpty(this IWebDriver driver, By locator, TimeSpan timeout)
    {
        WebDriverWait wait = new WebDriverWait(driver, timeout)
        {
            Message = $"Element {locator} was not cleared.",
        };
        wait.Until(d => d.FindElement(locator).Text.Length == 0);
    }
}
