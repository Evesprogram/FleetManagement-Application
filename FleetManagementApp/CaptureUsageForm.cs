using System;
using System.Data;
using System.Windows.Forms;

namespace FleetManagementApp
{
    public partial class CaptureUsageForm : Form
    {
        public CaptureUsageForm()
        {
            InitializeComponent();
            this.Load += CaptureUsageForm_Load;
        }

        private void CaptureUsageForm_Load(object sender, EventArgs e)
        {
            PopulateVehicles();
        }

        private void PopulateVehicles()
        {
            try
            {
                DataTable vehicles = DataAccess.GetVehicles();
                if (vehicles.Rows.Count == 0)
                {
                    MessageBox.Show("No vehicles found in the system. Please register vehicles first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                cmbVehicle.DataSource = vehicles;
                cmbVehicle.DisplayMember = "Model";
                cmbVehicle.ValueMember = "VehicleID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading vehicles: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                int vehicleId = (int)cmbVehicle.SelectedValue;
                decimal fuelUsed = decimal.Parse(txtFuelUsed.Text.Trim());
                decimal fuelCost = decimal.Parse(txtFuelCost.Text.Trim());
                int startMileage = int.Parse(txtStartMileage.Text.Trim());
                int endMileage = int.Parse(txtEndMileage.Text.Trim());
                decimal speed = decimal.Parse(txtSpeed.Text.Trim());

                DataAccess.CaptureUsage(vehicleId, fuelUsed, fuelCost, startMileage, endMileage, speed);
                MessageBox.Show("Usage data captured successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error capturing usage data: " + ex.Message, "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (cmbVehicle.SelectedValue == null)
            {
                MessageBox.Show("Please select a vehicle.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVehicle.Focus();
                return false;
            }

            if (!decimal.TryParse(txtFuelUsed.Text.Trim(), out decimal fuel) || fuel < 0)
            {
                MessageBox.Show("Please enter a valid positive number for Fuel Used.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFuelUsed.Focus();
                return false;
            }

            if (!decimal.TryParse(txtFuelCost.Text.Trim(), out decimal cost) || cost < 0)
            {
                MessageBox.Show("Please enter a valid positive number for Fuel Cost.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFuelCost.Focus();
                return false;
            }

            if (!int.TryParse(txtStartMileage.Text.Trim(), out int start) || start < 0)
            {
                MessageBox.Show("Please enter a valid positive integer for Start Mileage.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStartMileage.Focus();
                return false;
            }

            if (!int.TryParse(txtEndMileage.Text.Trim(), out int end) || end < start)
            {
                MessageBox.Show("End Mileage must be a valid integer and greater than or equal to Start Mileage.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndMileage.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSpeed.Text.Trim(), out decimal speed) || speed < 0)
            {
                MessageBox.Show("Please enter a valid positive number for Average Speed.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpeed.Focus();
                return false;
            }

            return true;
        }
    }
}
