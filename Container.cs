class Container<T> {
    
    List<T> items {get;}

    public Container()
    {
        items = new List<T>();
    }

    public void Add(T value)
    {
        items.Add(value);
    }
    public List<T> Get()
    {
        return [..items];
    }

} 

class pair<TKey, TValue>
{
    TKey key;
    TValue Value;

    public pair(TKey key, TValue value)
    {
        this.key = key;
        this.Value = value;
    }
}

