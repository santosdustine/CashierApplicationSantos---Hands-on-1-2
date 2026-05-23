using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplicationSantos
{
    public partial class frmLoginAccount : Form
    {
        // Hardcoded cashier credentials
        private Cashier cashier = new Cashier("Dustine Santos", "Cashier", "Cashier1", "password123");

        public frmLoginAccount()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string enteredUsername = txtUsername.Text;
            string enteredPassword = txtPassword.Text;

            if (cashier.validateLogin(enteredUsername, enteredPassword))
            {
                // Show welcome message with full name and department
                MessageBox.Show("Welcome " + cashier.getFullName() + " of " + cashier.getDepartment(),
                    "", MessageBoxButtons.OK, MessageBoxIcon.None);

                // Close login form and open main form
                frmPurchaseDiscountedItem mainForm = new frmPurchaseDiscountedItem();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }
    }
}
