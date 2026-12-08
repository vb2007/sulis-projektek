using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Motorcycle
{
    [Category("Motor")]
    [Description("Motor: Lassítás button")]
    public class DecelerationTests(BrowserType browser) : BaseTest(browser)
    {
        private MotorPanel Motor => Page.Motor;

        // Start: 120 km/h, 70 %. Fuel cost = Math.round(value / 15).
        [TestCase("20", 100, 69)]
        [TestCase("120", 0, 62)]
        [Description("A valid value decreases the speed and consumes fuel.")]
        public void ValidValueDecreasesSpeed(string input, int expectedSpeed, int expectedFuel)
        {
            string prompt = Motor.Decelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(prompt, Is.EqualTo("Kérlek add meg, hogy mennyivel szeretnél lassulni!"));
                Assert.That(Motor.Speed, Is.EqualTo(expectedSpeed));
                Assert.That(Motor.Fuel, Is.EqualTo(expectedFuel));
                Assert.That(Motor.ErrorText, Is.Empty);
            }
        }

        [Test]
        [Description("Going below 0 km/h shows an error and leaves the state unchanged.")]
        public void BelowZeroShowsError()
        {
            Motor.Decelerate("121");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.WaitForError(), Is.EqualTo("A minimum sebesség 0 km/h, nem lehet ennyit lassítani!"));
                Assert.That(Motor.Speed, Is.EqualTo(120));
                Assert.That(Motor.Fuel, Is.EqualTo(70));
            }
        }

        [TestCase("0")]
        [TestCase("-20")]
        [TestCase("xyz")]
        [TestCase("")]
        [Description("Invalid or empty input shows an alert and leaves the state unchanged.")]
        public void InvalidInputShowsAlert(string input)
        {
            Motor.Decelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
                Assert.That(Motor.Speed, Is.EqualTo(120));
            }
        }

        [Test]
        [Description("With 2 % fuel or less the motor refuses to decelerate.")]
        public void LowFuelBlocksDeceleration()
        {
            Motor.SetState(speed: 120, fuel: 2);

            Motor.Decelerate("10");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.WaitForError(), Is.EqualTo("Tankolnod kell mielőtt bármi mást csinálhatsz!"));
                Assert.That(Motor.Speed, Is.EqualTo(120));
            }
        }
    }
}
