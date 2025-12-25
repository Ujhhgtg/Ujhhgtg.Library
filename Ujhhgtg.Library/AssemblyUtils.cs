using System.Reflection;

namespace Ujhhgtg.Library;

public static class AssemblyUtils
{
    public static bool IsSingleFile => Assembly.GetCallingAssembly().Location.IsWhiteSpace();

    public static bool IsSelfContained => typeof(object).Assembly.Location.IsWhiteSpace();
}
