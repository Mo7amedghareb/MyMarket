using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static MyMarket.Classes.BrowseProduct;
using static MyMarket.Classes.User;

namespace MyMarket.Classes
{
    internal class PlaceOrder
    {
        public string connection_string = Global.ConnectionString;
        List<Product> Cart = Global.Cart;
        public int O_TotalAmount = 0;
        public int O_id = 0;
        public enum order_record
        {
            None = 0,
            pending = 1,
            succesfull = 2,
            failed = 3
        };
        public order_record O_Status = order_record.pending;
        Payment Paym = new Payment();
        public void Place_Order()
        {
            if (!Global.is_login)
            {
                Console.WriteLine("you should login first");
                return;
            }

            if (Cart.Count < 1)
            {
                Console.WriteLine("Your cart is empty!");
                return;
            }

            Console.WriteLine($"Your Cart contains {Cart.Count} product(s):");
            O_TotalAmount = 0;
            foreach (Product pr in Cart)
            {
                Console.WriteLine($"ID: {pr.p_id} | Name: {pr.p_FullName} | Price: {pr.p_price}");
                O_TotalAmount += pr.p_price;
            }

            Console.WriteLine($"Total Amount: {O_TotalAmount}");
            Console.WriteLine("Press 1 to proceed to payment, any other key to cancel");

            if (Console.ReadLine() != "1")
            {
                Console.WriteLine("Order cancelled.");
                return;
            }

            using (OdbcConnection conn = new OdbcConnection(connection_string))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("Database connection successful.");

                    int currentUserId = Global.CurrentUserId;

                    string insertOrderQuery = @"
                    INSERT INTO _Order (UserId, O_CreatedAt, O_TotalAmount, O_Status) 
                    VALUES (?, GETDATE(), ?, ?)";

                    Console.WriteLine($"Debug: Using User ID = {Global.CurrentUserId}"); // ← أضف ده

                    try
                    {
                        using (OdbcCommand cmd = new OdbcCommand(insertOrderQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserId", Global.CurrentUserId);
                            cmd.Parameters.AddWithValue("@TotalAmount", O_TotalAmount);
                            cmd.Parameters.AddWithValue("@Status", "Pending Payment");

                            int rowsAffected = cmd.ExecuteNonQuery();

                            Console.WriteLine($"Debug: Rows affected by INSERT = {rowsAffected}"); // ← أضف ده

                            if (rowsAffected == 0)
                            {
                                Console.WriteLine("INSERT failed - no rows affected. Check if UserId exists in _User table.");
                                return;
                            }
                        }
                    }
                    catch (Exception ex) // catch عام عشان يمسك أي خطأ
                    {
                        Console.WriteLine("Error during order creation:");
                        Console.WriteLine(ex.Message);
                        return;
                    }

                    string getIdQuery = "SELECT MAX(O_id) FROM _Order WHERE UserId = ?";
                    using (OdbcCommand idCmd = new OdbcCommand(getIdQuery, conn))
                    {
                        idCmd.Parameters.AddWithValue("@UserId", Global.CurrentUserId);
                        object result = idCmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                        {
                            Console.WriteLine("Failed to get order ID (MAX query failed).");
                            return;
                        }
                        O_id = Convert.ToInt32(result);
                        Console.WriteLine($"Order created successfully with ID: {O_id}");
                    }

                    string insertItemQuery = "INSERT INTO Order_Product (OrderId, ProductId) VALUES (?, ?)";
                    using (OdbcCommand itemCmd = new OdbcCommand(insertItemQuery, conn))
                    {
                        foreach (Product pr in Cart)
                        {
                            itemCmd.Parameters.Clear();
                            itemCmd.Parameters.AddWithValue("@OrderId", O_id);
                            itemCmd.Parameters.AddWithValue("@ProductId", pr.p_id);
                            itemCmd.ExecuteNonQuery();
                        }
                    }
                    Console.WriteLine("Products linked to order.");

                    bool paymentSuccess = Paym.Pay(O_TotalAmount, O_id);

                    if (paymentSuccess)
                    {
                        O_Status = order_record.succesfull;

                        string updateStockQuery = "UPDATE _Product SET p_StockQuantity = p_StockQuantity - 1 WHERE p_id = ?";
                        using (OdbcCommand stockCmd = new OdbcCommand(updateStockQuery, conn))
                        {
                            foreach (Product pr in Cart)
                            {
                                stockCmd.Parameters.Clear();
                                stockCmd.Parameters.AddWithValue("@p_id", pr.p_id);
                                stockCmd.ExecuteNonQuery();
                            }
                        }

                        Console.WriteLine("Payment successful! Order completed.");
                    }
                    else
                    {
                        O_Status = order_record.failed;
                        Console.WriteLine("Payment failed. Order cancelled.");
                    }

                    string updateStatusQuery = "UPDATE _Order SET O_Status = ? WHERE O_id = ?";
                    using (OdbcCommand updateCmd = new OdbcCommand(updateStatusQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@Status", O_Status.ToString());
                        updateCmd.Parameters.AddWithValue("@O_id", O_id);
                        updateCmd.ExecuteNonQuery();
                    }

                    Cart.Clear();
                    Console.WriteLine("Cart cleared.");
                    Global.WaitForBack();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

        }
    
    }
}
