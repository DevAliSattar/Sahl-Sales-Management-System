using System;
using System.Data.SqlClient;

namespace Data_Access_Layer
{
    public class clsSystemData
    {
        public static bool BackupDatabase(string path)
        {
            bool isSuccess = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection);
            // Replace 'SalesManagementDB' with the actual database name found in clsDataAccessSetting or use a dynamic one if preferred,
            // but sticking to static as per current pattern is safer for now.
            string query = @"BACKUP DATABASE [SalesManagementDB] TO DISK = @path";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@path", path);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                isSuccess = true;
            }
            catch (Exception ex)
            {
                // Simple error handling, could log if logger existed
                isSuccess = false;
            }
            finally
            {
                connection.Close();
            }

            return isSuccess;
        }
    }
}
