namespace Ujhhgtg.Library.ExtensionMethods;

public static class HashSetExtensionMethods
{
    /// <summary>
    /// Adds all elements in right to left.
    /// </summary>
    /// <param name="left">A HashSet.</param>
    /// <param name="right">An IEnumerable.</param>
    public static void AddRange<T>(this HashSet<T> left, IEnumerable<T> right)
    {
        foreach (var item in right)
        {
            left.Add(item);
        }
    }
}
