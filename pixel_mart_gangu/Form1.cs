using Return_Management;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace pixel_mart_gangu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dgvReturns_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCalculateCharges_Click(object sender, EventArgs e)
        {
            int lateDays = 0;
            double lateFee = 0;
            double damageFee = 0;

            if (dtpReturnDate.Value > dtpDueDate.Value)
            {
                lateDays = (dtpReturnDate.Value - dtpDueDate.Value).Days;
            }

            lateFee = lateDays * 500;

            damageFee = 1000;

            double totalCharge = lateFee + damageFee;

            txtLateDays.Text = lateDays.ToString();
            txtLateFee.Text = lateFee.ToString();
            txtDamageFee.Text = damageFee.ToString();
            txtTotalCharge.Text = totalCharge.ToString();
        }

        private void btnSaveReturn_Click(object sender, EventArgs e)
        {
            dgvReturns.Rows.Add(
                cmbRentalID.Text,
                txtCustomerName.Text,
                dtpDueDate.Text,
                dtpReturnDate.Text,
                txtLateDays.Text,
                txtLateFee.Text,
                txtDamageFee.Text,
                txtTotalCharge.Text
            );

            MessageBox.Show("Return Saved Successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReturnID.Clear();

            cmbRentalID.SelectedIndex = -1;

            txtCustomerName.Clear();
            txtItemName.Clear();

            dtpDueDate.Value = DateTime.Now;
            dtpReturnDate.Value = DateTime.Now;

            txtLateDays.Clear();
            txtLateFee.Clear();
            txtDamageFee.Clear();
            txtTotalCharge.Clear();
        }

        private void btnConnectDB_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection.con.Open();

                MessageBox.Show(
                    "Database Connected Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DBConnection.con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
