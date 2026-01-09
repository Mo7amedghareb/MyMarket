using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMarket.Classes
{
    internal class Home
    {
        public string ConnectionString = Global.ConnectionString;
        Register register = new Register();
        Signin signin = new Signin();
        ProductCategories categories = new ProductCategories();
        BrowseProduct browseProduct = new BrowseProduct();
        PlaceOrder placeOrder = new PlaceOrder();
        public void print()
        {

            while (true) {
                if (!Global.is_login)
                {
                    // Guest Menu
                    Console.WriteLine("1. Register");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Browse Product Categories");
                    Console.WriteLine("4. Browse Products");
                    Console.WriteLine("5. Exit");
                }
                else
                {
                    // Registered User Menu
                    Console.WriteLine($"Welcome back, {Global.CurrentUserName}!");
                    Console.WriteLine("1. Browse Product Categories");
                    Console.WriteLine("2. Browse Products");
                    Console.WriteLine("3. View Cart & Place Order");
                    Console.WriteLine("4. Logout");
                    Console.WriteLine("5. Exit");
                }
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
                if (!Global.is_login)
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            register.Register_fn();
                            break;
                        case "2":
                            Console.Clear();
                            signin.Login();
                            break;
                        case "3":
                            Console.Clear();
                            categories.Show_Product_Categories();
                            break;
                        case "4":
                            Console.Clear();
                            browseProduct.Browse_Products();
                            break;
                        case "5":
                            Console.WriteLine("Thank you for visiting My Market! Goodbye");
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            Global.WaitForBack();
                            break;
                    }
                }
                else
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            categories.Show_Product_Categories();
                            break;
                        case "2":
                            Console.Clear();
                            browseProduct.Browse_Products();
                            break;
                        case "3":
                            Console.Clear();
                            placeOrder.Place_Order();
                            break;
                        case "4":
                            Global.is_login = false;
                            Global.CurrentUserId = 0;
                            Global.CurrentUserName = "";
                            Global.CurrentUserEmail = "";
                            Global.Cart.Clear();
                            Console.WriteLine("You have been logged out successfully.");
                            Global.WaitForBack();
                            break;
                        case "5":
                            Console.WriteLine("Thank you for shopping with us! Goodbye ");
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            Global.WaitForBack();
                            break;
                    }
                }
            } 
            
        }
    }
}