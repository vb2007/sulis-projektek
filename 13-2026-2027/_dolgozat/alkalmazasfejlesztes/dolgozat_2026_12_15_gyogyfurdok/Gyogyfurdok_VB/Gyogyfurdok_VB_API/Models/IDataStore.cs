namespace Gyogyfurdok_VB_API.Models;

public interface IDataStore : IItemStore<Gyogyfurdo> { }


public interface IItemStore<T>
{
    IEnumerable<T> GetAll();
    bool Add(T item);
    bool Update(T item);
    bool Delete(T item);
}
