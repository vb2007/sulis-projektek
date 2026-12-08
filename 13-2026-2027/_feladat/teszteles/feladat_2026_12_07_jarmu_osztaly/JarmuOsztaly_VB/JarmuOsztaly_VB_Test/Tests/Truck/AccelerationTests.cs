using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Truck
{
    [Category("Truck")]
    [Description("Kamion: Gyorsítás button")]
    public class AccelerationTests(BrowserType browser) : BaseTest(browser)
    {
        private TruckPanel Truck => Page.Truck;

        // Start: 75 km/h, 40 %. Fuel cost = Math.round(value / 7).
        [TestCase("10", 85, 39)]
        [TestCase("65", 140, 31)]
        [Description("A valid value increases the speed and consumes fuel.")]
        public void ValidValueIncreasesSpeed(string input, int expectedSpeed, int expectedFuel)
        {
            string prompt = Truck.Accelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(prompt, Is.EqualTo("Kérlek add meg, hogy mennyivel szeretnél gyorsulni!"));
                Assert.That(Truck.Speed, Is.EqualTo(expectedSpeed));
                Assert.That(Truck.Fuel, Is.EqualTo(expectedFuel));
                Assert.That(Truck.ErrorText, Is.Empty);
            }
        }

        [Test]
        [Description("Going above 140 km/h shows an error and leaves the state unchanged.")]
        public void ExceedingTopSpeedShowsError()
        {
            Truck.Accelerate("66");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(), Is.EqualTo("A végsebesség 140 km/h, nem lehet ennyit gyorsítani!"));
                Assert.That(Truck.Speed, Is.EqualTo(75));
                Assert.That(Truck.Fuel, Is.EqualTo(40));
            }
        }

        [TestCase("0")]
        [TestCase("-1")]
        [TestCase("gyors")]
        [TestCase("")]
        [TestCase(null)]
        [Description("Invalid, empty or cancelled input shows an alert and leaves the state unchanged.")]
        public void InvalidInputShowsAlert(string? input)
        {
            Truck.Accelerate(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
                Assert.That(Truck.Speed, Is.EqualTo(75));
            }
        }

        [Test]
        [Description("With 2 % fuel or less the truck refuses to accelerate.")]
        public void LowFuelBlocksAcceleration()
        {
            Truck.SetState(speed: 75, fuel: 1);

            Truck.Accelerate("10");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(), Is.EqualTo("Tankolnod kell mielőtt bármi mást csinálhatsz!"));
                Assert.That(Truck.Speed, Is.EqualTo(75));
            }
        }
    }
}
