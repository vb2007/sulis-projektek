namespace ToDo_VB_API.Model;

public class DataStoer : IDataStore
{
    public bool Add(ToDoItem item)
    {
        throw new NotImplementedException();
    }

    public bool Add(User item)
    {
        throw new NotImplementedException();
    }

    public bool Delete(ToDoItem item)
    {
        throw new NotImplementedException();
    }

    public bool Delete(User item)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<ToDoItem> GetAll()
    {
        throw new NotImplementedException();
    }

    public bool Update(ToDoItem item)
    {
        throw new NotImplementedException();
    }

    public bool Update(User item)
    {
        throw new NotImplementedException();
    }

    IEnumerable<User> IItemStore<User>.GetAll()
    {
        throw new NotImplementedException();
    }
}
