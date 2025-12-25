using System.Diagnostics;
using System.Reflection;

namespace Ujhhgtg.Library;

public static class ProcessUtils
{
    public static Process Get(string name) => GetAll(name)[0];

    public static Process Get(int id) => Process.GetProcessById(id);

    public static Process? Get(nint handle)
    {
        foreach (var process in Process.GetProcesses())
        {
            if (process.Handle == handle)
            {
                return process;
            }
        }

        return null;
    }

    public static List<Process> GetAll(string name) => [.. Process.GetProcessesByName(name)];

    public static Process Run(string path, string? arguments = null, ProcessWindowStyle? style = null, bool? block = null)
    {
        arguments ??= "";
        style ??= ProcessWindowStyle.Normal;
        block ??= false;

        Process process = new()
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = path,
                Arguments = arguments,
                WindowStyle = (ProcessWindowStyle)style
            }
        };
        process.Start();
        if ((bool)block)
        {
            process.WaitForExit();
        }
        return process;
    }

    public static string? RunWithOutput(string filename, string arguments, bool trimOutput = false, ProcessWindowStyle windowStyle = ProcessWindowStyle.Normal)
    {
        var processStartInfo = new ProcessStartInfo
        {
            FileName = filename,
            Arguments = arguments,
            UseShellExecute = false,
            WindowStyle = windowStyle,
            RedirectStandardOutput = true
        };

        var process = Process.Start(processStartInfo);

        if (process is null) return null;

        process.WaitForExit();

        var output = process.StandardOutput.ReadToEnd();
        if (trimOutput) output = output.Trim();

        return output;
    }

    public static void EnsureWorkingDirectory()
    {
        Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!);
    }
}
