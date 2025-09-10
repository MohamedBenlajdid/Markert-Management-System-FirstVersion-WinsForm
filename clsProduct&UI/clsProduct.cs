using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Win32;

namespace MarketManagementSystem
{
    internal class clsProduct
    {
        static string FilePath = "D:\\WinFormProj\\Market Management System\\Products.txt";

        private int _ID;
        private string _Name;
        private string _Category;
        private int _PurchasePrice;
        private int _SellingPrice;
        private int _StockQuantity;
        private bool _MarkedForDelete = false;

        public int ID { get { return _ID; } set { _ID = value; } }
        public string Name { get { return _Name; } set { _Name = value; } }
        public string Category { get { return _Category; } set { _Category = value; } }
        public int PurchasePrice { get { return (int) _PurchasePrice; } set { _PurchasePrice = value; } }
        public int SellingPrice { get { return (int)_SellingPrice; } set { _SellingPrice = value; } }
        public int StockQuantity { get { return (int)_StockQuantity; } set { _StockQuantity = value; } }
        public bool MarkedForDelete { get { return _MarkedForDelete; } set { _MarkedForDelete = value; } }


        public clsProduct(int ID,string Name,string Category,int PurchasePrice,
            int SellingPrice,int StockQuantity)
        {
            this.ID = ID;
            this.Name = Name;
            this.Category = Category;
            this.PurchasePrice = PurchasePrice;
            this.SellingPrice = SellingPrice;
            this.StockQuantity = StockQuantity;
        }

        static string ConvertRecordToLine(clsProduct Product,string Separator = "#//#")
        {
            string Line = "";
            Line += Product.ID + Separator;
            Line += Product.Name + Separator;
            Line += Product.Category + Separator;
            Line += Product.PurchasePrice.ToString() + Separator;
            Line += Product.SellingPrice.ToString() + Separator;
            Line += Product.StockQuantity.ToString();
            return Line;
        }
        static clsProduct ConvertLineToRecord(string Line,string Separator = "#//#")
        {
            List<string> Record =
                Line.Split(new string[] {Separator},StringSplitOptions.None).ToList();

           
            return new clsProduct
                (
                   int.Parse(Record[0]),
                   Record[1],
                   Record[2],
                   int.Parse(Record[3]),
                   int.Parse(Record[4]),
                   int.Parse(Record[5])
                );

           
        }
        static bool SaveRecordsToFile(List<clsProduct> Products)
        {
            using (StreamWriter Writer = new StreamWriter(FilePath, false))
            {
                foreach(clsProduct Product in Products)
                {
                    if(!Product.MarkedForDelete)
                    {
                        string Line = ConvertRecordToLine(Product);
                        Writer.WriteLine(Line);
                    }
                }
            }
            return true;
        }
        static List<clsProduct> LoadRecordsFromFile()
        {
            List<clsProduct> Products = new List<clsProduct>();
            if(!File.Exists(FilePath))
            {
                return null;
            }
            else
            {
                string[] Lines = File.ReadAllLines(FilePath);
                foreach(string Line in Lines)
                {
                    Products.Add(ConvertLineToRecord(Line));
                }
            }
            return Products;
        }

        bool AddNew()
        {
            using(StreamWriter Writer = new StreamWriter(FilePath, true))
            {
                Writer.WriteLine(ConvertRecordToLine(this));
            }
            return true;
        }
        bool Delete()
        {
            List<clsProduct>Products = LoadRecordsFromFile();
            foreach(clsProduct Product in Products)
            {
                if(Product.ID == this.ID)
                {
                    this.MarkedForDelete = true;
                    SaveRecordsToFile(Products);
                    return true;
                }
            }
            return false;
        }
        bool Update()
        {
            List<clsProduct> Products = LoadRecordsFromFile();
            for(int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ID == this.ID)
                {
                    Products[i] = this;
                    SaveRecordsToFile(Products);
                    return true;
                }
            }
            return false;
        }

        public static bool AddNew(clsProduct Product)
        {
            return Product.AddNew();
        }
        public static bool Delete(int ProductID)
        {
            clsProduct product = Find(ProductID);
            return product != null && product.Delete();
        }
        public static clsProduct Find(int ProductID)
        {
            List<clsProduct> Products = LoadRecordsFromFile();
            foreach (clsProduct Product in Products)
            {
                if (Product.ID == ProductID)
                {
                    return Product;
                }
            }
            return null;
        }
        public static clsProduct Find(string Name)
        {
            List<clsProduct> Products = LoadRecordsFromFile();

            foreach (clsProduct Product in Products)
            {
                if (Product.Name.ToUpper() == Name.ToUpper())
                {
                    return Product;
                }
            }

            return null;
        }
        public static bool Update(clsProduct UpdatedProduct)
        {
            return UpdatedProduct.Update();
        }

        // More Fonctions : 
        public static List<clsProduct> GetAllProducts()
        {
            return LoadRecordsFromFile() ?? new List<clsProduct>();
        }
        public static List<clsProduct> FindByCategory(string category)
        {
            List<clsProduct> products = LoadRecordsFromFile();
            return products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public bool IsInStock()
        {
            return this.StockQuantity > 0;
        }
        public bool IncreaseStock(int amount)
        {
            if (amount <= 0) return false;
            this.StockQuantity += amount;
            return this.Update();
        }
        public bool DecreaseStock(int amount)
        {
            if (amount <= 0 || amount > this.StockQuantity) return false;
            this.StockQuantity -= amount;
            return this.Update();
        }
        public static decimal GetTotalStockValue()
        {
            List<clsProduct> products = LoadRecordsFromFile();
            return products.Sum(p => p.StockQuantity * p.PurchasePrice);
        }
        public decimal GetProfitMargin()
        {
            return this.SellingPrice - this.PurchasePrice;
        }
        public static List<clsProduct> GetLowStockProducts(int threshold = 5)
        {
            List<clsProduct> products = LoadRecordsFromFile();
            return products.Where(p => p.StockQuantity <= threshold).ToList();
        }
        public static int GetNextID()
        {
            List<clsProduct> products = LoadRecordsFromFile();
            if (products.Count == 0) return 1;
            return products.Max(p => p.ID) + 1;
        }

    }
}
