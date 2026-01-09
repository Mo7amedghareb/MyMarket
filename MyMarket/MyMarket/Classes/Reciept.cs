using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Odbc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MyMarket.Classes
{
    internal class Reciept
    {
        public string connection_string = Global.ConnectionString;
        private int currentUserId = Global.CurrentUserId;
        public string FullName = Global.CurrentUserName;
        public void Receive_Reciepts(int order_id, double originalAmount, double final_amount, int paymentMethodId, double discountPercent, int method_No)
        {
            if (!Global.is_login)
            {
                Console.WriteLine("you should login first");
                return;
            }

            using (OdbcConnection conn = new OdbcConnection(connection_string))
            {
                try
                {
                    conn.Open();
                    string userName = FullName;
                    string userQuery = "SELECT FullName FROM _User WHERE id = ?";
                    using (OdbcCommand uCmd = new OdbcCommand(userQuery, conn))
                    {
                        uCmd.Parameters.AddWithValue("@id", GetCurrentUserId());
                        object result = uCmd.ExecuteScalar();
                        if (result != null) userName = result.ToString();
                    }

                    DateTime paidAt = DateTime.Now;
                    string dateQuery = "SELECT Py_PaidAt FROM _Payement WHERE order_id = ?";
                    using (OdbcCommand dCmd = new OdbcCommand(dateQuery, conn))
                    {
                        dCmd.Parameters.AddWithValue("@id", order_id);
                        object result = dCmd.ExecuteScalar();
                        if (result != null) paidAt = Convert.ToDateTime(result);
                    }

                    string methodName = method_No == 1 ? "Cash" : "Visa Card";

                    List<Product> orderedProducts = new List<Product>();
                    string itemsQuery = "SELECT p.p_FullName, p.p_price FROM _Product p INNER JOIN Order_Product op ON p.p_id = op.ProductId WHERE op.OrderId = ?";
                    using (OdbcCommand iCmd = new OdbcCommand(itemsQuery, conn))
                    {
                        iCmd.Parameters.AddWithValue("@OrderId", order_id);
                        using (var reader = iCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orderedProducts.Add(new Product
                                {
                                    p_FullName = reader.GetString(0),
                                    p_price = reader.GetInt32(1)
                                });
                            }
                        }
                    }

                    string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Receipts");
                    string pdfPath = Path.Combine(folderPath, $"Receipt_Order_{order_id}.pdf");
                    Directory.CreateDirectory(folderPath); 
                    Console.WriteLine($"Saving PDF to: {pdfPath}");
                    QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
                    Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(2, Unit.Centimetre);
                            page.PageColor(Colors.White);
                            page.DefaultTextStyle(x => x.FontSize(12));

                            page.Header()
                                .Text("MY MARKET - OFFICIAL RECEIPT")
                                .SemiBold().FontSize(24).FontColor(Colors.Blue.Medium)
                                .AlignCenter();

                            page.Content()
                                .PaddingVertical(1, Unit.Centimetre)
                                .Column(column =>
                                {
                                    column.Item().Text($"Customer: {userName}").FontSize(14);
                                    column.Item().Text($"Order ID: {order_id}");
                                    column.Item().Text($"Date: {paidAt:yyyy-MM-dd HH:mm:ss}");
                                    column.Item().Text($"Payment Method: {methodName}");
                                    column.Spacing(20);

                                    column.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn(3);
                                            columns.RelativeColumn(1);
                                            columns.RelativeColumn(1);
                                            columns.RelativeColumn(1);
                                        });

                                        table.Header(header =>
                                        {
                                            header.Cell().Text("Item").SemiBold();
                                            header.Cell().Text("Price").SemiBold().AlignRight();
                                            header.Cell().Text("Qty").SemiBold().AlignCenter();
                                            header.Cell().Text("Total").SemiBold().AlignRight();
                                        });

                                        foreach (var item in orderedProducts)
                                        {
                                            int qty = 1;
                                            int total = item.p_price;
                                            table.Cell().Text(item.p_FullName);
                                            table.Cell().Text($"{item.p_price} EGP").AlignRight();
                                            table.Cell().Text($"{qty}").AlignCenter();
                                            table.Cell().Text($"{total} EGP").AlignRight();
                                        }
                                    });

                                    column.Spacing(20);
                                    column.Item().AlignRight().Text($"Subtotal: {originalAmount:F2} EGP").FontSize(14);

                                    if (discountPercent > 0)
                                    {
                                        double discountValue = originalAmount - final_amount;
                                        column.Item().AlignRight().Text($"Discount ({discountPercent}%): -{discountValue:F2} EGP").FontColor(Colors.Red.Medium);
                                    }

                                    column.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

                                    column.Item().AlignRight().Text($"TOTAL PAID: {final_amount:F2} EGP")
                                        .SemiBold().FontSize(18).FontColor(Colors.Green.Darken3);
                                });

                            page.Footer()
                                .AlignCenter()
                                .Text("Thank you for shopping with My Market! 💚")
                                .FontSize(10);
                        });
                    }).GeneratePdf(pdfPath);

             
                    int paymentId = 0;
                    string getPaymentId = "SELECT Py_id FROM _Payement WHERE order_id = ?";
                    using (OdbcCommand payIdCmd = new OdbcCommand(getPaymentId, conn))
                    {
                        payIdCmd.Parameters.AddWithValue("@order_id", order_id);
                        object result = payIdCmd.ExecuteScalar();
                        if (result != null) paymentId = Convert.ToInt32(result);
                    }

                    string insertReceipt = @"
                    INSERT INTO Receipt (OrderId, payement_id, R_Notes, R_ReceiptFilePath)
                    VALUES (?, ?, ?, ?)";
                    using (OdbcCommand receiptCmd = new OdbcCommand(insertReceipt, conn))
                    {
                        receiptCmd.Parameters.AddWithValue("@OrderId", order_id);
                        receiptCmd.Parameters.AddWithValue("@payement_id", paymentId);
                        receiptCmd.Parameters.AddWithValue("@Notes", "Auto-generated receipt after successful payment");
                        receiptCmd.Parameters.AddWithValue("@FilePath", pdfPath);
                        receiptCmd.ExecuteNonQuery();
                    }

                    Console.Clear();
                    Console.WriteLine("\n" + new string('=', 60));
                    Console.WriteLine("           ✅ RECEIPT GENERATED SUCCESSFULLY!           ");
                    Console.WriteLine(new string('=', 60));
                    Console.WriteLine($"PDF saved at: {pdfPath}");
                    Console.WriteLine($"Receipt linked to Order {order_id} in database.");
                    Console.WriteLine(new string('=', 60));
                    Global.WaitForBack();
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error generating receipt: " + ex.Message);
                    Console.ReadKey();
                }
                
            }
        }
        private int GetCurrentUserId()
        {
            return currentUserId;

        }
    }
}
