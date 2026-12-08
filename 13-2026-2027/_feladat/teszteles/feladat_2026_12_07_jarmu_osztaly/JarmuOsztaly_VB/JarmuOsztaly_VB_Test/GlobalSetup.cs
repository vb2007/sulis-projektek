using JarmuOsztaly_VB_Test.Infrastructure;

namespace JarmuOsztaly_VB_Test
{
    /// <summary>
    /// Runs once before / after every test in the assembly (no namespace filter, because it sits in the root namespace).
    /// </summary>
    [SetUpFixture]
    public class GlobalSetup
    {
        [OneTimeSetUp]
        public void BeforeAllTests()
        {
            Assert.That(TestSettings.SitePath, Does.Exist, "The website under test was not copied to the output directory.");

            if (Directory.Exists(TestSettings.ScreenshotDirectory))
                Directory.Delete(TestSettings.ScreenshotDirectory, recursive: true);
            Directory.CreateDirectory(TestSettings.ScreenshotDirectory);

            TestContext.Progress.WriteLine(
                $"Site: {TestSettings.SiteUrl} | Browsers: {string.Join(", ", TestSettings.Browsers)} | Headless: {TestSettings.Headless}");
        }

        [OneTimeTearDown]
        public void AfterAllTests()
        {
            int count = Directory.GetFiles(TestSettings.ScreenshotDirectory).Length;
            TestContext.Progress.WriteLine($"Failure screenshots saved: {count} ({TestSettings.ScreenshotDirectory})");
        }
    }
}
