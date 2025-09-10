using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Market_Management_System.MainMenue;
using MarketManagementSystem;

namespace Market_Management_System.clsInvoice_UI
{
    public partial class UCInvoiceUI : UserControl
    {
        public event EventHandler GoToUCAddNewProduct;
        public event EventHandler GoToUCFindInvoice;

        public UCInvoiceUI()
        {
            InitializeComponent();

            ShowCurrentInvoiceInfos();
        }

        private void ShowCurrentInvoiceInfos()
        {
            if(FormMainMenue.CurrentInvoice == null)
            {
                return;
            }
            else
            {
                ImplementInvoiceInfos();
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            // raise the event so MainForm can handle navigation
            GoToUCAddNewProduct?.Invoke(this, EventArgs.Empty);

        }

        public void AddInvoiceItem(clsInvoiceItem item)
        {
            dgvInvoiceItems.Rows.Add(
                item.ProductID,
                item.ProductName,
                item.UnitPrice,
                item.Quantity
            );

            // Also add it to the current invoice in memory
            if (FormMainMenue.CurrentInvoice != null)
                FormMainMenue.CurrentInvoice.Items.Add(item);

            // Recalculate totals
            UpDownInvoiceTotalAmount.Value = (decimal)FormMainMenue.CurrentInvoice.TotalAmount;
            UpDownInvoiceBalance.Value = (decimal)(FormMainMenue.CurrentInvoice.TotalAmount - FormMainMenue.CurrentInvoice.PaidAmount);
        }


        public void DeleteInvoiceItem(int productID)
        {
            // Remove from the in-memory list
            FormMainMenue.CurrentInvoice?.Items.RemoveAll(i => i.ProductID == productID);

            // Remove from the grid
            foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
            {
                if (row.IsNewRow) continue;
                if (int.Parse(row.Cells["ID"].Value.ToString()) == productID)
                {
                    dgvInvoiceItems.Rows.Remove(row);
                    break;
                }
            }

            // Recalculate totals
            if (FormMainMenue.CurrentInvoice != null)
            {
                UpDownInvoiceTotalAmount.Value = (decimal)FormMainMenue.CurrentInvoice.TotalAmount;
                UpDownInvoiceBalance.Value = (decimal)(FormMainMenue.CurrentInvoice.TotalAmount - FormMainMenue.CurrentInvoice.PaidAmount);
            }
        }


        private void AddExistedItems()
        {
                dgvInvoiceItems.Rows.Clear();
            foreach(clsInvoiceItem Item in FormMainMenue.CurrentInvoice.Items)
            {
                dgvInvoiceItems.Rows.Add
                    (
                       Item.ProductID.ToString(),
                       Item.ProductName,
                       Item.UnitPrice.ToString(),
                       Item.Quantity.ToString()
                    );
            }
        }
        private void ImplementInvoiceInfos()
        {
            lblInvoiceID.Text = FormMainMenue.CurrentInvoice.InvoiceID.ToString();
            txtEmployeeID.Text = FormMainMenue.CurrentInvoice.EmployeeID.ToString();
            txtCustomerID.Text = FormMainMenue.CurrentInvoice.CustomerID.ToString();
            dateInvoice.Text = FormMainMenue.CurrentInvoice.Date.ToString();
            UpDownInvoiceTotalAmount.Value = (decimal)(FormMainMenue.CurrentInvoice.TotalAmount);
            UpDownInvoicePaidAmount.Value = (decimal)(FormMainMenue.CurrentInvoice.PaidAmount);
            UpDownInvoiceBalance.Value = (decimal)(FormMainMenue.CurrentInvoice.Balance);
            AddExistedItems();
        }
        List<clsInvoiceItem> GetInvoiceItemsFromGrid()
        {
            List<clsInvoiceItem> items = new List<clsInvoiceItem>();

            foreach (DataGridViewRow row in dgvInvoiceItems.Rows)
            {
                // skip the new row
                if (row.IsNewRow) continue;

                clsInvoiceItem item = new clsInvoiceItem
                (
                    int.Parse(row.Cells["ID"].Value.ToString()),
                     row.Cells["ProductName"].Value?.ToString(),
                    double.Parse(row.Cells["Price"].Value.ToString()),
                     int.Parse(row.Cells["Quantity"].Value.ToString())
                );

                items.Add(item);
            }

            return items;
        }
        private clsInvoice GetCurrentInvoiceInfos()
        {
            return new clsInvoice
                (
                   int.Parse(lblInvoiceID.Text),
                   int.Parse(txtCustomerID.Text),
                   int.Parse(txtEmployeeID.Text),
                   dateInvoice.Value,
                   GetInvoiceItemsFromGrid(),
                   (int)(UpDownInvoicePaidAmount.Value)
                );
        }
        private void UCInvoiceUI_Load(object sender, EventArgs e)
        {
            
        }

        private void btnFindInvoice_Click(object sender, EventArgs e)
        {
            GoToUCFindInvoice?.Invoke(this, EventArgs.Empty);
        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            clsInvoice.Update(GetCurrentInvoiceInfos());
        }

        private void ResetAllControls()
        {
            FormMainMenue.CurrentInvoice = null;
            lblInvoiceID.Text = string.Empty;
            txtCustomerID.Clear();
            txtCustomerID.Focus();
            txtEmployeeID.Clear();
            dateInvoice.Value = DateTime.Now;
            UpDownInvoiceTotalAmount.Value = 0;
            UpDownInvoicePaidAmount.Value = 0;
            UpDownInvoiceBalance.Value = 0;
            dgvInvoiceItems.Rows.Clear();

        }
        private void btnResetInvoice_Click(object sender, EventArgs e)
        {
            ResetAllControls();
        }


        private void btnNewInvoice_Click(object sender, EventArgs e)
        {
            ResetAllControls();
            FormMainMenue.CurrentInvoice = new clsInvoice(
                clsInvoice.GetNextID(),
                int.Parse(txtCustomerID.Text = "0"),
                int.Parse(txtEmployeeID.Text = "0"),
                dateInvoice.Value,
                GetInvoiceItemsFromGrid(),
                (double)UpDownInvoicePaidAmount.Value
                );

            clsInvoice.AddNew( FormMainMenue.CurrentInvoice );
            ImplementInvoiceInfos();

            MessageBox.Show("Please Implement Invoice and Save it .","Information",
                MessageBoxButtons.OK, MessageBoxIcon.Information );
        }

        private void btnDeleteInvoice_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("You Are Sure You Want To Delete This Invoice","Wanring",
                MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
            {
                if(clsInvoice.Delete(FormMainMenue.CurrentInvoice.InvoiceID))
                {
                    MessageBox.Show("Deleted Successfuly", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetAllControls();
                }
                else
                {
                    MessageBox.Show("Something went Wrong.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }

        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceItems.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvInvoiceItems.SelectedRows[0];

                int productID = int.Parse(row.Cells["ID"].Value.ToString());

                DeleteInvoiceItem(productID);
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
