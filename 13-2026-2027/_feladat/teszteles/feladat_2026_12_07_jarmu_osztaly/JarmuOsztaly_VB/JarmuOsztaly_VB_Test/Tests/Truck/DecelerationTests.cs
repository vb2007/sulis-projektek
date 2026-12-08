using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Truck
{
    [Category("Truck")]
    [Description("Kamion: Lassítás button")]
    public class DecelerationTests(BrowserType browser) : BaseTest(browser)
    {
        private TruckPanel Truck => Page.Truck;

        // Start: 75 km/h, 40 %. Fuel cost = Math.round(value / 15).
        [TestCase("25", 50, 38)]
        [TestCase("75", 0, 35)]
        [Description("A valid value decreases the speed and consumes fuel.")]
        public void ValidValueDecreasesSpeed(string input, int expectedSpeed, int expectedFuel)
        {
            string prompt = Truck.Decelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(prompt, Is.EqualTo("Kérlek add meg, hogy mennyivel szeretnél lassulni!"));
                Assert.That(Truck.Speed, Is.EqualTo(expectedSpeed));
                Assert.That(Truck.Fuel, Is.EqualTo(expectedFuel));
            }
        }

        [Test]
        [Description("Going below 0 km/h shows an error and leaves the state unchanged.")]
        public void BelowZeroShowsError()
        {
            Truck.Decelerate("76");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(), Is.EqualTo("A minimum sebesség 0 km/h, nem lehet ennyit lassítani!"));
                Assert.That(Truck.Speed, Is.EqualTo(75));
                Assert.That(Truck.Fuel, Is.EqualTo(40));
            }
        }

        [TestCase("0")]
        [TestCase("-75")]
        [TestCase("")]
        [Description("Invalid or empty input shows an alert and leaves the state unchanged.")]
        public void InvalidInputShowsAlert(string input)
        {
            Truck.Decelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
                Assert.That(Truck.Speed, Is.EqualTo(75));
            }
        }

        [Test]
        [Description("With 2 % fuel or less the truck refuses to decelerate.")]
        public void LowFuelBlocksDeceleration()
        {
            Truck.SetState(speed: 75, fuel: 2);

            Truck.Decelerate("10");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(), Is.EqualTo("Tankolnod kell mielőtt bármi mást csinálhatsz!"));
                Assert.That(Truck.Speed, Is.EqualTo(75));
            }
        }
    }
}
