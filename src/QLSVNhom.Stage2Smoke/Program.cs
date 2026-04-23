using QLSVNhom.Core.Data;
using QLSVNhom.Core.Data.Auth;
using QLSVNhom.Core.Security;

var sha1Hex = Sha1Hasher.ComputeHashHex("MKMKMKMK");
Console.WriteLine($"SHA1(MKMKMKMK) = {sha1Hex}");

var rsa = new RsaCryptoService();
var keyPair = rsa.GenerateKeyPair();
var encryptedScore = rsa.EncryptToBase64("8.5", keyPair.PublicKeyPem);
var decryptedScore = rsa.DecryptFromBase64(encryptedScore, keyPair.PrivateKeyPem);

Console.WriteLine($"Encrypted score (base64) = {encryptedScore}");
Console.WriteLine($"Decrypted score = {decryptedScore}");

var dbOptions = new DatabaseOptions
{
	ConnectionString = @"Server=DESKTOP-1OE7EUU\SQLEXPRESS;Database=QLSVNhom;Trusted_Connection=True;TrustServerCertificate=True"
};

var connectionFactory = new SqlConnectionFactory(dbOptions);
var authRepository = new SqlAuthRepository(connectionFactory);

Console.WriteLine($"Auth SP Contract = {StoredProcedureNames.LoginNhanVien}");
Console.WriteLine($"Auth Repository Type = {authRepository.GetType().Name}");
Console.WriteLine("Stage 2 smoke test completed.");
