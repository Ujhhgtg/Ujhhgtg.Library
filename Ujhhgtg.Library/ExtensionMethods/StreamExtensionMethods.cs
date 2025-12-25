using System.Text;

namespace Ujhhgtg.Library.ExtensionMethods;

public static class StreamExtensionMethods
{
    public static string ReadText(this Stream stream)
    {
        return stream.ReadText(Encoding.UTF8);
    }

    public static string ReadText(this Stream stream, Encoding encoding)
    {
        using var reader = new StreamReader(stream, encoding);
        return reader.ReadToEnd();
    }

    public static byte[] ReadAllBytes(this Stream s)
    {
        using var ms = new MemoryStream();
        s.CopyTo(ms);
        return ms.ToArray();
    }
}
