
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    namespace MarketManagementSystem
    {
        internal class clsCustomer
        {
            static string FilePath = "D:\\WinFormProj\\Market Management System\\Customers.txt";

            private int _ID;
            private string _Name;
            private string _Phone;
            private string _Email;
            private string _Address;
            private int _LoyaltyPoints;
            private bool _MarkedForDelete = false;

            public int ID { get { return _ID; } set { _ID = value; } }
            public string Name { get { return _Name; } set { _Name = value; } }
            public string Phone { get { return _Phone; } set { _Phone = value; } }
            public string Email { get { return _Email; } set { _Email = value; } }
            public string Address { get { return _Address; } set { _Address = value; } }
            public int LoyaltyPoints { get { return _LoyaltyPoints; } set { _LoyaltyPoints = value; } }
            public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

            public clsCustomer(int ID, string Name, string Phone, string Email, string Address, int LoyaltyPoints = 0)
            {
                this.ID = ID;
                this.Name = Name;
                this.Phone = Phone;
                this.Email = Email;
                this.Address = Address;
                this.LoyaltyPoints = LoyaltyPoints;
            }

            // ---------------------- File Helpers ----------------------
            static string ConvertRecordToLine(clsCustomer customer, string Separator = "#//#")
            {
                return $"{customer.ID}{Separator}{customer.Name}{Separator}{customer.Phone}{Separator}" +
                       $"{customer.Email}{Separator}{customer.Address}{Separator}{customer.LoyaltyPoints}";
            }

            static clsCustomer ConvertLineToRecord(string Line, string Separator = "#//#")
            {
                List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();

                return new clsCustomer(
                    int.Parse(Record[0]),
                    Record[1],
                    Record[2],
                    Record[3],
                    Record[4],
                    int.Parse(Record[5])
                );
            }

            static bool SaveRecordsToFile(List<clsCustomer> customers)
            {
                using (StreamWriter writer = new StreamWriter(FilePath, false))
                {
                    foreach (clsCustomer customer in customers)
                    {
                        if (!customer.MarkedForDelete)
                        {
                            writer.WriteLine(ConvertRecordToLine(customer));
                        }
                    }
                }
                return true;
            }

            static List<clsCustomer> LoadRecordsFromFile()
            {
                List<clsCustomer> customers = new List<clsCustomer>();
                if (!File.Exists(FilePath))
                    return new List<clsCustomer>();

                string[] lines = File.ReadAllLines(FilePath);
                foreach (string line in lines)
                {
                    customers.Add(ConvertLineToRecord(line));
                }
                return customers;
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
                List<clsCustomer> customers = LoadRecordsFromFile();
                foreach (clsCustomer customer in customers)
                {
                    if (customer.ID == this.ID)
                    {
                        this.MarkedForDelete = true;
                        SaveRecordsToFile(customers);
                        return true;
                    }
                }
                return false;
            }

            bool Update()
            {
                List<clsCustomer> customers = LoadRecordsFromFile();
                for (int i = 0; i < customers.Count; i++)
                {
                    if (customers[i].ID == this.ID)
                    {
                        customers[i] = this;
                        SaveRecordsToFile(customers);
                        return true;
                    }
                }
                return false;
            }

            // ---------------------- Static Methods ----------------------
            public static bool AddNew(clsCustomer customer) => customer.AddNew();
            public static bool Delete(int customerID)
            {
                clsCustomer customer = Find(customerID);
                return customer != null && customer.Delete();
            }
            public static bool Update(clsCustomer updatedCustomer) => updatedCustomer.Update();

            public static clsCustomer Find(int customerID)
            {
                List<clsCustomer> customers = LoadRecordsFromFile();
                return customers.FirstOrDefault(c => c.ID == customerID);
            }

            public static clsCustomer Find(string name)
            {
                List<clsCustomer> customers = LoadRecordsFromFile();
                return customers.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            }

            public static List<clsCustomer> GetAllCustomers() => LoadRecordsFromFile();

            public static int GetNextID()
            {
                List<clsCustomer> customers = LoadRecordsFromFile();
                if (customers.Count == 0) return 1;
                return customers.Max(c => c.ID) + 1;
            }

            // ---------------------- Extra Useful Methods ----------------------
            public void AddLoyaltyPoints(int points)
            {
                if (points > 0)
                {
                    this.LoyaltyPoints += points;
                    this.Update();
                }
            }

            public void RedeemLoyaltyPoints(int points)
            {
                if (points > 0 && points <= this.LoyaltyPoints)
                {
                    this.LoyaltyPoints -= points;
                    this.Update();
                }
            }

            // Later you can link this to Invoices/Orders
            public List<string> GetOrderHistory()
            {
                // Placeholder: in future, load from Invoice/Order system
                return new List<string> { $"Order history for {this.Name} is not implemented yet." };
            }

        }
    }

