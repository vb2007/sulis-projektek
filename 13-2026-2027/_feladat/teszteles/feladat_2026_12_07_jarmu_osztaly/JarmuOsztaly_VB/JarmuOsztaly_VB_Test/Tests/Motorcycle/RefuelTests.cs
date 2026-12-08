using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Motorcycle
{
    [Category("Motor")]
    [Description("Motor: Tankolás button")]
    public class RefuelTests(BrowserType browser) : BaseTest(browser)
    {
        private MotorPanel Motor => Page.Motor;

        [Test]
        [Description("Refuelling after driving fills the tank to 100 % and keeps the speed.")]
        public void RefuelAfterDrivingFillsTank()
        {
            Motor.Accelerate("70");
            Assume.That(Motor.Fuel, Is.LessThan(100));

            Motor.Refuel();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.FuelText, Is.EqualTo("Jelenlegi üzemanyag szint: 100%"));
                Assert.That(Motor.Speed, Is.EqualTo(190));
            }
        }

        [Test]
        [Description("An empty tank can be refuelled, after which driving works again.")]
        public void EmptyTankCanBeRefuelled()
        {
            Motor.SetState(speed: 120, fuel: 0);

            Motor.Refuel();
            Motor.Accelerate("14");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.Fuel, Is.EqualTo(98));
                Assert.That(Motor.Speed, Is.EqualTo(134));
            }
        }
    }
}
