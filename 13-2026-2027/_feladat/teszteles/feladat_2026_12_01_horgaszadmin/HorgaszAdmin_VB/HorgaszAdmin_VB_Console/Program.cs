using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EngedelyElbiralo elbiralo = new();

            Horgasz felnott = new("Kiss Béla", new DateOnly(1990, 1, 1));
            Horgasz gyerek = new("Kiss Peti", new DateOnly(2018, 1, 1));

            felnott.TagsagiDijEvek.Add(2026);

            Horgaszterulet tisza = new("Tisza");
            Horgaszterulet vedett = new("Védett tó", true);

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
            Eredmeny eredmeny = elbiralo.Elbiral(horgasz, terulet, tipus, DateOnly.Parse(kezdet), DateOnly.Parse(veg), kisero);

            Console.WriteLine($"{horgasz.Nev} - {terulet.Nev} - {tipus} {kezdet}..{veg}: {eredmeny}");
        }
    }
}
