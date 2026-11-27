using System.Security.Cryptography;
using System.Text;

namespace LTWEB_QuaMonHai_CuoiKy.Helpers
{
    /// <summary>
    /// Mã hóa / Giải mã AES cho cấu hình nhạy cảm trong appsettings.json (Chương 5 - Data Encryption).
    /// </summary>
    public static class AesEncryptionHelper
    {
        private const string EncryptedPrefix = "ENC:";

        private static byte[] GetKeyBytes(string key)
        {
            var normalized = (key ?? string.Empty).PadRight(32);
            return Encoding.UTF8.GetBytes(normalized.Substring(0, 32));
        }

        public static string Encrypt(string plainText, string key)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;

            using var aesAlg = Aes.Create();
            aesAlg.Key = GetKeyBytes(key);
            aesAlg.IV = new byte[16];

            using var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
            using var msEncrypt = new MemoryStream();
            using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
            using (var swEncrypt = new StreamWriter(csEncrypt))
            {
                swEncrypt.Write(plainText);
            }

            return Convert.ToBase64String(msEncrypt.ToArray());
        }

        public static string Decrypt(string cipherText, string key)
        {
            if (string.IsNullOrEmpty(cipherText)) return string.Empty;

            using var aesAlg = Aes.Create();
            aesAlg.Key = GetKeyBytes(key);
            aesAlg.IV = new byte[16];

            using var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
            var cipherBytes = Convert.FromBase64String(cipherText);
            using var msDecrypt = new MemoryStream(cipherBytes);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);

            return srDecrypt.ReadToEnd();
        }

        /// <summary>
        /// Nếu giá trị có tiền tố "ENC:" thì tự động giải mã AES, ngược lại trả nguyên bản.
        /// </summary>
        public static string DecryptIfEncrypted(string? value, string key)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            if (value.StartsWith(EncryptedPrefix, StringComparison.Ordinal))
            {
                var cipher = value.Substring(EncryptedPrefix.Length);
                return Decrypt(cipher, key);
            }

            return value;
        }
    }
}
