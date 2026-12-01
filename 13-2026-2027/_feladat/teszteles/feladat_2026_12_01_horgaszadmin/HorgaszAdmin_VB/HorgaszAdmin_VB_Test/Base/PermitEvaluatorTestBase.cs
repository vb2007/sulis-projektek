using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test.Base;

public abstract class PermitEvaluatorTestBase
{
    protected static DateOnly D(int year, int month, int day) => new(year, month, day);

    protected PermitEvaluator _evaluator = null!;
    protected Angler _adult = null!;
    protected FishingArea _river = null!;
    protected FishingArea _protectedArea = null!;

    [SetUp]
    public void Setup()
    {
        _evaluator = new PermitEvaluator();
        _adult = new Angler("Kiss Béla", D(1990, 1, 1));
        _adult.MembershipFeeYears.Add(2026);
        _river = new FishingArea("Tisza");
        _protectedArea = new FishingArea("Védett tó", true);
    }

    protected Result Request(Angler h, FishingArea t, PermitType tip, DateOnly k, DateOnly v, Angler? companion = null) =>
        _evaluator.Evaluate(h, t, tip, k, v, companion);
}
