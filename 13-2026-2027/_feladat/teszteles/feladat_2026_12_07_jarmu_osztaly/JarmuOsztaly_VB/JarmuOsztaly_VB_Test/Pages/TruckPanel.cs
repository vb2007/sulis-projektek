using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Pages
{
    public class TruckPanel(IWebDriver driver) : VehiclePanel(driver, "kamion")
    {
        public const int MaxCapacity = 12;

        public By CargoLabel => By.Id("kamionJelenlegiRakomany");

        public string CargoText => Driver.FindElement(CargoLabel).Text;

        public int Cargo => ParseNumber(CargoText);

        /// <summary>Clicks "Felrakodás" and answers the prompt (<c>null</c> = Cancel). Returns the prompt text.</summary>
        public string Load(string? input) => ClickAndAnswer("felrakodas", input);

        /// <summary>Clicks "Lerakodás" and answers the prompt (<c>null</c> = Cancel). Returns the prompt text.</summary>
        public string Unload(string? input) => ClickAndAnswer("lerakodas", input);

        /// <summary>Stops the truck through the UI (decelerates by its current speed).</summary>
        public void Stop() => Decelerate(Speed.ToString());

        public void SetCargo(int tons) =>
            ((IJavaScriptExecutor)Driver).ExecuteScript("kamion.rakomany = arguments[0]; allapotFrissites();", tons);
    }
}
