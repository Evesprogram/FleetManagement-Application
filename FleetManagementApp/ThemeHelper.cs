using System.Drawing;
using System.Windows.Forms;

namespace FleetManagementApp
{
    public static class ThemeHelper
    {
        // Professional Palette based on the screenshot
        public static Color SidebarColor = Color.FromArgb(0, 51, 102); // Deep Blue
        public static Color SidebarActiveColor = Color.FromArgb(0, 102, 204); // Lighter Blue for active
        public static Color HeaderColor = Color.FromArgb(248, 249, 250); // Very Light Gray
        public static Color BackgroundColor = Color.FromArgb(240, 242, 245); // Light Gray background
        public static Color TextColor = Color.FromArgb(33, 37, 41); // Dark Gray text
        public static Color AccentColor = Color.FromArgb(0, 123, 255); // Primary Blue
        public static Color CardColor = Color.White;
        public static Color SecondaryTextColor = Color.Gray;

        // Status Colors
        public static Color SuccessColor = Color.FromArgb(40, 167, 69);
        public static Color WarningColor = Color.FromArgb(255, 193, 7);
        public static Color DangerColor = Color.FromArgb(220, 53, 69);
        public static Color InfoColor = Color.FromArgb(23, 162, 184);
        
        public static void ApplyButtonTheme(Button btn, bool isActive = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = isActive ? SidebarActiveColor : SidebarColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11, isActive ? FontStyle.Bold : FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
        }

        public static void ApplyHeaderTheme(Label lbl)
        {
            lbl.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lbl.ForeColor = TextColor;
        }

        public static void ApplyCardStyle(Panel pnl)
        {
            pnl.BackColor = CardColor;
            pnl.Padding = new Padding(20);
        }
    }
}
