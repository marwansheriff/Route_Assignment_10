public class BaseEntity
{
    public int Id {private set; get;}
}


namespace CustomInterface{


interface IGenericRepository<T>
{
    public List<T> items {get; set;}
    public void Add(T item);
    public T Get(int id);
    public void Remove(T item);
    public T[] GetAll();
}
}