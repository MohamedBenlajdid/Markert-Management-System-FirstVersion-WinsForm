using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MarketManagementSystem
{
    internal class clsPayment
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Payments.txt";

        private int _PaymentID;
        private int _InvoiceID;
        private decimal _Amount;
        private string _Method; // Cash, Card, Mobile
        private DateTime _Date;
        private bool _MarkedForDelete = false;

        public int PaymentID { get { return _PaymentID; } set { _PaymentID = value; } }
        public int InvoiceID { get { return _InvoiceID; } set { _InvoiceID = value; } }
        public decimal Amount { get { return _Amount; } set { _Amount = value; } }
        public string Method { get { return _Method; } set { _Method = value; } }
        public DateTime Date { get { return _Date; } set { _Date = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsPayment(int paymentID, int invoiceID, decimal amount, string method, DateTime date)
        {
            this.PaymentID = paymentID;
            this.InvoiceID = invoiceID;
            this.Amount = amount;
            this.Method = method;
            this.Date = date;
        }

        // ---------------------- File Helpers ----------------------
        static string ConvertRecordToLine(clsPayment payment, string Separator = "#//#")
        {
            return $"{payment.PaymentID}{Separator}{payment.InvoiceID}{Separator}{payment.Amount}{Separator}" +
                   $"{payment.Method}{Separator}{payment.Date}";
        }

        static clsPayment ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();
            return new clsPayment(
                int.Parse(Record[0]),
                int.Parse(Record[1]),
                decimal.Parse(Record[2]),
                Record[3],
                DateTime.Parse(Record[4])
            );
        }

        static bool SaveRecordsToFile(List<clsPayment> payments)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (clsPayment payment in payments)
                {
                    if (!payment.MarkedForDelete)
                        writer.WriteLine(ConvertRecordToLine(payment));
                }
            }
            return true;
        }

        static List<clsPayment> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsPayment>();
            List<clsPayment> payments = new List<clsPayment>();
            string[] Lines = File.ReadAllLines(FilePath);
            foreach (string line in Lines)
                payments.Add(ConvertLineToRecord(line));
            return payments;
        }

        // ---------------------- Instance Methods ----------------------
        bool AddNew()
        {
            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine(ConvertRecordToLine(this));
            }
            return true;
        }

        bool Delete()
        {
            List<clsPayment> payments = LoadRecordsFromFile();
            foreach (clsPayment payment in payments)
            {
                if (payment.PaymentID == this.PaymentID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(payments);
                    return true;
                }
            }
            return false;
        }

        bool Update()
        {
            List<clsPayment> payments = LoadRecordsFromFile();
            for (int i = 0; i < payments.Count; i++)
            {
                if (payments[i].PaymentID == this.PaymentID)
                {
                    payments[i] = this;
                    SaveRecordsToFile(payments);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Business Logic ----------------------
        public bool ProcessPayment()
        {
            // In real world → update invoice status, balance, etc.
            return AddNew();
        }

        public bool RefundPayment()
        {
            // Business: mark as refunded (simple version = delete it)
            return Delete();
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsPayment payment) => payment.AddNew();

        public static bool Delete(int paymentID)
        {
            clsPayment payment = Find(paymentID);
            return payment != null && payment.Delete();
        }

        public static bool Update(clsPayment updatedPayment) => updatedPayment.Update();

        public static clsPayment Find(int paymentID)
        {
            List<clsPayment> payments = LoadRecordsFromFile();
            return payments.FirstOrDefault(p => p.PaymentID == paymentID);
        }

        public static List<clsPayment> GetAllPayments() => LoadRecordsFromFile();

        public static int GetNextID()
        {
            List<clsPayment> payments = LoadRecordsFromFile();
            if (payments.Count == 0) return 1;
            return payments.Max(p => p.PaymentID) + 1;
        }
    }
}

