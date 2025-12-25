using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Runtime.Versioning;
using System.Security;

namespace Ujhhgtg.Library;

public static class FileUtils
{
    public static string? ReadText(PathObject path)
    {
        string content;
        try
        {
            content = File.ReadAllText(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException or FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }

        return content;
    }

    public static JObject? ReadJson(PathObject path)
    {
        var content = ReadText(path);
        if (content is null) return null;

        return JObject.Parse(content);
    }

    public static T? ReadJson<T>(PathObject path, JsonSerializerSettings? settings = null) where T : class
    {
        var content = ReadText(path);
        if (content is null) return null;

        return JsonConvert.DeserializeObject<T>(content, settings);
    }

    public static T? ReadJson<T>(PathObject path, params JsonConverter[] converters) where T : class
    {
        var content = ReadText(path);
        if (content is null) return null;

        return JsonConvert.DeserializeObject<T>(content, converters);
    }

    [SupportedOSPlatform("windows")]
    [SupportedOSPlatform("macos")]
    [SupportedOSPlatform("linux")]
    public static void Open(string something)
    {
        if (OperatingSystem.IsWindows())
        {
            ProcessUtils.Run("OpenWith", something);
        }
        else if (OperatingSystem.IsLinux())
        {
            ProcessUtils.Run("xdg-open", something);
        }
        else if (OperatingSystem.IsMacOS())
        {
            ProcessUtils.Run("open", something);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
}
