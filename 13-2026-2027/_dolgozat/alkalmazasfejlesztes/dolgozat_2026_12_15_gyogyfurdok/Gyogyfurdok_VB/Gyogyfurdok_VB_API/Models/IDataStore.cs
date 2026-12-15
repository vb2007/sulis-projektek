namespace Gyogyfurdok_VB_API.Models;

public interface IDataStore : IItemStore<Gyogyfurdo> { }


public interface IItemStore<T>
{
    IEnumerable<T> GetAll();
    bool Delete();
    bool Update();
    bool Add();
}
