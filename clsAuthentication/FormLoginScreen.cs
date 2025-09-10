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

namespace Market_Management_System.clsAuthentication
{
    public partial class FormLoginScreen : Form
    {
        public FormLoginScreen()
        {
            InitializeComponent();
        }

        private void TempLogin()
        {
            txtUserName.Text = "mohamedben";
            txtPassword.Text = "000000";
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
        private bool Login()
        {
            clsGlobal.CurrentEmployee = clsEmployee.Find(txtUserName.Text, txtPassword.Text);

            if(clsGlobal.CurrentEmployee != null )
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void FormLoginScreen_Load(object sender, EventArgs e)
        {
            // Temprory Login()
            TempLogin();
        }
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            FormAddNewEmployee formAddNewEmployee = new FormAddNewEmployee();
            formAddNewEmployee.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(Login())
            {
                MessageBox.Show("Login Successfuly","Confirmation",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormMainMenue formMainMenue = new FormMainMenue();
                formMainMenue.ShowDialog();
            }
            else
            {
                MessageBox.Show("Something went wrong","Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
