using Serilog;
using System.Management;
using System.Net;
using Vanara.PInvoke;

namespace Ujhhgtg.Library.Windows;

public partial class NetworkUtilsWin
{
    public static string? GetMacByIp(string ip)
    {
        var ldest = (int)Ws2_32.inet_addr(ip);
        string? mac;
        try
        {
            var macAddr = new byte[6];
            var macAddrLen = (uint)macAddr.Length;
            var result = IpHlpApi.SendARP(ldest, 0, macAddr, ref macAddrLen);
            if (result.Failed)
            {
                return null;
            }
            mac = BitConverter.ToString(macAddr, 0, (int)macAddrLen);
        }
        catch
        {
            return null;
        }
        mac = "000000000000" + mac;
        mac = mac[^12..];
        return mac.Substring(10, 2).ToUpper() + "-" + mac.Substring(8, 2).ToUpper() + "-"
            + mac.Substring(6, 2).ToUpper() + "-" + mac.Substring(4, 2).ToUpper() + "-"
            + mac.Substring(2, 2).ToUpper() + "-" + mac[..2].ToUpper();
    }

    public static string? GetMacByIp(IPAddress ip)
    {
        return GetMacByIp(ip.ToString());
    }

    private static IEnumerable<ManagementObject> GetRealNetworkAdapters()
    {
        var query =
            "SELECT * FROM Win32_NetworkAdapter " +
            "WHERE PhysicalAdapter = TRUE " +
            "AND NetConnectionID IS NOT NULL " +
            "AND PNPDeviceID IS NOT NULL";

        using var searcher = new ManagementObjectSearcher(query);

        foreach (ManagementObject mo in searcher.Get())
            yield return mo;
    }

    public static void RestartRealInterfaces()
    {
        foreach (ManagementObject adapter in GetRealNetworkAdapters())
        {
            try
            {
                SetInterfaceEnabled(adapter, false);
                Thread.Sleep(500);
                SetInterfaceEnabled(adapter, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ÍøÂçÊÊÅäÆ÷ÖØÆôÊ§°Ü");
            }
        }
    }

    public static void SetInterfaceEnabled(ManagementObject adapter, bool enabled)
    {
        try
        {
            var result = (uint)adapter.InvokeMethod(enabled ? "Enable" : "Disable", null);
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to {(enabled ? "enable" : "disable")} adapter '{adapter["NetConnectionID"]}': {MapAdapterError(result)}");
            }
        }
        catch (ManagementException ex)
        {
            throw new InvalidOperationException(
                $"Failed to {(enabled ? "enable" : "disable")} adapter '{adapter["NetConnectionID"]}'", ex);
        }
    }

    private static string MapAdapterError(uint code) => code switch
    {
        0 => "Success",
        1 => "Not supported",
        5 => "Access denied",
        64 => "Method not supported",
        65 => "Unknown failure",
        70 => "Adapter already disabled",
        71 => "Adapter not found",
        _ => "Unrecognized error"
    };
}
