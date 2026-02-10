using System.Security.Cryptography;
using System.Text;

namespace TestEncryption.Api.Services;

public interface IEncryptionService
{
    string Encrypt(string plainText, string userKey);
    string Decrypt(string cipherText, string userKey);
}

public class AesEncryptionService : IEncryptionService
{
    private readonly byte[] _salt;

    public AesEncryptionService(IConfiguration configuration)
    {
        // Salt should be stored securely in configuration
        var saltString = configuration["Encryption:Salt"] ?? "YourSecureSaltHere123!";
        _salt = Encoding.UTF8.GetBytes(saltString);
    }

    public string Encrypt(string plainText, string userKey)
    {
        if (string.IsNullOrEmpty(plainText))
            return plainText;

        using var aes = Aes.Create();
        var key = DeriveKey(userKey);
        aes.Key = key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var msEncrypt = new MemoryStream();
        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
        using (var swEncrypt = new StreamWriter(csEncrypt))
        {
            swEncrypt.Write(plainText);
        }

        var iv = aes.IV;
        var encryptedContent = msEncrypt.ToArray();
        var result = new byte[iv.Length + encryptedContent.Length];
        
        Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
        Buffer.BlockCopy(encryptedContent, 0, result, iv.Length, encryptedContent.Length);

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string cipherText, string userKey)
    {
        if (string.IsNullOrEmpty(cipherText))
            return cipherText;

        try
        {
            var fullCipher = Convert.FromBase64String(cipherText);
            var iv = new byte[16];
            var cipher = new byte[fullCipher.Length - iv.Length];

            Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
            Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);

            using var aes = Aes.Create();
            var key = DeriveKey(userKey);
            aes.Key = key;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var msDecrypt = new MemoryStream(cipher);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);
            
            return srDecrypt.ReadToEnd();
        }
        catch (CryptographicException)
        {
            throw new UnauthorizedAccessException("Unable to decrypt data. Invalid credentials or corrupted data.");
        }
    }

    private byte[] DeriveKey(string userKey)
    {
        // Use PBKDF2 to derive a 256-bit key from the user's password
        using var deriveBytes = new Rfc2898DeriveBytes(userKey, _salt, 10000, HashAlgorithmName.SHA256);
        return deriveBytes.GetBytes(32); // 256 bits
    }
}
