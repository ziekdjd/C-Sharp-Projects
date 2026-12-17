using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Selection_Structure
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIf_Click(object sender, EventArgs e)
        {
            double grade = Convert.ToDouble(txtIf.Text);

            if (grade >= 75)
            {
                MessageBox.Show("You passed!");
            }
        }

        private void btnIfElse_Click(object sender, EventArgs e)
        {
            double grade = Convert.ToDouble(txtIfElse.Text);
            if (grade >= 75)
            {
                MessageBox.Show("You passed!");
            }
            else
            {
                MessageBox.Show("You failed!");
            }
        }

        private void btnIfElseIf_Click(object sender, EventArgs e)
        {
            double grade = Convert.ToDouble(txtIfElseIf.Text);
            string letter;

            if (grade >= 90)
            {
                letter = "A";
            }
            else if (grade >= 80)
            {
                letter = "B";
            }
            else if (grade >= 70)
            {
                letter = "C";
            }
            else if (grade >= 60)
            {
                letter = "D";
            }
            else
            {
                letter = "F";
            }

            MessageBox.Show(letter);
        }
    }
}
