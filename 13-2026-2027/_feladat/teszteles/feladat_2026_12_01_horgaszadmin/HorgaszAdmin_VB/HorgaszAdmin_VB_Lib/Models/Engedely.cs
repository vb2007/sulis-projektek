namespace HorgaszAdmin_VB_Lib.Models;

public class Engedely
{
    public Horgasz Horgasz { get; }
    public Horgaszterulet Terulet { get; }
    public DateOnly Kezdet { get; }
    public DateOnly Veg { get; }
    // Gyermek engedélyénél a felnőtt kísérő.
    public Horgasz? Kisero { get; }

    public Engedely(Horgasz horgasz, Horgaszterulet terulet, DateOnly kezdet, DateOnly veg, Horgasz? kisero = null)
    {
        Horgasz = horgasz;
        Terulet = terulet;
        Kezdet = kezdet;
        Veg = veg;
        Kisero = kisero;
    }

    public bool Atfed(DateOnly kezdet, DateOnly veg) => Kezdet <= veg && kezdet <= Veg;
}
