using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CashierApplicationSantos
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem discountedItem;

        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtItem.Text;
                double price = Convert.ToDouble(txtPrice.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);
                double discount = Convert.ToDouble(txtDiscount.Text);

                discountedItem = new DiscountedItem(name, price, quantity, discount);

                double total = discountedItem.getTotalPrice();
                lblTotalValue.Text = "₱ " + total.ToString("F2");

                txtPayment.Text = "";
                lblChangeValue.Text = "₱ 0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter valid values.\n" + ex.Message,
                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (discountedItem == null)
                {
                    MessageBox.Show("Please compute the total amount first.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double payment = Convert.ToDouble(txtPayment.Text);
                discountedItem.setPayment(payment);

                double change = discountedItem.getChange();

                if (change < 0)
                {
                    MessageBox.Show("Insufficient payment amount.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lblChangeValue.Text = "₱ " + change.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter a valid payment amount.\n" + ex.Message,
                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLoginAccount loginForm = new frmLoginAccount();
            loginForm.Show();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
