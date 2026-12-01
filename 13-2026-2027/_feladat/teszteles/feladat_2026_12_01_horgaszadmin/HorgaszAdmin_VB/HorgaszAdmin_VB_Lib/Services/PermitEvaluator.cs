using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;

namespace HorgaszAdmin_VB_Lib.Services;

public class PermitEvaluator
{
    private const int MonthlyMaxDays = 5;
    private const int MaxChildrenPerCompanion = 2;

    private readonly List<Permit> _permits;

    public PermitEvaluator(IEnumerable<Permit>? existingPermits = null)
    {
        _permits = [.. existingPermits ?? []];
    }

    // An accepted request is also added to the existing permits.
    public Result Evaluate(Angler angler, FishingArea area, PermitType type,
        DateOnly start, DateOnly end, Angler? companion = null)
    {
        var result = Check(angler, area, type, start, end, companion);
        if (result == Result.Accepted)
        {
            _permits.Add(new Permit(angler, area, start, end, companion));
        }

        return result;
    }

    private Result Check(Angler angler, FishingArea area, PermitType type,
        DateOnly start, DateOnly end, Angler? companion)
    {
        if (!IsPeriodValid(type, start, end))
        {
            return Result.InvalidPeriod;
        }

        if (!angler.Active)
        {
            return Result.InactiveAngler;
        }

        if (angler.IsBanned(start, end))
        {
            return Result.Banned;
        }

        if (type != PermitType.Daily && !Enumerable.Range(start.Year, end.Year - start.Year + 1).All(angler.MembershipFeeYears.Contains))
        {
            return Result.NoMembershipFee;
        }

        var own = _permits.Where(e => e.Angler == angler && e.Area == area).ToList();
        if (own.Any(e => e.Overlaps(start, end)))
        {
            return Result.Overlap;
        }

        if (!area.HighlyProtected)
        {
            return Result.Accepted;
        }

        if (type == PermitType.Annual)
        {
            return Result.AnnualPermitOnProtectedArea;
        }

        if (MonthlyLimitExceeded(own, start, end))
        {
            return Result.MonthlyLimitExceeded;
        }

        return angler.IsChild(start) ? CheckCompanion(area, start, end, companion) : Result.Accepted;
    }

    private static bool IsPeriodValid(PermitType type, DateOnly start, DateOnly end)
    {
        if (start > end)
        {
            return false;
        }

        var days = end.DayNumber - start.DayNumber + 1;
        return type switch
        {
            PermitType.Daily => days == 1,
            PermitType.Periodic => days is >= 2 and <= 7,
            _ => end == new DateOnly(start.Year, 12, 31)
        };
    }

    // Existing and new days are counted together per month.
    private static bool MonthlyLimitExceeded(List<Permit> own, DateOnly start, DateOnly end)
    {
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            var newDays = Days(start, end).Count(n => n.Year == day.Year && n.Month == day.Month);
            var oldDays = own.Sum(e => Days(e.Start, e.End).Count(n => n.Year == day.Year && n.Month == day.Month));
            if (newDays + oldDays > MonthlyMaxDays)
            {
                return true;
            }
        }

        return false;
    }

    private Result CheckCompanion(FishingArea area, DateOnly start, DateOnly end, Angler? companion)
    {
        if (companion is null)
        {
            return Result.NoCompanion;
        }

        var companionHasPermit = _permits.Any(e => e.Angler == companion && e.Area == area && e.Start <= start && e.End >= end);
        if (companion.IsChild(start) || !companion.Active || companion.IsBanned(start, end) || !companionHasPermit)
        {
            return Result.InvalidCompanion;
        }

        var overloaded = Days(start, end).Any(day => _permits.Count(e => e.Companion == companion && e.Area == area && e.Overlaps(day, day)) >= MaxChildrenPerCompanion);
        return overloaded ? Result.CompanionOverloaded : Result.Accepted;
    }

    private static IEnumerable<DateOnly> Days(DateOnly start, DateOnly end)
    {
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            yield return day;
        }
    }
}
