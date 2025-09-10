using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MarketManagementSystem
{
    internal class clsOrderItem
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public int UnitCost { get; set; }

        public clsOrderItem(int productID, int quantity, int unitCost)
        {
            ProductID = productID;
            Quantity = quantity;
            UnitCost = unitCost;
        }

        public int GetTotalCost() => Quantity * UnitCost;

        public override string ToString()
        {
            return $"{ProductID}:{Quantity}:{UnitCost}";
        }

        public static clsOrderItem Parse(string data)
        {
            string[] parts = data.Split(':');
            return new clsOrderItem(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
        }
    }

    internal class clsPurchaseOrder
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\PurchaseOrders.txt";

        private int _OrderID;
        private int _SupplierID;
        private List<clsOrderItem> _OrderItems;
        private int _TotalCost;
        private string _Status;  // Pending, Received, Cancelled
        private bool _MarkedForDelete = false;

        public int OrderID { get { return _OrderID; } set { _OrderID = value; } }
        public int SupplierID { get { return _SupplierID; } set { _SupplierID = value; } }
        public List<clsOrderItem> OrderItems { get { return _OrderItems; } set { _OrderItems = value; } }
        public int TotalCost { get { return _TotalCost; } set { _TotalCost = value; } }
        public string Status { get { return _Status; } set { _Status = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsPurchaseOrder(int orderID, int supplierID, List<clsOrderItem> orderItems, string status = "Pending")
        {
            this.OrderID = orderID;
            this.SupplierID = supplierID;
            this.OrderItems = orderItems;
            this.TotalCost = CalculateTotalCost();
            this.Status = status;
        }

        // ---------------------- Helpers ----------------------
        private int CalculateTotalCost()
        {
            int total = 0;
            foreach (var item in OrderItems)
                total += item.GetTotalCost();
            return total;
        }

        static string ConvertRecordToLine(clsPurchaseOrder order, string Separator = "#//#")
        {
            string items = string.Join(",", order.OrderItems.Select(i => i.ToString()));
            return $"{order.OrderID}{Separator}{order.SupplierID}{Separator}{items}{Separator}{order.TotalCost}{Separator}{order.Status}";
        }

        static clsPurchaseOrder ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();

            int orderID = int.Parse(Record[0]);
            int supplierID = int.Parse(Record[1]);

            List<clsOrderItem> items = new List<clsOrderItem>();
            if (!string.IsNullOrEmpty(Record[2]))
            {
                foreach (var part in Record[2].Split(','))
                    items.Add(clsOrderItem.Parse(part));
            }

            int totalCost = int.Parse(Record[3]);
            string status = Record[4];

            return new clsPurchaseOrder(orderID, supplierID, items, status);
        }

        static bool SaveRecordsToFile(List<clsPurchaseOrder> orders)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (clsPurchaseOrder order in orders)
                {
                    if (!order.MarkedForDelete)
                        writer.WriteLine(ConvertRecordToLine(order));
                }
            }
            return true;
        }

        static List<clsPurchaseOrder> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsPurchaseOrder>();
            List<clsPurchaseOrder> orders = new List<clsPurchaseOrder>();
            string[] Lines = File.ReadAllLines(FilePath);
            foreach (string line in Lines)
                orders.Add(ConvertLineToRecord(line));
            return orders;
        }

        // ---------------------- Instance Methods ----------------------
        public bool AddNew()
        {
            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine(ConvertRecordToLine(this));
            }
            return true;
        }

        public bool Delete()
        {
            List<clsPurchaseOrder> orders = LoadRecordsFromFile();
            foreach (clsPurchaseOrder order in orders)
            {
                if (order.OrderID == this.OrderID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(orders);
                    return true;
                }
            }
            return false;
        }

        public bool Update()
        {
            List<clsPurchaseOrder> orders = LoadRecordsFromFile();
            for (int i = 0; i < orders.Count; i++)
            {
                if (orders[i].OrderID == this.OrderID)
                {
                    orders[i] = this;
                    SaveRecordsToFile(orders);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Business Logic ----------------------
        public bool ApproveOrder()
        {
            if (Status == "Pending")
            {
                Status = "Approved";
                return Update();
            }
            return false;
        }

        public bool ReceiveStock()
        {
            if (Status == "Approved")
            {
                Status = "Received";
                return Update();
            }
            return false;
        }

        public bool CancelOrder()
        {
            if (Status == "Pending" || Status == "Approved")
            {
                Status = "Cancelled";
                return Update();
            }
            return false;
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsPurchaseOrder order) => order.AddNew();

        public static bool Delete(int orderID)
        {
            clsPurchaseOrder order = Find(orderID);
            return order != null && order.Delete();
        }

        public static bool Update(clsPurchaseOrder updatedOrder) => updatedOrder.Update();

        public static clsPurchaseOrder Find(int orderID)
        {
            List<clsPurchaseOrder> orders = LoadRecordsFromFile();
            return orders.FirstOrDefault(o => o.OrderID == orderID);
        }

        public static List<clsPurchaseOrder> GetAllOrders() => LoadRecordsFromFile();

        public static int GetNextID()
        {
            List<clsPurchaseOrder> orders = LoadRecordsFromFile();
            if (orders.Count == 0) return 1;
            return orders.Max(o => o.OrderID) + 1;
        }
    }
}
