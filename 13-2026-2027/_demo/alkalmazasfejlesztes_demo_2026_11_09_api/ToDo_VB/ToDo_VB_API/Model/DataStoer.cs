namespace ToDo_VB_API.Model;

public class DataStoer : IDataStore
{
    readonly Dictionary<int, ToDoItem> toDoItems = new();
    readonly Dictionary<string, User> users = new();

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

    public bool Update(ToDoItem item)
    {
        if (!toDoItems.ContainsKey(item.Id))
        {
            return false;
        }

        toDoItems[item.Id] = item;
        return true;
    }

    public bool Update(User item)
    {
        if (!users.ContainsKey(item.UserName))
        {
            return false;
        }

        users[item.UserName] = item;
        return true;
    }

    public IEnumerable<ToDoItem> GetAll()
    {
        return toDoItems.Values;
    }

    IEnumerable<User> IItemStore<User>.GetAll()
    {
        return users.Values;
    }
}
