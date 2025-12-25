using System.ComponentModel;
using Vanara.PInvoke;

namespace Ujhhgtg.Library.Windows;

public class ServiceUtilsWin
{
    public static AdvApi32.SafeSC_HANDLE OpenServiceManager()
    {
        var scm = AdvApi32.OpenSCManager(null, null, AdvApi32.ScManagerAccessTypes.SC_MANAGER_CONNECT);
        if (scm.IsNull || scm.IsInvalid)
            throw new Win32Exception(Kernel32.GetLastError().ToString());
        return scm;
    }

    public static void Stop(string serviceName)
    {
        using var scm = OpenServiceManager();

        using var svc = AdvApi32.OpenService(
            scm,
            serviceName,
            AdvApi32.ServiceAccessTypes.SERVICE_ALL_ACCESS);

        if (svc.IsNull || svc.IsInvalid)
            throw new Win32Exception(Kernel32.GetLastError().ToString());

        if (!AdvApi32.StopService(svc, out _))
            throw new Win32Exception(Kernel32.GetLastError().ToString());
    }

    public static void Delete(string serviceName)
    {
        using var scm = OpenServiceManager();

        using var svc = AdvApi32.OpenService(
            scm,
            serviceName,
            AdvApi32.ServiceAccessTypes.SERVICE_ALL_ACCESS);

        if (svc.IsNull || svc.IsInvalid)
            throw new Win32Exception(Kernel32.GetLastError().ToString());

        if (!AdvApi32.DeleteService(svc))
            throw new Win32Exception(Kernel32.GetLastError().ToString());
    }
}
