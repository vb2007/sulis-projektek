using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

[TestFixture]
public class AltalanosSzabalyTesztek : EngedelyElbiraloTesztBase
{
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
}
