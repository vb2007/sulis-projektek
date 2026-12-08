using JarmuOsztaly_VB_Test.Infrastructure;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace JarmuOsztaly_VB_Test.Helpers
{
    /// <summary>
    /// Helpers for the native prompt() / alert() dialogs the site uses for every input.
    /// </summary>
    public static class AlertExtensions
    {
        public static IAlert WaitForAlert(this IWebDriver driver)
        {
            var wait = new WebDriverWait(driver, TestSettings.Timeout);
            wait.IgnoreExceptionTypes(typeof(NoAlertPresentException));
            return wait.Until(d => d.SwitchTo().Alert());
        }

        /// <summary>Types <paramref name="value"/> into the open prompt and confirms it. Returns the prompt's text.</summary>
        public static string AnswerPrompt(this IWebDriver driver, string value)
        {
            IAlert prompt = driver.WaitForAlert();
            string text = prompt.Text ?? string.Empty;
            prompt.SendKeys(value);
            prompt.Accept();
            return text;
        }

        /// <summary>Presses Cancel on the open prompt. Returns the prompt's text.</summary>
        public static string CancelPrompt(this IWebDriver driver)
        {
            IAlert prompt = driver.WaitForAlert();
            string text = prompt.Text ?? string.Empty;
            prompt.Dismiss();
            return text;
        }

        /// <summary>Waits for an alert, accepts it and returns its text.</summary>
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
            // A prompt can be followed by an error alert, so keep closing until none is left.
            while (driver.IsAlertPresent())
                driver.SwitchTo().Alert().Dismiss();
        }
    }
}
