public static class CollectionExtensions
{
    public static bool HasItems<T>(this List<T>? items) => (items.Count == 0) ? true : false;

    public static int CountGreaterThan(this List<int> numbers, int value)
    {
        int count = 0;
        foreach (var item in numbers)
        {
            if (value > item)
                count++;
        }

        return count;
    }

    public static List<T> TakeFirst<T>(this List<T> items, int count)
    {
        List<T> values = new List<T>();
        for (int i = 0; i < count; i++)
        {
            values[i] = items[i];
        }
        return values;
    }
}
