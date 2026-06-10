using System;
using System.Windows.Forms;

namespace RideCostCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Add ride options when form loads
            cmbRideType.Items.Add("Direct");
            cmbRideType.Items.Add("Pool");
        }

        /*
            Calculate button click event

            Reads user input
            Validates data
            Calculates fare
            Displays result
        */

        private void btnCalculate_Click(
            object sender,
            EventArgs e)
        {
            // Check if distance field is empty

            if (txtDistance.Text == "")
            {
                MessageBox.Show(
                    "Please enter a distance.");

                return;
            }

            // Check if ride type is selected

            if (cmbRideType.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a ride type.");

                return;
            }

            try
            {
                // Convert distance to number

                double distance =
                    Convert.ToDouble(
                        txtDistance.Text);

                // Ensure distance is positive

                if (distance <= 0)
                {
                    MessageBox.Show(
                        "Distance must be greater than zero.");

                    return;
                }

                // Create Ride object

                Ride ride = new Ride();

                ride.Distance = distance;

                ride.RideType =
                    cmbRideType.SelectedItem.ToString();

                // Calculate fare

                double totalFare =
                    ride.CalculateFare();

                // Display result

                lblResult.Text =
                    "Total Fare: $" +
                    totalFare.ToString("0.00");
            }
            catch
            {
                MessageBox.Show(
                    "Please enter a valid number.");
            }
        }

        /*
            Clear button

            Resets all controls
        */

        private void btnClear_Click(
            object sender,
            EventArgs e)
        {
            txtDistance.Text = "";

            cmbRideType.SelectedIndex = -1;

            lblResult.Text = "";
        }
    }
}