using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class IdoszakTesztek : EngedelyElbiraloTesztBase
{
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
}
