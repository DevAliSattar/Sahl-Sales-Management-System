using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer
{
    public class clsInvoicesData
    {
        public static bool GetInvoiceByID(int InvoiceID, ref int CustomerID, ref DateTime InvoiceDate,
                                          ref decimal TotalAmount, ref string Status, ref string Currency, ref byte InvoiceType)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM Invoices WHERE InvoiceID = @InvoiceID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    CustomerID = (int)reader["CustomerID"];
                    InvoiceDate = (DateTime)reader["InvoiceDate"];

                    if (reader["TotalAmount"] != DBNull.Value)
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"]);
                    else
                        TotalAmount = 0;

                    if (reader["Status"] != DBNull.Value)
                        Status = (string)reader["Status"];
                    else
                        Status = "";

                    if (reader["Currency"] != DBNull.Value)
                        Currency = (string)reader["Currency"];
                    else
                        Currency = "IQD";

                    if (reader["InvoiceType"] != DBNull.Value)
                        InvoiceType = Convert.ToByte(reader["InvoiceType"]);
                    else
                        InvoiceType = 1;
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

        public static int AddNewInvoice(int CustomerID, DateTime InvoiceDate, decimal TotalAmount, string Status, string Currency, byte InvoiceType)
        {
            int InvoiceID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"INSERT INTO Invoices (CustomerID, InvoiceDate, TotalAmount, Status, Currency, InvoiceType)
                             VALUES (@CustomerID, @InvoiceDate, @TotalAmount, @Status, @Currency, @InvoiceType);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);
            Command.Parameters.AddWithValue("@InvoiceDate", InvoiceDate);
            Command.Parameters.AddWithValue("@TotalAmount", TotalAmount);

            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@Currency", Currency);
            Command.Parameters.AddWithValue("@InvoiceType", InvoiceType);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InvoiceID = insertedID;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Connection.Close();
            }

            return InvoiceID;
        }

        public static bool UpdateInvoice(int InvoiceID, int CustomerID, DateTime InvoiceDate, decimal TotalAmount, string Status, string Currency, byte InvoiceType)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"UPDATE Invoices  
                             SET CustomerID = @CustomerID, 
                                 InvoiceDate = @InvoiceDate,
                                 TotalAmount = @TotalAmount,
                                 Status = @Status,
                                 Currency = @Currency,
                                 InvoiceType = @InvoiceType
                             WHERE InvoiceID = @InvoiceID";

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);
            Command.Parameters.AddWithValue("@CustomerID", CustomerID);
            Command.Parameters.AddWithValue("@InvoiceDate", InvoiceDate);
            Command.Parameters.AddWithValue("@TotalAmount", TotalAmount);

            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@Currency", Currency);
            Command.Parameters.AddWithValue("@InvoiceType", InvoiceType);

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

        public static bool DeleteInvoice(int InvoiceID)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"DELETE FROM Invoices WHERE InvoiceID = @InvoiceID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceID", InvoiceID);

            try
            {
                Connection.Open();
                rowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                Connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllInvoices(byte InvoiceType = 1)
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = @"SELECT Invoices.InvoiceID, Customers.FullName as CustomerName, Invoices.InvoiceDate, Invoices.TotalAmount, Invoices.Status, Invoices.Currency, Invoices.InvoiceType
                             FROM Invoices 
                             INNER JOIN Customers ON Invoices.CustomerID = Customers.CustomerID
                             WHERE Invoices.InvoiceType = @InvoiceType
                             ORDER BY Invoices.InvoiceDate DESC";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@InvoiceType", InvoiceType);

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
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }

        public static decimal GetTotalSalesAmount(DateTime FromDate, DateTime ToDate, string CategoryName = null, string Currency = "IQD")
        {
            decimal total = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "";

            if (string.IsNullOrEmpty(CategoryName) || CategoryName == "All")
            {
                query = @"SELECT SUM(TotalAmount) FROM Invoices 
                           WHERE InvoiceDate >= @FromDate AND InvoiceDate <= @ToDate AND Currency = @Currency AND InvoiceType = @InvoiceType";
            }
            else
            {
                query = @"SELECT SUM(D.Subtotal) 
                           FROM Invoices I
                           INNER JOIN InvoiceDetails D ON I.InvoiceID = D.InvoiceID
                           INNER JOIN Products P ON D.ProductID = P.ProductID
                           WHERE I.InvoiceDate >= @FromDate AND I.InvoiceDate <= @ToDate
                           AND P.Category = @CategoryName
                           AND I.Currency = @Currency
                           AND I.InvoiceType = @InvoiceType";
            }

            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@FromDate", FromDate);
            Command.Parameters.AddWithValue("@ToDate", ToDate);
            Command.Parameters.AddWithValue("@Currency", Currency);
            Command.Parameters.AddWithValue("@InvoiceType", (byte)1);

            if (!string.IsNullOrEmpty(CategoryName) && CategoryName != "All")
            {
                Command.Parameters.AddWithValue("@CategoryName", CategoryName);
            }

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    total = Convert.ToDecimal(result);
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

            return total;
        }

        public static int GetNewInvoiceID()
        {
            int nextID = 1;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            // Get Max ID + 1. If null, return 1.
            string query = "SELECT MAX(InvoiceID) FROM Invoices";
            SqlCommand Command = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();
                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int maxID))
                {
                    nextID = maxID + 1;
                }
            }
            catch { /* Ignore */ }
            finally
            {
                Connection.Close();
            }

            return nextID;
        }
        public static decimal GetTotalAmount(DateTime FromDate, DateTime ToDate, byte InvoiceType, string CategoryName = null, string Currency = "IQD")
        {
            decimal total = 0;

            string query = "";
            bool hasCategory = !string.IsNullOrEmpty(CategoryName) && CategoryName != "All";

            if (!hasCategory)
            {
                query = @"SELECT ISNULL(SUM(TotalAmount), 0) 
                          FROM Invoices 
                          WHERE InvoiceDate >= @FromDate AND InvoiceDate <= @ToDate 
                            AND Currency = @Currency AND InvoiceType = @InvoiceType";
            }
            else
            {
                query = @"SELECT ISNULL(SUM(D.Subtotal), 0) 
                          FROM Invoices I
                          INNER JOIN InvoiceDetails D ON I.InvoiceID = D.InvoiceID
                          INNER JOIN Products P ON D.ProductID = P.ProductID
                          WHERE I.InvoiceDate >= @FromDate AND I.InvoiceDate <= @ToDate
                            AND P.Category = @CategoryName
                            AND I.Currency = @Currency
                            AND I.InvoiceType = @InvoiceType";
            }

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FromDate", FromDate);
                command.Parameters.AddWithValue("@ToDate", ToDate);
                command.Parameters.AddWithValue("@Currency", Currency);
                command.Parameters.AddWithValue("@InvoiceType", InvoiceType);

                if (hasCategory)
                {
                    command.Parameters.AddWithValue("@CategoryName", CategoryName);
                }

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToDecimal(result);
                    }
                }
                catch (Exception ex)
                {
                    // Logging Strategy
                }
            }

            return total;
        }


        public static decimal GetNetProfitAmount(DateTime FromDate, DateTime ToDate, string CategoryName = null, string Currency = "IQD", decimal exchangeRate = 1550m)
        {
            decimal profit = 0;

            // استعلام توحيد العملات وحساب الأرباح بناءً على العملة المطلوبة في التقرير
            string query = @"
        SELECT ISNULL(SUM(
            CASE 
                WHEN @ReportCurrency = 'IQD' THEN
                    -- تقرير بالدينار: نحول البيع إلى دينار ونطرح التكلفة بالدينار
                    ((CASE WHEN I.Currency = 'IQD' THEN D.UnitPrice ELSE D.UnitPrice * @ExchangeRate END) - (P.PurchasePrice * @ExchangeRate)) * D.Quantity
                ELSE
                    -- تقرير بالدولار: نحول البيع إلى دولار ونطرح التكلفة بالدولار
                    ((CASE WHEN I.Currency = 'USD' THEN D.UnitPrice ELSE D.UnitPrice / @ExchangeRate END) - P.PurchasePrice) * D.Quantity
            END
        ), 0)
        FROM Invoices I
        INNER JOIN InvoiceDetails D ON I.InvoiceID = D.InvoiceID
        INNER JOIN Products P ON D.ProductID = P.ProductID
        WHERE I.InvoiceDate >= @FromDate AND I.InvoiceDate <= @ToDate
          AND I.InvoiceType = 1"; // 1 = Sales

            if (!string.IsNullOrEmpty(CategoryName) && CategoryName != "All")
            {
                query += @" AND P.ProductID IN (
                        SELECT ProductID FROM Products P2 
                        INNER JOIN Categories C ON P2.CategoryID = C.CategoryID 
                        WHERE C.CategoryName = @CategoryName
                    )";
            }

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FromDate", FromDate);
                command.Parameters.AddWithValue("@ToDate", ToDate);
                command.Parameters.AddWithValue("@ReportCurrency", Currency);
                command.Parameters.AddWithValue("@ExchangeRate", exchangeRate);

                if (!string.IsNullOrEmpty(CategoryName) && CategoryName != "All")
                {
                    command.Parameters.AddWithValue("@CategoryName", CategoryName);
                }

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        profit = Convert.ToDecimal(result);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in GetNetProfitAmount: " + ex.Message);
                }
            }

            return profit;
        }
    }
}
