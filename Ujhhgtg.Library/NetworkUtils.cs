using System.Net;
using System.Net.NetworkInformation;

namespace Ujhhgtg.Library;

public class NetworkUtils
{
    public static List<IPAddress> GetAllIpByHostname(string hostname) => [.. Dns.GetHostAddresses(hostname).Where(ip => !IPAddress.IsLoopback(ip))];

    public static List<IPAddress> GetAllCurrentIp() => [.. Dns.GetHostAddresses(Dns.GetHostName()).Where(ip => !IPAddress.IsLoopback(ip))];

    public static IPAddress GetMainCurrentIp() => Dns.GetHostAddresses(Dns.GetHostName()).Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).First();

    public static string? GetHostnameByIp(string ip)
    {
        string hostname;
        try
        {
            hostname = Dns.GetHostEntry(ip).HostName;
        }
        catch { return null; }
        return hostname;
    }

    public static string? GetHostnameByIp(IPAddress ip)
    {
        string hostname;
        try
        {
            hostname = Dns.GetHostEntry(ip).HostName;
        }
        catch { return null; }
        return hostname;
    }

    public static bool IsPortInUse(int port)
    {
        var ipProperties = IPGlobalProperties.GetIPGlobalProperties();
        var endpoints = ipProperties.GetActiveTcpListeners();
        foreach (var endpoint in endpoints)
        {
            if (endpoint.Port == port)
            {
                return true;
            }
        }
        return false;
    }

    public static IPAddress? ConvertToIp(string ipStr)
    {
        if (IPAddress.TryParse(ipStr, out var ip))
        {
            return ip;
        }

        return null;
    }
}
