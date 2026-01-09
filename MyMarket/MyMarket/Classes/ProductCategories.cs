using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MyMarket.Classes.User;

namespace MyMarket.Classes
{
    internal class ProductCategories
    {
        public string connection_string = Global.ConnectionString;

        public struct Product_Category
        {
            public int Pc_id;
            public string Pc_Name;
            public string Pc_Description;
        };

        public void Show_Product_Categories()
        {
            Console.WriteLine("Welcome ! you can browse all products Categories");

            List<Product_Category> products_Categories = new List<Product_Category>();
            using (OdbcConnection conn = new OdbcConnection(connection_string))
            {
                conn.Open();
                Console.WriteLine("database connection done successfully");
                string Query = "Select Pc_id, Pc_Name, Pc_Description from _ProductCategory";
                using (OdbcCommand cmd = new OdbcCommand(Query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products_Categories.Add(new Product_Category
                            {
                                Pc_id = reader.GetInt32("Pc_id"),
                                Pc_Name = reader.GetString("Pc_Name"),
                                Pc_Description = reader.GetString("Pc_Description"),
                            });
                        }
                    }
                    if (products_Categories.Count == 0)
                    {
                        Console.WriteLine("No Available Categories Right Now !");
                        return;
                    }
                    Console.WriteLine("Available Categories:");
                    foreach (Product_Category category in products_Categories)
                    {
                        Console.WriteLine($"category id : {category.Pc_id} \n Category Name : {category.Pc_Name} \n Category Description : {category.Pc_Description}");
                    }
                }
            }
            Console.WriteLine("You can Search by Product Name ,Enter the Product Name");
            string Product_Name = Console.ReadLine();
            search_by_name(Product_Name);
            Global.WaitForBack();
        }
        public void search_by_name(string name)
        {
            List<Product> products = new List<Product>();
            using (OdbcConnection conn = new OdbcConnection(connection_string))
            {
                conn.Open();
                Console.WriteLine("database connection done successfully");
                string Query = "Select p_id, p_FullName, p_description, p_price, p_StockQuantity from _Product WHERE p_FullName LIKE ?";
                using (OdbcCommand cmd = new OdbcCommand(Query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                p_id = reader.GetInt32("p_id"),
                                p_FullName = reader.GetString("p_FullName"),
                                p_description = reader.GetString("p_description"),
                                p_price = reader.GetInt32("p_price"),
                                p_StockQuantity = reader.GetInt32("p_StockQuantity"),
                            });
                        }
                    }
                    if (products.Count == 0)
                    {
                        Console.WriteLine("No Available Products Right Now !");
                        return;
                    }
                    Console.WriteLine("Available Products:");
                    foreach (Product Pr in products)
                    {
                        Console.WriteLine($"Product id : {Pr.p_id}");
                        Console.WriteLine($"Product Name : {Pr.p_FullName}");
                        Console.WriteLine($"Product Description : {Pr.p_description}");
                        Console.WriteLine($"Product Price : {Pr.p_price}");
                        Console.WriteLine($"Product StockQuantity : {Pr.p_StockQuantity}");
                    }
                }
            }
            Global.WaitForBack();
        }
    }
}
