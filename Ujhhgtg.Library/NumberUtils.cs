using System.Diagnostics.Contracts;

namespace Ujhhgtg.Library;

public static class NumberUtils
{
    [Pure]
    public static int SafeAdd(int left, int right, long min = 0, long max = int.MaxValue)
    {
        unchecked
        {
            var result = left + (long)right;
            if (result < min)
                return (int)min;
            if (result > max)
                return (int)max;
            return (int)result;
        }
    }

    [Pure]
    public static int SafeSubtract(int left, int right, long min = int.MinValue, long max = int.MaxValue)
    {
        unchecked
        {
            var result = left - (long)right;
            if (result < min)
                return (int)min;
            if (result > max)
                return (int)max;
            return (int)result;
        }
    }
}
