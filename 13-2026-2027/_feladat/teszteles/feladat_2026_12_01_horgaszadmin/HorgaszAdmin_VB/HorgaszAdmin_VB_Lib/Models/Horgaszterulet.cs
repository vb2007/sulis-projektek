namespace HorgaszAdmin_VB_Lib.Models;

public class Horgaszterulet
{
    public string Nev { get; }
    public bool KiemeltenVedett { get; }

    public Horgaszterulet(string nev, bool kiemeltenVedett = false)
    {
        if (string.IsNullOrWhiteSpace(nev))
        {
            throw new ArgumentException("A terület neve nem lehet üres.", nameof(nev));
        }

        Nev = nev;
        KiemeltenVedett = kiemeltenVedett;
    }
}
