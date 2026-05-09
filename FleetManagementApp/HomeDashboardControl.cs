using System;
using System.Drawing;
using System.Windows.Forms;

namespace FleetManagementApp
{
    public partial class HomeDashboardControl : UserControl
    {
        public HomeDashboardControl()
        {
            InitializeComponent();
            SetupDashboard();
        }

        private void SetupDashboard()
        {
            this.BackColor = ThemeHelper.BackgroundColor;
            this.Dock = DockStyle.Fill;
            this.AutoScroll = true;

            // Header Section
            Panel pnlWelcome = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(20) };
            Label lblWelcome = new Label { 
                Text = "Welcome back, Admin User!", 
                Font = new Font("Segoe UI", 20, FontStyle.Bold), 
                ForeColor = ThemeHelper.TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            Label lblSub = new Label { 
                Text = "Here's what's happening with your fleet today.", 
                Font = new Font("Segoe UI", 11), 
                ForeColor = ThemeHelper.SecondaryTextColor,
                AutoSize = true,
                Location = new Point(23, 60)
            };
            pnlWelcome.Controls.AddRange(new Control[] { lblWelcome, lblSub });

            // Date/Time Display
            Label lblDate = new Label {
                Text = DateTime.Now.ToString("MMMM dd, yyyy\ndddd, HH:mm tt"),
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeHelper.SecondaryTextColor,
                TextAlign = ContentAlignment.TopRight,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(this.Width - 200, 25)
            };
            pnlWelcome.Controls.Add(lblDate);

            // Stats Row
            FlowLayoutPanel pnlStats = new FlowLayoutPanel { 
                Dock = DockStyle.Top, 
                Height = 180, 
                Padding = new Padding(15),
                WrapContents = false 
            };

            pnlStats.Controls.Add(CreateStatCard("TOTAL VEHICLES", "128", "All vehicles in fleet", Icons.Vehicles, Color.FromArgb(0, 123, 255), "↑ 5 from last month"));
            pnlStats.Controls.Add(CreateStatCard("ACTIVE DRIVERS", "96", "Currently active", Icons.Drivers, Color.FromArgb(40, 167, 69), "↑ 8 from last month"));
            pnlStats.Controls.Add(CreateStatCard("FUEL", "2,340 L", "This month", Icons.Fuel, Color.FromArgb(255, 193, 7), "↓ 120 L from last month"));
            pnlStats.Controls.Add(CreateStatCard("MAINTENANCE DUE", "14", "Vehicles", Icons.Maintenance, Color.FromArgb(220, 53, 69), "View maintenance " + Icons.ArrowRight));

            // Bottom Section (Two Columns)
            TableLayoutPanel pnlBottom = new TableLayoutPanel { 
                Dock = DockStyle.Fill, 
                ColumnCount = 2, 
                RowCount = 1,
                Padding = new Padding(15)
            };
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            pnlBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

            pnlBottom.Controls.Add(CreateActivityCard("Recent Activity"), 0, 0);
            pnlBottom.Controls.Add(CreateMaintenanceCard("Maintenance Due"), 1, 0);

            // Footer Panel
            Panel pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = ThemeHelper.SidebarColor };
            Label lblFooter = new Label { 
                Text = "© Eva Tsatsi, 2026", 
                Font = new Font("Segoe UI", 9), 
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            pnlFooter.Controls.Add(lblFooter);

            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlStats);
            this.Controls.Add(pnlWelcome);
        }

        private Panel CreateStatCard(string title, string value, string subValue, string icon, Color iconColor, string trend)
        {
            Panel card = new Panel { Width = 240, Height = 150, BackColor = Color.White, Margin = new Padding(10) };
            
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(80, 20), AutoSize = true };
            Label lblValue = new Label { Text = value, Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = ThemeHelper.TextColor, Location = new Point(80, 40), AutoSize = true };
            Label lblSub = new Label { Text = subValue, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray, Location = new Point(80, 85), AutoSize = true };
            
            Label lblIcon = new Label { 
                Text = icon, 
                Font = new Font("Segoe UI", 24), 
                ForeColor = iconColor, 
                BackColor = Color.FromArgb(20, iconColor),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(50, 50),
                Location = new Point(15, 25)
            };

            Panel trendBar = new Panel { Dock = DockStyle.Bottom, Height = 40, BackColor = Color.FromArgb(248, 249, 250) };
            Label lblTrend = new Label { 
                Text = trend, 
                Font = new Font("Segoe UI", 9), 
                ForeColor = trend.Contains("↑") ? Color.Green : (trend.Contains("↓") ? Color.Red : ThemeHelper.AccentColor),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            trendBar.Controls.Add(lblTrend);

            card.Controls.AddRange(new Control[] { lblTitle, lblValue, lblSub, lblIcon, trendBar });
            return card;
        }

        private Panel CreateActivityCard(string title)
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10), Padding = new Padding(20) };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 14, FontStyle.Bold), Dock = DockStyle.Top, Height = 40 };
            
            Panel list = new Panel { Dock = DockStyle.Fill };
            AddActivityItem(list, Icons.Vehicles, "Vehicle MH-12-AB-1234 added", "New vehicle has been added to the fleet.", "Today, 10:15 AM");
            AddActivityItem(list, Icons.Fuel, "Fuel entry recorded", "50 L fuel added for vehicle MH-12-CD-5678.", "Today, 09:45 AM");
            AddActivityItem(list, Icons.Maintenance, "Maintenance completed", "Maintenance completed for vehicle MH-12-EF-9012.", "Yesterday, 04:30 PM");
            
            Label lblViewAll = new Label { 
                Text = "View all activity " + Icons.ArrowRight, 
                Font = new Font("Segoe UI", 10, FontStyle.Bold), 
                ForeColor = ThemeHelper.AccentColor, 
                Dock = DockStyle.Bottom, 
                Height = 40, 
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            card.Controls.AddRange(new Control[] { list, lblViewAll, lblTitle });
            return card;
        }

        private void AddActivityItem(Panel parent, string icon, string title, string desc, string time)
        {
            Panel item = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(0, 10, 0, 10) };
            Label lblIcon = new Label { Text = icon, Font = new Font("Segoe UI", 18), Size = new Size(40, 40), Location = new Point(0, 5), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(240, 242, 245) };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(50, 5), AutoSize = true };
            Label lblDesc = new Label { Text = desc, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray, Location = new Point(50, 25), AutoSize = true };
            Label lblTime = new Label { Text = time, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Location = new Point(parent.Width - 120, 5) };
            
            item.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblDesc, lblTime });
            parent.Controls.Add(item);
        }

        private Panel CreateMaintenanceCard(string title)
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10), Padding = new Padding(20) };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 14, FontStyle.Bold), Dock = DockStyle.Top, Height = 40 };
            
            Panel list = new Panel { Dock = DockStyle.Fill };
            AddMaintenanceItem(list, "MH-12-AB-1234", "Oil Change", "May 24, 2025");
            AddMaintenanceItem(list, "MH-12-CD-5678", "Brake Inspection", "May 25, 2025");
            AddMaintenanceItem(list, "MH-12-EF-9012", "Tire Rotation", "May 26, 2025");
            
            Label lblViewAll = new Label { 
                Text = "View all maintenance " + Icons.ArrowRight, 
                Font = new Font("Segoe UI", 10, FontStyle.Bold), 
                ForeColor = ThemeHelper.AccentColor, 
                Dock = DockStyle.Bottom, 
                Height = 40, 
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            card.Controls.AddRange(new Control[] { list, lblViewAll, lblTitle });
            return card;
        }

        private void AddMaintenanceItem(Panel parent, string vehicle, string task, string date)
        {
            Panel item = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(0, 5, 0, 5) };
            Label lblIcon = new Label { Text = Icons.Maintenance, Font = new Font("Segoe UI", 14), Size = new Size(35, 35), Location = new Point(0, 5), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(255, 235, 238), ForeColor = Color.Red };
            Label lblVehicle = new Label { Text = vehicle, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(45, 5), AutoSize = true };
            Label lblTask = new Label { Text = task, Font = new Font("Segoe UI", 9), ForeColor = Color.Gray, Location = new Point(45, 25), AutoSize = true };
            Label lblDate = new Label { Text = date, Font = new Font("Segoe UI", 9), ForeColor = Color.Red, Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Location = new Point(parent.Width - 100, 15) };
            
            item.Controls.AddRange(new Control[] { lblIcon, lblVehicle, lblTask, lblDate });
            parent.Controls.Add(item);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "HomeDashboardControl";
            this.Size = new System.Drawing.Size(1060, 800);
            this.ResumeLayout(false);
        }
    }
}
