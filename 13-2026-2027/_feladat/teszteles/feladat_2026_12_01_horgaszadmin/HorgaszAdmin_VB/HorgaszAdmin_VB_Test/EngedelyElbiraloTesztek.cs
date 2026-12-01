using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class EngedelyElbiraloTesztek
{
    private static DateOnly D(int ev, int ho, int nap) => new(ev, ho, nap);

    private EngedelyElbiralo _elbiralo = null!;
    private Horgasz _felnott = null!;
    private Horgaszterulet _tavak = null!;
    private Horgaszterulet _vedett = null!;

    [SetUp]
    public void Setup()
    {
        _elbiralo = new EngedelyElbiralo();
        _felnott = new Horgasz("Kiss Béla", D(1990, 1, 1));
        _felnott.TagsagiDijEvek.Add(2026);
        _tavak = new Horgaszterulet("Tisza");
        _vedett = new Horgaszterulet("Védett tó", true);
    }

    private Eredmeny Ker(Horgasz h, Horgaszterulet t, EngedelyTipus tip, DateOnly k, DateOnly v, Horgasz? kisero = null) =>
        _elbiralo.Elbiral(h, t, tip, k, v, kisero);

    // --- Típusok és időszak ---

    [Test]
    [Description("Napi engedély pontosan egy napra érvényes")]
    public void NapiEgyNapraElfogadva()
    {
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.Elfogadva));
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 6, 1), D(2026, 6, 2)), Is.EqualTo(Eredmeny.ErvenytelenIdoszak), "A napi engedély nem lehet két napos");
    }

    [Test]
    [Description("Időszakos engedély 2-7 napra adható")]
    [TestCase(1, Eredmeny.ErvenytelenIdoszak)]
    [TestCase(2, Eredmeny.Elfogadva)]
    [TestCase(7, Eredmeny.Elfogadva)]
    [TestCase(8, Eredmeny.ErvenytelenIdoszak)]
    public void IdoszakosHosszHatarok(int napok, Eredmeny elvart)
    {
        var kezdet = D(2026, 5, 1);
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Idoszakos, kezdet, kezdet.AddDays(napok - 1)), Is.EqualTo(elvart));
    }

    [Test]
    [Description("Éves engedély a kiadás évének december 31-éig érvényes")]
    public void EvesDecember31ig()
    {
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Eves, D(2026, 3, 1), D(2026, 11, 30)), Is.EqualTo(Eredmeny.ErvenytelenIdoszak));
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Eves, D(2026, 3, 1), D(2026, 12, 31)), Is.EqualTo(Eredmeny.Elfogadva));
    }

    [Test]
    [Description("A kezdő dátum nem lehet későbbi a befejezőnél")]
    public void KezdetKesobbMintVeg()
    {
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 2), D(2026, 5, 1)), Is.EqualTo(Eredmeny.ErvenytelenIdoszak));
    }

    // --- Általános szabályok ---

    [Test]
    [Description("Inaktív horgász nem kaphat engedélyt")]
    public void InaktivElutasitva()
    {
        var inaktiv = new Horgasz("Inaktív", D(1990, 1, 1), false);
        Assert.That(Ker(inaktiv, _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.InaktivHorgasz));
    }

    [Test]
    [Description("Az eltiltás kezdő és záró napja is az eltiltás része")]
    [TestCase(4, 30, 4, 30, Eredmeny.Elfogadva)]
    [TestCase(5, 1, 5, 1, Eredmeny.Eltiltott)]
    [TestCase(5, 5, 5, 5, Eredmeny.Eltiltott)]
    [TestCase(5, 6, 5, 6, Eredmeny.Elfogadva)]
    [TestCase(4, 29, 5, 2, Eredmeny.Eltiltott)]
    public void EltiltasHatarok(int kho, int knap, int vho, int vnap, Eredmeny elvart)
    {
        _felnott.Eltiltasok.Add((D(2026, 5, 1), D(2026, 5, 5)));
        var tipus = kho == vho && knap == vnap ? EngedelyTipus.Napi : EngedelyTipus.Idoszakos;
        Assert.That(Ker(_felnott, _tavak, tipus, D(2026, kho, knap), D(2026, vho, vnap)), Is.EqualTo(elvart));
    }

    // --- Tagdíj ---

    [Test]
    [Description("Napi engedély tagdíj nélkül is kérhető, az időszakos és éves nem")]
    public void TagdijSzabaly()
    {
        var dijtalan = new Horgasz("Díjtalan", D(1990, 1, 1));
        Assert.That(Ker(dijtalan, _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.Elfogadva));
        Assert.That(Ker(dijtalan, _tavak, EngedelyTipus.Idoszakos, D(2026, 6, 1), D(2026, 6, 3)), Is.EqualTo(Eredmeny.NincsTagsagiDij));
        Assert.That(Ker(dijtalan, _tavak, EngedelyTipus.Eves, D(2026, 6, 1), D(2026, 12, 31)), Is.EqualTo(Eredmeny.NincsTagsagiDij));
    }

    [Test]
    [Description("Csak az adott évi tagdíj számít")]
    public void MasEviTagdij()
    {
        var h = new Horgasz("Tavalyi", D(1990, 1, 1));
        h.TagsagiDijEvek.Add(2025);
        Assert.That(Ker(h, _tavak, EngedelyTipus.Idoszakos, D(2026, 6, 1), D(2026, 6, 3)), Is.EqualTo(Eredmeny.NincsTagsagiDij));
    }

    // --- Meglévő engedélyek ---

    [Test]
    [Description("Ugyanazon a területen egyetlen napos átfedés is tiltott")]
    public void AtfedesUgyanazonTeruleten()
    {
        Ker(_felnott, _tavak, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 3), D(2026, 5, 3)), Is.EqualTo(Eredmeny.Atfedes));
        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 4), D(2026, 5, 4)), Is.EqualTo(Eredmeny.Elfogadva));
    }

    [Test]
    [Description("Más területre ugyanarra az időszakra lehet engedély")]
    public void AtfedesMasTeruleten()
    {
        Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1));

        Assert.That(Ker(_felnott, new Horgaszterulet("Duna"), EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.Elfogadva));
    }

    [Test]
    [Description("Az éves engedély is átfed más engedélyekkel")]
    public void EvesEngedelyAtfed()
    {
        Ker(_felnott, _tavak, EngedelyTipus.Eves, D(2026, 3, 1), D(2026, 12, 31));

        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 12, 31), D(2026, 12, 31)), Is.EqualTo(Eredmeny.Atfedes));
    }

    [Test]
    [Description("Az elutasított kérelem nem kerül a meglévők közé")]
    public void ElutasitottNemKerulMentesre()
    {
        Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 2), D(2026, 5, 1));

        Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, 1), D(2026, 5, 1)), Is.EqualTo(Eredmeny.Elfogadva));
    }

    // --- Kiemelten védett terület ---

    [Test]
    [Description("Kiemelten védett területre éves engedély nem adható")]
    public void VedettEvesTiltott()
    {
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Eves, D(2026, 3, 1), D(2026, 12, 31)), Is.EqualTo(Eredmeny.EvesEngedelyVedettTeruleten));
    }

    [Test]
    [Description("Havonta legfeljebb 5 nap, a meglévő engedélyekkel együtt")]
    public void VedettHaviLimit()
    {
        Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 1), D(2026, 5, 3));

        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 10), D(2026, 5, 12)), Is.EqualTo(Eredmeny.HaviLimitTullepve), "3 + 3 nap > 5");
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 10), D(2026, 5, 11)), Is.EqualTo(Eredmeny.Elfogadva), "3 + 2 nap = 5");
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Napi, D(2026, 5, 20), D(2026, 5, 20)), Is.EqualTo(Eredmeny.HaviLimitTullepve), "Már 5 napja van");
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Napi, D(2026, 6, 20), D(2026, 6, 20)), Is.EqualTo(Eredmeny.Elfogadva), "Új hónap, új keret");
    }

    [Test]
    [Description("Hónapokat érintő időszakos engedély napjait hónaponként számoljuk")]
    public void VedettHonapokatErinto()
    {
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 29), D(2026, 6, 4)), Is.EqualTo(Eredmeny.Elfogadva), "3 nap májusban, 4 júniusban");
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 6, 10), D(2026, 6, 11)), Is.EqualTo(Eredmeny.HaviLimitTullepve), "Júniusban 4 + 2 nap");
        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 10), D(2026, 5, 11)), Is.EqualTo(Eredmeny.Elfogadva), "Májusban 3 + 2 nap");
    }

    [Test]
    [Description("A havi limit csak védett területen él, és területenként számolódik")]
    public void HaviLimitCsakVedettenEsTeruletenkent()
    {
        for (var i = 1; i <= 6; i++)
        {
            Assert.That(Ker(_felnott, _tavak, EngedelyTipus.Napi, D(2026, 5, i), D(2026, 5, i)), Is.EqualTo(Eredmeny.Elfogadva), "Nem védett területen nincs limit");
        }

        Assert.That(Ker(_felnott, _vedett, EngedelyTipus.Idoszakos, D(2026, 5, 10), D(2026, 5, 14)), Is.EqualTo(Eredmeny.Elfogadva), "Más terület napjai nem számítanak");
    }

    // --- Gyermek ---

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
