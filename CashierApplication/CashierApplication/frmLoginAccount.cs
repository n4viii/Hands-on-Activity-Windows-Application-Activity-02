using System;
using System.Windows.Forms;
using UserAccountNamespace; 

namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        private Cashier activeCashier = new Cashier("Ivan Caparros", "Finance", "cashier101", "password123");

        public frmLoginAccount()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string inputUser = txtUsername.Text;
            string inputPass = txtPassword.Text;

            if (activeCashier.validateLogin(inputUser, inputPass))
            {
                // Successful login
                MessageBox.Show($"Welcome {activeCashier.getFullName()} of {activeCashier.getDepartment()}",
                                "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                frmPurchaseDiscountedItem purchaseForm = new frmPurchaseDiscountedItem();

                // Show as modal dialog so we can track when it closes
                purchaseForm.ShowDialog();

                if (purchaseForm.Tag != null && purchaseForm.Tag.ToString() == "Logout")
                {
                    // Clear inputs and show login again
                    txtUsername.Clear();
                    txtPassword.Clear();
                    this.Show();
                }
                else
                {
                    // Close application entirely if not logging out
                    this.Close();
                }
            }
            else
            {
                // Failed login
                MessageBox.Show("Invalid username or password.", "Login Failed",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}