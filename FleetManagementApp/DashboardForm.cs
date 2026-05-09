using System;
using System.Drawing;
using System.Windows.Forms;

namespace FleetManagementApp
{
    public partial class DashboardForm : Form
    {
        private Button currentBtn;
        private Control activeControl;

        public DashboardForm()
        {
            InitializeComponent();
            SetupUI();
            // Default to Dashboard on load
            ShowDashboard();
        }

        private void SetupUI()
        {
            // Apply theme to sidebar buttons
            btnDashboard.Text = Icons.Dashboard + "  Dashboard";
            btnVehicles.Text = Icons.Vehicles + "  Vehicles";
            btnDrivers.Text = Icons.Drivers + "  Drivers";
            btnFuel.Text = Icons.Fuel + "  Fuel Management";
            btnMaintenance.Text = Icons.Maintenance + "  Maintenance";
            btnTrips.Text = Icons.Trips + "  Trips";
            btnReports.Text = Icons.Reports + "  Reports";
            btnSettings.Text = Icons.Settings + "  Settings";

            // Add Logout button at bottom
            Button btnLogout = new Button
            {
                Text = Icons.Logout + "  Logout",
                Dock = DockStyle.Bottom,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand,
                Name = "btnLogout"
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => Application.Exit();
            pnlSidebar.Controls.Add(btnLogout);

            // Set welcome label
            lblUserWelcome.Text = Icons.Drivers + " Welcome, Admin";
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null && btnSender is Button btn)
            {
                if (currentBtn != btn)
                {
                    DisableButton();
                    currentBtn = btn;
                    ThemeHelper.ApplyButtonTheme(btn, true);
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn && btn.Name != "btnLogout")
                {
                    ThemeHelper.ApplyButtonTheme(btn, false);
                }
            }
        }

        private void ShowDashboard()
        {
            ActivateButton(btnDashboard);
            lblMainTitle.Text = "Dashboard";
            lblSubTitle.Text = "Overview of your fleet operations";
            
            if (activeControl != null) pnlMainContent.Controls.Remove(activeControl);
            
            HomeDashboardControl home = new HomeDashboardControl();
            activeControl = home;
            pnlMainContent.Controls.Add(home);
            home.BringToFront();
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeControl != null)
                pnlMainContent.Controls.Remove(activeControl);
            
            ActivateButton(btnSender);
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.pnlMainContent.Controls.Add(childForm);
            this.pnlMainContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            activeControl = childForm;
            lblMainTitle.Text = childForm.Text;
            lblSubTitle.Text = "Manage your " + childForm.Text.ToLower();
        }

        private void Navigation_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string name = btn.Name;

            switch (name)
            {
                case "btnDashboard":
                    ShowDashboard();
                    break;
                case "btnVehicles":
                    OpenChildForm(new AddVehicleForm(), sender);
                    break;
                case "btnFuel":
                    OpenChildForm(new CaptureUsageForm(), sender);
                    break;
                case "btnReports":
                    OpenChildForm(new DisplayReportForm(), sender);
                    break;
                case "btnMaintenance":
                    OpenChildForm(new MaintenanceForm(), sender);
                    break;
                case "btnTrips":
                    OpenChildForm(new TripsForm(), sender);
                    break;
                case "btnSettings":
                    OpenChildForm(new SettingsForm(), sender);
                    break;
                case "btnDrivers":
                    OpenChildForm(new DriversForm(), sender);
                    break;
            }
        }
    }
}
