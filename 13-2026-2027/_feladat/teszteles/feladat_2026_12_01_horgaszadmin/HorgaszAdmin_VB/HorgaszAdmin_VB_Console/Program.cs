using HorgaszAdmin_VB_Lib;

namespace HorgaszAdmin_VB_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var elbiralo = new EngedelyElbiralo();
            var felnott = new Horgasz("Kiss Béla", new DateOnly(1990, 1, 1));
            var gyerek = new Horgasz("Kiss Peti", new DateOnly(2018, 1, 1));
            felnott.TagsagiDijEvek.Add(2026);
            var tisza = new Horgaszterulet("Tisza");
            var vedett = new Horgaszterulet("Védett tó", true);

            Kerelem(elbiralo, felnott, tisza, EngedelyTipus.Napi, "2026-05-01", "2026-05-01");
            Kerelem(elbiralo, felnott, tisza, EngedelyTipus.Napi, "2026-05-01", "2026-05-01");
            Kerelem(elbiralo, felnott, vedett, EngedelyTipus.Eves, "2026-03-01", "2026-12-31");
            Kerelem(elbiralo, gyerek, vedett, EngedelyTipus.Napi, "2026-05-10", "2026-05-10");
            Kerelem(elbiralo, felnott, vedett, EngedelyTipus.Napi, "2026-05-10", "2026-05-10");
            Kerelem(elbiralo, gyerek, vedett, EngedelyTipus.Napi, "2026-05-10", "2026-05-10", felnott);
            Kerelem(elbiralo, felnott, tisza, EngedelyTipus.Idoszakos, "2026-06-01", "2026-06-10");
        }

        static void Kerelem(EngedelyElbiralo elbiralo, Horgasz horgasz, Horgaszterulet terulet,
            EngedelyTipus tipus, string kezdet, string veg, Horgasz? kisero = null)
        {
            var eredmeny = elbiralo.Elbiral(horgasz, terulet, tipus, DateOnly.Parse(kezdet), DateOnly.Parse(veg), kisero);
            Console.WriteLine($"{horgasz.Nev} - {terulet.Nev} - {tipus} {kezdet}..{veg}: {eredmeny}");
        }
    }
}
