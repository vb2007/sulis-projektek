namespace JarmuOsztaly_VB_Test.Infrastructure;

public static class TestSettings
{
    public static BrowserType[] Browsers =>
        TestContext.Parameters.Get("Browsers", "Chrome")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(name => Enum.Parse<BrowserType>(name, ignoreCase: true))
            .ToArray();

    public static bool Headless => TestContext.Parameters.Get("Headless", false);

    public static TimeSpan Timeout => TimeSpan.FromSeconds(TestContext.Parameters.Get("TimeoutSeconds", 5));

    public static string SitePath => Path.Combine(AppContext.BaseDirectory, "Site", "fooldal.html");

    public static string SiteUrl => new Uri(SitePath).AbsoluteUri;

    public static string ScreenshotDirectory => Path.Combine(AppContext.BaseDirectory, "Screenshots");
}
