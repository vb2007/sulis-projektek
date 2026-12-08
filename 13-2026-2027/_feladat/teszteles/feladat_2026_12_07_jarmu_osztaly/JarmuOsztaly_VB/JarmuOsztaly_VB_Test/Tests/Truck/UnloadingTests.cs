using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Truck
{
    [Category("Truck")]
    [Description("Kamion: Lerakodás button")]
    public class UnloadingTests(BrowserType browser) : BaseTest(browser)
    {
        private TruckPanel Truck => Page.Truck;

        [Test]
        [Description("A moving truck cannot be unloaded.")]
        public void MovingTruckCannotUnload()
        {
            Truck.Unload("1");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(), Does.StartWith("Meg kell állnod"));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }

        // Start cargo: 3 t.
        [TestCase("1", 2)]
        [TestCase("3", 0)]
        [Description("A stopped truck can be unloaded down to zero.")]
        public void StoppedTruckUnloads(string input, int expectedCargo)
        {
            Truck.Stop();

            Truck.Unload(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForSuccess(), Is.EqualTo("Sikeres lerakodás!"));
                Assert.That(Truck.Cargo, Is.EqualTo(expectedCargo));
            }
        }

        [Test]
        [Description("Unloading more than the cargo shows an error and leaves the cargo unchanged.")]
        public void MoreThanCargoShowsError()
        {
            Truck.Stop();

            Truck.Unload("4");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.WaitForError(),
                    Is.EqualTo("A rakomány nem lehet negatív mennyiségű, nem lehet ennyit lerakodni!"));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }

        [TestCase("0")]
        [TestCase("12")]
        [TestCase("")]
        [Description("Out-of-range or empty input shows an alert and leaves the cargo unchanged.")]
        public void InvalidInputShowsAlert(string input)
        {
            Truck.Stop();

            Truck.Unload(input);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Driver.AcceptAlert(), Is.EqualTo(MainPage.InvalidInputAlert));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }
    }
}
