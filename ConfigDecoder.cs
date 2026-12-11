using System.Security.Cryptography;
using System.Text;

namespace SecAuth;

internal static class ConfigDecoder
{
    internal static string Decode(string encoded, string mask)
    {
        var bytes = Convert.FromBase64String(encoded);
        var key = Convert.FromBase64String(mask);
        try
        {
            for (int i = 0; i < bytes.Length; i++) bytes[i] ^= key[i];
            return Encoding.UTF8.GetString(bytes);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(bytes);
            CryptographicOperations.ZeroMemory(key);
        }
    }
}