using System.ComponentModel;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Vanara.PInvoke;
using static Ujhhgtg.Library.ProcessUtils;

namespace Ujhhgtg.Library.Windows;

public static partial class ProcessUtilsWin
{
    public static string? NtsdPath = null;

    private static void NtDllNtTerminateProcessThrown(nint processHandle)
    {
        var result = NtTerminateProcess(processHandle);
        if (result != 0)
        {
            throw new Win32Exception((int)result);
        }
    }

    private static void User32EndTaskThrown(HWND handle, bool shutdown, bool force)
    {
        if (!User32.EndTask(handle, true, true))
        {
            throw new Win32Exception(Kernel32.GetLastError().ToString());
        }
    }

    public static void TerminateAll(string name, WithProcessTool with = WithProcessTool.Native)
    {
        foreach (var process in GetAll(name))
        {
            Terminate(process.Id, with);
        }
    }

    public static void Terminate(int id, WithProcessTool with = WithProcessTool.Native)
    {
        var process = Get(id) ?? throw new InvalidOperationException($"could not find process {id}");
        if (process.HasExited)
        {
            return;
        }
        if (with.HasFlag(WithProcessTool.Native))
        {
            process.Kill();
        }
        if (process.HasExited)
        {
            return;
        }
        if (with.HasFlag(WithProcessTool.Nt))
        {
            NtDllNtTerminateProcessThrown(process.Handle);
        }
        if (process.HasExited)
        {
            return;
        }
        if (with.HasFlag(WithProcessTool.Ntsd))
        {
            if (NtsdPath == null)
            {
                throw new InvalidOperationException("NtsdPath is not set");
            }
            else
            {
                Run(NtsdPath, $"-c q -p {id}", ProcessWindowStyle.Hidden, true);
            }
        }
        if (process.HasExited)
        {
            return;
        }
        if (with.HasFlag(WithProcessTool.User32))
        {
            User32EndTaskThrown(process.Handle, true, true);
        }
    }

    public static void Terminate(Process process, WithProcessTool with = WithProcessTool.Native)
    {
        Terminate(process.Id, with);
    }

    // the name of this function looks scary to me ...
    public static void TerminateChildren(int parentId, WithProcessTool with = WithProcessTool.Native)
    {
        ManagementObjectSearcher mos = new("Select * From Win32_Process Where ParentProcessID = " + parentId);
        var moc = mos.Get();
        foreach (var mo in moc.Cast<ManagementObject>())
        {
            Terminate(Convert.ToInt32(mo["ProcessID"]), with);
        }
    }

    private static void NtDllNtSuspendProcessThrown(nint processHandle)
    {
        var result = NtSuspendProcess(processHandle);
        if (result != 0)
        {
            throw new Win32Exception((int)result);
        }
    }

    private static void NtDllNtResumeProcessThrown(nint processHandle)
    {
        var result = NtResumeProcess(processHandle);
        if (result != 0)
        {
            throw new Win32Exception((int)result);
        }
    }

    public static void SuspendAll(string name)
    {
        foreach (var process in GetAll(name))
        {
            Suspend(process);
        }
    }

    private static Kernel32.SafeHPROCESS OpenProcessThrown(ACCESS_MASK desiredAccess, bool inheritHandle, uint processId)
    {
        var handle = Kernel32.OpenProcess(new ACCESS_MASK(desiredAccess), inheritHandle, processId);
        if (handle.IsNull || handle.IsInvalid)
        {
            throw new InvalidOperationException($"could not open process {processId}");
        }
        return handle;
    }

    public static void Suspend(int id)
    {
        using var handle = OpenProcessThrown(new ACCESS_MASK(ProcessAccess.SuspendResume), false, (uint)id);
        NtDllNtSuspendProcessThrown((nint)handle);
    }

    public static void Suspend(Process process)
    {
        if (process.HasExited)
        {
            throw new InvalidOperationException("process has exited");
        }

        NtDllNtSuspendProcessThrown(process.Handle);
    }

    public static void ResumeAll(string name)
    {
        foreach (var process in GetAll(name))
        {
            Resume(process);
        }
    }

    public static void Resume(int id)
    {
        using var handle = OpenProcessThrown(new ACCESS_MASK(ProcessAccess.SuspendResume), false, (uint)id);
        NtDllNtResumeProcessThrown((nint)handle);
    }

    public static void Resume(Process process)
    {
        if (process.HasExited)
        {
            throw new InvalidOperationException("process has exited");
        }

        NtDllNtResumeProcessThrown(process.Handle);
    }

    public static string[] GetArgs(int id)
    {
        string argsString;
        using (ManagementObjectSearcher mos = new("Select CommandLine From Win32_Process Where ProcessId = " + id))
        {
            using var moc = mos.Get();
            var mbo = moc.Cast<ManagementBaseObject>().SingleOrDefault();
            argsString = mbo?["CommandLine"]?.ToString() ?? "";
        }
        var argsPtr = Shell32.CommandLineToArgvW(argsString, out var argc);
        if (argsPtr.IsNull || argsPtr.IsInvalid)
        {
            throw new Exception("could not get args");
        }
        try
        {
            var args = new string[argc];
            for (var i = 0; i < args.Length; i++)
            {
                var p = Marshal.ReadIntPtr(argsPtr, i * nint.Size);
                args[i] = Marshal.PtrToStringUni(p)!;
            }
            return args;
        }
        finally
        {
            Marshal.FreeHGlobal(argsPtr);
        }
    }

    public static bool IsElevated
    {
        get
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            var result = principal.IsInRole(WindowsBuiltInRole.Administrator);
            return result;
        }
    }

    public static void SendCtrlEvent(Process proc, Kernel32.CTRL_EVENT ctrlEvent)
    {
        SendCtrlEvent((uint)proc.Id, ctrlEvent);
    }

    public static void SendCtrlEvent(uint id, Kernel32.CTRL_EVENT ctrlEvent)
    {
        Kernel32.FreeConsole();
        Kernel32.AttachConsole(id);
#pragma warning disable CS8625
        Kernel32.SetConsoleCtrlHandler(null, true);
#pragma warning restore CS8625
        Kernel32.GenerateConsoleCtrlEvent(ctrlEvent, 0);
    }

    #region dll import functions
    // Vanara hasn't covered all NtDll functions yet
    [LibraryImport("ntdll.dll")]
    private static partial uint NtResumeProcess(nint processHandle);

    [LibraryImport("ntdll.dll")]
    private static partial uint NtSuspendProcess(nint processHandle);

    [LibraryImport("ntdll.dll")]
    private static partial uint NtTerminateProcess(nint processHandle);
    #endregion

    #region dll import constants
    [Flags]
    private enum ProcessAccess : uint
    {
        Terminate = 0x0001,
        SuspendResume = 0x0800,
    }
    #endregion
}