using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace MarketManagementSystem
{
    // ---------------------- Base Class ----------------------
    internal abstract class clsReport
    {
        public int ReportID { get; set; }
        public DateTime ReportDate { get; set; }
        public string ReportType { get; protected set; }

        public clsReport(int reportID, DateTime reportDate, string reportType)
        {
            this.ReportID = reportID;
            this.ReportDate = reportDate;
            this.ReportType = reportType;
        }

        public abstract string GenerateReport();

        public override string ToString()
        {
            return $"{ReportType} Report (ID: {ReportID}, Date: {ReportDate.ToShortDateString()})";
        }
    }

    // ---------------------- Sales Report ----------------------
    internal class clsSalesReport : clsReport
    {
        public string Period { get; set; } // "Daily", "Weekly", "Monthly"
        public decimal TotalSales { get; set; }

        public clsSalesReport(int reportID, DateTime reportDate, string period, decimal totalSales)
            : base(reportID, reportDate, "Sales")
        {
            this.Period = period;
            this.TotalSales = totalSales;
        }

        public override string GenerateReport()
        {
            return $"Sales Report - {Period}\nDate: {ReportDate}\nTotal Sales: {TotalSales:C}";
        }
    }

    // ---------------------- Inventory Report ----------------------
    internal class clsInventoryReport : clsReport
    {
        public List<(string ProductName, int Quantity)> StockItems { get; set; }

        public clsInventoryReport(int reportID, DateTime reportDate, List<(string, int)> stockItems)
            : base(reportID, reportDate, "Inventory")
        {
            this.StockItems = stockItems;
        }

        public override string GenerateReport()
        {
            string details = string.Join("\n", StockItems.Select(s => $"{s.ProductName}: {s.Quantity}"));
            return $"Inventory Report\nDate: {ReportDate}\n\n{details}";
        }

        public List<(string ProductName, int Quantity)> GetLowStockItems(int threshold = 5)
        {
            return StockItems.Where(s => s.Quantity <= threshold).ToList();
        }
    }

    // ---------------------- Profit Report ----------------------
    internal class clsProfitReport : clsReport
    {
        public decimal TotalSales { get; set; }
        public decimal TotalPurchases { get; set; }

        public clsProfitReport(int reportID, DateTime reportDate, decimal totalSales, decimal totalPurchases)
            : base(reportID, reportDate, "Profit")
        {
            this.TotalSales = totalSales;
            this.TotalPurchases = totalPurchases;
        }

        public override string GenerateReport()
        {
            decimal profit = TotalSales - TotalPurchases;
            return $"Profit Report\nDate: {ReportDate}\nTotal Sales: {TotalSales:C}\n" +
                   $"Total Purchases: {TotalPurchases:C}\nProfit: {profit:C}";
        }
    }

    // ---------------------- Customer Report ----------------------
    internal class clsCustomerReport : clsReport
    {
        public List<(string CustomerName, decimal TotalSpent)> TopCustomers { get; set; }

        public clsCustomerReport(int reportID, DateTime reportDate, List<(string, decimal)> topCustomers)
            : base(reportID, reportDate, "Customer")
        {
            this.TopCustomers = topCustomers;
        }

        public override string GenerateReport()
        {
            string details = string.Join("\n", TopCustomers.Select(c => $"{c.CustomerName}: {c.TotalSpent:C}"));
            return $"Customer Report\nDate: {ReportDate}\n\nTop Customers:\n{details}";
        }
    }
}
