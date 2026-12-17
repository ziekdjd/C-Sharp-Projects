using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Purchased_Discount
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void amount_TextChanged(object sender, EventArgs e) 
        {
            if (!decimal.TryParse(amt.Text, out decimal amount))
            {
                dscnt.Text = "0.00";
                nt.Text = "0.00";
                return;
            }

            decimal rate;

            if (amount >= 5000)
            {
                rate = 0.2m;
            }
            else if (amount >= 1000)
            {
                rate = 0.1m;
            }
            else
            {
                rate = 0.05m;
            }

            decimal discount = amount * rate;
            decimal net = amount - discount;

            dscnt.Text = discount.ToString("N2");
            nt.Text = net.ToString("N2");
        }
    }
}
