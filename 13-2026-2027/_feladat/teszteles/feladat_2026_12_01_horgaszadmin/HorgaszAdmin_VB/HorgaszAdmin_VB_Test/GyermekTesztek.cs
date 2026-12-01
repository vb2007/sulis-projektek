using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class GyermekTesztek : EngedelyElbiraloTesztBase
{
    private Horgasz Gyerek(string nev, DateOnly szul)
    {
        var gyerek = new Horgasz(nev, szul);
        gyerek.TagsagiDijEvek.Add(2026);
        return gyerek;
    }

    [Test]
    [Description("A 14. életévét be nem töltött horgász gyermek")]
    public void GyermekHatar()
    {
        Assert.That(new Horgasz("A", D(2012, 5, 2)).Gyermek(D(2026, 5, 1)), Is.True, "Holnap tölti a 14-et");
        Assert.That(new Horgasz("B", D(2012, 5, 1)).Gyermek(D(2026, 5, 1)), Is.False, "Ma töltötte a 14-et");
    }

    [Test]
    [Description("Gyermek nem védett területen kísérő nélkül is kaphat engedélyt")]
    public void GyermekNemVedettKiseroNelkul()
    {
        Assert.That(Ker(Gyerek("Gyerek", D(2018, 1, 1)), _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.Elfogadva));
    }

    [Test]
    [Description("Gyermek védett területre csak érvényes kísérővel kaphat engedélyt")]
    public void GyermekVedettKiseroSzabalyok()
    {
        var gyerek = Gyerek("Gyerek", D(2018, 1, 1));
        Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Ker(gyerek, _vedett, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.NincsKisero));
        Assert.That(Ker(gyerek, _vedett, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1), _felnott), Is.EqualTo(Eredmeny.Elfogadva));
        Assert.That(Ker(gyerek, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 2), D(2026, 5, 4), _felnott), Is.EqualTo(Eredmeny.ErvenytelenKisero), "A kísérő engedélye nem fedi le a teljes időtartamot");
    }

    [Test]
    [Description("A kísérőnek engedélye kell, hogy legyen ugyanazon a területen")]
    public void KiseroNincsEngedelye()
    {
        var gyerek = Gyerek("Gyerek", D(2018, 1, 1));
        Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1));

        Assert.That(Ker(gyerek, _vedett, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1), _felnott), Is.EqualTo(Eredmeny.ErvenytelenKisero), "Más területen van engedélye");
    }

    [Test]
    [Description("A kísérő nem lehet gyermek, inaktív vagy eltiltott")]
    public void KiseroNemMegfelelo()
    {
        var gyerek = Gyerek("Gyerek", D(2018, 1, 1));
        var testver = Gyerek("Testvér", D(2016, 1, 1));
        var inaktiv = new Horgasz("Inaktív", D(1990, 1, 1), false);
        var eltiltott = new Horgasz("Eltiltott", D(1990, 1, 1));
        var vedettEngedelyek = new[] { testver, inaktiv, eltiltott }.Select(h => new Engedely(h, _vedett, D(2026, 5, 1), D(2026, 5, 1))).ToList();
        eltiltott.Eltiltasok.Add((D(2026, 5, 1), D(2026, 5, 1)));
        _elbiralo = new EngedelyElbiralo(vedettEngedelyek);

        foreach (var kisero in new[] { testver, inaktiv, eltiltott })
        {
            Assert.That(Ker(gyerek, _vedett, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1), kisero), Is.EqualTo(Eredmeny.ErvenytelenKisero), kisero.Nev);
        }
    }

    [Test]
    [Description("Egy felnőtt ugyanazon a napon legfeljebb két gyermek kísérője")]
    public void KiseroMaxKetGyermek()
    {
        Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Ker(Gyerek("G1", D(2018, 1, 1)), _vedett, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1), _felnott), Is.EqualTo(Eredmeny.Elfogadva));
        Assert.That(Ker(Gyerek("G2", D(2018, 1, 1)), _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 2), _felnott), Is.EqualTo(Eredmeny.Elfogadva));
        Assert.That(Ker(Gyerek("G3", D(2018, 1, 1)), _vedett, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1), _felnott), Is.EqualTo(Eredmeny.KiseroTulterhelt), "Május 1-jén már két gyermek van");
        Assert.That(Ker(Gyerek("G4", D(2018, 1, 1)), _vedett, EngedelyTipus.Napi, D(2026, 5, 3), D(2026, 5, 3), _felnott), Is.EqualTo(Eredmeny.Elfogadva), "Május 3-án szabad a hely");
    }

    [Test]
    [Description("A gyermekre is vonatkozik a havi 5 napos limit védett területen")]
    public void GyermekHaviLimit()
    {
        var gyerek = Gyerek("Gyerek", D(2018, 1, 1));
        Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 5));
        Ker(gyerek, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 5), _felnott);

        Assert.That(Ker(gyerek, _vedett, EngedelyTipus.Napi, D(2026, 5, 6), D(2026, 5, 6), _felnott), Is.EqualTo(Eredmeny.HaviLimitTullepve));
    }
}
