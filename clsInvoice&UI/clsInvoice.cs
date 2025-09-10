using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketManagementSystem
{
    internal class clsInvoice
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Invoices.txt";

        private int _InvoiceID;
        private int _CustomerID;
        private int _EmployeeID;
        private DateTime _Date;
        private List<clsInvoiceItem> _Items;
        private double _TotalAmount;
        private double _PaidAmount;
        private double _Balance;
        private bool _MarkedForDelete = false;

        public int InvoiceID { get { return _InvoiceID; } set { _InvoiceID = value; } }
        public int CustomerID { get { return _CustomerID; } set { _CustomerID = value; } }
        public int EmployeeID { get { return _EmployeeID; } set { _EmployeeID = value; } }
        public DateTime Date { get { return _Date; } set { _Date = value; } }
        public List<clsInvoiceItem> Items { get { return _Items; } set { _Items = value; } }
        public double TotalAmount { get { return _TotalAmount; } set { _TotalAmount = value; } }
        public double PaidAmount { get { return _PaidAmount; } set { _PaidAmount = value; } }
        public double Balance { get { return _Balance; } set { _Balance = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsInvoice(int invoiceID, int customerID, int employeeID,
                          DateTime date, List<clsInvoiceItem> items,
                          double paidAmount)
        {
            this.InvoiceID = invoiceID;
            this.CustomerID = customerID;
            this.EmployeeID = employeeID;
            this.Date = date;
            this.Items = items ?? new List<clsInvoiceItem>();
            this.TotalAmount = CalculateTotal();
            this.PaidAmount = paidAmount;
            this.Balance = this.TotalAmount - this.PaidAmount;
        }

        // ---------------------- File Helpers ----------------------
        static string ConvertRecordToLine(clsInvoice inv, string Separator = "#//#")
        {
            // Items will be stored as ProductID,Name,Price,Qty|ProductID,Name,Price,Qty
            string itemsStr = string.Join("|", inv.Items.Select(i =>
                $"{i.ProductID},{i.ProductName},{i.UnitPrice},{i.Quantity}"
            ));

            return $"{inv.InvoiceID}{Separator}{inv.CustomerID}{Separator}{inv.EmployeeID}{Separator}{inv.Date}{Separator}" +
                   $"{itemsStr}{Separator}{inv.TotalAmount}{Separator}{inv.PaidAmount}{Separator}{inv.Balance}";
        }

        static clsInvoice ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();

            int invoiceID = int.Parse(Record[0]);
            int customerID = int.Parse(Record[1]);
            int employeeID = int.Parse(Record[2]);
            DateTime date = DateTime.Parse(Record[3]);

            string itemsStr = Record[4];
            List<clsInvoiceItem> items = new List<clsInvoiceItem>();
            if (!string.IsNullOrEmpty(itemsStr))
            {
                string[] parts = itemsStr.Split('|');
                foreach (string p in parts)
                {
                    string[] fields = p.Split(',');
                    items.Add(new clsInvoiceItem(
                        int.Parse(fields[0]),
                        fields[1],
                        double.Parse(fields[2]),
                        int.Parse(fields[3])
                    ));
                }
            }

            double total = double.Parse(Record[5]);
            double paid = double.Parse(Record[6]);
            double balance = double.Parse(Record[7]);

            clsInvoice inv = new clsInvoice(invoiceID, customerID, employeeID, date, items, paid);
            inv.TotalAmount = total;
            inv.Balance = balance;
            return inv;
        }

        static bool SaveRecordsToFile(List<clsInvoice> invoices)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (clsInvoice inv in invoices)
                {
                    if (!inv.MarkedForDelete)
                    {
                        writer.WriteLine(ConvertRecordToLine(inv));
                    }
                        
                }
            }
            return true;
        }

        static List<clsInvoice> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsInvoice>();
            List<clsInvoice> invoices = new List<clsInvoice>();
            string[] Lines = File.ReadAllLines(FilePath);
            foreach (string line in Lines)
                invoices.Add(ConvertLineToRecord(line));
            return invoices;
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
            List<clsInvoice> invoices = LoadRecordsFromFile();
            foreach (clsInvoice inv in invoices)
            {
                if (inv.InvoiceID == this.InvoiceID)
                {
                    inv.MarkedForDelete = true;
                    
                    SaveRecordsToFile(invoices);
                    return true;
                }
            }
            return false;
        }

        public bool Update()
        {
            List<clsInvoice> invoices = LoadRecordsFromFile();
            for (int i = 0; i < invoices.Count; i++)
            {
                if (invoices[i].InvoiceID == this.InvoiceID)
                {
                    invoices[i] = this;
                    SaveRecordsToFile(invoices);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Business Logic ----------------------
        public void AddProduct(clsInvoiceItem item)
        {
            Items.Add(item);
            Recalculate();
        }

        public void RemoveProduct(int productID)
        {
            Items.RemoveAll(i => i.ProductID == productID);
            Recalculate();
        }

        public double CalculateTotal()
        {
            return Items.Sum(i => i.TotalPrice);
        }

        private void Recalculate()
        {
            this.TotalAmount = CalculateTotal();
            this.Balance = this.TotalAmount - this.PaidAmount;
        }

        public string PrintInvoice()
        {
            string invoiceText = $"Invoice ID: {InvoiceID}\nCustomer ID: {CustomerID}\nEmployee ID: {EmployeeID}\nDate: {Date}\n";
            invoiceText += "--------------------------------------------------\n";
            foreach (var item in Items)
                invoiceText += $"{item}\n";
            invoiceText += "--------------------------------------------------\n";
            invoiceText += $"Total: {TotalAmount}\nPaid: {PaidAmount}\nBalance: {Balance}\n";
            return invoiceText;
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsInvoice inv) => inv.AddNew();

        public static bool Delete(int invoiceID)
        {
            clsInvoice inv = Find(invoiceID);
            return inv != null && inv.Delete();
        }

        public static bool Update(clsInvoice updatedInv) => updatedInv.Update();

        public static clsInvoice Find(int invoiceID)
        {
            List<clsInvoice> invoices = LoadRecordsFromFile();
            return invoices.FirstOrDefault(i => i.InvoiceID == invoiceID);
        }

        public static List<clsInvoice> GetAllInvoices() => LoadRecordsFromFile();

        public static int GetNextID()
        {
            List<clsInvoice> invoices = LoadRecordsFromFile();
            if (invoices.Count == 0) return 1;
            return invoices.Max(i => i.InvoiceID) + 1;
        }
    }
}