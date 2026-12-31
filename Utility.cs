using System.Numerics;
using CustomInterface;

static class Utility
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
    public static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }

// Interface Constraint
    public static T Sum<T>(T a, T b) where T : INumber<T>
    {
        return a + b;
    }

// struct Constraint
    public static T GetValueOrDefault<T>(T? value, T fallback) where T : struct
    {
        return value.HasValue ? value.Value : fallback;
    }
// class Constraint
    public static bool SameClassCheck<T>(T value, T fallback) where T : class
    {
        return value?.GetType() == fallback?.GetType();
    }
// new() Constraint
    public static T CreateInstance<T>() where T : new()
{
    return new T(); 
}

// multiple constraints
    public static T CreateInstanceWithConstraints<T>() where T : BaseEntity ,new()
    {
        return new T();
    }




}

// base class constraint
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    public List<T> items { get ; set ; }

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int id)
    {
       var result =  items.Find(x => x.Id.Equals(id)) ;
       return result is not null ? result : throw new Exception("Item not found");
    }

    public T[] GetAll()
    {
        return items.ToArray();
    }

    public void Remove(T item)
    {
        items.Remove(item);
    }
    public void Remove(int id)
    {
        items.Remove(Get(id));
    }
}










