using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace OfflineLicenseGenerator
{
    internal static class Program
    {
        private const string PrivateKeyXml = @"<RSAKeyValue><Modulus>lNMtMoHK07fGHMdMvvbGjy7g00RuPHmeUuDzXif6drD3a3Ou0QdLTnSwdzdk6szDvpOolpw5faRWYtFib1ut+3yGv1dByLmkzM74uIf5mZQ5S+LSqVsVL9dEK81hM1WMRu6/cTzXxUy+a3h3lZw0s1zppn4GNZTYrPFZ+h8QGgkwKzuPeQLW/5TI2qpGzW1WYRSstGbUWPW/9udKpUUdgCekZr6M8R3wpkXlPDx2q6pG0CT0LPGf2+rj95wK5MUH0bhM9C2jCuo0AzkCER6vEU9fEMqL6VPxHIUyrynmoVRzeI7s6Ic+pBn2N1+AdOSug1Jkja1Hd9VG6ZipqnMh4w==</Modulus><Exponent>AQAB</Exponent><P>xOE2pelmEYXY/8XrGuZJK+P6n3H9qXWgCcSA7yDwMbma/Me8tl+Lc853/WmEFblrPMsfi6MddwcEObH7+UeCrj6JuS3Fr1plFysIbrcfeGNKenWs+SyVIjjjLNKai0jQnMH38gMRwrzzgNYU2xMpc+QlsqAnUtQ0X56hkQ/3hXk=</P><Q>wYPU7Jg1PmADo2kOLiscMHm5WrBFCH0RpgLaT202jibpIYFuahGu2Dfc1dZw28qG5vLElZ8W0ADkKhvNkzA40wdnW4abhRFBbk9hPex6b+NkJsDBQPUaWI//kWaeE87DGuKFI4vDnek5wz8Ml5HQZWOe6EklgKUja7JqLKfVlzs=</Q><DP>rhf4mv2opBYXrRT2sPKyAX23QQcrp4271udMnCgkPdRCmQSGez5BskYBFLUZd5xel4OGgZPbmkU6F0qr5eK2TB5A6t7u0AC/I52J9103Ft22HlOwgSZLOdfUCu6wejoJPpTHC9pq+ijbqjGkf5SSM0irjSjRnQzIw0Ui2YOk/QE=</DP><DQ>VlRuyAH7NtF0rhDu/4/B6qpTE28xzOCm3+3D4M0zGmWneYgZbv5mhxUc0tTw0kzes+c35hvr/G15XIO8yV4o65QQ+xbpCIszKngFRK/by1ChXFx/mm/+CeZruD0UZnfGOJc3mC0A3tCuMTlOb8vgMWso+C2xqluBmskkbrmNIwM=</DQ><InverseQ>MMtPlRbGVy2Fc5hN1vkz7y3yvA7x8U+UoGwT5wsp8R4DesGeVzothJVdo/tCkZUHJCRDaWvDF0l7DHQkhh97/z1SHfhZ20YMkA0Fl2FIwPxzzYm0F/INAoYYVE/Tzz84/FNOjvGRnc1SlfSK3eNHfneQbIT6B6J/KFoctD0s/WU=</InverseQ><D>KVeOhyjKDM1Q0f7FQYkw+GaH2vh3/QG16wUFZiMJ7z3SxX0x02xIzacZvExdkuJGACNpokkMqWvk+Xd79j5MEv/xOKcHJbj4YFKggjZ3rmOgFQYSCiy8snkEvXxEo6uAl9XLxaumru7WOOmSorNtamQFnhQFKo5KMKStH4/Qe8KkNWNwTNPsEkd24357xeebWqPah0FVcv42Vtb7JtLvJCEbaQzih5ZXzXx8yA2gHjwHNhNe5Amsaty0+Kk6KJUMVLkHVaW3FzQIgIXED/Ph+zjy9H1P1HtJyYrn+jmH62roYo2AOrDv35GInH2LfbYY/P2yxaBrqIb4NhTzmIjpCQ==</D></RSAKeyValue>";

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== SAHL Offline License Generator ===");
            Console.Write("Customer Name: ");
            string customerName = Console.ReadLine();

            Console.Write("Machine ID: ");
            string machineId = Console.ReadLine();

            Console.Write("Expiry in days (0 = perpetual): ");
            string input = Console.ReadLine();
            int days = 0;
            int.TryParse(input, out days);

            string payload = BuildPayload(customerName, machineId, days);
            string license = BuildLicense(payload);

            Console.WriteLine();
            Console.WriteLine("License:");
            Console.WriteLine(license);
            Console.WriteLine();

            string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "generated-license.txt");
            File.WriteAllText(outputPath, license);
            Console.WriteLine("Saved to: " + outputPath);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static string BuildPayload(string customerName, string machineId, int days)
        {
            DateTime now = DateTime.UtcNow;
            string expiry = days > 0 ? now.AddDays(days).ToString("O") : string.Empty;

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Product=SAHL");
            builder.AppendLine("CustomerName=" + (customerName ?? string.Empty).Trim());
            builder.AppendLine("MachineId=" + (machineId ?? string.Empty).Trim().ToUpperInvariant());
            builder.AppendLine("IssuedUtc=" + now.ToString("O"));
            builder.AppendLine("ExpiryUtc=" + expiry);
            return builder.ToString().Trim();
        }

        private static string BuildLicense(string payload)
        {
            byte[] data = Encoding.UTF8.GetBytes(payload);
            byte[] signature;

            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(PrivateKeyXml);
                signature = rsa.SignData(data, CryptoConfig.MapNameToOID("SHA256"));
            }

            return Convert.ToBase64String(data) + "." + Convert.ToBase64String(signature);
        }
    }
}
