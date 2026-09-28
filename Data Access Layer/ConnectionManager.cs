using System;
using System.IO;

namespace Data_Access_Layer
{
    public static class ConnectionManager
    {
        private const string DefaultEncryptedConnection = "jiagaH7p/wp/72GqQ65E7U9UK82i09w/mPdhfIghvkghBpyOCOBncofimBXyuGkUZtNL91WKLCQahC2MKHVucQ==";

        public static string ConnectionFilePath
        {
            get
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SAHL");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                return Path.Combine(folder, "connection.dat");
            }
        }

        public static string GetConnectionString()
        {
            string encryptedValue = DefaultEncryptedConnection;

            if (File.Exists(ConnectionFilePath))
            {
                string fileValue = File.ReadAllText(ConnectionFilePath).Trim();
                if (!string.IsNullOrWhiteSpace(fileValue))
                    encryptedValue = fileValue;
            }

            return CryptoHelper.Decrypt(encryptedValue);
        }

        public static void SaveConnectionString(string plainConnectionString)
        {
            string encryptedValue = CryptoHelper.Encrypt(plainConnectionString);
            File.WriteAllText(ConnectionFilePath, encryptedValue);
        }
    }
}
