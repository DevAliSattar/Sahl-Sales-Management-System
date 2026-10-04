using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsCustomerLedger
    {
        public int LedgerID { get; set; }
        public int CustomerID { get; set; }
        public int? InvoiceID { get; set; }
        public int? EntryNumber { get; set; }
        public DateTime TranDate { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Notes { get; set; }
        public string SourceType { get; set; }
        public string Currency { get; set; }

        public clsCustomerLedger()
        {
            LedgerID = -1;
            TranDate = DateTime.Now;
            Currency = "IQD";
        }

        public bool Save(SqlConnection con = null, SqlTransaction tran = null)
        {
            if (LedgerID == -1)
            {
                LedgerID = clsCustomerLedgerData.AddNew(CustomerID, InvoiceID, EntryNumber, TranDate, Debit, Credit, Notes, SourceType, Currency, con, tran);
                return LedgerID != -1;
            }
            else
            {
                return clsCustomerLedgerData.Update(LedgerID, CustomerID, InvoiceID, EntryNumber, TranDate, Debit, Credit, Notes, SourceType, Currency, con, tran);
            }
        }

        public static clsCustomerLedger Find(int LedgerID)
        {
            int CustomerID = -1;
            int? InvoiceID = null;
            int? EntryNumber = null;
            DateTime TranDate = DateTime.Now;
            decimal Debit = 0;
            decimal Credit = 0;
            string Notes = "";
            string SourceType = "";
            string Currency = "";

            if (clsCustomerLedgerData.GetLedgerByID(LedgerID, ref CustomerID, ref InvoiceID, ref EntryNumber, ref TranDate, ref Debit, ref Credit, ref Notes, ref SourceType, ref Currency))
            {
                // We need a constructor or object initializer
                return new clsCustomerLedger
                {
                    LedgerID = LedgerID,
                    CustomerID = CustomerID,
                    InvoiceID = InvoiceID,
                    EntryNumber = EntryNumber,
                    TranDate = TranDate,
                    Debit = Debit,
                    Credit = Credit,
                    Notes = Notes,
                    SourceType = SourceType,
                    Currency = Currency,
                    // Mode = enMode.Update // Mode is internal logic to saving, not exposed property here usually, but we can set ID.
                };
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetByCustomerID(int customerID)
            => clsCustomerLedgerData.GetByCustomerID(customerID);

        public static void SyncInvoiceLedger(int invoiceID, int customerID, DateTime tranDate,
                                             decimal debit, decimal credit, string currency,
                                             string notes = null, SqlConnection con = null,
                                             SqlTransaction tran = null, byte invoiceType = 1)
        {
            // إرسال القيم المباشرة للمدين والدائن إلى طبقة الوصول للبيانات Data Access Layer
            clsCustomerLedgerData.SyncInvoiceLedger(invoiceID, customerID, tranDate, debit, credit, currency, notes, con, tran, invoiceType);
        }

        public static bool DeleteByInvoiceID(int invoiceID, SqlConnection con = null, SqlTransaction tran = null)
        {
            return clsCustomerLedgerData.DeleteByInvoiceID(invoiceID, con, tran);
        }

        public static decimal GetBalance(int customerID, string currency)
        {
            return clsCustomerLedgerData.GetBalance(customerID, currency);
        }

        public static int? GetCustomerIDByTransactionID(int id)
        {
            return clsCustomerLedgerData.GetCustomerIDByTransactionID(id);
        }

        public static int GetNextEntryNumber()
        {
            return clsCustomerLedgerData.GetMaxEntryNumber() + 1;
        }

        public static int? GetCustomerIDByInvoiceID(int invoiceID)
        {
            return clsCustomerLedgerData.GetCustomerIDByInvoiceID(invoiceID);
        }

        public static int? GetCustomerIDByEntryNumber(int entryNumber)
        {
            return clsCustomerLedgerData.GetCustomerIDByEntryNumber(entryNumber);
        }
        public static DataTable GetThursdayAccountsSummary()
        {
            return clsCustomerLedgerData.GetThursdayAccountsSummary();
        }

        public static DataTable GetUnpaidItemsByCustomerID(int customerID)
        {
            return clsCustomerLedgerData.GetUnpaidItemsByCustomerID(customerID);
        }
        public static decimal GetTotalJournalCreditByCustomerID(int customerID)
        {

            return clsCustomerLedgerData.GetTotalJournalCreditByCustomerID(customerID);
        }
        public static decimal GetCustomerBalanceByCustomerID(int customerID)
        {
            return clsCustomerLedgerData.GetCustomerBalanceByCustomerID(customerID);
        }
        public static DataTable GetAccountsSummary()
        {
            return clsCustomerLedgerData.GetAccountsSummary();
        }
        public static DataTable GetLedgerByInvoiceID(int invoiceID)
        {
            return clsCustomerLedgerData.GetLedgerByInvoiceID(invoiceID);
        }
        public static bool DeleteCustomerLedger(int ledgerID)
        {
             return clsCustomerLedgerData.DeleteCustomerLedger(ledgerID);
        }

    }
}

