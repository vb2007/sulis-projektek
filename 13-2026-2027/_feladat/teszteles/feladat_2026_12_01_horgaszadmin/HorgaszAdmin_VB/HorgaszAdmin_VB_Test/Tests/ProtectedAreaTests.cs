using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;
using HorgaszAdmin_VB_Test.Base;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class ProtectedAreaTests : PermitEvaluatorTestBase
{
    [Test]
    [Description("Kiemelten védett területre éves engedély nem adható")]
    public void ProtectedAnnualForbidden()
    {
        Assert.That(Request(_adult, _protectedArea, PermitType.Annual, D(2026, 3, 1), D(2026, 12, 31)), Is.EqualTo(Result.AnnualPermitOnProtectedArea));
    }

    [Test]
    [Description("Havonta legfeljebb 5 nap, a meglévő engedélyekkel együtt")]
    public void ProtectedMonthlyLimit()
    {
        Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 10), D(2026, 5, 12)), Is.EqualTo(Result.MonthlyLimitExceeded), "3 + 3 nap > 5");
        Assert.That(Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 10), D(2026, 5, 11)), Is.EqualTo(Result.Accepted), "3 + 2 nap = 5");
        Assert.That(Request(_adult, _protectedArea, PermitType.Daily, D(2026, 5, 20), D(2026, 5, 20)), Is.EqualTo(Result.MonthlyLimitExceeded), "Már 5 napja van");
        Assert.That(Request(_adult, _protectedArea, PermitType.Daily, D(2026, 6, 20), D(2026, 6, 20)), Is.EqualTo(Result.Accepted), "Új hónap, új keret");
    }

    [Test]
    [Description("Hónapokat érintő időszakos engedély napjait hónaponként számoljuk")]
    public void ProtectedSpansMonths()
    {
        Assert.That(Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 29), D(2026, 6, 4)), Is.EqualTo(Result.Accepted), "3 nap májusban, 4 júniusban");
        Assert.That(Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 6, 10), D(2026, 6, 11)), Is.EqualTo(Result.MonthlyLimitExceeded), "Júniusban 4 + 2 nap");
        Assert.That(Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 10), D(2026, 5, 11)), Is.EqualTo(Result.Accepted), "Májusban 3 + 2 nap");
    }

    [Test]
    [Description("A havi limit csak védett területen él, és területenként számolódik")]
    public void MonthlyLimitOnlyProtectedPerArea()
    {
        for (var i = 1; i <= 6; i++)
        {
            Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 5, i), D(2026, 5, i)), Is.EqualTo(Result.Accepted), "Nem védett területen nincs limit");
        }

        Assert.That(Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 10), D(2026, 5, 14)), Is.EqualTo(Result.Accepted), "Más terület napjai nem számítanak");
    }
}
