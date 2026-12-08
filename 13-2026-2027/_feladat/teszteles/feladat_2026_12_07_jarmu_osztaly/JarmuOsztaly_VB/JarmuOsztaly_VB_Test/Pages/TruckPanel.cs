using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Pages;

public class TruckPanel(IWebDriver driver) : VehiclePanel(driver, "kamion")
{
    public const int MaxCapacity = 12;

    public By CargoLabel => By.Id("kamionJelenlegiRakomany");

    public string CargoText => Driver.FindElement(CargoLabel).Text;

    public int Cargo => ParseNumber(CargoText);

    public string Load(string? input) => ClickAndAnswer("felrakodas", input);

    public string Unload(string? input) => ClickAndAnswer("lerakodas", input);

    public void Stop() => Decelerate(Speed.ToString());

    public void SetCargo(int tons) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("kamion.rakomany = arguments[0]; allapotFrissites();", tons);
}
