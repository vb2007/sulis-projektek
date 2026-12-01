using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;
using HorgaszAdmin_VB_Test.Base;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class ExistingPermitTests : PermitEvaluatorTestBase
{
    [Test]
    [Description("Ugyanazon a területen egyetlen napos átfedés is tiltott")]
    public void OverlapSameArea()
    {
        Request(_adult, _river, PermitType.Periodic, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 5, 3), D(2026, 5, 3)), Is.EqualTo(Result.Overlap));
        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 5, 4), D(2026, 5, 4)), Is.EqualTo(Result.Accepted));
    }

    [Test]
    [Description("Más területre ugyanarra az időszakra lehet engedély")]
    public void OverlapOtherArea()
    {
        Request(_adult, _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1));

        Assert.That(Request(_adult, new FishingArea("Duna"), PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.Accepted));
    }

    [Test]
    [Description("Az éves engedély is átfed más engedélyekkel")]
    public void AnnualPermitOverlaps()
    {
        Request(_adult, _river, PermitType.Annual, D(2026, 3, 1), D(2026, 12, 31));

        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 12, 31), D(2026, 12, 31)), Is.EqualTo(Result.Overlap));
    }

    [Test]
    [Description("Az elutasított kérelem nem kerül a meglévők közé")]
    public void RejectedNotStored()
    {
        Request(_adult, _river, PermitType.Daily, D(2026, 5, 2), D(2026, 5, 1));

        Assert.That(Request(_adult, _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.Accepted));
    }
}
