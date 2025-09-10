using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MarketManagementSystem
{
    internal class clsReceipt
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Receipts.txt";

        private int _ReceiptID;
        private int _InvoiceID;
        private DateTime _PaymentDate;
        private string _PaymentMethod;  // Cash, Card, Mobile
        private bool _MarkedForDelete = false;

        public int ReceiptID { get { return _ReceiptID; } set { _ReceiptID = value; } }
        public int InvoiceID { get { return _InvoiceID; } set { _InvoiceID = value; } }
        public DateTime PaymentDate { get { return _PaymentDate; } set { _PaymentDate = value; } }
        public string PaymentMethod { get { return _PaymentMethod; } set { _PaymentMethod = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsReceipt(int receiptID, int invoiceID, DateTime paymentDate, string paymentMethod)
        {
            this.ReceiptID = receiptID;
            this.InvoiceID = invoiceID;
            this.PaymentDate = paymentDate;
            this.PaymentMethod = paymentMethod;
        }

        // ---------------------- File Helpers ----------------------
        static string ConvertRecordToLine(clsReceipt receipt, string Separator = "#//#")
        {
            return $"{receipt.ReceiptID}{Separator}{receipt.InvoiceID}{Separator}{receipt.PaymentDate}{Separator}{receipt.PaymentMethod}";
        }

        static clsReceipt ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();
            return new clsReceipt(
                int.Parse(Record[0]),
                int.Parse(Record[1]),
                DateTime.Parse(Record[2]),
                Record[3]
            );
        }

        static bool SaveRecordsToFile(List<clsReceipt> receipts)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (clsReceipt receipt in receipts)
                {
                    if (!receipt.MarkedForDelete)
                        writer.WriteLine(ConvertRecordToLine(receipt));
                }
            }
            return true;
        }

        static List<clsReceipt> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsReceipt>();
            List<clsReceipt> receipts = new List<clsReceipt>();
            string[] Lines = File.ReadAllLines(FilePath);
            foreach (string line in Lines)
                receipts.Add(ConvertLineToRecord(line));
            return receipts;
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
            List<clsReceipt> receipts = LoadRecordsFromFile();
            foreach (clsReceipt receipt in receipts)
            {
                if (receipt.ReceiptID == this.ReceiptID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(receipts);
                    return true;
                }
            }
            return false;
        }

        public bool Update()
        {
            List<clsReceipt> receipts = LoadRecordsFromFile();
            for (int i = 0; i < receipts.Count; i++)
            {
                if (receipts[i].ReceiptID == this.ReceiptID)
                {
                    receipts[i] = this;
                    SaveRecordsToFile(receipts);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Business Logic ----------------------
        public string PrintReceipt()
        {
            string receiptText = $"Receipt ID: {ReceiptID}\nInvoice ID: {InvoiceID}\n" +
                                 $"Payment Date: {PaymentDate}\nPayment Method: {PaymentMethod}\n";
            receiptText += "-------------------------------------------\n";
            receiptText += "Thank you for your payment!\n";
            return receiptText;
        }

        public bool EmailReceipt(string emailAddress)
        {
            // Placeholder: Integrate with email system later
            Console.WriteLine($"[Email Sent] Receipt {ReceiptID} sent to {emailAddress}");
            return true;
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsReceipt receipt) => receipt.AddNew();

        public static bool Delete(int receiptID)
        {
            clsReceipt receipt = Find(receiptID);
            return receipt != null && receipt.Delete();
        }

        public static bool Update(clsReceipt updatedReceipt) => updatedReceipt.Update();

        public static clsReceipt Find(int receiptID)
        {
            List<clsReceipt> receipts = LoadRecordsFromFile();
            return receipts.FirstOrDefault(r => r.ReceiptID == receiptID);
        }

        public static List<clsReceipt> GetAllReceipts() => LoadRecordsFromFile();

        public static int GetNextID()
        {
            List<clsReceipt> receipts = LoadRecordsFromFile();
            if (receipts.Count == 0) return 1;
            return receipts.Max(r => r.ReceiptID) + 1;
        }
    }
}

