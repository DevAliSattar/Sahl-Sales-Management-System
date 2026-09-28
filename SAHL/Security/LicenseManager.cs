using Microsoft.Win32;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SAHL.Security
{
    public static class LicenseManager
    {
        private const string PublicKeyXml = @"<RSAKeyValue><Modulus>lNMtMoHK07fGHMdMvvbGjy7g00RuPHmeUuDzXif6drD3a3Ou0QdLTnSwdzdk6szDvpOolpw5faRWYtFib1ut+3yGv1dByLmkzM74uIf5mZQ5S+LSqVsVL9dEK81hM1WMRu6/cTzXxUy+a3h3lZw0s1zppn4GNZTYrPFZ+h8QGgkwKzuPeQLW/5TI2qpGzW1WYRSstGbUWPW/9udKpUUdgCekZr6M8R3wpkXlPDx2q6pG0CT0LPGf2+rj95wK5MUH0bhM9C2jCuo0AzkCER6vEU9fEMqL6VPxHIUyrynmoVRzeI7s6Ic+pBn2N1+AdOSug1Jkja1Hd9VG6ZipqnMh4w==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

        public static string LicenseFolder
        {
            get
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SAHL");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                return folder;
            }
        }

        public static string LicenseFilePath => Path.Combine(LicenseFolder, "license.dat");

        public static string GetMachineId()
        {
            string raw = GetRawMachineIdentity();
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                string hex = BitConverter.ToString(hash).Replace("-", string.Empty);
                return string.Format("{0}-{1}-{2}-{3}-{4}-{5}",
                    hex.Substring(0, 6),
                    hex.Substring(6, 6),
                    hex.Substring(12, 6),
                    hex.Substring(18, 6),
                    hex.Substring(24, 6),
                    hex.Substring(30, 6));
            }
        }

        public static bool IsActivated()
        {
            if (!File.Exists(LicenseFilePath))
                return false;

            string license = File.ReadAllText(LicenseFilePath).Trim();
            return ValidateLicense(license, out _);
        }

        public static bool Activate(string license, out string message)
        {
            if (!ValidateLicense(license, out message))
                return false;

            File.WriteAllText(LicenseFilePath, license.Trim());
            message = "تم تفعيل البرنامج بنجاح.";
            return true;
        }

        public static bool ValidateLicense(string license, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(license))
            {
                message = "مفتاح التفعيل فارغ.";
                return false;
            }

            string[] parts = license.Trim().Split('.');
            if (parts.Length != 2)
            {
                message = "صيغة مفتاح التفعيل غير صحيحة.";
                return false;
            }

            string payload;
            byte[] signature;

            try
            {
                payload = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0]));
                signature = Convert.FromBase64String(parts[1]);
            }
            catch
            {
                message = "تعذر قراءة مفتاح التفعيل.";
                return false;
            }

            if (!VerifyPayload(payload, signature))
            {
                message = "فشل التحقق من التوقيع الرقمي للمفتاح.";
                return false;
            }

            LicensePayload parsedPayload;
            try
            {
                parsedPayload = LicensePayload.Parse(payload);
            }
            catch
            {
                message = "بيانات الترخيص تالفة أو غير مكتملة.";
                return false;
            }

            if (!string.Equals(parsedPayload.Product, "SAHL", StringComparison.OrdinalIgnoreCase))
            {
                message = "هذا المفتاح لا يخص برنامج SAHL.";
                return false;
            }

            if (!string.Equals(parsedPayload.MachineId, GetMachineId(), StringComparison.OrdinalIgnoreCase))
            {
                message = "هذا المفتاح مخصص لجهاز آخر.";
                return false;
            }

            if (parsedPayload.ExpiryUtc.HasValue && parsedPayload.ExpiryUtc.Value < DateTime.UtcNow)
            {
                message = "انتهت صلاحية هذا المفتاح.";
                return false;
            }

            message = parsedPayload.ExpiryUtc.HasValue
                ? $"الترخيص صالح لغاية {parsedPayload.ExpiryUtc.Value.ToLocalTime():yyyy-MM-dd}."
                : "الترخيص دائم وصالح.";
            return true;
        }

        private static bool VerifyPayload(string payload, byte[] signature)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(PublicKeyXml);
                byte[] data = Encoding.UTF8.GetBytes(payload);
                return rsa.VerifyData(data, CryptoConfig.MapNameToOID("SHA256"), signature);
            }
        }

        private static string GetRawMachineIdentity()
        {
            string machineGuid = string.Empty;
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography"))
                {
                    if (key != null)
                        machineGuid = Convert.ToString(key.GetValue("MachineGuid"));
                }
            }
            catch
            {
            }

            return string.Join("|",
                Environment.MachineName,
                machineGuid ?? string.Empty,
                Environment.OSVersion.VersionString,
                Environment.ProcessorCount.ToString());
        }

        private sealed class LicensePayload
        {
            public string Product { get; private set; }
            public string CustomerName { get; private set; }
            public string MachineId { get; private set; }
            public DateTime? ExpiryUtc { get; private set; }
            public string IssuedUtc { get; private set; }

            public static LicensePayload Parse(string payload)
            {
                LicensePayload item = new LicensePayload();
                string[] lines = payload.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string line in lines)
                {
                    int index = line.IndexOf('=');
                    if (index <= 0)
                        continue;

                    string key = line.Substring(0, index).Trim();
                    string value = line.Substring(index + 1).Trim();

                    switch (key)
                    {
                        case "Product":
                            item.Product = value;
                            break;
                        case "CustomerName":
                            item.CustomerName = value;
                            break;
                        case "MachineId":
                            item.MachineId = value;
                            break;
                        case "IssuedUtc":
                            item.IssuedUtc = value;
                            break;
                        case "ExpiryUtc":
                            if (!string.IsNullOrWhiteSpace(value))
                                item.ExpiryUtc = DateTime.Parse(value, null, System.Globalization.DateTimeStyles.RoundtripKind);
                            break;
                    }
                }

                if (string.IsNullOrWhiteSpace(item.Product) || string.IsNullOrWhiteSpace(item.MachineId))
                    throw new InvalidOperationException("Invalid payload.");

                return item;
            }
        }
    }
}
