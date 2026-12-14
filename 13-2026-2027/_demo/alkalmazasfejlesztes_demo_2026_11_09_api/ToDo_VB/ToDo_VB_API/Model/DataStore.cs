namespace ToDo_VB_API.Model;

public class DataStore : IDataStore
{
    readonly Dictionary<int, ToDoItem> _toDoItems = new();
    readonly Dictionary<string, User> _users = new();

    public bool Add(ToDoItem item)
    {
        if (_toDoItems.ContainsKey(item.Id))
        {
            return false;
        }

        _toDoItems.Add(item.Id, item);
        return true;
    }

    public bool Add(User item)
    {
        if (_users.ContainsKey(item.UserName))
        {
            return false;
        }

        _users.Add(item.UserName, item);
        return true;
    }

    public bool Delete(ToDoItem item)
    {
        if (!_toDoItems.ContainsKey(item.Id))
        {
            return false;
        }

        _toDoItems.Remove(item.Id);
        return true;
    }

    public bool Delete(User item)
    {
        if (!_users.ContainsKey(item.UserName))
        {
            return false; 
        }

        _users.Remove(item.UserName);
        return true;
    }

    public bool Update(ToDoItem item)
    {
        if (!_toDoItems.ContainsKey(item.Id))
        {
            return false;
        }

        _toDoItems[item.Id] = item;
        return true;
    }

    public bool Update(User item)
    {
        if (!_users.ContainsKey(item.UserName))
        {
            return false;
        }

        _users[item.UserName] = item;
        return true;
    }

    public IEnumerable<ToDoItem> GetAll()
    {
        return _toDoItems.Values;
    }

    IEnumerable<User> IItemStore<User>.GetAll()
    {
        return _users.Values;
    }
}
