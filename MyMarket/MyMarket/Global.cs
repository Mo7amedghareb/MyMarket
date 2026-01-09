using MyMarket.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMarket
{
    internal class Global
    {
        public static bool is_login = false;
        public static int CurrentUserId = 0;
        public static string CurrentUserName = "";
        public static string CurrentUserEmail = "";
        public static List<Product> Cart = new List<Product>();

        public static string ConnectionString = "Driver={ODBC Driver 17 for SQL Server};Server=localhost;Database=MyMarket;Trusted_Connection=Yes;";
        public static void WaitForBack()
        {
            Console.WriteLine("Press Enter to return to the main menu...");
            Console.WriteLine("Or type 'exit' to quit the program.");
            string input = Console.ReadLine()?.Trim().ToLower();

            if (input == "exit")
            {
                Console.WriteLine("Thank you for using My Market! Goodbye");
                Environment.Exit(0);
            }
        }
    }
}
