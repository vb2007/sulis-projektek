namespace VedettAllatok_VB_API.Model;

public interface IDataStore : IItemStore<Animal> { } 

public interface IItemStore<T>
{
    IEnumerable<T> GetAll();
    bool Delete(T item);
    bool Update(T item);
    bool Add(T item);
}