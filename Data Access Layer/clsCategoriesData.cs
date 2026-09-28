using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer
{
    public class clsCategoriesData
    {
        public static bool GetCategoryByID(int CategoryID, ref string CategoryName, ref DateTime DateAdded)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM Categories WHERE CategoryID = @CategoryID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    CategoryName = (string)reader["CategoryName"];
                    if (reader["DateAdded"] != DBNull.Value)
                        DateAdded = (DateTime)reader["DateAdded"];
                    else
                        DateAdded = DateTime.Now;

                }
                else
                {
                    IsFound = false;
                }
                reader.Close();
            }
            catch (Exception)
            {
                // Console.WriteLine("Error: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetCategoryByName(string CategoryName, ref int CategoryID, ref DateTime DateAdded)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM Categories WHERE CategoryName = @CategoryName";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CategoryName", CategoryName);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    CategoryID = (int)reader["CategoryID"];
                    if (reader["DateAdded"] != DBNull.Value)
                        DateAdded = (DateTime)reader["DateAdded"];
                    else
                        DateAdded = DateTime.Now;

                }
                else
                {
                    IsFound = false;
                }
                reader.Close();
            }
            catch (Exception)
            {
                // Console.WriteLine("Error: " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int AddNewCategory(string CategoryName, DateTime DateAdded)
        {
            int CategoryID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"INSERT INTO Categories (CategoryName, DateAdded)
                             VALUES (@CategoryName, @DateAdded);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CategoryName", CategoryName);
            Command.Parameters.AddWithValue("@DateAdded", DateAdded);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    CategoryID = insertedID;
                }
            }
            catch (Exception)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return CategoryID;
        }

        public static bool UpdateCategory(int CategoryID, string CategoryName, DateTime DateAdded)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"UPDATE Categories  
                             SET CategoryName = @CategoryName, 
                                 DateAdded = @DateAdded
                             WHERE CategoryID = @CategoryID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CategoryID", CategoryID);
            Command.Parameters.AddWithValue("@CategoryName", CategoryName);
            Command.Parameters.AddWithValue("@DateAdded", DateAdded);

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static bool DeleteCategory(int CategoryID)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"DELETE FROM Categories WHERE CategoryID = @CategoryID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM Categories";
            SqlCommand Command = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }
    }
}
