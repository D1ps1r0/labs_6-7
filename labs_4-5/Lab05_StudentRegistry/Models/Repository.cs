namespace StudentRegistry.Models;
public sealed class Repository<T> where T : class
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);
    public bool Remove(T item) => _items.Remove(item);
    public IEnumerable<T> GetAll() => _items.AsReadOnly();
    public T? Find(Func<T, bool> predicate) => _items.FirstOrDefault(predicate);
    public void Update(T oldItem, T replacement)
    {
        int i = _items.IndexOf(oldItem);
        if (i < 0) throw new InvalidOperationException("Елемент не знайдено.");
        _items[i] = replacement;
    }
    public void Clear() => _items.Clear();
}
