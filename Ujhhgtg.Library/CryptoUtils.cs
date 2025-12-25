using System.Security.Cryptography;
using System.Text;

namespace Ujhhgtg.Library;

public static class CryptoUtils
{
    public static ICryptoAlgorithm Md5 { get; } = new Md5CryptoAlgorithm();
    public static ICryptoAlgorithm Sha1 { get; } = new Sha1CryptoAlgorithm();
    public static ICryptoAlgorithm Sha256 { get; } = new Sha256CryptoAlgorithm();
    public static ICryptoAlgorithm Sha512 { get; } = new Sha512CryptoAlgorithm();

    public interface ICryptoAlgorithm
    {
        public string Of(string text);
    }

    private class Md5CryptoAlgorithm : ICryptoAlgorithm
    {
        public string Of(string text)
        {
            var textBytes = Encoding.UTF8.GetBytes(text);
            var hashBytes = MD5.HashData(textBytes);
            return Convert.ToHexString(hashBytes);
        }
    }

    private class Sha1CryptoAlgorithm : ICryptoAlgorithm
    {
        public string Of(string text)
        {
            var textBytes = Encoding.UTF8.GetBytes(text);
            var hashBytes = SHA1.HashData(textBytes);
            return Convert.ToHexString(hashBytes);
        }
    }

    private class Sha256CryptoAlgorithm : ICryptoAlgorithm
    {
        public string Of(string text)
        {
            var textBytes = Encoding.UTF8.GetBytes(text);
            var hashBytes = SHA256.HashData(textBytes);
            return Convert.ToHexString(hashBytes);
        }
    }

    private class Sha512CryptoAlgorithm : ICryptoAlgorithm
    {
        public string Of(string text)
        {
            var inputBytes = Encoding.UTF8.GetBytes(text);
            var hashBytes = SHA512.HashData(inputBytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}
