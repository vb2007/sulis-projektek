using HorgaszAdmin_VB_Lib.Models;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class ModelTests
{
    [Test]
    [Description("A horgász neve nem lehet üres")]
    public void AnglerNameRequired()
    {
        Assert.Throws<ArgumentException>(() => new Angler(" ", new DateOnly(1990, 1, 1)));
    }

    [Test]
    [Description("A terület neve nem lehet üres")]
    public void FishingAreaNameRequired()
    {
        Assert.Throws<ArgumentException>(() => new FishingArea(""));
    }

    [Test]
    [Description("Az eltiltás nélküli horgász nincs eltiltva")]
    public void NoBansNotBanned()
    {
        Assert.That(new Angler("Béla", new DateOnly(1990, 1, 1)).IsBanned(new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 1)), Is.False);
    }
}
