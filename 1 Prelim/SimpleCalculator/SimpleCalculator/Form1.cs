using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sum = int.Parse(textBox1.Text) + int.Parse(textBox2.Text);
            textBox3.Text = sum.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int difference = int.Parse(textBox1.Text) - int.Parse(textBox2.Text);
            textBox3.Text = difference.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int product = int.Parse(textBox1.Text) * int.Parse(textBox2.Text);
            textBox3.Text = product.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int quotient = int.Parse(textBox1.Text) / int.Parse(textBox2.Text);
            textBox3.Text = quotient.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }
    }
}
