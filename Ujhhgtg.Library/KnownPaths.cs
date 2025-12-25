using System.Runtime.Versioning;
using Ujhhgtg.Library.ExtensionMethods;

namespace Ujhhgtg.Library;

public static class KnownPaths
{
    public static PathObject System
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return "C:";
            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
                return "/";
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Desktop
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Desktop.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.DesktopDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Downloads
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Downloads.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.DownloadsDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Documents
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Documents.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.DocumentsDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Music
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Music.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.MusicDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Pictures
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Pictures.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.PicturesDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Videos
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Videos.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.VideosDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Templates
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Templates.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.TemplatesDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Public
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.Public.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Xdg.PublicDir;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    public static PathObject Home
    {
        get
        {
            if (OperatingSystem.IsWindows())
                return Syroot.Windows.IO.KnownFolders.UserProfiles.ExpandedPath;
            if (OperatingSystem.IsLinux())
                return Environment.GetEnvironmentVariable("HOME")!;
            throw new NotSupportedException("operating system unsupported");
        }
    }

    [SupportedOSPlatform("windows")]
    public static class Windows
    {
        public static PathObject LocalAppData
        {
            get
            {
                if (OperatingSystem.IsWindows())
                    return Syroot.Windows.IO.KnownFolders.LocalAppData.ExpandedPath;
                throw new NotSupportedException("operating system unsupported");
            }
        }

        public static PathObject LocalLowAppData
        {
            get
            {
                if (OperatingSystem.IsWindows())
                    return Syroot.Windows.IO.KnownFolders.LocalAppDataLow.ExpandedPath;
                throw new NotSupportedException("operating system unsupported");
            }
        }

        public static PathObject RoamingAppData
        {
            get
            {
                if (OperatingSystem.IsWindows())
                    return Syroot.Windows.IO.KnownFolders.RoamingAppData.ExpandedPath;
                throw new NotSupportedException("operating system unsupported");
            }
        }
    }

    [SupportedOSPlatform("linux")]
    public static class Xdg
    {
        public static PathObject DesktopDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "DESKTOP", true)!;
        public static PathObject DownloadsDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "DOWNLOAD", true)!;
        public static PathObject DocumentsDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "DOCUMENTS", true)!;
        public static PathObject MusicDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "MUSIC", true)!;
        public static PathObject PicturesDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "PICTURES", true)!;
        public static PathObject VideosDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "VIDEOS", true)!;
        public static PathObject TemplatesDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "TEMPLATES", true)!;
        public static PathObject PublicDir { get; } = ProcessUtils.RunWithOutput("xdg-user-dir", "PUBLIC", true)!;

        public static PathObject ConfigHome => Environment.GetEnvironmentVariable("XDG_CONFIG_HOME")!;
        public static PathObject CacheHome => Environment.GetEnvironmentVariable("XDG_CACHE_HOME")!;
        public static PathObject DataHome => Environment.GetEnvironmentVariable("XDG_DATA_HOME")!;
        public static PathObject StateHome => Environment.GetEnvironmentVariable("XDG_STATE_HOME")!;
        public static PathObject RuntimeDir => Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR")!;
        public static IEnumerable<PathObject> DataDirs => Environment.GetEnvironmentVariable("XDG_DATA_DIRS")!.Split(':').Select(s => s.AsPath());
        public static IEnumerable<PathObject> ConfigDirs => Environment.GetEnvironmentVariable("XDG_CONFIG_DIRS")!.Split(':').Select(s => s.AsPath());
    }
}
