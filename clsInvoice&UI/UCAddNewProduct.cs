using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MarketManagementSystem;

namespace Market_Management_System.clsInvoice_UI
{
    public partial class UCAddNewProduct : UserControl
    {
        public event EventHandler GoBackToUCInvoiceUI;
        public event Action<clsInvoiceItem> ProductAdded;

        public UCAddNewProduct()
        {
            InitializeComponent();
        }
        
        private clsProduct CurrentProduct = null;

        private void AddProductItem()
        {
            clsInvoiceItem Item = GetProductInfo();
            ProductAdded?.Invoke(Item);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddProductItem();
            // raise the event so MainForm can handle navigation
            GoBackToUCInvoiceUI?.Invoke(this, EventArgs.Empty);

        }

        private void ImplementCurrentProduct()
        {
            txtProductID.Text = CurrentProduct.ID.ToString();
            txtProductName.Text = CurrentProduct.Name.ToString();
            UpDwProductUnitPrice.Value = CurrentProduct.SellingPrice;
            UpDwProductQuantity.Value = CurrentProduct.StockQuantity;
        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            CurrentProduct = clsProduct.Find(int.Parse(txtProductID.Text));
            if (CurrentProduct == null)
            {
                MessageBox.Show("Something Went Wrong", "Error");
                return;
            }
            ImplementCurrentProduct();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void UpDownInvoicePaidAmount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void UpDownInvoiceTotalAmount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtProductID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void UCAddNewProduct_Load(object sender, EventArgs e)
        {

        }

        private clsInvoiceItem GetProductInfo()
        {
            // Create a temporary product
            return new clsInvoiceItem(
            int.Parse(txtProductID.Text),
            txtProductName.Text,
            double.Parse(UpDwProductUnitPrice.Text),
            int.Parse(UpDwProductQuantity.Text)
            );
        }


    }
}
