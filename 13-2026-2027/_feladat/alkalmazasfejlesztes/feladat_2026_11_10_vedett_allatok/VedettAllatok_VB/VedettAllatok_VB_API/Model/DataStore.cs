namespace VedettAllatok_VB_API.Model;

public class DataStore : IDataStore
{
    private readonly Dictionary<int, Animal> _animals = new();
    
    public IEnumerable<Animal> GetAll()
    {
        return _animals.Values;
    }

    public bool Delete(Animal item)
    {
        if (!_animals.ContainsKey(item.Id))
        {
            return false;
        }

        _animals.Remove(item.Id);
        return true;
    }

    public bool Update(Animal item)
    {
        if (!_animals.ContainsKey(item.Id))
        {
            return false;
        }

        _animals[item.Id] = item;
        return true;
    }

    public bool Add(Animal item)
    {
        if (!_animals.ContainsKey(item.Id))
        {
            return false;
        }
        
        _animals.Add(item.Id, item);
        return true;
    }
}