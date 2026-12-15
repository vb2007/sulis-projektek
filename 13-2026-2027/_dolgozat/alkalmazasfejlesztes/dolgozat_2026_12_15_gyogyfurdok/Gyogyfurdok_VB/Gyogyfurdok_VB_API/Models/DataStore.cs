namespace Gyogyfurdok_VB_API.Models;

public class DataStore : IDataStore
{
    private readonly Dictionary<int, Gyogyfurdo> _gyogyfurdok;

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
