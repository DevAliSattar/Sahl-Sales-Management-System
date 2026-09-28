using Data_Access_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SAHL.Startup
{
    public static class DatabaseBootstrapper
    {
        public static bool EnsureDatabaseReady()
        {
            try
            {
                SqlConnectionStringBuilder appBuilder = new SqlConnectionStringBuilder(clsDataAccessSetting.Connection);
                string databaseName = appBuilder.InitialCatalog;
                string appConnectionString = appBuilder.ConnectionString;

                SqlConnectionStringBuilder masterBuilder = new SqlConnectionStringBuilder(appConnectionString)
                {
                    InitialCatalog = "master"
                };

                if (!CanConnect(masterBuilder.ConnectionString))
                {
                    MessageBox.Show(
                        "تعذر الوصول إلى خادم قاعدة البيانات. تأكد من تنصيب SQL Server وإعداد بيانات الاتصال بشكل صحيح.",
                        "خطأ قاعدة البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }

                bool created = false;
                if (!DatabaseExists(masterBuilder.ConnectionString, databaseName))
                {
                    CreateDatabase(masterBuilder.ConnectionString, databaseName);
                    created = true;
                }

                if (created)
                {
                    string[] scripts = FindSqlScripts();
                    if (scripts.Length == 0)
                    {
                        MessageBox.Show(
                            "تم إنشاء قاعدة البيانات، لكن لم يتم العثور على ملفات SQL لتهيئة الجداول. ضع ملفات الإنشاء داخل مجلد Database أو بجانب الملف التنفيذي.",
                            "تنبيه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        foreach (string script in scripts)
                        {
                            ExecuteSqlScript(appConnectionString, script);
                        }
                    }
                }

                using (SqlConnection connection = new SqlConnection(appConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT 1", connection))
                {
                    connection.Open();
                    command.ExecuteScalar();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "فشل تجهيز قاعدة البيانات.\n\n" + ex.Message,
                    "خطأ قاعدة البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private static bool CanConnect(string connectionString)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool DatabaseExists(string connectionString, string databaseName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = @name", connection))
            {
                command.Parameters.AddWithValue("@name", databaseName);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static void CreateDatabase(string connectionString, string databaseName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand($"CREATE DATABASE [{databaseName}]", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static string[] FindSqlScripts()
        {
            List<string> scripts = new List<string>();
            string startupPath = Application.StartupPath;
            string commonAppDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SAHL", "Database");

            if (Directory.Exists(commonAppDataPath))
                scripts.AddRange(Directory.GetFiles(commonAppDataPath, "*.sql", SearchOption.AllDirectories));

            string databaseFolder = Path.Combine(startupPath, "Database");
            if (Directory.Exists(databaseFolder))
                scripts.AddRange(Directory.GetFiles(databaseFolder, "*.sql", SearchOption.AllDirectories));

            scripts.AddRange(Directory.GetFiles(startupPath, "*.sql", SearchOption.TopDirectoryOnly));

            return scripts
                .Where(s => Path.GetFileName(s).Equals("Schema.sql", StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private static void ExecuteSqlScript(string connectionString, string scriptPath)
        {
            string script = File.ReadAllText(scriptPath);
            IEnumerable<string> commands = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
                .Where(command => !string.IsNullOrWhiteSpace(command));

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (string commandText in commands)
                {
                    using (SqlCommand command = new SqlCommand(commandText, connection))
                    {
                        command.CommandType = CommandType.Text;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
