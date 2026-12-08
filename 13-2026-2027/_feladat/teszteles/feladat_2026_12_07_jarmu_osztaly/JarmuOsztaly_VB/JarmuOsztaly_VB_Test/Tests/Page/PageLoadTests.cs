using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;
using OpenQA.Selenium;

namespace JarmuOsztaly_VB_Test.Tests.Page
{
    [Category("Page")]
    [Description("Page structure and initial state")]
    public class PageLoadTests(BrowserType browser) : BaseTest(browser)
    {
        private static readonly string[] Buttons =
        [
            "motor.gyorsitas()", "motor.lassitas()", "motor.tankolas()", "motor.egykerekezes()",
            "kamion.gyorsitas()", "kamion.lassitas()", "kamion.tankolas()", "kamion.felrakodas()", "kamion.lerakodas()",
        ];

        [Test]
        [Description("The browser tab shows the project title.")]
        public void TitleIsCorrect()
        {
            Assert.That(Page.Title, Is.EqualTo(MainPage.ExpectedTitle));
        }

        [Test]
        [Description("Both vehicle panels have their heading.")]
        public void BothPanelsHaveHeadings()
        {
            Assert.That(Page.Headings, Is.EqualTo(new[] { "Motor", "Kamion" }));
        }

        [TestCaseSource(nameof(Buttons))]
        [Description("Every action button is visible and clickable.")]
        public void ButtonIsUsable(string onclick)
        {
            IWebElement button = Driver.FindElement(By.CssSelector($"button[onclick='{onclick}']"));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(button.Displayed, Is.True);
                Assert.That(button.Enabled, Is.True);
            }
        }

        [Test]
        [Description("The motor starts at 120 km/h with 70 % fuel.")]
        public void MotorInitialState()
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Page.Motor.SpeedText, Is.EqualTo("Jelenlegi sebesség: 120 km/h"));
                Assert.That(Page.Motor.FuelText, Is.EqualTo("Jelenlegi üzemanyag szint: 70%"));
            }
        }

        [Test]
        [Description("The truck starts at 75 km/h with 40 % fuel and 3 t cargo.")]
        public void TruckInitialState()
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Page.Truck.SpeedText, Is.EqualTo("Jelenlegi sebesség: 75 km/h"));
                Assert.That(Page.Truck.FuelText, Is.EqualTo("Jelenlegi üzemanyag szint: 40%"));
                Assert.That(Page.Truck.Cargo, Is.EqualTo(3));
            }
        }

        [Test]
        [Description("No error or success message is shown on load.")]
        public void NoMessagesOnLoad()
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(Page.Motor.ErrorText, Is.Empty);
                Assert.That(Page.Motor.SuccessText, Is.Empty);
                Assert.That(Page.Truck.ErrorText, Is.Empty);
                Assert.That(Page.Truck.SuccessText, Is.Empty);
            }
        }
    }
}
