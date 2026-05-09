using System;
using System.Data;
using System.Windows.Forms;

namespace FleetManagementApp
{
    public partial class AddVehicleForm : Form
    {
        public AddVehicleForm()
        {
            InitializeComponent();
            this.Load += AddVehicleForm_Load;
        }

        private void AddVehicleForm_Load(object sender, EventArgs e)
        {
            PopulateDrivers();
        }

        private void PopulateDrivers()
        {
            try
            {
                DataTable drivers = DataAccess.GetDrivers();
                if (drivers.Rows.Count == 0)
                {
                    MessageBox.Show("No drivers found in the system. Please add drivers first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                cmbDriver.DataSource = drivers;
                cmbDriver.DisplayMember = "DriverName";
                cmbDriver.ValueMember = "DriverID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading drivers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                int vehicleId = int.Parse(txtVehicleID.Text.Trim());
                string model = txtModel.Text.Trim();
                int driverId = (int)cmbDriver.SelectedValue;

                DataAccess.AddVehicle(vehicleId, model, driverId);
                MessageBox.Show("Vehicle registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding vehicle: " + ex.Message, "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtVehicleID.Text))
            {
                MessageBox.Show("Vehicle ID is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleID.Focus();
                return false;
            }

            if (!int.TryParse(txtVehicleID.Text.Trim(), out _))
            {
                MessageBox.Show("Vehicle ID must be a valid numeric identifier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Vehicle Model is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtModel.Focus();
                return false;
            }

            if (cmbDriver.SelectedValue == null)
            {
                MessageBox.Show("Please select an assigned driver.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDriver.Focus();
                return false;
            }

            return true;
        }
    }
}
