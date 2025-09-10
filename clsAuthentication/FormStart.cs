using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Market_Management_System.clsAuthentication
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
            
        }

        private void ProgressBarLoading()
        {
            timer1.Start();
        }
        private void ShowLoginScreen()
        {
            FormLoginScreen formLoginScreen = new FormLoginScreen();
            formLoginScreen.ShowDialog();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if(progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value += 10;
            }
            else
            {
                timer1.Stop();
                ShowLoginScreen();
            }
            
        }

        private void FormStart_Load(object sender, EventArgs e)
        {
            ProgressBarLoading();

        }
    }
}
