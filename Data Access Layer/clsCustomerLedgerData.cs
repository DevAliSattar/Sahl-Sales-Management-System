using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    public class clsCustomerLedgerData
    {
        public static int AddNew(int customerID, int? invoiceID, int? entryNumber, DateTime tranDate,
                                 decimal debit, decimal credit, string notes, string sourceType, string currency,
                                 SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = @"
                INSERT INTO CustomerLedger (CustomerID, InvoiceID, EntryNumber, TranDate, Debit, Credit, Notes, SourceType, Currency)
                VALUES (@CustomerID, @InvoiceID, @EntryNumber, @TranDate, @Debit, @Credit, @Notes, @SourceType, @Currency);
                SELECT SCOPE_IDENTITY();
            ";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;

                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@InvoiceID", (object)invoiceID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EntryNumber", (object)entryNumber ?? DBNull.Value); // New Parameter
                cmd.Parameters.AddWithValue("@TranDate", tranDate);
                cmd.Parameters.AddWithValue("@Debit", debit);
                cmd.Parameters.AddWithValue("@Credit", credit);
                cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SourceType", (object)sourceType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Currency", currency);

                try
                {
                    if (!externalCon) con.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null && int.TryParse(result.ToString(), out int id)) ? id : -1;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }

        public static bool Update(int ledgerID, int customerID, int? invoiceID, int? entryNumber, DateTime tranDate,
                                  decimal debit, decimal credit, string notes, string sourceType, string currency,
                                  SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = @"
                UPDATE CustomerLedger
                SET CustomerID=@CustomerID, InvoiceID=@InvoiceID, EntryNumber=@EntryNumber, TranDate=@TranDate,
                    Debit=@Debit, Credit=@Credit, Notes=@Notes, SourceType=@SourceType, Currency=@Currency
                WHERE LedgerID=@LedgerID;
            ";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;

                cmd.Parameters.AddWithValue("@LedgerID", ledgerID);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@InvoiceID", (object)invoiceID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EntryNumber", (object)entryNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TranDate", tranDate);
                cmd.Parameters.AddWithValue("@Debit", debit);
                cmd.Parameters.AddWithValue("@Credit", credit);
                cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SourceType", (object)sourceType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Currency", currency);

                try
                {
                    if (!externalCon) con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }

        public static bool Delete(int ledgerID, SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "DELETE FROM CustomerLedger WHERE LedgerID=@LedgerID;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@LedgerID", ledgerID);

                try
                {
                    if (!externalCon) con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }

        public static bool DeleteByInvoiceID(int invoiceID, SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "DELETE FROM CustomerLedger WHERE InvoiceID=@InvoiceID;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);

                try
                {
                    if (!externalCon) con.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }


        public static bool GetLedgerByID(int ledgerID, ref int customerID, ref int? invoiceID, ref int? entryNumber, ref DateTime tranDate,
                                         ref decimal debit, ref decimal credit, ref string notes, ref string sourceType, ref string currency)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
            string query = "SELECT * FROM CustomerLedger WHERE LedgerID = @LedgerID";
            SqlCommand Command = new SqlCommand(query, Connection);
            Command.Parameters.AddWithValue("@LedgerID", ledgerID);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    customerID = (int)reader["CustomerID"];
                    invoiceID = reader["InvoiceID"] != DBNull.Value ? (int?)reader["InvoiceID"] : null;
                    entryNumber = reader["EntryNumber"] != DBNull.Value ? (int?)reader["EntryNumber"] : null;
                    tranDate = (DateTime)reader["TranDate"];
                    debit = (decimal)reader["Debit"];
                    credit = (decimal)reader["Credit"];
                    notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : "";
                    sourceType = reader["SourceType"] != DBNull.Value ? (string)reader["SourceType"] : "";
                    currency = reader["Currency"] != DBNull.Value ? (string)reader["Currency"] : "IQD";
                }
                reader.Close();
            }
            catch { /* Ignore */ }
            finally
            {
                Connection.Close();
            }

            return isFound;
        }

        public static int GetLedgerIDByInvoiceID(int invoiceID, SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "SELECT TOP 1 LedgerID FROM CustomerLedger WHERE InvoiceID=@InvoiceID ORDER BY LedgerID DESC;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);

                try
                {
                    if (!externalCon) con.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null && int.TryParse(result.ToString(), out int id)) ? id : -1;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }

        public static DataTable GetByCustomerID(int customerID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(clsDataAccessSetting.Connection))
            {
                string query = @"
                    SELECT LedgerID, TranDate, SourceType, InvoiceID, EntryNumber, Notes, Currency, Debit, Credit,
                           (Debit - Credit) AS BalanceEffect
                    FROM CustomerLedger
                    WHERE CustomerID=@CustomerID
                    ORDER BY TranDate, LedgerID;
                ";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public static void SyncInvoiceLedger(int invoiceID, int customerID, DateTime tranDate,
                                             decimal debit, decimal credit, string currency,
                                             string notes, SqlConnection con = null,
                                             SqlTransaction tran = null, byte invoiceType = 1)
        {
            int existingLedgerID = GetLedgerIDByInvoiceID(invoiceID, con, tran);

            if (existingLedgerID == -1)
            {
                // إضافة قيد جديد بالقيمة الصحيحة لـ credit
                AddNew(customerID, invoiceID, null, tranDate, debit, credit, notes, "Invoice", currency, con, tran);
            }
            else
            {
                // تحديث القيد الحالي
                Update(existingLedgerID, customerID, invoiceID, null, tranDate, debit, credit, notes, "Invoice", currency, con, tran);
            }
        }


        public static decimal GetBalance(int customerID, string currency)
        {
            decimal balance = 0;
            string query = "SELECT ISNULL(SUM(Debit - Credit), 0) FROM CustomerLedger WHERE CustomerID = @CustomerID AND Currency = @Currency";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // --- الحل هنا: يجب ربط الباراميترات بالقيمة المرسلة ---
                    command.Parameters.AddWithValue("@CustomerID", customerID);
                    command.Parameters.AddWithValue("@Currency", currency);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && decimal.TryParse(result.ToString(), out decimal dbBalance))
                        {
                            balance = dbBalance;
                        }
                    }
                    catch (Exception ex)
                    {
                        // سجل الخطأ أو تعامل معه
                    }
                }
            }
            return balance;
        }
        public static int? GetCustomerIDByTransactionID(int id, SqlConnection con = null, SqlTransaction tran = null)
        {
            // Search by InvoiceID OR EntryNumber
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "SELECT TOP 1 CustomerID FROM CustomerLedger WHERE InvoiceID = @ID OR EntryNumber = @ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    if (!externalCon) con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                    else
                        return null;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }
        public static int GetMaxEntryNumber(SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "SELECT MAX(EntryNumber) FROM CustomerLedger";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;

                try
                {
                    if (!externalCon) con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int max))
                    {
                        return max;
                    }
                    return 0;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }
        public static int? GetCustomerIDByInvoiceID(int invoiceID, SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "SELECT TOP 1 CustomerID FROM CustomerLedger WHERE InvoiceID = @ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@ID", invoiceID);

                try
                {
                    if (!externalCon) con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                    else
                        return null;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }

        public static int? GetCustomerIDByEntryNumber(int entryNumber, SqlConnection con = null, SqlTransaction tran = null)
        {
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = "SELECT TOP 1 CustomerID FROM CustomerLedger WHERE EntryNumber = @ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@ID", entryNumber);

                try
                {
                    if (!externalCon) con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        return Convert.ToInt32(result);
                    else
                        return null;
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }
        }
        public static DataTable GetThursdayAccountsSummary()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.Connection))
            {
                string query = @"
                    SELECT 
                        c.CustomerID,
                        c.FullName,
                        ISNULL(SUM(l.Debit), 0) AS TotalGiven,
                        ISNULL(SUM(l.Credit), 0) AS TotalPaid,
                        l.Currency
                    FROM Customers c
                    INNER JOIN CustomerLedger l ON c.CustomerID = l.CustomerID
                    GROUP BY c.CustomerID, c.FullName, l.Currency";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Logging exception if needed
                        throw ex;
                    }
                }
            }

            return dt;
        }

    
          public static DataTable GetUnpaidItemsByCustomerID(int customerID)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT 
    d.ProductID AS [رقم المادة],
    p.ProductName AS [اسم المادة],
    d.Quantity AS [الكمية],
    d.UnitPrice AS [السعر],
    d.Subtotal AS [المجموع],
    i.InvoiceID AS [رقم الفاتورة],
    i.InvoiceDate AS [تاريخ الفاتورة],
    i.TotalAmount AS [اجمالي الفاتورة],
    i.PaidAmount AS [المسدد],
    (i.TotalAmount - i.PaidAmount) AS [المتبقي]
FROM [dbo].[Invoices] i
INNER JOIN [dbo].[InvoiceDetails] d ON i.InvoiceID = d.InvoiceID
INNER JOIN [dbo].[Products] p ON d.ProductID = p.ProductID
WHERE i.CustomerID = @CustomerID 
  AND (i.TotalAmount - i.PaidAmount) > 0";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // إرسال قيمة البارامتر
                    command.Parameters.AddWithValue("@CustomerID", customerID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("خطأ أثناء جلب التفاصيل: " + ex.Message);
                    }
                }
            }

            return dt;
        }

        public static decimal GetTotalJournalCreditByCustomerID(int customerID)
        {
            decimal totalCredit = 0;

            string query = @"SELECT ISNULL(SUM(Credit), 0) 
                    FROM CustomerLedger 
                    WHERE CustomerID = @CustomerID 
                      AND SourceType = 'Journal'";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", customerID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && decimal.TryParse(result.ToString(), out decimal value))
                        {
                            totalCredit = value;
                        }
                    }
                    catch (Exception ex)
                    {
                        // يمكنك تسجيل الخطأ هنا حسب نظام Logging المتبع لديك
                        totalCredit = 0;
                    }
                }
            }

            return totalCredit;
        }
        public static decimal GetCustomerBalanceByCustomerID(int customerID)
        {
            decimal balance = 0;

            string query = @"SELECT ISNULL(SUM(Debit), 0) - ISNULL(SUM(Credit), 0) 
                            FROM CustomerLedger 
                            WHERE CustomerID = @CustomerID";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", customerID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && decimal.TryParse(result.ToString(), out decimal value))
                        {
                            balance = value;
                        }
                    }
                    catch (Exception ex)
                    {
                        // يمكنك تسجيل الخطأ هنا حسب نظام Logging المتبع لديك
                        balance = 0;
                    }
                }
            }

            return balance;
        }
        public static DataTable GetAccountsSummary()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    c.CustomerID,
                    c.FullName AS [اسم الزبون],
                    cl.Currency AS [العملة],
                    ISNULL(SUM(cl.Debit), 0) AS [إجمالي المبيعات],
                    ISNULL(SUM(cl.Credit), 0) AS [إجمالي المسدد],
                    ISNULL(SUM(cl.Debit - cl.Credit), 0) AS [إجمالي المتبقي]
                FROM Customers c
                INNER JOIN CustomerLedger cl ON c.CustomerID = cl.CustomerID
                GROUP BY 
                    c.CustomerID,
                    c.FullName,
                    cl.Currency
                ORDER BY 
                    c.FullName, cl.Currency;";

            try
            {
                using (SqlConnection con = new SqlConnection(clsDataAccessSetting.Connection))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("خطأ في الاتصال بقاعدة البيانات: " + ex.Message);
            }

            return dt;
        }

        public static DataTable GetLedgerByInvoiceID(int invoiceID, SqlConnection con = null, SqlTransaction tran = null)
        {
            DataTable dt = new DataTable();
            bool externalCon = (con != null);
            if (!externalCon) con = new SqlConnection(clsDataAccessSetting.Connection);

            string query = @"
        SELECT LedgerID, CustomerID, InvoiceID, EntryNumber, TranDate, Debit, Credit, Notes, SourceType, Currency
        FROM CustomerLedger
        WHERE InvoiceID = @InvoiceID
        ORDER BY LedgerID DESC;";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (tran != null) cmd.Transaction = tran;
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);

                try
                {
                    if (!externalCon) con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
                finally
                {
                    if (!externalCon) con.Close();
                }
            }

            return dt;
     
        }

        public static bool DeleteCustomerLedger(int ledgerID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.Connection))
            {
                string query = @"DELETE FROM CustomerLedger WHERE LedgerID = @LedgerID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LedgerID", ledgerID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // يمكن تسجيل الخطأ هنا في حال حدوث استثناء
                        return false;
                    }
                }
            }

            // إرجاع true إذا تم حذف السطر، و false إذا لم يتم العثور على القيد أو حدث خطأ
            return (rowsAffected > 0);
        }
    }
}