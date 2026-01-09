using System.Data;
using System.Data.Odbc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace MyMarket.Classes
{
    internal class User
    {
        Register new_register=new Register();
        Signin new_signin=new Signin();
        BrowseProduct new_browse_pr=new BrowseProduct();
        ProductCategories new_product_categories=new ProductCategories();
    }
    
}