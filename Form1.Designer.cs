namespace RideCostCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.TextBox txtDistance;

        private System.Windows.Forms.Label lblRideType;
        private System.Windows.Forms.ComboBox cmbRideType;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.Label lblResult;

        private void InitializeComponent()
        {
            this.lblDistance =
                new System.Windows.Forms.Label();

            this.txtDistance =
                new System.Windows.Forms.TextBox();

            this.lblRideType =
                new System.Windows.Forms.Label();

            this.cmbRideType =
                new System.Windows.Forms.ComboBox();

            this.btnCalculate =
                new System.Windows.Forms.Button();

            this.btnClear =
                new System.Windows.Forms.Button();

            this.lblResult =
                new System.Windows.Forms.Label();

            // Distance Label

            this.lblDistance.Text =
                "Distance (km)";

            this.lblDistance.Location =
                new System.Drawing.Point(30, 30);

            // Distance TextBox

            this.txtDistance.Location =
                new System.Drawing.Point(150, 30);

            // Ride Type Label

            this.lblRideType.Text =
                "Ride Type";

            this.lblRideType.Location =
                new System.Drawing.Point(30, 70);

            // Ride Type ComboBox

            this.cmbRideType.Location =
                new System.Drawing.Point(150, 70);

            // Calculate Button

            this.btnCalculate.Text =
                "Calculate";

            this.btnCalculate.Location =
                new System.Drawing.Point(30, 120);

            this.btnCalculate.Click +=
                new System.EventHandler(
                    this.btnCalculate_Click);

            // Clear Button

            this.btnClear.Text =
                "Clear";

            this.btnClear.Location =
                new System.Drawing.Point(150, 120);

            this.btnClear.Click +=
                new System.EventHandler(
                    this.btnClear_Click);

            // Result Label

            this.lblResult.Location =
                new System.Drawing.Point(30, 180);

            this.lblResult.AutoSize = true;

            // Form

            this.Controls.Add(this.lblDistance);
            this.Controls.Add(this.txtDistance);

            this.Controls.Add(this.lblRideType);
            this.Controls.Add(this.cmbRideType);

            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnClear);

            this.Controls.Add(this.lblResult);

            this.Text = "Ride Cost Calculator";
        }
    }
}