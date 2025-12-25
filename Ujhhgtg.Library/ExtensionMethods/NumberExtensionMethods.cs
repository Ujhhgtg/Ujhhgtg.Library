using System.Diagnostics.Contracts;
using InvalidOperationException = System.InvalidOperationException;

namespace Ujhhgtg.Library.ExtensionMethods;

public static class NumberExtensionMethods
{
    [Pure]
    public static int SafeAdd(this int left, int right, long min = 0, long max = int.MaxValue)
    {
        return NumberUtils.SafeAdd(left, right, min, max);
    }

    [Pure]
    public static int SafeSubtract(this int left, int right, long min = 0, long max = int.MaxValue)
    {
        return NumberUtils.SafeSubtract(left, right, min, max);
    }

    /// <summary>
    /// Returns a sequence of all numbers ranging from 'left' to 'right'.
    /// </summary>
    /// <param name="left">An integer.</param>
    /// <param name="right">Another integer.</param>
    /// <returns></returns>
    [Pure]
    public static IEnumerable<int> To(this int left, int right)
    {
        if (left == right)
        {
            return new List<int>().AsEnumerable();
        }

        if (left < right)
        {
            return YieldFromSmallerToBigger(left, right);
        }

        if (left > right)
        {
            return YieldFromBiggerToSmaller(left, right);
        }

        throw new InvalidOperationException("should not happen");
    }

    [Pure]
    private static IEnumerable<int> YieldFromSmallerToBigger(int left, int right)
    {
        for (var i = left; i <= right; i++)
        {
            yield return i;
        }
    }

    [Pure]
    private static IEnumerable<int> YieldFromBiggerToSmaller(int left, int right)
    {
        for (var i = left; i >= right; i--)
        {
            yield return i;
        }
    }
}
