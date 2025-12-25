using System.Diagnostics.Contracts;

namespace Ujhhgtg.Library.ExtensionMethods;

public static class DictionaryExtensionMethods
{
    /// <summary>
    /// Joins up all elements in two dictionaries.
    /// </summary>
    /// <param name="left">A Dictionary.</param>
    /// <param name="right">A Dictionary.</param>
    /// <returns>A dictionary containing elements from 'right' added to 'left' or set in 'left' if key already exists.</returns>
    [Pure]
    public static Dictionary<TKey, TValue> JoinRange<TKey, TValue>(this Dictionary<TKey, TValue> left,
        Dictionary<TKey, TValue> right) where TKey : notnull
    {
        var dict = left.ToDictionary(pair => pair.Key, pair => pair.Value);

        foreach (var pair in right)
        {
            if (!dict.TryAdd(pair.Key, pair.Value))
            {
                dict[pair.Key] = pair.Value;
            }
        }

        return dict;
    }
}
