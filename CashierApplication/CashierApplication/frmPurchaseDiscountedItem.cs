using System;
using System.Diagnostics; // Added for opening the Calculator
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem currentItem;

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
                double discount = Convert.ToDouble(txtDiscount.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);

                currentItem = new DiscountedItem(name, price, quantity, discount);
                double total = currentItem.getTotalPrice();
                lblTotalAmount.Text = total.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please make sure Price, Discount, and Quantity contain valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentItem == null)
                {
                    MessageBox.Show("Please compute the total amount first.", "Process Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                double payment = Convert.ToDouble(txtPayment.Text);
                currentItem.setPayment(payment);
                double change = currentItem.getChange();

                if (change < 0)
                {
                    MessageBox.Show("Insufficient payment amount.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblChange.Text = "0.00";
                }
                else
                {
                    lblChange.Text = change.ToString("F2");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid amount for payment.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- MenuStrip Events ---

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Tag = "Logout";
            this.Close();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}