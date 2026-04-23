using System.Security.Cryptography;
using System.Text;

namespace QLSVNhom.Core.Security;

public static class Sha1Hasher
{
    public static byte[] ComputeHash(string plainText)
    {
        ArgumentNullException.ThrowIfNull(plainText);

        return SHA1.HashData(Encoding.UTF8.GetBytes(plainText));
    }

    public static string ComputeHashHex(string plainText, bool upperCase = true)
    {
        var hex = Convert.ToHexString(ComputeHash(plainText));
        return upperCase ? hex : hex.ToLowerInvariant();
    }

    public static string ComputeHashBase64(string plainText)
    {
        return Convert.ToBase64String(ComputeHash(plainText));
    }
}
