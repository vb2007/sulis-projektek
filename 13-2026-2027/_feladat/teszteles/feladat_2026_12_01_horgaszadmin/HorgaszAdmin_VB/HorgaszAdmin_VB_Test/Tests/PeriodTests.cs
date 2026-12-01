using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;
using HorgaszAdmin_VB_Test.Base;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class PeriodTests : PermitEvaluatorTestBase
{
    [Test]
    [Description("Napi engedély pontosan egy napra érvényes")]
    public void DailyOneDayAccepted()
    {
        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.Accepted));
        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 6, 1), D(2026, 6, 2)), Is.EqualTo(Result.InvalidPeriod), "A napi engedély nem lehet két napos");
    }

    [Test]
    [Description("Időszakos engedély 2-7 napra adható")]
    [TestCase(1, Result.InvalidPeriod)]
    [TestCase(2, Result.Accepted)]
    [TestCase(7, Result.Accepted)]
    [TestCase(8, Result.InvalidPeriod)]
    public void PeriodicLengthBoundaries(int days, Result expected)
    {
        var start = D(2026, 5, 1);
        Assert.That(Request(_adult, _river, PermitType.Periodic, start, start.AddDays(days - 1)), Is.EqualTo(expected));
    }

    [Test]
    [Description("Éves engedély a kiadás évének december 31-éig érvényes")]
    public void AnnualUntilDecember31()
    {
        Assert.That(Request(_adult, _river, PermitType.Annual, D(2026, 3, 1), D(2026, 11, 30)), Is.EqualTo(Result.InvalidPeriod));
        Assert.That(Request(_adult, _river, PermitType.Annual, D(2026, 3, 1), D(2026, 12, 31)), Is.EqualTo(Result.Accepted));
    }

    [Test]
    [Description("A kezdő dátum nem lehet későbbi a befejezőnél")]
    public void StartAfterEnd()
    {
        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 5, 2), D(2026, 5, 1)), Is.EqualTo(Result.InvalidPeriod));
    }
}
