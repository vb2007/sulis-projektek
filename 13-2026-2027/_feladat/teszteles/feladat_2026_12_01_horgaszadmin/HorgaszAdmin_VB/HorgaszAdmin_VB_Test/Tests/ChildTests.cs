using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;
using HorgaszAdmin_VB_Test.Base;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class ChildTests : PermitEvaluatorTestBase
{
    private Angler Child(string name, DateOnly birth)
    {
        var child = new Angler(name, birth);
        child.MembershipFeeYears.Add(2026);
        return child;
    }

    [Test]
    [Description("A 14. életévét be nem töltött horgász gyermek")]
    public void ChildBoundary()
    {
        Assert.That(new Angler("A", D(2012, 5, 2)).IsChild(D(2026, 5, 1)), Is.True, "Holnap tölti a 14-et");
        Assert.That(new Angler("B", D(2012, 5, 1)).IsChild(D(2026, 5, 1)), Is.False, "Ma töltötte a 14-et");
    }

    [Test]
    [Description("Gyermek nem védett területen kísérő nélkül is kaphat engedélyt")]
    public void ChildUnprotectedWithoutCompanion()
    {
        Assert.That(Request(Child("Gyerek", D(2018, 1, 1)), _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.Accepted));
    }

    [Test]
    [Description("Gyermek védett területre csak érvényes kísérővel kaphat engedélyt")]
    public void ChildProtectedCompanionRules()
    {
        var child = Child("Gyerek", D(2018, 1, 1));
        Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Request(child, _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.NoCompanion));
        Assert.That(Request(child, _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1), _adult), Is.EqualTo(Result.Accepted));
        Assert.That(Request(child, _protectedArea, PermitType.Periodic, D(2026, 5, 2), D(2026, 5, 4), _adult), Is.EqualTo(Result.InvalidCompanion), "A kísérő engedélye nem fedi le a teljes időtartamot");
    }

    [Test]
    [Description("A kísérőnek engedélye kell, hogy legyen ugyanazon a területen")]
    public void CompanionHasNoPermit()
    {
        var child = Child("Gyerek", D(2018, 1, 1));
        Request(_adult, _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1));

        Assert.That(Request(child, _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1), _adult), Is.EqualTo(Result.InvalidCompanion), "Más területen van engedélye");
    }

    [Test]
    [Description("A kísérő nem lehet gyermek, inaktív vagy eltiltott")]
    public void CompanionNotSuitable()
    {
        var child = Child("Gyerek", D(2018, 1, 1));
        var sibling = Child("Testvér", D(2016, 1, 1));
        var inactive = new Angler("Inaktív", D(1990, 1, 1), false);
        var banned = new Angler("Eltiltott", D(1990, 1, 1));
        var protectedPermits = new[] { sibling, inactive, banned }.Select(h => new Permit(h, _protectedArea, D(2026, 5, 1), D(2026, 5, 1))).ToList();
        banned.Bans.Add((D(2026, 5, 1), D(2026, 5, 1)));
        _evaluator = new PermitEvaluator(protectedPermits);

        foreach (var companion in new[] { sibling, inactive, banned })
        {
            Assert.That(Request(child, _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1), companion), Is.EqualTo(Result.InvalidCompanion), companion.Name);
        }
    }

    [Test]
    [Description("Egy felnőtt ugyanazon a napon legfeljebb két gyermek kísérője")]
    public void CompanionMaxTwoChildren()
    {
        Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Request(Child("G1", D(2018, 1, 1)), _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1), _adult), Is.EqualTo(Result.Accepted));
        Assert.That(Request(Child("G2", D(2018, 1, 1)), _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 2), _adult), Is.EqualTo(Result.Accepted));
        Assert.That(Request(Child("G3", D(2018, 1, 1)), _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1), _adult), Is.EqualTo(Result.CompanionOverloaded), "Május 1-jén már két gyermek van");
        Assert.That(Request(Child("G4", D(2018, 1, 1)), _protectedArea, PermitType.Daily, D(2026, 5, 3), D(2026, 5, 3), _adult), Is.EqualTo(Result.Accepted), "Május 3-án szabad a hely");
    }

    [Test]
    [Description("A gyermekre is vonatkozik a havi 5 napos limit védett területen")]
    public void ChildMonthlyLimit()
    {
        var child = Child("Gyerek", D(2018, 1, 1));
        Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 5));
        Request(child, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 5), _adult);

        Assert.That(Request(child, _protectedArea, PermitType.Daily, D(2026, 5, 6), D(2026, 5, 6), _adult), Is.EqualTo(Result.MonthlyLimitExceeded));
    }

    [Test]
    [Description("A kísérő eltiltása az időszak bármely napján kizárja")]
    public void CompanionBannedDuringPeriod()
    {
        var child = Child("Gyerek", D(2018, 1, 1));
        Request(_adult, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 3));
        _adult.Bans.Add((D(2026, 5, 3), D(2026, 5, 9)));

        Assert.That(Request(child, _protectedArea, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 3), _adult), Is.EqualTo(Result.InvalidCompanion));
    }

    [Test]
    [Description("Az eltiltott gyermek a kísérővel sem kaphat engedélyt")]
    public void BannedChildRejectedEvenWithCompanion()
    {
        var child = Child("Gyerek", D(2018, 1, 1));
        child.Bans.Add((D(2026, 5, 1), D(2026, 5, 1)));
        Request(_adult, _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1));

        Assert.That(Request(child, _protectedArea, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1), _adult), Is.EqualTo(Result.Banned));
    }
}
