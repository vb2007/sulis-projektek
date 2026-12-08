using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;

namespace JarmuOsztaly_VB_Test.Tests
{
    /// <summary>
    /// Bugs found in jarmu.js. Each test asserts the CORRECT behaviour and is ignored so the suite stays green.
    /// Remove the [Ignore] once the site is fixed.
    /// </summary>
    [Category("KnownBug")]
    [Description("Known defects of the website")]
    public class KnownBugTests(BrowserType browser) : BaseTest(browser)
    {
        [Test]
        [Ignore("Bug: allapotFrissites() labels the cargo as \"Jelenlegi sebesség\".")]
        [Description("The cargo label should say cargo, not speed.")]
        public void CargoLabelSaysCargo()
        {
            Assert.That(Page.Truck.CargoText, Does.Not.Contain("sebesség"));
        }

        [Test]
        [Ignore("Bug: the fuel check is only 'fuel <= 2', so a large acceleration drives the fuel negative.")]
        [Description("Fuel level can never go below 0 %.")]
        public void FuelNeverGoesNegative()
        {
            Page.Motor.SetState(speed: 0, fuel: 3);

            Page.Motor.Accelerate("100");

            Assert.That(Page.Motor.Fuel, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        [Ignore("Bug: input is validated with 'ertek < 300', so the motor can't go 0 -> 300 km/h in one step.")]
        [Description("A stopped motor can accelerate straight to its 300 km/h top speed.")]
        public void MotorReachesTopSpeedFromZero()
        {
            Page.Motor.SetState(speed: 0, fuel: 100);

            Page.Motor.Accelerate("300");

            Assert.That(Driver.IsAlertPresent(), Is.False, "300 was rejected as invalid input.");
            Assert.That(Page.Motor.Speed, Is.EqualTo(300));
        }

        [Test]
        [Ignore("Bug: input is validated with 'ertek < 140', so the truck can't go 0 -> 140 km/h in one step.")]
        [Description("A stopped truck can accelerate straight to its 140 km/h top speed.")]
        public void TruckReachesTopSpeedFromZero()
        {
            Page.Truck.SetState(speed: 0, fuel: 100);

            Page.Truck.Accelerate("140");

            Assert.That(Driver.IsAlertPresent(), Is.False, "140 was rejected as invalid input.");
            Assert.That(Page.Truck.Speed, Is.EqualTo(140));
        }

        [Test]
        [Ignore("Bug: input is validated with 'ertek < 12', so an empty truck can't take a full 12 t load.")]
        [Description("An empty, stopped truck can be loaded to full capacity at once.")]
        public void EmptyTruckLoadsFullCapacity()
        {
            Page.Truck.Stop();
            Page.Truck.SetCargo(0);

            Page.Truck.Load("12");

            Assert.That(Driver.IsAlertPresent(), Is.False, "12 was rejected as invalid input.");
            Assert.That(Page.Truck.Cargo, Is.EqualTo(12));
        }

        [Test]
        [Ignore("Bug: lerakodas() reuses the loading prompt text (\"felrakodni\").")]
        [Description("The unload prompt asks how much to unload.")]
        public void UnloadPromptMentionsUnloading()
        {
            string prompt = Page.Truck.Unload("1");

            Assert.That(prompt, Does.Contain("lerakodni"));
        }

        [Test]
        [Ignore("Bug: lerakodas() reuses the loading error text (\"felrakodj\").")]
        [Description("The 'must stop' error for unloading mentions unloading.")]
        public void UnloadStopErrorMentionsUnloading()
        {
            Page.Truck.Unload("1");

            Assert.That(Page.Truck.WaitForError(), Does.Contain("lerakodj"));
        }
    }
}
