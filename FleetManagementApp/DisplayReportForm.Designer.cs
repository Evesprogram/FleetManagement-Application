namespace FleetManagementApp
{
    partial class DisplayReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabPageOverview = new System.Windows.Forms.TabPage();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.dataGridViewSummary = new System.Windows.Forms.DataGridView();
            this.dataGridViewUsage = new System.Windows.Forms.DataGridView();
            this.tabPageVehicles = new System.Windows.Forms.TabPage();
            this.tabPageDrivers = new System.Windows.Forms.TabPage();
            this.tabPageFuel = new System.Windows.Forms.TabPage();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExportCSV = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.tabControlReports.SuspendLayout();
            this.tabPageOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsage)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlReports
            // 
            this.tabControlReports.Controls.Add(this.tabPageOverview);
            this.tabControlReports.Controls.Add(this.tabPageVehicles);
            this.tabControlReports.Controls.Add(this.tabPageDrivers);
            this.tabControlReports.Controls.Add(this.tabPageFuel);
            this.tabControlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControlReports.Location = new System.Drawing.Point(0, 0);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(1000, 600);
            this.tabControlReports.TabIndex = 0;
            // 
            // tabPageOverview
            // 
            this.tabPageOverview.Controls.Add(this.lblSummaryTitle);
            this.tabPageOverview.Controls.Add(this.dataGridViewSummary);
            this.tabPageOverview.Controls.Add(this.dataGridViewUsage);
            this.tabPageOverview.Location = new System.Drawing.Point(4, 26);
            this.tabPageOverview.Name = "tabPageOverview";
            this.tabPageOverview.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageOverview.Size = new System.Drawing.Size(992, 570);
            this.tabPageOverview.TabIndex = 0;
            this.tabPageOverview.Text = "Reports Overview";
            this.tabPageOverview.UseVisualStyleBackColor = true;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(10, 260);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(157, 21);
            this.lblSummaryTitle.TabIndex = 2;
            this.lblSummaryTitle.Text = "Summary by Vehicle";
            // 
            // dataGridViewSummary
            // 
            this.dataGridViewSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSummary.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewSummary.ColumnHeadersHeight = 35;
            this.dataGridViewSummary.Location = new System.Drawing.Point(10, 290);
            this.dataGridViewSummary.Name = "dataGridViewSummary";
            this.dataGridViewSummary.RowHeadersVisible = false;
            this.dataGridViewSummary.Size = new System.Drawing.Size(972, 250);
            this.dataGridViewSummary.TabIndex = 1;
            // 
            // dataGridViewUsage
            // 
            this.dataGridViewUsage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewUsage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUsage.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewUsage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewUsage.ColumnHeadersHeight = 35;
            this.dataGridViewUsage.Location = new System.Drawing.Point(10, 10);
            this.dataGridViewUsage.Name = "dataGridViewUsage";
            this.dataGridViewUsage.RowHeadersVisible = false;
            this.dataGridViewUsage.Size = new System.Drawing.Size(972, 230);
            this.dataGridViewUsage.TabIndex = 0;
            // 
            // tabPageVehicles
            // 
            this.tabPageVehicles.Location = new System.Drawing.Point(4, 26);
            this.tabPageVehicles.Name = "tabPageVehicles";
            this.tabPageVehicles.Size = new System.Drawing.Size(992, 570);
            this.tabPageVehicles.TabIndex = 1;
            this.tabPageVehicles.Text = "Vehicles";
            this.tabPageVehicles.UseVisualStyleBackColor = true;
            // 
            // tabPageDrivers
            // 
            this.tabPageDrivers.Location = new System.Drawing.Point(4, 26);
            this.tabPageDrivers.Name = "tabPageDrivers";
            this.tabPageDrivers.Size = new System.Drawing.Size(992, 570);
            this.tabPageDrivers.TabIndex = 2;
            this.tabPageDrivers.Text = "Drivers";
            this.tabPageDrivers.UseVisualStyleBackColor = true;
            // 
            // tabPageFuel
            // 
            this.tabPageFuel.Location = new System.Drawing.Point(4, 26);
            this.tabPageFuel.Name = "tabPageFuel";
            this.tabPageFuel.Size = new System.Drawing.Size(992, 570);
            this.tabPageFuel.TabIndex = 3;
            this.tabPageFuel.Text = "Fuel Management";
            this.tabPageFuel.UseVisualStyleBackColor = true;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnExportExcel);
            this.pnlActions.Controls.Add(this.btnExportCSV);
            this.pnlActions.Controls.Add(this.btnPrint);
            this.pnlActions.Controls.Add(this.btnRefresh);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(0, 600);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(1000, 50);
            this.pnlActions.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(880, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "🔄 Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.Location = new System.Drawing.Point(620, 10);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 30);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "🖨️ Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExportCSV
            // 
            this.btnExportCSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportCSV.Location = new System.Drawing.Point(730, 10);
            this.btnExportCSV.Name = "btnExportCSV";
            this.btnExportCSV.Size = new System.Drawing.Size(110, 30);
            this.btnExportCSV.TabIndex = 2;
            this.btnExportCSV.Text = "📥 Export CSV";
            this.btnExportCSV.UseVisualStyleBackColor = true;
            this.btnExportCSV.Click += new System.EventHandler(this.btnExportCSV_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportExcel.Location = new System.Drawing.Point(750, 10);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(110, 30);
            this.btnExportExcel.TabIndex = 3;
            this.btnExportExcel.Text = "📊 Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // DisplayReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabControlReports);
            this.Controls.Add(this.pnlActions);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "DisplayReportForm";
            this.Text = "Performance Reports";
            this.Load += new System.EventHandler(this.DisplayReportForm_Load);
            this.tabControlReports.ResumeLayout(false);
            this.tabPageOverview.ResumeLayout(false);
            this.tabPageOverview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsage)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabPageOverview;
        private System.Windows.Forms.TabPage tabPageVehicles;
        private System.Windows.Forms.TabPage tabPageDrivers;
        private System.Windows.Forms.TabPage tabPageFuel;
        private System.Windows.Forms.DataGridView dataGridViewUsage;
        private System.Windows.Forms.DataGridView dataGridViewSummary;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExportCSV;
        private System.Windows.Forms.Button btnExportExcel;
    }
}
