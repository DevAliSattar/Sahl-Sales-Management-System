using System;
using System.Data;
using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsInvoiceDetails
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int InvoiceDetailID { get; set; }
        public int InvoiceID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }

        public clsProducts ProductInfo { get; set; }

        public clsInvoiceDetails()
        {
            this.InvoiceDetailID = -1;
            this.InvoiceID = -1;
            this.ProductID = -1;
            this.Quantity = 0;
            this.UnitPrice = 0;
            this.Subtotal = 0;
            Mode = enMode.AddNew;
        }

        private clsInvoiceDetails(int InvoiceDetailID, int InvoiceID, int ProductID, int Quantity, decimal UnitPrice, decimal Subtotal)
        {
            this.InvoiceDetailID = InvoiceDetailID;
            this.InvoiceID = InvoiceID;
            this.ProductID = ProductID;
            this.Quantity = Quantity;
            this.UnitPrice = UnitPrice;
            this.Subtotal = Subtotal;
            this.ProductInfo = clsProducts.Find(ProductID);
            Mode = enMode.Update;
        }

        private bool _AddNewInvoiceDetail()
        {
            this.InvoiceDetailID = clsInvoiceDetailsData.AddNewInvoiceDetail(this.InvoiceID, this.ProductID, this.Quantity, this.UnitPrice, this.Subtotal);
            return (this.InvoiceDetailID != -1);
        }

        private bool _UpdateInvoiceDetail()
        {
            return clsInvoiceDetailsData.UpdateInvoiceDetail(this.InvoiceDetailID, this.InvoiceID, this.ProductID, this.Quantity, this.UnitPrice, this.Subtotal);
        }

        public static clsInvoiceDetails Find(int InvoiceDetailID)
        {
            int InvoiceID = -1, ProductID = -1, Quantity = 0;
            decimal UnitPrice = 0, Subtotal = 0;

            if (clsInvoiceDetailsData.GetInvoiceDetailByID(InvoiceDetailID, ref InvoiceID, ref ProductID, ref Quantity, ref UnitPrice, ref Subtotal))
            {
                return new clsInvoiceDetails(InvoiceDetailID, InvoiceID, ProductID, Quantity, UnitPrice, Subtotal);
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
                    if (_AddNewInvoiceDetail())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateInvoiceDetail();
            }

            return false;
        }

        public static bool DeleteInvoiceDetail(int InvoiceDetailID)
        {
            return clsInvoiceDetailsData.DeleteInvoiceDetail(InvoiceDetailID);
        }

        public static bool DeleteDetailsByInvoiceID(int InvoiceID)
        {
            return clsInvoiceDetailsData.DeleteDetailsByInvoiceID(InvoiceID);
        }

        public static DataTable GetInvoiceDetails(int InvoiceID)
        {
            return clsInvoiceDetailsData.GetInvoiceDetails(InvoiceID);
        }
    }
}
