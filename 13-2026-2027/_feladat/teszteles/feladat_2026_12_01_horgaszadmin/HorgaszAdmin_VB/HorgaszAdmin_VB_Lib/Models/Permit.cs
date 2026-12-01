namespace HorgaszAdmin_VB_Lib.Models;

public class Permit
{
    public Angler Angler { get; }
    public FishingArea Area { get; }
    public DateOnly Start { get; }
    public DateOnly End { get; }
    // The adult companion on a child's permit.
    public Angler? Companion { get; }

    public Permit(Angler angler, FishingArea area, DateOnly start, DateOnly end, Angler? companion = null)
    {
        Angler = angler;
        Area = area;
        Start = start;
        End = end;
        Companion = companion;
    }

    public bool Overlaps(DateOnly start, DateOnly end) => Start <= end && start <= End;
}
