using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarketManagementSystem
{
    public partial class FormAddNewEmployee : Form
    {
        public FormAddNewEmployee()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;

                Control nextControl = this.GetNextControl((Control)sender, true);
                if (nextControl != null)
                    nextControl.Focus();
            }
        }


        private string GetEmployeeName()
        {
            return txtEmpFName.Text + " " + txtEmpLName.Text;
        }
        private bool CheckEmployeeInformation()
        {
            if(txtEmpFName.Text == "")
            {
                MessageBox.Show("You Missed First Name .","Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(txtEmpLName.Text == "")
            {
                MessageBox.Show("You Missed Last Name .", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(txtEmpUserName.Text == "")
            {
                MessageBox.Show("You Missed UserName .", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(txtEmpPassword.Text == "" || 
                txtEmpPassword.Text != txtEmpConfirmePassWord.Text)
            {
                MessageBox.Show("You Missed PassWord .", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(cbEmployeeRole.ToString() == "SelectRole")
            {
                MessageBox.Show("You Missed Role .", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private clsEmployee GetEmployee()
        {
            if (CheckEmployeeInformation())
            {
                return new clsEmployee
                (
                     clsEmployee.GetNextID(),
                     GetEmployeeName(),
                     cbEmployeeRole.Text,
                     2000,
                     txtEmpUserName.Text,
                     txtEmpPassword.Text
                );
            }
            else
                return null;
        }
        private void ClearBoxes()
        {
            txtEmpFName.Clear();
            txtEmpLName.Clear();
            txtEmpUserName.Clear();
            txtEmpPassword.Clear();
            txtEmpConfirmePassWord.Clear();
            cbEmployeeRole.SelectedIndex = 0;
            txtEmpFName.Focus();   
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (GetEmployee() == null)
            {
                MessageBox.Show("Something went wrong", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(clsEmployee.AddNew(GetEmployee()))
            {
                MessageBox.Show("Done Successfuly","Confirmation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearBoxes();
            }
            else
            {
                MessageBox.Show("Something went wrong", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
