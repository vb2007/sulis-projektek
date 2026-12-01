namespace ToDo_VB_API.Model;

public class DataStoer : IDataStore
{
    Dictionary<int, ToDoItem> toDoItems = new();
    Dictionary<string, User> users = new();

    public bool Add(ToDoItem item)
    {
        if (!toDoItems.ContainsKey(item.Id))
        {
            return false;
        }

        toDoItems.Add(item.Id, item);
        return true;
    }

    public bool Add(User item)
    {
        if (!users.ContainsKey(item.UserName))
        {
            return false;
        }

        users.Add(item.UserName, item);
        return true;
    }

    public bool Delete(ToDoItem item)
    {
        if (!toDoItems.ContainsKey(item.Id))
        {
            return false;
        }

        toDoItems.Remove(item.Id);
        return true;
    }

    public bool Delete(User item)
    {
        if (!users.ContainsKey(item.UserName))
        {
            return false; 
        }

        users.Remove(item.UserName);
        return true;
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
