using System.Diagnostics.Contracts;

namespace Ujhhgtg.Library.ExtensionMethods;

public static class EnumerableExtensionMethods
{
    /// <summary>
    /// Determines whether an IEnumerable contains any element in another IEnumerable.
    /// </summary>
    /// <param name="left">An IEnumerable.</param>
    /// <param name="right">An IEnumerable.</param>
    /// <returns>A boolean indicating whether any item in right exists in left.</returns>
    [Pure]
    public static bool ContainsAnyIn<T>(this IEnumerable<T> left, IEnumerable<T> right)
    {
        ArgumentNullException.ThrowIfNull(left, nameof(left));
        return left.Any(right.Contains);
    }

    [Pure]
    public static bool ContainsAllIn<T>(this IEnumerable<T> left, IEnumerable<T> right)
    {
        ArgumentNullException.ThrowIfNull(left, nameof(left));
        return left.All(right.Contains);
    }

    /// <summary>Joins a sequence of another sequence into one single sequence.</summary>
    /// <param name="source">An IEnumerable of values to join.</param>
    /// <returns>An IEnumerable whose elements are joined.</returns>
    [Pure]
    public static IEnumerable<T> SelectMany<T>(this IEnumerable<IEnumerable<T>> source)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        return source.SelectMany(item => item);
    }

    /// <summary>
    /// Returns an element in an array according to its index,
    /// or null if index is out of bound.
    /// </summary>
    /// <param name="array">An array.</param>
    /// <param name="index">An int representing the index.</param>
    /// <returns>The element in the array if index in bound, or null if index out of bound.</returns>
    [Pure]
    public static T? TryGetByIndex<T>(this T?[] array, int index) where T : class
    {
        ArgumentNullException.ThrowIfNull(array, nameof(array));

        T? value;

        try
        {
            value = array[index];
        }
        catch (IndexOutOfRangeException)
        {
            return null;
        }

        return value;
    }

    /// <summary>
    /// Returns a sequence of another sequence which is source chunked by a given size.
    /// </summary>
    /// <param name="source">An IEnumerable.</param>
    /// <param name="chunkSize">An int representing the chunk size.</param>
    /// <returns>A sequence of another sequence which is source chunked by a given size.</returns>
    [Pure]
    public static IEnumerable<IEnumerable<T>> ChunkBy<T>(this IEnumerable<T> source, int chunkSize)
    {
        ArgumentNullException.ThrowIfNull(source, nameof(source));
        return source
            .Select((value, index) => new { Index = index, Value = value })
            .GroupBy(pair => pair.Index / chunkSize)
            .Select(x => x.Select(v => v.Value).ToList());
    }

    [Pure]
    public static string JoinToString(this IEnumerable<string> source, string separator = "")
    {
        return string.Join(separator, source);
    }
}
