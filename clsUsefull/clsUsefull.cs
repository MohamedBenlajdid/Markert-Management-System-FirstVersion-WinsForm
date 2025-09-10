using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MarketManagementSystem
{
    // ---------------------- Stock Manager ----------------------
    internal class clsStockManager
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Stock.txt";

        public static int CheckStock(int productID)
        {
            if (!File.Exists(FilePath)) return 0;

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                var parts = line.Split(',');
                if (int.Parse(parts[0]) == productID)
                    return int.Parse(parts[1]); // quantity
            }
            return 0;
        }

        public static List<int> AlertLowStock(int threshold = 5)
        {
            List<int> lowStockProducts = new List<int>();
            if (!File.Exists(FilePath)) return lowStockProducts;

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                var parts = line.Split(',');
                int productID = int.Parse(parts[0]);
                int qty = int.Parse(parts[1]);

                if (qty <= threshold)
                    lowStockProducts.Add(productID);
            }
            return lowStockProducts;
        }

        public static bool ReorderProducts(List<int> productIDs)
        {
            // Placeholder: in real world → create Purchase Orders
            foreach (int id in productIDs)
                Console.WriteLine($"Reorder triggered for Product {id}");
            return true;
        }
    }

    // ---------------------- Discount ----------------------
    internal class clsDiscount
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Discounts.txt";

        private int _DiscountID;
        private string _Description;
        private decimal _Percentage;
        private DateTime _StartDate;
        private DateTime _EndDate;
        private bool _MarkedForDelete = false;

        public int DiscountID { get { return _DiscountID; } set { _DiscountID = value; } }
        public string Description { get { return _Description; } set { _Description = value; } }
        public decimal Percentage { get { return _Percentage; } set { _Percentage = value; } }
        public DateTime StartDate { get { return _StartDate; } set { _StartDate = value; } }
        public DateTime EndDate { get { return _EndDate; } set { _EndDate = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsDiscount(int discountID, string description, decimal percentage, DateTime start, DateTime end)
        {
            this.DiscountID = discountID;
            this.Description = description;
            this.Percentage = percentage;
            this.StartDate = start;
            this.EndDate = end;
        }

        // ---------------------- File Helpers ----------------------
        static string ConvertRecordToLine(clsDiscount discount, string Separator = "#//#")
        {
            return $"{discount.DiscountID}{Separator}{discount.Description}{Separator}{discount.Percentage}{Separator}" +
                   $"{discount.StartDate}{Separator}{discount.EndDate}";
        }

        static clsDiscount ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            var parts = Line.Split(new string[] { Separator }, StringSplitOptions.None);
            return new clsDiscount(
                int.Parse(parts[0]),
                parts[1],
                decimal.Parse(parts[2]),
                DateTime.Parse(parts[3]),
                DateTime.Parse(parts[4])
            );
        }

        static bool SaveRecordsToFile(List<clsDiscount> discounts)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (var d in discounts)
                {
                    if (!d.MarkedForDelete)
                        writer.WriteLine(ConvertRecordToLine(d));
                }
            }
            return true;
        }

        static List<clsDiscount> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsDiscount>();

            return File.ReadAllLines(FilePath)
                       .Select(line => ConvertLineToRecord(line)) // supply only Line
                       .ToList();
        }


        // ---------------------- Instance Methods ----------------------
        public bool AddNew()
        {
            using (StreamWriter writer = new StreamWriter(FilePath, true))
                writer.WriteLine(ConvertRecordToLine(this));
            return true;
        }

        public bool Delete()
        {
            List<clsDiscount> discounts = LoadRecordsFromFile();
            foreach (clsDiscount d in discounts)
            {
                if (d.DiscountID == this.DiscountID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(discounts);
                    return true;
                }
            }
            return false;
        }

        public bool Update()
        {
            List<clsDiscount> discounts = LoadRecordsFromFile();
            for (int i = 0; i < discounts.Count; i++)
            {
                if (discounts[i].DiscountID == this.DiscountID)
                {
                    discounts[i] = this;
                    SaveRecordsToFile(discounts);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Business Logic ----------------------
        public decimal ApplyDiscount(decimal amount)
        {
            if (IsValid())
                return amount - (amount * (Percentage / 100));
            return amount;
        }

        public bool IsValid()
        {
            return DateTime.Now >= StartDate && DateTime.Now <= EndDate;
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsDiscount d) => d.AddNew();
        public static bool Delete(int id) { var d = Find(id); return d != null && d.Delete(); }
        public static bool Update(clsDiscount d) => d.Update();
        public static clsDiscount Find(int id) => LoadRecordsFromFile().FirstOrDefault(x => x.DiscountID == id);
        public static List<clsDiscount> GetAll() => LoadRecordsFromFile();
        public static int GetNextID() => LoadRecordsFromFile().Count == 0 ? 1 : LoadRecordsFromFile().Max(x => x.DiscountID) + 1;
    }

    // ---------------------- Authentication ----------------------
    internal class clsAuthentication
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\LoginData.txt";

        public static bool Login(string username, string password)
        {
            if (!File.Exists(FilePath)) return false;

            string[] lines = File.ReadAllLines(FilePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts[0] == username && parts[1] == password)
                    return true;
            }
            return false;
        }

        public static void Logout(string username)
        {
            Console.WriteLine($"{username} logged out successfully.");
        }

        public static bool CheckPermissions(string username, string requiredRole)
        {
            if (!File.Exists(FilePath)) return false;

            string[] lines = File.ReadAllLines(FilePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts[0] == username && parts[2] == requiredRole)
                    return true;
            }
            return false;
        }
    }

    // ---------------------- Logger ----------------------
    internal class clsLogger
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Logs.txt";

        public static void LogAction(string action, string username = "System")
        {
            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine($"{DateTime.Now} - {username} - {action}");
            }
        }

        public static List<string> GetLogs()
        {
            if (!File.Exists(FilePath)) return new List<string>();
            return File.ReadAllLines(FilePath).ToList();
        }
    }
}

