using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMarket.Classes
{
    internal class Register
    {
        public string connection_string = Global.ConnectionString;

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public void Register_fn()
        {
            Console.WriteLine("welcome to my market program");
            Console.WriteLine("please fill these data to Register");

            Console.WriteLine("Enter your full name");
            FullName = Console.ReadLine();
            Console.WriteLine("Enter your Email");
            Email = Console.ReadLine();
            Console.WriteLine("Enter your Password");
            Password = Console.ReadLine();


            using (OdbcConnection Conn = new OdbcConnection(connection_string))
            {
                Conn.Open();
                Console.WriteLine("database connection done successfully");

                string insert_record = "insert into _User (FullName,Email,password) values(?,?,?)";

                using (OdbcCommand cmd2 = new OdbcCommand(insert_record, Conn))
                {
                    //Validate Inputs
                    //-------------------------------------------------------------------------------
                    //validate email
                    if (string.IsNullOrWhiteSpace(Email))
                    {
                        Console.WriteLine("email is required");
                        return;
                    }
                    // validate password
                    if (string.IsNullOrWhiteSpace(Password))
                    {
                        Console.WriteLine("Password Required");
                        return;
                    }
                    else if ((Password.Length < 6))
                    {
                        Console.WriteLine("Password Must be more than 6 characters");
                        return;
                    }
                    cmd2.Parameters.AddWithValue("@FullName", FullName);
                    cmd2.Parameters.AddWithValue("@Email", Email);
                    cmd2.Parameters.AddWithValue("@Password", Password);

                    // check for uniqueness of email
                    try
                    {
                        int rows = cmd2.ExecuteNonQuery();
                        Console.WriteLine(rows + "row(s) inserted and user Registered Successfully");
                    }
                    catch (OdbcException ex)
                    {
                        if (ex.Message.Contains("UNIQUE"))
                            Console.WriteLine("Email already exists");
                        else
                            Console.WriteLine("Database error");
                    }
                }
            }
            Global.WaitForBack();
        }
    }
}
