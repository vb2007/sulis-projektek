using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class MeglevoEngedelyTesztek : EngedelyElbiraloTesztBase
{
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
}
