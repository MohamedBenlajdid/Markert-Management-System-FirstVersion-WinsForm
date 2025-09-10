using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketManagementSystem
{
    internal class clsEmployee
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Employees.txt";

        private int _ID;
        private string _Name;
        private string _Role;
        private double _Salary;
        private string _Username;
        private string _Password;
        private bool _MarkedForDelete = false;

        public int ID { get { return _ID; } set { _ID = value; } }
        public string Name { get { return _Name; } set { _Name = value; } }
        public string Role { get { return _Role; } set { _Role = value; } }
        public double Salary { get { return _Salary; } set { _Salary = value; } }
        public string Username { get { return _Username; } set { _Username = value; } }
        public string Password { get { return _Password; } set { _Password = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }

        public clsEmployee(int ID, string Name, string Role, double Salary, string Username, string Password)
        {
            this.ID = ID;
            this.Name = Name;
            this.Role = Role;
            this.Salary = Salary;
            this.Username = Username;
            this.Password = Password;
        }

        // ---------------------- File Helpers ----------------------
        static string ConvertRecordToLine(clsEmployee emp, string Separator = "#//#")
        {
            return $"{emp.ID}{Separator}{emp.Name}{Separator}{emp.Role}{Separator}{emp.Salary}{Separator}" +
                   $"{emp.Username}{Separator}{emp.Password}";
        }

        static clsEmployee ConvertLineToRecord(string Line, string Separator = "#//#")
        {
            List<string> Record = Line.Split(new string[] { Separator }, StringSplitOptions.None).ToList();
            return new clsEmployee(
                int.Parse(Record[0]),
                Record[1],
                Record[2],
                double.Parse(Record[3]),
                Record[4],
                Record[5]
            );
        }

        static bool SaveRecordsToFile(List<clsEmployee> employees)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                foreach (clsEmployee emp in employees)
                {
                    if (!emp.MarkedForDelete)
                        writer.WriteLine(ConvertRecordToLine(emp));
                }
            }
            return true;
        }

        static List<clsEmployee> LoadRecordsFromFile()
        {
            if (!File.Exists(FilePath)) return new List<clsEmployee>();
            List<clsEmployee> employees = new List<clsEmployee>();
            string[] Lines = File.ReadAllLines(FilePath);
            foreach (string line in Lines)
                employees.Add(ConvertLineToRecord(line));
            return employees;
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
            List<clsEmployee> employees = LoadRecordsFromFile();
            foreach (clsEmployee emp in employees)
            {
                if (emp.ID == this.ID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(employees);
                    return true;
                }
            }
            return false;
        }

        bool Update()
        {
            List<clsEmployee> employees = LoadRecordsFromFile();
            for (int i = 0; i < employees.Count; i++)
            {
                if (employees[i].ID == this.ID)
                {
                    employees[i] = this;
                    SaveRecordsToFile(employees);
                    return true;
                }
            }
            return false;
        }

        // ---------------------- Static Methods ----------------------
        public static bool AddNew(clsEmployee emp) => emp.AddNew();

        public static bool Delete(int empID)
        {
            clsEmployee emp = Find(empID);
            return emp != null && emp.Delete();
        }

        public static bool Update(clsEmployee updatedEmp) => updatedEmp.Update();

        public static clsEmployee Find(int empID)
        {
            List<clsEmployee> employees = LoadRecordsFromFile();
            return employees.FirstOrDefault(e => e.ID == empID);
        }

        public static clsEmployee Find(string username, string password)
        {
            List<clsEmployee> employees = LoadRecordsFromFile();
            return employees.FirstOrDefault(e =>
                e.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                e.Password.Equals(password, StringComparison.Ordinal)
            );
        }


        public static List<clsEmployee> GetAllEmployees() => LoadRecordsFromFile();

        public static int GetNextID()
        {
            List<clsEmployee> employees = LoadRecordsFromFile();
            if (employees.Count == 0) return 1;
            return employees.Max(e => e.ID) + 1;
        }

        // ---------------------- Extra Useful Methods ----------------------
        public static clsEmployee Authenticate(string username, string password)
        {
            List<clsEmployee> employees = LoadRecordsFromFile();
            return employees.FirstOrDefault(e => e.Username == username && e.Password == password);
        }

        // Placeholder: to connect employee with sales later
        public List<string> GetSalesHandled()
        {
            return new List<string> { $"Sales handled by {this.Name} are not implemented yet." };
        }
    }

}
