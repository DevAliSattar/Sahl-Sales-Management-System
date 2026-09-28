using System;
using System.Data;
using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsCustomers
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime RegistrationDate { get; set; }

        public clsCustomers()
        {
            this.CustomerID = -1;
            this.FullName = "";
            this.Phone = "";
            this.Email = "";
            this.Address = "";
            this.RegistrationDate = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private clsCustomers(int CustomerID, string FullName, string Phone, string Email, string Address, DateTime RegistrationDate)
        {
            this.CustomerID = CustomerID;
            this.FullName = FullName;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
            this.RegistrationDate = RegistrationDate;
            Mode = enMode.Update;
        }

        private bool _AddNewCustomer()
        {
            this.CustomerID = clsCustomersData.AddNewCustomer(this.FullName, this.Phone, this.Email, this.Address, this.RegistrationDate);
            return (this.CustomerID != -1);
        }

        private bool _UpdateCustomer()
        {
            return clsCustomersData.UpdateCustomer(this.CustomerID, this.FullName, this.Phone, this.Email, this.Address, this.RegistrationDate);
        }

        public static clsCustomers Find(int CustomerID)
        {
            string FullName = "", Phone = "", Email = "", Address = "";
            DateTime RegistrationDate = DateTime.Now;

            if (clsCustomersData.GetCustomerByID(CustomerID, ref FullName, ref Phone, ref Email, ref Address, ref RegistrationDate))
            {
                return new clsCustomers(CustomerID, FullName, Phone, Email, Address, RegistrationDate);
            }
            else
            {
                return null;
            }
        }

        public static clsCustomers Find(string FullName)
        {
            int CustomerID = -1;
            string Phone = "", Email = "", Address = "";
            DateTime RegistrationDate = DateTime.Now;

            if (clsCustomersData.GetCustomerByName(FullName, ref CustomerID, ref Phone, ref Email, ref Address, ref RegistrationDate))
            {
                return new clsCustomers(CustomerID, FullName, Phone, Email, Address, RegistrationDate);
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
                    if (_AddNewCustomer())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateCustomer();
            }

            return false;
        }

        public static bool DeleteCustomer(int CustomerID)
        {
            return clsCustomersData.DeleteCustomer(CustomerID);
        }

        public static DataTable GetAllCustomers()
        {
            return clsCustomersData.GetAllCustomers();
        }
        public static bool UpdateBalance(int CustomerID, decimal Amount, string Currency)
        {
            return clsCustomersData.UpdateBalance(CustomerID, Amount, Currency);
        }

        public static decimal GetBalance(int CustomerID, string Currency)
        {
            return clsCustomersData.GetBalance(CustomerID, Currency);
        }
    }
}
