using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Receipt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            decimal price = Convert.ToDecimal(txtPrice.Text);
            int qty = Convert.ToInt32(txtQuantity.Text);

            decimal subtotal = price * qty;
            decimal vat = subtotal * 0.12m;
            decimal total = subtotal + vat;

            lblSubtotal.Text = subtotal.ToString("n2");
            lblVat.Text = vat.ToString("n2");
            lblTotal.Text = total.ToString("n2");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPrice.Clear();
            txtQuantity.Clear();
            lblSubtotal.Text = "";
            lblVat.Text = "";
            lblTotal.Text = "";
        }
    }
}
