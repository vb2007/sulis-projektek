using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;
using HorgaszAdmin_VB_Test.Base;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class GeneralRuleTests : PermitEvaluatorTestBase
{
    [Test]
    [Description("Inaktív horgász nem kaphat engedélyt")]
    public void InactiveRejected()
    {
        var inactive = new Angler("Inaktív", D(1990, 1, 1), false);
        Assert.That(Request(inactive, _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.InactiveAngler));
    }

    [Test]
    [Description("Az eltiltás kezdő és záró napja is az eltiltás része")]
    [TestCase(4, 30, 4, 30, Result.Accepted)]
    [TestCase(5, 1, 5, 1, Result.Banned)]
    [TestCase(5, 5, 5, 5, Result.Banned)]
    [TestCase(5, 6, 5, 6, Result.Accepted)]
    [TestCase(4, 29, 5, 2, Result.Banned)]
    public void BanBoundaries(int startMonth, int startDay, int endMonth, int endDay, Result expected)
    {
        _adult.Bans.Add((D(2026, 5, 1), D(2026, 5, 5)));
        var type = startMonth == endMonth && startDay == endDay ? PermitType.Daily : PermitType.Periodic;
        Assert.That(Request(_adult, _river, type, D(2026, startMonth, startDay), D(2026, endMonth, endDay)), Is.EqualTo(expected));
    }
}
