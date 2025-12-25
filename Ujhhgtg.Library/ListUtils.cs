namespace Ujhhgtg.Library;

public static class ListUtils
{
    public static IEnumerable<int> FromIntRange(int start, int end)
    {
        for (var i = start; i <= end; i++)
        {
            yield return i;
        }
    }

    public static IEnumerable<uint> FromUIntRange(uint start, uint end)
    {
        for (var i = start; i <= end; i++)
        {
            yield return i;
        }
    }

    public static IEnumerable<T> FromNumberRange<T>(T start, T end) where T : struct
    {
        dynamic current = start;
        dynamic max = end;

        while (current.CompareTo(max) <= 0)
        {
            yield return current;
            current += 1;
        }
    }
}
