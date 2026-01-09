using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMarket.Classes
{
    internal class Payment
    {
        public string connection_string = Global.ConnectionString;
        private int currentUserId = Global.CurrentUserId;
        Reciept Rec=new Reciept();
        public bool Pay(int originalAmount, int orderId)
        {
            if (!Global.is_login)
            {
                Console.WriteLine("you should login first");
                return false;
            }
            double finalAmount = originalAmount;
            double discount = 0;
            int paymentMethodId = 1; // default cash

            int previousOrders = 0;
            using (OdbcConnection conn = new OdbcConnection(connection_string))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("Database connection successful.");
                    int currentUserId = GetCurrentUserId();

                    string countCmd = "SELECT COUNT(*) FROM _Order WHERE UserId = ? AND O_Status = 'Paid'";
                    using (OdbcCommand cmd = new OdbcCommand(countCmd, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", GetCurrentUserId());
                        object result = cmd.ExecuteScalar();
                        previousOrders = result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
                    }
                    int thisOrderNumber = previousOrders + 1;
                    if (thisOrderNumber % 5 == 0)
                    {
                        discount += 5;
                        Console.WriteLine($"🎉 This is your {thisOrderNumber}th order! 5% discount applied!");
                    }
                    Console.WriteLine("Choose Payement Method ");
                    Console.WriteLine("1- Cash");
                    Console.WriteLine("2- Visa (2% extra discount)");
                    Console.WriteLine("or press any button to exit");
                    if (!int.TryParse(Console.ReadLine(), out int choice) || (choice != 1 && choice != 2))
                    {
                        Console.WriteLine("Invalid choice. Payment cancelled.");
                        return false;
                    }
                    if (choice == 2)
                    {
                        paymentMethodId = 2;
                        discount += 2;
                        Console.WriteLine("✅ Card selected → +2% discount!");
                    }

                    if (discount > 0)
                    {
                        double discountValue = originalAmount * (discount / 100);
                        finalAmount = originalAmount - discountValue;
                        Console.WriteLine($"Total Discount: {discount}% ({discountValue} EGP)");
                    }
                    Console.WriteLine($"Final Amount: {finalAmount} EGP");
                    Console.WriteLine("Press 1 to confirm payment otherwise to cancel:");
                    if (Console.ReadLine() != "1")
                    {
                        Console.WriteLine("Payment cancelled.");
                        return false;
                    }
                    string inserttoPayement = @"
                    INSERT INTO _Payement (order_id, Py_Amount, Py_PaidAt,Payement_Method_id) 
                    VALUES (?, ?,GETDATE(),?)";
                    using (OdbcCommand payCmd = new OdbcCommand(inserttoPayement, conn))
                    {
                        payCmd.Parameters.AddWithValue("@order_id", orderId);
                        payCmd.Parameters.AddWithValue("@amount", finalAmount);
                        payCmd.Parameters.AddWithValue("@method_id", paymentMethodId);
                        payCmd.ExecuteNonQuery();
                    }
                    Console.WriteLine("Payment Recorded successful!");
                    Rec.Receive_Reciepts(orderId, originalAmount, finalAmount, paymentMethodId, discount, choice);
                    Global.WaitForBack();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Payment error: " + ex.Message);
                    return false;
                }
                
            }
            
        }
        private int GetCurrentUserId()
        {
            return currentUserId;

        }
    }
}
