using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;
using HorgaszAdmin_VB_Test.Base;

namespace HorgaszAdmin_VB_Test.Tests;

[TestFixture]
public class MembershipFeeTests : PermitEvaluatorTestBase
{
    [Test]
    [Description("Napi engedély tagdíj nélkül is kérhető, az időszakos és éves nem")]
    public void MembershipFeeRule()
    {
        var noFee = new Angler("Díjtalan", D(1990, 1, 1));
        Assert.That(Request(noFee, _river, PermitType.Daily, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Result.Accepted));
        Assert.That(Request(noFee, _river, PermitType.Periodic, D(2026, 6, 1), D(2026, 6, 3)), Is.EqualTo(Result.NoMembershipFee));
        Assert.That(Request(noFee, _river, PermitType.Annual, D(2026, 6, 1), D(2026, 12, 31)), Is.EqualTo(Result.NoMembershipFee));
    }

    [Test]
    [Description("Csak az adott évi tagdíj számít")]
    public void OtherYearFee()
    {
        var h = new Angler("Tavalyi", D(1990, 1, 1));
        h.MembershipFeeYears.Add(2025);
        Assert.That(Request(h, _river, PermitType.Periodic, D(2026, 6, 1), D(2026, 6, 3)), Is.EqualTo(Result.NoMembershipFee));
    }
}
