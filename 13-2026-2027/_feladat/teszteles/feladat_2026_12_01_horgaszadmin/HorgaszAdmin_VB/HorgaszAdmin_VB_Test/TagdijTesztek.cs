using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class TagdijTesztek : EngedelyElbiraloTesztBase
{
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
}
