using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer
{
    public class clsInvoiceDetailsData
    {
        public static bool GetInvoiceDetailByID(int InvoiceDetailID, ref int InvoiceID, ref int ProductID,
                                                ref int Quantity, ref decimal UnitPrice, ref decimal Subtotal)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM InvoiceDetails WHERE InvoiceDetailID = @InvoiceDetailID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceDetailID", InvoiceDetailID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    InvoiceID = (int)reader["InvoiceID"];
                    ProductID = (int)reader["ProductID"];
                    Quantity = (int)reader["Quantity"];
                    UnitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                    Subtotal = Convert.ToDecimal(reader["Subtotal"]);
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

        public static int AddNewInvoiceDetail(int InvoiceID, int ProductID, int Quantity, decimal UnitPrice, decimal Subtotal)
        {
            int InvoiceDetailID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"INSERT INTO InvoiceDetails (InvoiceID, ProductID, Quantity, UnitPrice, Subtotal)
                             VALUES (@InvoiceID, @ProductID, @Quantity, @UnitPrice, @Subtotal);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);
            Command.Parameters.AddWithValue("@ProductID", ProductID);
            Command.Parameters.AddWithValue("@Quantity", Quantity);
            Command.Parameters.AddWithValue("@UnitPrice", UnitPrice);
            Command.Parameters.AddWithValue("@Subtotal", Subtotal);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InvoiceDetailID = insertedID;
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

            return InvoiceDetailID;
        }

        public static bool UpdateInvoiceDetail(int InvoiceDetailID, int InvoiceID, int ProductID, int Quantity, decimal UnitPrice, decimal Subtotal)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"UPDATE InvoiceDetails  
                             SET InvoiceID = @InvoiceID, 
                                 ProductID = @ProductID,
                                 Quantity = @Quantity,
                                 UnitPrice = @UnitPrice,
                                 Subtotal = @Subtotal
                             WHERE InvoiceDetailID = @InvoiceDetailID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceDetailID", InvoiceDetailID);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);
            Command.Parameters.AddWithValue("@ProductID", ProductID);
            Command.Parameters.AddWithValue("@Quantity", Quantity);
            Command.Parameters.AddWithValue("@UnitPrice", UnitPrice);
            Command.Parameters.AddWithValue("@Subtotal", Subtotal);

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

        public static bool DeleteInvoiceDetail(int InvoiceDetailID)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"DELETE FROM InvoiceDetails WHERE InvoiceDetailID = @InvoiceDetailID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceDetailID", InvoiceDetailID);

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

        public static DataTable GetInvoiceDetails(int InvoiceID)
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM InvoiceDetails WHERE InvoiceID = @InvoiceID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);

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
        public static bool DeleteDetailsByInvoiceID(int InvoiceID)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"DELETE FROM InvoiceDetails WHERE InvoiceID = @InvoiceID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);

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
    }
}
