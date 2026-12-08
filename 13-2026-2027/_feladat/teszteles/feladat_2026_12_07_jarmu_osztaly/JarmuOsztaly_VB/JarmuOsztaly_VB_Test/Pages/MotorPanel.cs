using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Pages
{
    public class MotorPanel(IWebDriver driver) : VehiclePanel(driver, "motor")
    {
        public void Wheelie() => Button("egykerekezes").Click();
    }
}
