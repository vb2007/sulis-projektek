namespace ToDo_VB_API.Model;

public interface IDataStore : IItemStore<ToDoItem>, IItemStore<User> { }

public interface IItemStore<T>
{
    IEnumerable<T> GetAll();
    bool Delete(T item);
    bool Update(T item);
    bool Add(T item);
}