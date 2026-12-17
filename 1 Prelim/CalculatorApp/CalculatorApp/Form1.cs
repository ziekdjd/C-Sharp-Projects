using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNumber1.Text, out double number1) && double.TryParse(txtNumber2.Text, out double number2))
            {
                double result = number1 + number2;
                lblResult.Text = $"Result: {result}";
            }
            else
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtNumber1.Text, out double number1) && double.TryParse(txtNumber2.Text, out double number2))
            {
                double result = number1 - number2;
                lblResult.Text = $"Result: {result}";
            }
            else
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }
    }
}
