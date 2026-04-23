using System.Security.Cryptography;
using System.Text;

namespace QLSVNhom.Core.Security;

public sealed class RsaCryptoService
{
    private readonly RSAEncryptionPadding _defaultPadding;

    public RsaCryptoService(RSAEncryptionPadding? defaultPadding = null)
    {
        _defaultPadding = defaultPadding ?? RSAEncryptionPadding.Pkcs1;
    }

    public RsaKeyPair GenerateKeyPair(int keySize = 512)
    {
        if (keySize < 512)
        {
            throw new ArgumentOutOfRangeException(nameof(keySize), "RSA key size must be at least 512 bits.");
        }

        using var rsa = RSA.Create(keySize);
        var publicKeyPem = rsa.ExportRSAPublicKeyPem();
        var privateKeyPem = rsa.ExportRSAPrivateKeyPem();

        return new RsaKeyPair(publicKeyPem, privateKeyPem);
    }

    public string EncryptToBase64(string plainText, string publicKeyPem)
    {
        ArgumentNullException.ThrowIfNull(plainText);
        ArgumentException.ThrowIfNullOrWhiteSpace(publicKeyPem);

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var encrypted = Encrypt(plainBytes, publicKeyPem);

        return Convert.ToBase64String(encrypted);
    }

    public string DecryptFromBase64(string cipherTextBase64, string privateKeyPem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cipherTextBase64);
        ArgumentException.ThrowIfNullOrWhiteSpace(privateKeyPem);

        var cipherBytes = Convert.FromBase64String(cipherTextBase64);
        var decrypted = Decrypt(cipherBytes, privateKeyPem);

        return Encoding.UTF8.GetString(decrypted);
    }

    public byte[] Encrypt(byte[] data, string publicKeyPem)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(publicKeyPem);

        using var rsa = RSA.Create();
        rsa.ImportFromPem(publicKeyPem);

        return rsa.Encrypt(data, _defaultPadding);
    }

    public byte[] Decrypt(byte[] encryptedData, string privateKeyPem)
    {
        ArgumentNullException.ThrowIfNull(encryptedData);
        ArgumentException.ThrowIfNullOrWhiteSpace(privateKeyPem);

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem);

        return rsa.Decrypt(encryptedData, _defaultPadding);
    }

    public string ExportPublicKeyFromPrivateKey(string privateKeyPem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(privateKeyPem);

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem);
        return rsa.ExportRSAPublicKeyPem();
    }
}
