using System.Text.RegularExpressions;
using JarmuOsztaly_VB_Test.Helpers;
using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Pages;

public abstract partial class VehiclePanel(IWebDriver driver, string prefix)
{
    protected IWebDriver Driver { get; } = driver;
    protected string Prefix { get; } = prefix;

    public By SpeedLabel => By.Id($"{Prefix}JelenlegiSebesseg");
    public By FuelLabel => By.Id($"{Prefix}JelenlegiUzemanyag");
    public By ErrorLabel => By.Id($"{Prefix}HibaUzenet");
    public By SuccessLabel => By.Id($"{Prefix}SikerUzenet");

    public string SpeedText => Driver.FindElement(SpeedLabel).Text;
    public string FuelText => Driver.FindElement(FuelLabel).Text;

    public int Speed => ParseNumber(SpeedText);
    public int Fuel => ParseNumber(FuelText);

    public string ErrorText => Driver.FindElement(ErrorLabel).Text;

    public string SuccessText => Driver.FindElement(SuccessLabel).Text;

    public string WaitForError() => Driver.WaitForText(ErrorLabel);

    public string WaitForSuccess() => Driver.WaitForText(SuccessLabel);

    public IWebElement Button(string jsMethod) =>
        Driver.FindElement(By.CssSelector($"button[onclick='{Prefix}.{jsMethod}()']"));

    public string Accelerate(string? input) => ClickAndAnswer("gyorsitas", input);

    public string Decelerate(string? input) => ClickAndAnswer("lassitas", input);

    public void Refuel() => Button("tankolas").Click();

    public void SetState(int speed, int fuel) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            $"{Prefix}.sebesseg = arguments[0]; {Prefix}.uzemanyag = arguments[1]; allapotFrissites();", speed, fuel);

    protected string ClickAndAnswer(string jsMethod, string? input)
    {
        Button(jsMethod).Click();
        return input is null ? Driver.CancelPrompt() : Driver.AnswerPrompt(input);
    }

    protected static int ParseNumber(string text)
    {
        Match match = NumberRegex().Match(text);
        if (!match.Success)
        {
            throw new FormatException($"No number in \"{text}\".");
        }

        return int.Parse(match.Value);
    }

    [GeneratedRegex(@"-?\d+")]
    private static partial Regex NumberRegex();
}
