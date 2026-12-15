namespace VedettAllatok_VB_API.Model;

public class DataStore : IDataStore
{
    private readonly Dictionary<int, Animal> _animals = new();

    public void LoadDataFromFile(IEnumerable<string> dataLines)
    {
        foreach (string dataLine in dataLines)
        {
            string[] dataChunk = dataLine.Split(';');

            int id = int.Parse(dataChunk[0]);
            string name = dataChunk[1];
            string value = dataChunk[2];
            int year = int.Parse(dataChunk[3]);
            string category = dataChunk[4];
            
            _animals.Add(id, new Animal(id, name, value, year, category));
        }
    }
    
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