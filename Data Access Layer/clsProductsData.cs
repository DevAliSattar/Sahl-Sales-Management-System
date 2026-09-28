using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer
{
    namespace Data_Access_Layer
    {
        public class clsProductsData
        {
            public static bool GetProductByID(int ProductID, ref string ProductName, ref string Description,
                                              ref decimal? PurchasePrice, ref decimal? SalePrice,
                                              ref int? QuantityInStock, ref DateTime? ExpiryDate, ref string Category)
            {
                bool IsFound = false;
                SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
                string query = "SELECT * FROM Products WHERE ProductID = @ProductID";
                SqlCommand Command = new SqlCommand(query, Connection);
                Command.Parameters.AddWithValue("@ProductID", ProductID);

                try
                {
                    Connection.Open();
                    SqlDataReader reader = Command.ExecuteReader();

                    if (reader.Read())
                    {
                        IsFound = true;
                        ProductName = (string)reader["ProductName"];
                        if (reader["Description"] != DBNull.Value)
                            Description = (string)reader["Description"];
                        else
                            Description = "";


                        // Fixed: SalePrice was incorrectly assigned to PurchasePrice in previous bugs
                        PurchasePrice = reader["PurchasePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["PurchasePrice"]);
                        SalePrice = reader["SalePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["SalePrice"]);

                        QuantityInStock = reader["QuantityInStock"] == DBNull.Value ? (int?)null : (int)reader["QuantityInStock"];
                        ExpiryDate = reader["ExpiryDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ExpiryDate"];

                        if (reader["Category"] != DBNull.Value)
                            Category = (string)reader["Category"];
                        else
                            Category = "";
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

            public static bool GetProductByName(ref int ProductID, string ProductName, ref string Description,
                                                ref decimal? PurchasePrice, ref decimal? SalePrice,
                                                ref int? QuantityInStock, ref DateTime? ExpiryDate, ref string Category)
            {
                bool IsFound = false;
                SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
                string query = "SELECT * FROM Products WHERE ProductName = @ProductName";
                SqlCommand Command = new SqlCommand(query, Connection);
                Command.Parameters.AddWithValue("@ProductName", ProductName);

                try
                {
                    Connection.Open();
                    SqlDataReader reader = Command.ExecuteReader();

                    if (reader.Read())
                    {
                        IsFound = true;
                        ProductID = (int)reader["ProductID"];
                        if (reader["Description"] != DBNull.Value)
                            Description = (string)reader["Description"];
                        else
                            Description = "";

                        PurchasePrice = reader["PurchasePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["PurchasePrice"]);
                        SalePrice = reader["SalePrice"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["SalePrice"]);
                        QuantityInStock = reader["QuantityInStock"] == DBNull.Value ? (int?)null : (int)reader["QuantityInStock"];
                        ExpiryDate = reader["ExpiryDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ExpiryDate"];

                        if (reader["Category"] != DBNull.Value)
                            Category = (string)reader["Category"];
                        else
                            Category = "";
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

            public static int AddNewProducts(string ProductName, string Description,
                                             decimal? PurchasePrice, decimal? SalePrice, int? QuantityInStock,
                                             DateTime? ExpiryDate, string Category)
            {
                int ProductID = -1;
                SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
                string query = @"INSERT INTO Products (ProductName, Description, PurchasePrice, SalePrice, QuantityInStock, ExpiryDate, Category)
                             VALUES (@ProductName, @Description, @PurchasePrice, @SalePrice, @QuantityInStock, @ExpiryDate, @Category);
                             SELECT SCOPE_IDENTITY();";

                SqlCommand Command = new SqlCommand(query, Connection);
                Command.Parameters.AddWithValue("@ProductName", ProductName);
                if (string.IsNullOrEmpty(Description))
                    Command.Parameters.AddWithValue("@Description", DBNull.Value);
                else
                    Command.Parameters.AddWithValue("@Description", Description);

                Command.Parameters.AddWithValue("@PurchasePrice", (object)PurchasePrice ?? DBNull.Value);
                Command.Parameters.AddWithValue("@SalePrice", (object)SalePrice ?? DBNull.Value);
                Command.Parameters.AddWithValue("@QuantityInStock", (object)QuantityInStock ?? DBNull.Value);
                Command.Parameters.AddWithValue("@ExpiryDate", (object)ExpiryDate ?? DBNull.Value);

                if (string.IsNullOrEmpty(Category))
                    Command.Parameters.AddWithValue("@Category", DBNull.Value);
                else
                    Command.Parameters.AddWithValue("@Category", Category);

                try
                {
                    Connection.Open();
                    object result = Command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        ProductID = insertedID;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("DB Error AddNew: " + ex.Message);
                    // Console.WriteLine("Error: " + ex.Message);
                }
                finally
                {
                    Connection.Close();
                }

                return ProductID;
            }

            public static bool UpdateProducts(int ProductID, string ProductName, string Description,
                                              decimal? PurchasePrice, decimal? SalePrice, int? QuantityInStock,
                                              DateTime? ExpiryDate, string Category)
            {
                int rowsAffected =  0;
                SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
                string query = @"UPDATE Products  
                             SET ProductName = @ProductName, 
                                 Description = @Description,
                                 PurchasePrice = @PurchasePrice,
                                 SalePrice = @SalePrice,
                                 QuantityInStock = @QuantityInStock,
                                 ExpiryDate = @ExpiryDate,
                                 Category = @Category
                             WHERE ProductID = @ProductID";

                SqlCommand Command = new SqlCommand(query, Connection);
                Command.Parameters.AddWithValue("@ProductID", ProductID);
                Command.Parameters.AddWithValue("@ProductName", ProductName);
                if (string.IsNullOrEmpty(Description))
                    Command.Parameters.AddWithValue("@Description", DBNull.Value);
                else
                    Command.Parameters.AddWithValue("@Description", Description);

                Command.Parameters.AddWithValue("@PurchasePrice", (object)PurchasePrice ?? DBNull.Value);
                Command.Parameters.AddWithValue("@SalePrice", (object)SalePrice ?? DBNull.Value);
                Command.Parameters.AddWithValue("@QuantityInStock", (object)QuantityInStock ?? DBNull.Value);
                Command.Parameters.AddWithValue("@ExpiryDate", (object)ExpiryDate ?? DBNull.Value);

                if (string.IsNullOrEmpty(Category))
                    Command.Parameters.AddWithValue("@Category", DBNull.Value);
                else
                    Command.Parameters.AddWithValue("@Category", Category);

                try
                {
                    Connection.Open();
                    rowsAffected = Command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("DB Error Update: " + ex.Message);
                }
                finally
                {
                    Connection.Close();
                }

                return (rowsAffected >  0);
            }

            public static DataTable GetAllProducts()
            {
                DataTable dt = new DataTable();
                SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);
                string query = "SELECT Products.ProductID, Products.ProductName, Products.QuantityInStock, Products.PurchasePrice, Products.SalePrice, Products.Category, Products.Description FROM Products";
                SqlCommand Command = new SqlCommand(query, Connection);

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

            public static bool DeleteProduct(int ProductID)
            {
                int rowsAffected =  0;

                SqlConnection Connection = new SqlConnection(clsDataAccessSetting.Connection);

                string query = @"Delete Products  where ProductID = @ProductID";

                SqlCommand Command = new SqlCommand(query, Connection);

                Command.Parameters.AddWithValue("@ProductID", ProductID);

                try
                {
                    Connection.Open();
                    rowsAffected = Command.ExecuteNonQuery();

                }


                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }


                finally
                {
                    Connection.Close();
                }


                return (rowsAffected > 0 );
            }
        }
    }
}
