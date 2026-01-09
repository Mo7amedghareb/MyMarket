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
    internal class BrowseProduct
    {
        public string connection_string = Global.ConnectionString;

        List<Product> Cart = Global.Cart;
        public void Browse_Products()
        {
            Console.WriteLine("Welcome ! you can browse all products");

            List<Product> products = new List<Product>();
            using (OdbcConnection conn = new OdbcConnection(connection_string))
            {
                conn.Open();
                Console.WriteLine("database connection done successfully");
                string query = "SELECT p_id, p_FullName ,p_description,p_price,p_StockQuantity FROM _Product";
                using (OdbcCommand cmd = new OdbcCommand(query, conn))
                {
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
                                p_StockQuantity = reader.GetInt32("p_StockQuantity")
                            });
                        }
                    }
                }
                if (products.Count == 0)
                {
                    Console.WriteLine("No Available Products");
                    return;
                }
                Console.WriteLine("Available Products:");
                for (int i = 0; i < products.Count; i++)
                {
                    var product = products[i];

                    Console.Write("product id : ");
                    Console.WriteLine(product.p_id);
                    Console.Write("product Name : ");
                    Console.WriteLine(product.p_FullName);
                    Console.Write("product description : ");
                    Console.WriteLine(product.p_description);
                    Console.Write("product price : ");
                    Console.WriteLine(product.p_price);
                    Console.Write("product stock quantity : ");
                    Console.WriteLine(product.p_StockQuantity);
                    if (product.p_StockQuantity <= 0)
                    {
                        Console.WriteLine("Out of stock");
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine(); 
                        continue;
                    }

                    Console.WriteLine("to Add to cart enter 1 else press any button");
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Invalid input");
                        continue;
                    }
                    if (choice == 1)
                    {
                        //add to cart
                        Cart.Add(product);
                        product.p_StockQuantity--;

                        string updateQuery =
                        "UPDATE _Product SET p_StockQuantity = p_StockQuantity - 1 WHERE p_id = ?";

                        using (OdbcCommand updateCmd = new OdbcCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("", product.p_id);
                            int rowsAffected = updateCmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                Console.WriteLine("Failed to update stock");
                                Cart.Remove(product);
                                product.p_StockQuantity++;
                            }
                            else
                            {
                                Console.WriteLine("Product added to cart");
                            }
                        }
                    }
                    else
                    {
                        continue;
                    }
                    
                }

            }

            Console.WriteLine("End of product list.");
            Console.WriteLine("You can Search by Product Name, Enter the Product Name (or press Enter to go back):");
            string Product_Name = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(Product_Name))
            {
                search_by_name(Product_Name);
            }
            else
            {
                Global.WaitForBack(); // رجوع للمنيو
            }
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
                
            }
    }
}
