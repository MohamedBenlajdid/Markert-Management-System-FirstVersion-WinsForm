using System;
using System.Windows.Forms;
using Market_Management_System.clsAuthentication;

namespace MarketManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Required setup
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Open your first form (replace FormStart with your form class name)
            Application.Run(new FormStart());
        }
    }
}

