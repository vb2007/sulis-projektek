namespace HorgaszAdmin_VB_Lib.Models;

public class Horgasz
{
    public string Nev { get; }
    public DateOnly SzuletesiDatum { get; }
    public bool Aktiv { get; }
    public List<(DateOnly Kezdet, DateOnly Veg)> Eltiltasok { get; } = [];
    public HashSet<int> TagsagiDijEvek { get; } = [];

    public Horgasz(string nev, DateOnly szuletesiDatum, bool aktiv = true)
    {
        if (string.IsNullOrWhiteSpace(nev))
        {
            throw new ArgumentException("A név nem lehet üres.", nameof(nev));
        }

        Nev = nev;
        SzuletesiDatum = szuletesiDatum;
        Aktiv = aktiv;
    }

    // A 14. életévét még be nem töltött horgász gyermek.
    public bool Gyermek(DateOnly nap) => SzuletesiDatum.AddYears(14) > nap;

    // Az eltiltás kezdő és záró napja is az eltiltás része.
    public bool EltiltasAlatt(DateOnly kezdet, DateOnly veg) =>
        Eltiltasok.Any(e => e.Kezdet <= veg && kezdet <= e.Veg);
}
