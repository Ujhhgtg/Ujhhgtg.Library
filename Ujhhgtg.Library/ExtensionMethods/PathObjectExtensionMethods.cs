using System.Diagnostics.Contracts;

namespace Ujhhgtg.Library.ExtensionMethods;

public static class PathObjectExtensionMethods
{
    [Pure]
    public static PathObject AsPath(this string path)
    {
        return new PathObject(path);
    }
}
