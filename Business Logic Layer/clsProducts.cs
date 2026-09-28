using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Data_Access_Layer.Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsProducts
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int ProductID { set; get; }

        public string ProductName { set; get; }
        public string Description { set; get; }
        public decimal? PurchasePrice { set; get; }
        public decimal? SalePrice { set; get; }
        public int? QuantityInStock { set; get; }
        public DateTime? ExpiryDate { set; get; }
        public string Category { set; get; }

        public clsProducts()
        {
            this.ProductID = -1;
            this.ProductName = "";
            this.Description = "";
            this.PurchasePrice = null;
            this.SalePrice = null;
            this.QuantityInStock = null;
            this.ExpiryDate = null;
            this.Category = "";
            Mode = enMode.AddNew;
        }
        private clsProducts(int ProductID, string ProductName, string Description, decimal? PurchasePrice, decimal? SalePrice, int? QuantityInStock, DateTime? ExpiryDate, string Category)
        {
            this.ProductID = ProductID;
            this.ProductName = ProductName;
            this.Description = Description;
            this.PurchasePrice = PurchasePrice;
            this.SalePrice = SalePrice;
            this.QuantityInStock = QuantityInStock;
            this.ExpiryDate = ExpiryDate;
            this.Category = Category;
            Mode = enMode.Update;
        }
        private bool _AddNewProducts()
        {
            if (string.IsNullOrEmpty(this.ProductName))
            {
                // تحقق من أن جميع القيم صحيحة
                return false;
            }

            this.ProductID = clsProductsData.AddNewProducts(this.ProductName, this.Description,
                                                            this.PurchasePrice,
                                                            this.SalePrice, this.QuantityInStock,
                                                            this.ExpiryDate, this.Category);

            return (this.ProductID != -1);
        }


        private bool _UpdateProducts()
        {
           
            return clsProductsData.UpdateProducts(this.ProductID, this.ProductName, this.Description,
            this.PurchasePrice, this.SalePrice, this.QuantityInStock, this.ExpiryDate, this.Category);
        }
        public static bool _DeleteProduct(int ProductID)
        {
            return clsProductsData.DeleteProduct(ProductID);
        }

        public static clsProducts Find(int ProductID)
        {
            string ProductName = ""; string Description = "";  string Category="";
            int? QuantityInStock = null;
            DateTime? ExpiryDate = null;
            decimal? PurchasePrice = null; decimal? SalePrice = null;

            bool IsFound = clsProductsData.GetProductByID
                (ProductID, ref ProductName, ref Description,
                 ref PurchasePrice, ref SalePrice, ref QuantityInStock, ref ExpiryDate, ref Category);
            if (IsFound)
            {
                return new clsProducts(ProductID, ProductName, Description,
                 PurchasePrice, SalePrice, QuantityInStock, ExpiryDate, Category);
            }
    
            else
                return null;
        }
        public static clsProducts Find(string ProductName)
        {
            int ProductID = -1; string Description = ""; string Category = "";
            int? QuantityInStock = null;
            DateTime? ExpiryDate = null;
            decimal? PurchasePrice = null; decimal? SalePrice = null;

            if (clsProductsData.GetProductByName(ref ProductID, ProductName, ref Description,
                    ref PurchasePrice, ref SalePrice, ref QuantityInStock, ref ExpiryDate, ref Category))

                return new clsProducts(ProductID, ProductName, Description,
                    PurchasePrice, SalePrice, QuantityInStock, ExpiryDate, Category);
            else
                return null;
        }
        public static DataTable GetAllProduct()
        {
            return clsProductsData.GetAllProducts();
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewProducts())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateProducts();

            }

            return false;
        }

    }
}
