using System;
using System.Data;
using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsInvoices
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enInvoiceType : byte { Sales = 1, Purchases = 2 };
        public enInvoiceType InvoiceType { get; set; }

        public int InvoiceID { get; set; }
        public int CustomerID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }

        // Composition: Invoice has Customer
        public clsCustomers CustomerInfo { get; set; }

        public clsInvoices()
        {
            this.InvoiceID = -1;
            this.CustomerID = -1;
            this.InvoiceDate = DateTime.Now;
            this.TotalAmount = 0;
            this.Status = "";
            this.Currency = "IQD";
            this.InvoiceType = enInvoiceType.Sales;
            Mode = enMode.AddNew;
        }

        private clsInvoices(int InvoiceID, int CustomerID, DateTime InvoiceDate, decimal TotalAmount, string Status, string Currency, byte InvoiceType)
        {
            this.InvoiceID = InvoiceID;
            this.CustomerID = CustomerID;
            this.InvoiceDate = InvoiceDate;
            this.TotalAmount = TotalAmount;
            this.Status = Status;
            this.Currency = Currency;
            this.InvoiceType = (enInvoiceType)InvoiceType;
            this.CustomerInfo = clsCustomers.Find(CustomerID);
            Mode = enMode.Update;
        }

        private bool _AddNewInvoice()
        {
            this.InvoiceID = clsInvoicesData.AddNewInvoice(this.CustomerID, this.InvoiceDate, this.TotalAmount, this.Status, this.Currency, (byte)this.InvoiceType);
            return (this.InvoiceID != -1);
        }

        private bool _UpdateInvoice()
        {
            return clsInvoicesData.UpdateInvoice(this.InvoiceID, this.CustomerID, this.InvoiceDate, this.TotalAmount, this.Status, this.Currency, (byte)this.InvoiceType);
        }

        public static clsInvoices Find(int InvoiceID)
        {
            int CustomerID = -1;
            DateTime InvoiceDate = DateTime.Now;
            decimal TotalAmount = 0;
            string Status = "";
            string Currency = "";
            byte InvoiceType = 1;

            if (clsInvoicesData.GetInvoiceByID(InvoiceID, ref CustomerID, ref InvoiceDate, ref TotalAmount, ref Status, ref Currency, ref InvoiceType))
            {
                return new clsInvoices(InvoiceID, CustomerID, InvoiceDate, TotalAmount, Status, Currency, InvoiceType);
            }
            else
            {
                return null;
            }
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInvoice())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateInvoice();
            }

            return false;
        }

        public static bool DeleteInvoice(int InvoiceID)
        {
            // Cascade Delete: Delete details first
            clsInvoiceDetails.DeleteDetailsByInvoiceID(InvoiceID);

            // Cascade Delete: Delete related ledger entries
            clsCustomerLedger.DeleteByInvoiceID(InvoiceID);

            return clsInvoicesData.DeleteInvoice(InvoiceID);
        }

        public static DataTable GetAllInvoices(byte InvoiceType = 1)
        {
            return clsInvoicesData.GetAllInvoices(InvoiceType);
        }

        public static int GetNewInvoiceID()
        {
            return clsInvoicesData.GetNewInvoiceID();
        }

        public static decimal GetTotalSalesAmount(DateTime FromDate, DateTime ToDate, string CategoryName = null, string Currency = "IQD")
        {
            return clsInvoicesData.GetTotalAmount(FromDate, ToDate, (byte)enInvoiceType.Sales, CategoryName, Currency);
        }

        public static decimal GetTotalPurchasesAmount(DateTime FromDate, DateTime ToDate, string CategoryName = null, string Currency = "IQD")
        {
            return clsInvoicesData.GetTotalAmount(FromDate, ToDate, (byte)enInvoiceType.Purchases, CategoryName, Currency);
        }

        public static decimal GetNetProfit(DateTime FromDate, DateTime ToDate, string CategoryName = null, string Currency = "IQD")
        {
            return clsInvoicesData.GetNetProfitAmount(FromDate, ToDate, CategoryName, Currency);
        }
    }
}
