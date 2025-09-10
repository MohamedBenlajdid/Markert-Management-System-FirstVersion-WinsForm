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
using Market_Management_System.clsPayment_UI;
using MarketManagementSystem;

namespace Market_Management_System.MainMenue
{
    public partial class FormMainMenue : Form
    {
        static internal clsInvoice CurrentInvoice = null;
        public FormMainMenue()
        {
            InitializeComponent();
            LoadUserControl(new UCInvoiceUI());
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoadUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(uc);

            if (uc is UCInvoiceUI ucA)
            {
                ucA.GoToUCAddNewProduct += (s, e) =>
                {
                    UCAddNewProduct ucB = new UCAddNewProduct();
                    ucB.ProductAdded += AddInvoiceItemToTable; // ✅ subscribe here
                    LoadUserControl(ucB);
                };

                ucA.GoToUCFindInvoice += (s, e) =>
                {
                    UCFindInvoice ucC = new UCFindInvoice();
                    LoadUserControl(ucC);
                };
            }
            else if (uc is UCAddNewProduct ucB)
            {
                ucB.GoBackToUCInvoiceUI += (s, e) =>
                {
                    UCInvoiceUI UCA = new UCInvoiceUI();
                    LoadUserControl(UCA);
                };
            }
            else if (uc is UCFindInvoice ucC)
            {
                ucC.GoBackToInvoiceUI += (s, e) =>
                {
                    var UCB = new UCInvoiceUI();
                    LoadUserControl(UCB);
                };

            }
            
        }

        private void AddInvoiceItemToTable(clsInvoiceItem Item)
        {
            if (Item == null)
            {
                MessageBox.Show("Something Went Wrong", "Error");
                return;
            }
            UCInvoiceUI uCInvoiceUI = new UCInvoiceUI();
            uCInvoiceUI.AddInvoiceItem(Item);
        }

        private void ucInvoiceUI1_Load(object sender, EventArgs e)
        {

        }

        private void FormMainMenue_Load(object sender, EventArgs e)
        {
            
        }

        private void ucInvoiceUI1_Load_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SidePanel.Location = new Point(0, 273);
            UCPaymentUI uCPaymentUI = new UCPaymentUI();
            uCPaymentUI.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(uCPaymentUI);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SidePanel.Location = new Point(0, 191);
            LoadUserControl(new UCInvoiceUI());

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SidePanel.Location = new Point(0, 355);
            UCBillReceiptUI uCBillReceiptUI = new UCBillReceiptUI();
            uCBillReceiptUI.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(uCBillReceiptUI);
        }

    }
}
