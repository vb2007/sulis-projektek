using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Truck
{
    [Category("Truck")]
    [Description("Kamion: Tankolás button")]
    public class RefuelTests(BrowserType browser) : BaseTest(browser)
    {
        private TruckPanel Truck => Page.Truck;

        [Test]
        [Description("Refuelling fills the tank to 100 % without touching speed or cargo.")]
        public void RefuelFillsTank()
        {
            Truck.Refuel();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Truck.FuelText, Is.EqualTo("Jelenlegi üzemanyag szint: 100%"));
                Assert.That(Truck.Speed, Is.EqualTo(75));
                Assert.That(Truck.Cargo, Is.EqualTo(3));
            }
        }

        [Test]
        [Description("Refuelling one vehicle does not affect the other.")]
        public void RefuelDoesNotAffectMotor()
        {
            Truck.Refuel();

            Assert.That(Page.Motor.Fuel, Is.EqualTo(70));
        }
    }
}
