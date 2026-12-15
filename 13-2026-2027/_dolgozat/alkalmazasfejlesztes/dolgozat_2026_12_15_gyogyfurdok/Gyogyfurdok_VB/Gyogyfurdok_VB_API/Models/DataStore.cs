namespace Gyogyfurdok_VB_API.Models;

public class DataStore : IDataStore
{
    private readonly Dictionary<int, Gyogyfurdo> _gyogyfurdok = new();

    public void LoadFromFile(IEnumerable<string> dataLines)
    {
        foreach (string dataLine in dataLines)
        {
            string[] data = dataLine.Split(';');

            int id = int.Parse(data[0]);
            string nev = data[1];
            string telepules = data[2];
            int irsz = int.Parse(data[3]);
            string megye = data[4];

            _gyogyfurdok.Add(id, new Gyogyfurdo(
                id: id,
                nev: nev,
                telepules: telepules,
                irsz: irsz,
                megye: megye
            ));
        }
    }

    public IEnumerable<Gyogyfurdo> GetAll()
    {
        return _gyogyfurdok.Values;
    }

    public bool Add(Gyogyfurdo item)
    {
        if (_gyogyfurdok.ContainsKey(item.Id))
        {
            return false;
        }

        _gyogyfurdok.Add(item.Id, item);
        return true;
    }

    public bool Update(Gyogyfurdo item)
    {
        if (_gyogyfurdok.ContainsKey(item.Id))
        {
            return false;
        }

        _gyogyfurdok[item.Id] = item;
        return true;
    }

    public bool Delete(Gyogyfurdo item)
    {
        if (!_gyogyfurdok.ContainsKey(item.Id))
        {
            return false;
        }

        _gyogyfurdok.Remove(item.Id);
        return true;
    }
}
