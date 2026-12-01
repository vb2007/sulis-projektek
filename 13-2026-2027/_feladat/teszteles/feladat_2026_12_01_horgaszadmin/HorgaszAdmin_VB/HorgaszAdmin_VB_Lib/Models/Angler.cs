namespace HorgaszAdmin_VB_Lib.Models;

public class Angler
{
    public string Name { get; }
    public DateOnly BirthDate { get; }
    public bool Active { get; }
    public List<(DateOnly Start, DateOnly End)> Bans { get; } = [];
    public HashSet<int> MembershipFeeYears { get; } = [];

    public Angler(string name, DateOnly birthDate, bool active = true)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A név nem lehet üres.", nameof(name));
        }

        Name = name;
        BirthDate = birthDate;
        Active = active;
    }

    //under 14
    public bool IsChild(DateOnly day) => BirthDate.AddYears(14) > day;

    //1st + last day counts as banned
    public bool IsBanned(DateOnly start, DateOnly end) =>
        Bans.Any(e => e.Start <= end && start <= e.End);
}
