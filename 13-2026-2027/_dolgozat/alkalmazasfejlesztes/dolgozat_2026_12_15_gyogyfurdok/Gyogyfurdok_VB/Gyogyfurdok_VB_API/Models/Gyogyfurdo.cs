namespace Gyogyfurdok_VB_API.Models;

public class Gyogyfurdo
{
    public int Id { get; set; }
    public string Nev { get; set; }
    public string Telepules { get; set; }
    public int Irsz { get; set; }
    public string Megye { get; set; }

    public Gyogyfurdo(int id, string nev, string telepules, int irsz, string megye)
    {
        Id = id;
        Nev = nev;
        Telepules = telepules;
        Irsz = irsz;
        Megye = megye;
    }
}
