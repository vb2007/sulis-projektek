using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Test;

public abstract class EngedelyElbiraloTesztBase
{
    protected static DateOnly D(int ev, int ho, int nap) => new(ev, ho, nap);

    protected EngedelyElbiralo _elbiralo = null!;
    protected Horgasz _felnott = null!;
    protected Horgaszterulet _tavak = null!;
    protected Horgaszterulet _vedett = null!;

    [SetUp]
    public void Setup()
    {
        _elbiralo = new EngedelyElbiralo();
        _felnott = new Horgasz("Kiss Béla", D(1990, 1, 1));
        _felnott.TagsagiDijEvek.Add(2026);
        _tavak = new Horgaszterulet("Tisza");
        _vedett = new Horgaszterulet("Védett tó", true);
    }

    protected Eredmeny Ker(Horgasz h, Horgaszterulet t, EngedelyTipus tip, DateOnly k, DateOnly v, Horgasz? kisero = null) =>
        _elbiralo.Elbiral(h, t, tip, k, v, kisero);
}
