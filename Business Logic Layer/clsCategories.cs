using System;
using System.Data;
using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsCategories
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public DateTime DateAdded { get; set; }

        public clsCategories()
        {
            this.CategoryID = -1;
            this.CategoryName = "";
            this.DateAdded = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private clsCategories(int CategoryID, string CategoryName, DateTime DateAdded)
        {
            this.CategoryID = CategoryID;
            this.CategoryName = CategoryName;
            this.DateAdded = DateAdded;
            Mode = enMode.Update;
        }

        private bool _AddNewCategory()
        {
            this.CategoryID = clsCategoriesData.AddNewCategory(this.CategoryName, this.DateAdded);
            return (this.CategoryID != -1);
        }

        private bool _UpdateCategory()
        {
            return clsCategoriesData.UpdateCategory(this.CategoryID, this.CategoryName, this.DateAdded);
        }

        public static clsCategories Find(int CategoryID)
        {
            string CategoryName = ""; DateTime DateAdded = DateTime.Now;

            if (clsCategoriesData.GetCategoryByID(CategoryID, ref CategoryName, ref DateAdded))
            {
                return new clsCategories(CategoryID, CategoryName, DateAdded);
            }
            else
            {
                return null;
            }
        }

        public static clsCategories Find(string CategoryName)
        {
            int CategoryID = -1; DateTime DateAdded = DateTime.Now;

            if (clsCategoriesData.GetCategoryByName(CategoryName, ref CategoryID, ref DateAdded))
            {
                return new clsCategories(CategoryID, CategoryName, DateAdded);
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
                    if (_AddNewCategory())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateCategory();
            }

            return false;
        }

        public static bool DeleteCategory(int CategoryID)
        {
            return clsCategoriesData.DeleteCategory(CategoryID);
        }

        public static DataTable GetAllCategories()
        {
            return clsCategoriesData.GetAllCategories();
        }
    }
}
