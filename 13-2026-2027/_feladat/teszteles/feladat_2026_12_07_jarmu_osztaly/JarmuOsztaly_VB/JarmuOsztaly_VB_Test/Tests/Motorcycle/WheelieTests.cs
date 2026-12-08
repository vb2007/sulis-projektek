using JarmuOsztaly_VB_Test.Helpers;
using JarmuOsztaly_VB_Test.Infrastructure;
using JarmuOsztaly_VB_Test.Pages;

namespace JarmuOsztaly_VB_Test.Tests.Motorcycle
{
    [Category("Motor")]
    [Description("Motor: Egykerekezés button")]
    public class WheelieTests(BrowserType browser) : BaseTest(browser)
    {
        private const string Success = "Sikeres egykerekezés!";
        private const string Failure = "Sikertelen egykerekezés! Túl alacsony a sebesség!";

        private MotorPanel Motor => Page.Motor;

        [Test]
        [Description("At the initial 120 km/h the wheelie succeeds.")]
        public void WheelieSucceedsAtInitialSpeed()
        {
            Motor.Wheelie();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.WaitForSuccess(), Is.EqualTo(Success));
                Assert.That(Motor.ErrorText, Is.Empty);
            }
        }

        [Test]
        [Description("60 km/h is the lowest speed for a successful wheelie.")]
        public void WheelieSucceedsAtSixty()
        {
            Motor.Decelerate("60");
            Assume.That(Motor.Speed, Is.EqualTo(60));

            Motor.Wheelie();

            Assert.That(Motor.WaitForSuccess(), Is.EqualTo(Success));
        }

        [TestCase(59)]
        [TestCase(0)]
        [Description("Below 60 km/h the wheelie fails.")]
        public void WheelieFailsBelowSixty(int speed)
        {
            Motor.SetState(speed, fuel: 70);

            Motor.Wheelie();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(Motor.WaitForError(), Is.EqualTo(Failure));
                Assert.That(Motor.SuccessText, Is.Empty);
            }
        }

        [Test]
        [Category("Slow")]
        [Description("The success message disappears after about 3 seconds.")]
        public void SuccessMessageDisappears()
        {
            Motor.Wheelie();
            Motor.WaitForSuccess();

            Assert.DoesNotThrow(() => Driver.WaitForEmpty(Motor.SuccessLabel, TimeSpan.FromSeconds(5)));
        }
    }
}
