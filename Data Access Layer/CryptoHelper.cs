using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Data_Access_Layer
{
    public static class CryptoHelper
    {
        private static byte[] GetKey()
        {
            string[] parts = { "SAHL", "::Conn", "::2026", "::Protect" };
            string seed = string.Concat(parts);
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(seed));
            }
        }

        private static byte[] GetIV()
        {
            string[] parts = { "SAHL", "::Conn", "::2026", "::Protect", "::iv" };
            string seed = string.Concat(parts);
            using (MD5 md5 = MD5.Create())
            {
                return md5.ComputeHash(Encoding.UTF8.GetBytes(seed));
            }
        }

        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
                throw new ArgumentException("Value cannot be empty.", nameof(plainText));

            using (Aes aes = Aes.Create())
            {
                aes.Key = GetKey();
                aes.IV = GetIV();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                    return Convert.ToBase64String(encryptedBytes);
                }
            }
        }

        public static string Decrypt(string encryptedText)
        {
            if (string.IsNullOrWhiteSpace(encryptedText))
                throw new ArgumentException("Value cannot be empty.", nameof(encryptedText));

            using (Aes aes = Aes.Create())
            {
                aes.Key = GetKey();
                aes.IV = GetIV();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }
    }
}
