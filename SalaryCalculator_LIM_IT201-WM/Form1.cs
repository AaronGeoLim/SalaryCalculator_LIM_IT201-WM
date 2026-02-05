using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalaryCalculator_LIM_IT201_WM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
            txtHours.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close
            ();
        }

        private void btnCompute_Click_1(object sender, EventArgs e)
        {
            try
                {
                double hours = double.Parse(txtHours.Text);
                double rate = double.Parse(txtRate.Text);
                double salary = hours * rate;
                txtSalary.Text = salary.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for hours and rate.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}