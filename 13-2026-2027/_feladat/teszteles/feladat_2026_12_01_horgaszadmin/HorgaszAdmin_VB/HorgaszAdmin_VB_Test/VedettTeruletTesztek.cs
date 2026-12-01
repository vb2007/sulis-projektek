using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class VedettTeruletTesztek : EngedelyElbiraloTesztBase
{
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
}
