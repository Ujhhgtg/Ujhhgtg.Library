using System.Diagnostics.Contracts;

namespace Ujhhgtg.Library;

public static class RandomUtils
{
    private static readonly Random Random = new();

    [Pure]
    public static int FromIntRange(int end)
    {
        return Random.Next(0, end + 1);
    }

    [Pure]
    public static int FromIntRange(int start, int end)
    {
        return Random.Next(start, end + 1);
    }

    [Pure]
    public static T FromList<T>(IEnumerable<T> enumerable)
    {
        var list = enumerable.ToList();
        var index = FromIntRange(0, list.Count - 1);
        return list[index];
    }
}
