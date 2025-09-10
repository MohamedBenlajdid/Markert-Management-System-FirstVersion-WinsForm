using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Market_Management_System.clsInvoice_UI;
using MarketManagementSystem;

namespace Market_Management_System.MainMenue
{
    public partial class UCFindInvoice : UserControl
    {
        public event EventHandler GoBackToInvoiceUI;
        public UCFindInvoice()
        {
            InitializeComponent();
        }

        private void btnFindInvoice_Click(object sender, EventArgs e)
        {
            FormMainMenue.CurrentInvoice = clsInvoice.Find(int.Parse(txtInvoiceID.Text));

            GoBackToInvoiceUI?.Invoke(this, EventArgs.Empty);
        }

        private void UCFindInvoice_Load(object sender, EventArgs e)
        {
            
        }
    }
}
