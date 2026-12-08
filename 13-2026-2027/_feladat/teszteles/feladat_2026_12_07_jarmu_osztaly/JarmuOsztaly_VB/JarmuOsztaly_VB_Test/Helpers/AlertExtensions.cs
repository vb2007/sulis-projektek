using JarmuOsztaly_VB_Test.Infrastructure;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace JarmuOsztaly_VB_Test.Helpers;

public static class AlertExtensions
{
    public static IAlert WaitForAlert(this IWebDriver driver)
    {
        WebDriverWait wait = new WebDriverWait(driver, TestSettings.Timeout);
        wait.IgnoreExceptionTypes(typeof(NoAlertPresentException));
        return wait.Until(d => d.SwitchTo().Alert());
    }

    public static string AnswerPrompt(this IWebDriver driver, string value)
    {
        IAlert prompt = driver.WaitForAlert();
        string text = prompt.Text ?? string.Empty;
        prompt.SendKeys(value);
        prompt.Accept();
        return text;
    }

    public static string CancelPrompt(this IWebDriver driver)
    {
        IAlert prompt = driver.WaitForAlert();
        string text = prompt.Text ?? string.Empty;
        prompt.Dismiss();
        return text;
    }

    public static string AcceptAlert(this IWebDriver driver)
    {
        IAlert alert = driver.WaitForAlert();
        string text = alert.Text ?? string.Empty;
        alert.Accept();
        return text;
    }

    public static bool IsAlertPresent(this IWebDriver driver)
    {
        try
        {
            _ = driver.SwitchTo().Alert().Text;
            return true;
        }
        catch (NoAlertPresentException)
        {
            return false;
        }
    }

    public static void DismissAlertIfPresent(this IWebDriver driver)
    {
        while (driver.IsAlertPresent())
        {
            driver.SwitchTo().Alert().Dismiss();
        }
    }
}
