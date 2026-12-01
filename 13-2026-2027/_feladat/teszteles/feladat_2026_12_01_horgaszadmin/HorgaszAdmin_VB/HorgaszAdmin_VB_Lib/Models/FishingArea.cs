namespace HorgaszAdmin_VB_Lib.Models;

public class FishingArea
{
    public string Name { get; }
    public bool HighlyProtected { get; }

    public FishingArea(string name, bool highlyProtected = false)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A terület neve nem lehet üres.", nameof(name));
        }

        Name = name;
        HighlyProtected = highlyProtected;
    }
}
