using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MarketManagementSystem
{
    internal class clsSupplier
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Suppliers.txt";

        private int _ID;
        private string _Name;
        private string _Phone;
        private string _Email;
        private string _Address;
        private bool _MarkedForDelete = false;

        public int ID { get { return _ID; } set { _ID = value; } }
        public string Name { get { return _Name; } set { _Name = value; } }
        public string Phone { get { return _Phone; } set { _Phone = value; } }
        public string Email { get { return _Email; } set { _Email = value; } }
        public string Address { get { return _Address; } set { _Address = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsSupplier(int ID, string Name, string Phone, string Email, string Address)
        {
            this.ID = ID;
            this.Name = Name;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
        }

        // ---------------------- File Helpers ----------------------
        static string ConvertRecordToLine(clsSupplier supplier, string Separator = "#//#")
        {
            return $"{supplier.ID}{Separator}{supplier.Name}{Separator}{supplier.Phone}{Separator}" +
                   $"{supplier.Email}{Separator}{supplier.Address}";
        }

        static clsSupplier ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();
            return new clsSupplier(
                int.Parse(Record[0]),
                Record[1],
                Record[2],
                Record[3],
                Record[4]
            );
        }

        static bool SaveRecordsToFile(List<clsSupplier> suppliers)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (clsSupplier supplier in suppliers)
                {
                    if (!supplier.MarkedForDelete)
                        writer.WriteLine(ConvertRecordToLine(supplier));
                }
            }
            return true;
        }

        static List<clsSupplier> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsSupplier>();
            List<clsSupplier> suppliers = new List<clsSupplier>();
            string[] Lines = File.ReadAllLines(FilePath);
            foreach (string line in Lines)
                suppliers.Add(ConvertLineToRecord(line));
            return suppliers;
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
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            foreach (clsSupplier supplier in suppliers)
            {
                if (supplier.ID == this.ID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(suppliers);
                    return true;
                }
            }
            return false;
        }

        bool Update()
        {
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            for (int i = 0; i < suppliers.Count; i++)
            {
                if (suppliers[i].ID == this.ID)
                {
                    suppliers[i] = this;
                    SaveRecordsToFile(suppliers);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsSupplier supplier) => supplier.AddNew();

        public static bool Delete(int supplierID)
        {
            clsSupplier supplier = Find(supplierID);
            return supplier != null && supplier.Delete();
        }

        public static bool Update(clsSupplier updatedSupplier) => updatedSupplier.Update();

        public static clsSupplier Find(int supplierID)
        {
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            return suppliers.FirstOrDefault(s => s.ID == supplierID);
        }

        public static clsSupplier Find(string name)
        {
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            return suppliers.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static List<clsSupplier> GetAllSuppliers() => LoadRecordsFromFile();

        public static int GetNextID()
        {
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            if (suppliers.Count == 0) return 1;
            return suppliers.Max(s => s.ID) + 1;
        }

        // ---------------------- Extra Useful Methods ----------------------
        public static List<clsSupplier> SearchByEmail(string email)
        {
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            return suppliers
            .Where(s => s.Email != null && s.Email.
            IndexOf(email, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();

        }

        public static List<clsSupplier> SearchByPhone(string phone)
        {
            List<clsSupplier> suppliers = LoadRecordsFromFile();
            return suppliers.Where(s => s.Phone.Contains(phone)).ToList();
        }

        // Placeholder: to connect supplier with products later
        public List<string> GetSuppliedProducts()
        {
            return new List<string> { $"Products supplied by {this.Name} are not implemented yet." };
        }
    }
}

