using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Truck
{
    [Category("Truck")]
    [Description("Kamion: Felrakodás button")]
    public class LoadingTests(BrowserType browser) : BaseTest(browser)
    {
        private TruckPanel Truck => Page.Truck;

        [Test]
        [Description("A moving truck cannot be loaded.")]
        public void MovingTruckCannotLoad()
        {
            Truck.Load("5");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(),
                    Is.EqualTo("Meg kell állnod (azaz sebességednek 0 km/h-nak lennie), ahhoz hogy felrakodj!"));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }

        // Start cargo: 3 t, capacity 12 t.
        [TestCase("5", 8)]
        [TestCase("9", 12)]
        [Description("A stopped truck can be loaded up to its capacity.")]
        public void StoppedTruckLoads(string input, int expectedCargo)
        {
            Truck.Stop();

            string prompt = Truck.Load(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(prompt, Is.EqualTo("Kérlek add meg, hogy mennyit szeretnél felrakodni!"));
                Assert.That(Truck.WaitForSuccess(), Is.EqualTo("Sikeres felrakodás!"));
                Assert.That(Truck.Cargo, Is.EqualTo(expectedCargo));
            }
        }

        [Test]
        [Description("Loading beyond the capacity shows an error and leaves the cargo unchanged.")]
        public void OverCapacityShowsError()
        {
            Truck.Stop();

            Truck.Load("10");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(),
                    Is.EqualTo($"A kamion maximum teherbírása {TruckPanel.MaxCapacity} tonna, nem lehet ennyit felrakodni!"));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }

        [TestCase("0")]
        [TestCase("-3")]
        [TestCase("sok")]
        [TestCase(null)]
        [Description("Invalid, empty or cancelled input shows an alert and leaves the cargo unchanged.")]
        public void InvalidInputShowsAlert(string? input)
        {
            Truck.Stop();

            Truck.Load(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }
    }
}
