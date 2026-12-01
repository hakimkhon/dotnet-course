namespace Generics.Models;

public class ValueHolder<T>
{
    public T Value { get; set; }
    private T _value;

    public ValueHolder(T value) => _value = value;

    public void Show() => Console.WriteLine($"Qiymat: {_value}");
}
