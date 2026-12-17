using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOperation(object sender, EventArgs e)
        {
            if (double.TryParse(txtNum1.Text, out double num1) && double.TryParse(txtNum2.Text, out double num2))
            {
                double result = 0;

                //identify which button was clicked and perform the corresponding operation

                Button btn = sender as Button;
                if (btn != null)
                {
                    if (btn.Name == "btnAdd")
                    {
                        result = num1 + num2;
                        txtResult.Text = result.ToString();
                    }
                    else if (btn.Name == "btnSubtract")
                    {
                        result = num1 - num2;
                        txtResult.Text = result.ToString();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }
    }
}
