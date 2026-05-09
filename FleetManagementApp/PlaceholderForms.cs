using System.Windows.Forms;
using System.Drawing;
using System;

namespace FleetManagementApp
{
    public class MaintenanceForm : Form
    {
        public MaintenanceForm()
        {
            this.Text = "Maintenance";
            this.BackColor = Color.FromArgb(240, 242, 245);
            InitializeMaintenanceUI();
        }

        private void InitializeMaintenanceUI()
        {
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 10, 20, 10) };
            Label lblTitle = new Label { 
                Text = Icons.Maintenance + " Maintenance Schedules", 
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            pnlHeader.Controls.Add(lblTitle);

            DataGridView dgv = new DataGridView {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                RowHeadersVisible = false
            };
            dgv.Columns.Add("Vehicle", "Vehicle");
            dgv.Columns.Add("Task", "Maintenance Task");
            dgv.Columns.Add("DueDate", "Due Date");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("MH-12-AB-1234", "Oil Change", "2025-05-24", "Upcoming");
            dgv.Rows.Add("MH-12-CD-5678", "Brake Inspection", "2025-05-25", "Critical");
            dgv.Rows.Add("MH-12-EF-9012", "Tire Rotation", "2025-05-26", "Upcoming");

            this.Controls.Add(dgv);
            this.Controls.Add(pnlHeader);
        }
    }

    public class TripsForm : Form
    {
        public TripsForm()
        {
            this.Text = "Trips";
            this.BackColor = Color.FromArgb(240, 242, 245);
            InitializeTripsUI();
        }

        private void InitializeTripsUI()
        {
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 10, 20, 10) };
            Label lblTitle = new Label { 
                Text = Icons.Trips + " Trip Management", 
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            pnlHeader.Controls.Add(lblTitle);

            DataGridView dgv = new DataGridView {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                RowHeadersVisible = false
            };
            dgv.Columns.Add("TripID", "Trip ID");
            dgv.Columns.Add("Vehicle", "Vehicle");
            dgv.Columns.Add("Driver", "Driver");
            dgv.Columns.Add("Destination", "Destination");
            dgv.Columns.Add("Status", "Status");

            dgv.Rows.Add("TRP-001", "MH-12-AB-1234", "John Doe", "Johannesburg", "In Progress");
            dgv.Rows.Add("TRP-002", "MH-12-CD-5678", "Jane Smith", "Cape Town", "Completed");

            this.Controls.Add(dgv);
            this.Controls.Add(pnlHeader);
        }
    }

    public class SettingsForm : Form
    {
        public SettingsForm()
        {
            this.Text = "Settings";
            this.BackColor = Color.FromArgb(240, 242, 245);
            InitializeSettingsUI();
        }

        private void InitializeSettingsUI()
        {
            FlowLayoutPanel pnl = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            
            pnl.Controls.Add(new Label { Text = Icons.Settings + " Application Settings", Font = new Font("Segoe UI", 18, FontStyle.Bold), Width = 500, Margin = new Padding(0,0,0,20) });
            
            pnl.Controls.Add(CreateSettingItem("Company Name", "Fleet Solutions Ltd."));
            pnl.Controls.Add(CreateSettingItem("Currency Symbol", "R (ZAR)"));
            pnl.Controls.Add(CreateSettingItem("System Email", "admin@fleetsolutions.com"));

            Button btnSave = new Button { 
                Text = "Save Settings", 
                BackColor = ThemeHelper.AccentColor, 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Height = 40, Width = 150,
                Margin = new Padding(0, 20, 0, 0)
            };
            pnl.Controls.Add(btnSave);

            this.Controls.Add(pnl);
        }

        private Panel CreateSettingItem(string label, string value)
        {
            Panel p = new Panel { Width = 400, Height = 60 };
            p.Controls.Add(new Label { Text = label, Location = new Point(0, 5), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            p.Controls.Add(new TextBox { Text = value, Location = new Point(0, 25), Width = 380 });
            return p;
        }
    }
}
