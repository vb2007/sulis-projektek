using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Motorcycle
{
    [Category("Motor")]
    [Description("Motor: Gyorsítás button")]
    public class AccelerationTests(BrowserType browser) : BaseTest(browser)
    {
        private MotorPanel Motor => Page.Motor;

        // Start: 120 km/h, 70 %. Fuel cost = Math.round(value / 7).
        [TestCase("10", 130, 69)]
        [TestCase("100", 220, 56)]
        [TestCase("180", 300, 44)]
        [Description("A valid value increases the speed and consumes fuel.")]
        public void ValidValueIncreasesSpeed(string input, int expectedSpeed, int expectedFuel)
        {
            string prompt = Motor.Accelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(prompt, Is.EqualTo("Kérlek add meg, hogy mennyivel szeretnél gyorsulni!"));
                Assert.That(Motor.Speed, Is.EqualTo(expectedSpeed));
                Assert.That(Motor.Fuel, Is.EqualTo(expectedFuel));
                Assert.That(Motor.ErrorText, Is.Empty);
            }
        }

        [Test]
        [Description("Going above 300 km/h shows an error and leaves the state unchanged.")]
        public void ExceedingTopSpeedShowsError()
        {
            Motor.Accelerate("181");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.WaitForError(), Is.EqualTo("A végsebesség 300 km/h, nem lehet ennyit gyorsítani!"));
                Assert.That(Motor.Speed, Is.EqualTo(120));
                Assert.That(Motor.Fuel, Is.EqualTo(70));
            }
        }

        [TestCase("0")]
        [TestCase("-5")]
        [TestCase("abc")]
        [TestCase("")]
        [Description("Invalid or empty input shows an alert and leaves the state unchanged.")]
        public void InvalidInputShowsAlert(string input)
        {
            Motor.Accelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
                Assert.That(Motor.Speed, Is.EqualTo(120));
                Assert.That(Motor.Fuel, Is.EqualTo(70));
            }
        }

        [Test]
        [Description("Cancelling the prompt is treated as empty input.")]
        public void CancelledPromptShowsAlert()
        {
            Motor.Accelerate(null);

            Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
        }

        [Test]
        [Description("With 2 % fuel or less the motor refuses to accelerate.")]
        public void LowFuelBlocksAcceleration()
        {
            Motor.SetState(speed: 120, fuel: 2);

            Motor.Accelerate("10");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.WaitForError(), Is.EqualTo("Tankolnod kell mielőtt bármi mást csinálhatsz!"));
                Assert.That(Motor.Speed, Is.EqualTo(120));
            }
        }

        [Test]
        [Category("Slow")]
        [Description("The error message disappears after about 3 seconds.")]
        public void ErrorMessageDisappears()
        {
            Motor.Accelerate("181");
            Motor.WaitForError();

            Assert.DoesNotThrow(() => Driver.WaitForEmpty(Motor.ErrorLabel, TimeSpan.FromSeconds(5)));
        }
    }
}
