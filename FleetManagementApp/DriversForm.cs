using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FleetManagementApp
{
    public partial class DriversForm : Form
    {
        private DataGridView dgvDrivers;
        private TextBox txtDriverID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private int selectedDriverID = -1;

        public DriversForm()
        {
            this.Text = "Drivers";
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Size = new System.Drawing.Size(1000, 650);
            InitializeDriversUI();
            LoadDriversData();
        }

        private void InitializeDriversUI()
        {
            // Main container
            Panel pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(240, 242, 245) };

            // Header Panel
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 10, 20, 10), BackColor = Color.White };
            Label lblTitle = new Label { 
                Text = Icons.Drivers + " Driver Management", 
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15),
                ForeColor = ThemeHelper.TextColor
            };
            pnlHeader.Controls.Add(lblTitle);

            // Form Panel (Input Fields)
            Panel pnlForm = new Panel { Dock = DockStyle.Top, Height = 140, Padding = new Padding(20), BackColor = Color.White };
            
            int yPos = 10;
            pnlForm.Controls.Add(CreateLabel("Driver ID:", 10, yPos));
            txtDriverID = CreateTextBox(120, yPos, 100, true);
            pnlForm.Controls.Add(txtDriverID);

            pnlForm.Controls.Add(CreateLabel("First Name:", 250, yPos));
            txtFirstName = CreateTextBox(350, yPos, 150, false);
            pnlForm.Controls.Add(txtFirstName);

            pnlForm.Controls.Add(CreateLabel("Last Name:", 550, yPos));
            txtLastName = CreateTextBox(650, yPos, 150, false);
            pnlForm.Controls.Add(txtLastName);

            yPos += 50;
            btnAdd = CreateButton("➕ Add Driver", 10, yPos, 100);
            btnAdd.Click += BtnAdd_Click;
            pnlForm.Controls.Add(btnAdd);

            btnEdit = CreateButton("✏️ Edit", 120, yPos, 80);
            btnEdit.Click += BtnEdit_Click;
            pnlForm.Controls.Add(btnEdit);

            btnDelete = CreateButton("🗑️ Delete", 210, yPos, 80);
            btnDelete.Click += BtnDelete_Click;
            pnlForm.Controls.Add(btnDelete);

            btnRefresh = CreateButton("🔄 Refresh", 300, yPos, 80);
            btnRefresh.Click += BtnRefresh_Click;
            pnlForm.Controls.Add(btnRefresh);

            // DataGridView
            dgvDrivers = new DataGridView {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                RowHeadersVisible = false,
                AllowUserToAddRows = false
            };
            dgvDrivers.CellClick += DgvDrivers_CellClick;

            pnlMain.Controls.Add(dgvDrivers);
            pnlMain.Controls.Add(pnlForm);
            pnlMain.Controls.Add(pnlHeader);

            this.Controls.Add(pnlMain);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label { 
                Text = text, 
                Location = new Point(x, y), 
                AutoSize = true, 
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ThemeHelper.TextColor
            };
        }

        private TextBox CreateTextBox(int x, int y, int width, bool readOnly)
        {
            return new TextBox { 
                Location = new Point(x, y), 
                Size = new Size(width, 25), 
                ReadOnly = readOnly,
                Font = new Font("Segoe UI", 9)
            };
        }

        private Button CreateButton(string text, int x, int y, int width)
        {
            Button btn = new Button {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35),
                BackColor = ThemeHelper.AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void LoadDriversData()
        {
            try
            {
                DataTable dt = DataAccess.GetDrivers();
                dgvDrivers.DataSource = dt;
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading drivers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDrivers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDrivers.Rows[e.RowIndex];
                selectedDriverID = Convert.ToInt32(row.Cells["DriverID"].Value);
                txtDriverID.Text = selectedDriverID.ToString();
                
                string fullName = row.Cells["DriverName"].Value.ToString();
                string[] names = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                
                txtFirstName.Text = names.Length > 0 ? names[0] : "";
                txtLastName.Text = names.Length > 1 ? names[1] : "";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                int driverId = int.Parse(txtDriverID.Text);
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();

                DataAccess.AddDriver(driverId, firstName, lastName);
                MessageBox.Show("Driver added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDriversData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding driver: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedDriverID == -1)
            {
                MessageBox.Show("Please select a driver to edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();

                DataAccess.UpdateDriver(selectedDriverID, firstName, lastName);
                MessageBox.Show("Driver updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDriversData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating driver: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDriverID == -1)
            {
                MessageBox.Show("Please select a driver to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this driver?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    DataAccess.DeleteDriver(selectedDriverID);
                    MessageBox.Show("Driver deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDriversData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting driver: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDriversData();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtDriverID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            selectedDriverID = -1;
        }
    }
}
