using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuelList
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private readonly string[] fuelTypes = { "E10", "95 Octane", "Diesel", "Regular" };
        private readonly decimal[] fuelRates = { 1.65m, 2.01m, 2.50m, 1.85m };
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFuelType.Items.Clear();
            cmbFuelType.Items.AddRange(fuelTypes);
            cmbFuelType.SelectedIndex = 0;
            rdLoyalNo.Checked = true;

        }
        private decimal GetSelectedRate()
        {
            int i = cmbFuelType.SelectedIndex;
            if (i < 0) throw new InvalidOperationException("Please select a fuel type.");
            return fuelRates[i];
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1) Validate selection
            int i = cmbFuelType.SelectedIndex;
            if (i < 0)
            {
                MessageBox.Show("Please select a fuel type.");
                return;
            }

            // 2) Validate quantity
            if (!decimal.TryParse(txtQuantity.Text, out decimal qty))
            {
                MessageBox.Show("Please enter a valid quantity (number).");
                return;
            }

            if (qty <= 1)
            {
                MessageBox.Show("Quantity must be greater than 1.");
                return;
            }

            // 3) Get rate from parallel array
            decimal rate = fuelRates[i];

            // 4) Loyalty discount (4 cents)
            if (rdLoyalYes.Checked)
                rate -= 0.04m;

            // 5) Calculations
            decimal total = rate * qty;          // gross / total
            decimal gst = total * 0.10m;         // 10% GST
            decimal bill = total + gst;          // total + gst

            // 6) Round to 2 decimals
            total = Math.Round(total, 2);
            gst = Math.Round(gst, 2);
            bill = Math.Round(bill, 2);

            // 7) Display (separate lines)
            lblTotal.Text = $"Total Amount: {total:0.00}";
            lblGST.Text = $"GST Amount: {gst:0.00}";
            lblBill.Text = $"Bill Amount: {bill:0.00}";
        
    }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
