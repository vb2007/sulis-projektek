using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;

namespace HorgaszAdmin_VB_Lib.Services;

public class EngedelyElbiralo
{
    private const int HaviMaxNap = 5;
    private const int MaxGyermekKiserolonkent = 2;

    private readonly List<Engedely> _engedelyek;

    public EngedelyElbiralo(IEnumerable<Engedely>? meglevoEngedelyek = null)
    {
        _engedelyek = [.. meglevoEngedelyek ?? []];
    }

    // Elfogadás esetén az engedélyt fel is veszi a meglévők közé.
    public Eredmeny Elbiral(Horgasz horgasz, Horgaszterulet terulet, EngedelyTipus tipus,
        DateOnly kezdet, DateOnly veg, Horgasz? kisero = null)
    {
        var eredmeny = Ellenoriz(horgasz, terulet, tipus, kezdet, veg, kisero);
        if (eredmeny == Eredmeny.Elfogadva)
        {
            _engedelyek.Add(new Engedely(horgasz, terulet, kezdet, veg, kisero));
        }

        return eredmeny;
    }

    private Eredmeny Ellenoriz(Horgasz horgasz, Horgaszterulet terulet, EngedelyTipus tipus,
        DateOnly kezdet, DateOnly veg, Horgasz? kisero)
    {
        if (!IdoszakErvenyes(tipus, kezdet, veg))
        {
            return Eredmeny.ErvenytelenIdoszak;
        }

        if (!horgasz.Aktiv)
        {
            return Eredmeny.InaktivHorgasz;
        }

        if (horgasz.EltiltasAlatt(kezdet, veg))
        {
            return Eredmeny.Eltiltott;
        }

        if (tipus != EngedelyTipus.Napi && !Enumerable.Range(kezdet.Year, veg.Year - kezdet.Year + 1).All(horgasz.TagsagiDijEvek.Contains))
        {
            return Eredmeny.NincsTagsagiDij;
        }

        var sajat = _engedelyek.Where(e => e.Horgasz == horgasz && e.Terulet == terulet).ToList();
        if (sajat.Any(e => e.Atfed(kezdet, veg)))
        {
            return Eredmeny.Atfedes;
        }

        if (!terulet.KiemeltenVedett)
        {
            return Eredmeny.Elfogadva;
        }

        if (tipus == EngedelyTipus.Eves)
        {
            return Eredmeny.EvesEngedelyVedettTeruleten;
        }

        if (HaviLimitTullepve(sajat, kezdet, veg))
        {
            return Eredmeny.HaviLimitTullepve;
        }

        return horgasz.Gyermek(kezdet) ? KiseroEllenoriz(terulet, kezdet, veg, kisero) : Eredmeny.Elfogadva;
    }

    private static bool IdoszakErvenyes(EngedelyTipus tipus, DateOnly kezdet, DateOnly veg)
    {
        if (kezdet > veg)
        {
            return false;
        }

        var napok = veg.DayNumber - kezdet.DayNumber + 1;
        return tipus switch
        {
            EngedelyTipus.Napi => napok == 1,
            EngedelyTipus.Idoszakos => napok is >= 2 and <= 7,
            _ => veg == new DateOnly(kezdet.Year, 12, 31)
        };
    }

    // A meglévő és az új napokat hónaponként együtt számolja.
    private static bool HaviLimitTullepve(List<Engedely> sajat, DateOnly kezdet, DateOnly veg)
    {
        for (var nap = kezdet; nap <= veg; nap = nap.AddDays(1))
        {
            var ujNapok = Napok(kezdet, veg).Count(n => n.Year == nap.Year && n.Month == nap.Month);
            var regiNapok = sajat.Sum(e => Napok(e.Kezdet, e.Veg).Count(n => n.Year == nap.Year && n.Month == nap.Month));
            if (ujNapok + regiNapok > HaviMaxNap)
            {
                return true;
            }
        }

        return false;
    }

    private Eredmeny KiseroEllenoriz(Horgaszterulet terulet, DateOnly kezdet, DateOnly veg, Horgasz? kisero)
    {
        if (kisero is null)
        {
            return Eredmeny.NincsKisero;
        }

        var kiseroEngedelye = _engedelyek.Any(e => e.Horgasz == kisero && e.Terulet == terulet && e.Kezdet <= kezdet && e.Veg >= veg);
        if (kisero.Gyermek(kezdet) || !kisero.Aktiv || kisero.EltiltasAlatt(kezdet, veg) || !kiseroEngedelye)
        {
            return Eredmeny.ErvenytelenKisero;
        }

        var tulterhelt = Napok(kezdet, veg).Any(nap => _engedelyek.Count(e => e.Kisero == kisero && e.Terulet == terulet && e.Atfed(nap, nap)) >= MaxGyermekKiserolonkent);
        return tulterhelt ? Eredmeny.KiseroTulterhelt : Eredmeny.Elfogadva;
    }

    private static IEnumerable<DateOnly> Napok(DateOnly kezdet, DateOnly veg)
    {
        for (var nap = kezdet; nap <= veg; nap = nap.AddDays(1))
        {
            yield return nap;
        }
    }
}
