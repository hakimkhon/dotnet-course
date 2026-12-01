namespace Generics.Models;

public class NamedValue<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public NamedValue(TKey key, TValue value)
    {
        this.Key = key;
        this.Value = value;
    }

    public void Describe() => Console.WriteLine($"Kalit: {Key}, Qiymat: {Value}");
}
