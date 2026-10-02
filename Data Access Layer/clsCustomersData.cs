using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer
{
    public class clsCustomersData
    {
        public static bool GetCustomerByID(int CustomerID, ref string FullName, ref string Phone, ref string Email,
                                           ref string Address, ref DateTime RegistrationDate)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM Customers WHERE CustomerID = @CustomerID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    FullName = (string)reader["FullName"];

                    if (reader["Phone"] != DBNull.Value)
                        Phone = (string)reader["Phone"];
                    else
                        Phone = "";

                    if (reader["Email"] != DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    if (reader["Address"] != DBNull.Value)
                        Address = (string)reader["Address"];
                    else
                        Address = "";

                    if (reader["RegistrationDate"] != DBNull.Value)
                        RegistrationDate = (DateTime)reader["RegistrationDate"];
                    else
                        RegistrationDate = DateTime.Now;
                }
                else
                {
                    IsFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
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

        public static bool GetCustomerByName(string FullName, ref int CustomerID, ref string Phone, ref string Email,
                                           ref string Address, ref DateTime RegistrationDate)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM Customers WHERE FullName = @FullName";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@FullName", FullName);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    CustomerID = (int)reader["CustomerID"];

                    if (reader["Phone"] != DBNull.Value)
                        Phone = (string)reader["Phone"];
                    else
                        Phone = "";

                    if (reader["Email"] != DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    if (reader["Address"] != DBNull.Value)
                        Address = (string)reader["Address"];
                    else
                        Address = "";

                    if (reader["RegistrationDate"] != DBNull.Value)
                        RegistrationDate = (DateTime)reader["RegistrationDate"];
                    else
                        RegistrationDate = DateTime.Now;
                }
                else
                {
                    IsFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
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

        public static int AddNewCustomer(string FullName, string Phone, string Email, string Address, DateTime RegistrationDate)
        {
            int CustomerID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"INSERT INTO Customers (FullName, Phone, Email, Address, RegistrationDate, Balance, BalanceIQD, BalanceUSD)
                             VALUES (@FullName, @Phone, @Email, @Address, @RegistrationDate, 0, 0, 0);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@FullName", FullName);

            if (string.IsNullOrEmpty(Phone))
                Command.Parameters.AddWithValue("@Phone", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Phone", Phone);

            if (string.IsNullOrEmpty(Email))
                Command.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Email", Email);

            if (string.IsNullOrEmpty(Address))
                Command.Parameters.AddWithValue("@Address", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Address", Address);

            if (RegistrationDate == DateTime.MinValue)
                Command.Parameters.AddWithValue("@RegistrationDate", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    CustomerID = insertedID;
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return CustomerID;
        }

        public static bool UpdateCustomer(int CustomerID, string FullName, string Phone, string Email, string Address, DateTime RegistrationDate)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"UPDATE Customers  
                             SET FullName = @FullName, 
                                 Phone = @Phone,
                                 Email = @Email,
                                 Address = @Address,
                                 RegistrationDate = @RegistrationDate
                             WHERE CustomerID = @CustomerID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);
            Command.Parameters.AddWithValue("@FullName", FullName);

            if (string.IsNullOrEmpty(Phone))
                Command.Parameters.AddWithValue("@Phone", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Phone", Phone);

            if (string.IsNullOrEmpty(Email))
                Command.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Email", Email);

            if (string.IsNullOrEmpty(Address))
                Command.Parameters.AddWithValue("@Address", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Address", Address);

            if (RegistrationDate == DateTime.MinValue)
                Command.Parameters.AddWithValue("@RegistrationDate", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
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

        public static bool DeleteCustomer(int CustomerID)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"DELETE FROM Customers WHERE CustomerID = @CustomerID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"SELECT CustomerID, FullName, Phone, Email, Address, RegistrationDate, 
                                    ISNULL(Balance, 0) as Balance, 
                                    ISNULL(BalanceIQD, 0) as BalanceIQD, 
                                    ISNULL(BalanceUSD, 0) as BalanceUSD 
                             FROM Customers";
            SqlCommand Command = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                dt.Load(reader);
                reader.Close();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }
        public static bool UpdateBalance(int CustomerID, decimal Amount, string Currency)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);

            // Determine which balance to update
            string BalanceColumn = (Currency == "USD") ? "BalanceUSD" : "BalanceIQD";

            string query = $@"UPDATE Customers 
                             SET {BalanceColumn} = ISNULL({BalanceColumn}, 0) + @Amount
                             WHERE CustomerID = @CustomerID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);
            Command.Parameters.AddWithValue("@Amount", Amount);

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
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

        public static decimal GetBalance(int CustomerID, string Currency)
        {
            decimal balance = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);

            // Determine which balance to fetch
            string BalanceColumn = (Currency == "USD") ? "BalanceUSD" : "BalanceIQD";

            string query = $@"SELECT {BalanceColumn} FROM Customers WHERE CustomerID = @CustomerID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    balance = Convert.ToDecimal(result);
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return balance;
        }


    }
}
