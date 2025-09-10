using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketManagementSystem
{
    public class clsInvoiceItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public double UnitPrice { get; set; }
        public int Quantity { get; set; }

        public double TotalPrice => UnitPrice * Quantity;

        public clsInvoiceItem(int productID, string productName, double unitPrice, int quantity)
        {
            ProductID = productID;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{ProductID} - {ProductName} (x{Quantity}) = {TotalPrice}";
        }
    }
}
