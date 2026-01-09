using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMarket.Classes
{
    internal class Signin
    {
        public string connection_string = Global.ConnectionString;
        
        public void Login()
        {
            Console.WriteLine("Welcome Back");
            Console.WriteLine("Enter your Email");
            string email = Console.ReadLine();
            Console.WriteLine("Enter your password");
            string password = Console.ReadLine();

            using (OdbcConnection Conn = new OdbcConnection(connection_string))
            {
                Conn.Open();
                Console.WriteLine("database connection done successfully");

                //Validate Inputs
                //-------------------------------------------------------------------------------
                //validate email
                if (string.IsNullOrEmpty(email))
                {
                    Console.WriteLine("Email is Required in format example@gmail.com");
                    return;
                }
                //validate Password
                if (string.IsNullOrEmpty(password))
                {
                    Console.WriteLine("Password is Required and it should be more than 6 characters");
                    return;
                }

                string query = "SELECT 1 FROM _User WHERE Email = ? AND password = ?";
                using (OdbcCommand cmd = new OdbcCommand(query, Conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Console.WriteLine("Login successful");
                            Global.is_login = true;
                            reader.Close();

                            string getIdQuery = "SELECT id, FullName FROM _User WHERE Email = ?";
                            using (OdbcCommand idCmd = new OdbcCommand(getIdQuery, Conn))
                            {
                                idCmd.Parameters.AddWithValue("@Email", email);
                                using (var userReader = idCmd.ExecuteReader())
                                {
                                    if (userReader.Read())
                                    {
                                        Global.CurrentUserId = userReader.GetInt32("id");
                                        Global.CurrentUserName = userReader.GetString("FullName");
                                    }
                                }
                            }
                            Console.WriteLine($"Welcome back, {Global.CurrentUserName}!");
                            Console.WriteLine($"User ID: {Global.CurrentUserId}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid email or password");
                            return;
                        }
                    }
                }
            }
            Global.WaitForBack();
        }

    }
}
