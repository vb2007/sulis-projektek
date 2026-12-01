namespace ToDo_VB_API.Model;

public interface IDataStore
{
    interface IItemStore<T>
    {
        IEnumerable<T> GetAll();
        bool Delete(T item);
        bool Update(T item);
        bool Add(T item);
    }
}
