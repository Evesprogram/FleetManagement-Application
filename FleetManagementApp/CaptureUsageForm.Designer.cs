namespace FleetManagementApp
{
    partial class CaptureUsageForm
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
            this.lblVehicle = new System.Windows.Forms.Label();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.lblFuelUsed = new System.Windows.Forms.Label();
            this.txtFuelUsed = new System.Windows.Forms.TextBox();
            this.lblFuelCost = new System.Windows.Forms.Label();
            this.txtFuelCost = new System.Windows.Forms.TextBox();
            this.lblStartMileage = new System.Windows.Forms.Label();
            this.txtStartMileage = new System.Windows.Forms.TextBox();
            this.lblEndMileage = new System.Windows.Forms.Label();
            this.txtEndMileage = new System.Windows.Forms.TextBox();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.txtSpeed = new System.Windows.Forms.TextBox();
            this.btnCapture = new System.Windows.Forms.Button();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblVehicle
            // 
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblVehicle.Location = new System.Drawing.Point(30, 70);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(100, 20);
            this.lblVehicle.TabIndex = 0;
            this.lblVehicle.Text = "Select Vehicle";
            // 
            // cmbVehicle
            // 
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbVehicle.FormattingEnabled = true;
            this.cmbVehicle.Location = new System.Drawing.Point(30, 95);
            this.cmbVehicle.Name = "cmbVehicle";
            this.cmbVehicle.Size = new System.Drawing.Size(350, 28);
            this.cmbVehicle.TabIndex = 1;
            // 
            // lblFuelUsed
            // 
            this.lblFuelUsed.AutoSize = true;
            this.lblFuelUsed.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFuelUsed.Location = new System.Drawing.Point(30, 140);
            this.lblFuelUsed.Name = "lblFuelUsed";
            this.lblFuelUsed.Size = new System.Drawing.Size(121, 20);
            this.lblFuelUsed.TabIndex = 2;
            this.lblFuelUsed.Text = "Fuel Used (Liters)";
            // 
            // txtFuelUsed
            // 
            this.txtFuelUsed.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFuelUsed.Location = new System.Drawing.Point(30, 165);
            this.txtFuelUsed.Name = "txtFuelUsed";
            this.txtFuelUsed.Size = new System.Drawing.Size(160, 27);
            this.txtFuelUsed.TabIndex = 3;
            // 
            // lblFuelCost
            // 
            this.lblFuelCost.AutoSize = true;
            this.lblFuelCost.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFuelCost.Location = new System.Drawing.Point(220, 140);
            this.lblFuelCost.Name = "lblFuelCost";
            this.lblFuelCost.Size = new System.Drawing.Size(95, 20);
            this.lblFuelCost.TabIndex = 4;
            this.lblFuelCost.Text = "Fuel Cost (R)";
            // 
            // txtFuelCost
            // 
            this.txtFuelCost.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFuelCost.Location = new System.Drawing.Point(220, 165);
            this.txtFuelCost.Name = "txtFuelCost";
            this.txtFuelCost.Size = new System.Drawing.Size(160, 27);
            this.txtFuelCost.TabIndex = 5;
            // 
            // lblStartMileage
            // 
            this.lblStartMileage.AutoSize = true;
            this.lblStartMileage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStartMileage.Location = new System.Drawing.Point(30, 210);
            this.lblStartMileage.Name = "lblStartMileage";
            this.lblStartMileage.Size = new System.Drawing.Size(97, 20);
            this.lblStartMileage.TabIndex = 6;
            this.lblStartMileage.Text = "Start Mileage";
            // 
            // txtStartMileage
            // 
            this.txtStartMileage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtStartMileage.Location = new System.Drawing.Point(30, 235);
            this.txtStartMileage.Name = "txtStartMileage";
            this.txtStartMileage.Size = new System.Drawing.Size(160, 27);
            this.txtStartMileage.TabIndex = 7;
            // 
            // lblEndMileage
            // 
            this.lblEndMileage.AutoSize = true;
            this.lblEndMileage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblEndMileage.Location = new System.Drawing.Point(220, 210);
            this.lblEndMileage.Name = "lblEndMileage";
            this.lblEndMileage.Size = new System.Drawing.Size(91, 20);
            this.lblEndMileage.TabIndex = 8;
            this.lblEndMileage.Text = "End Mileage";
            // 
            // txtEndMileage
            // 
            this.txtEndMileage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEndMileage.Location = new System.Drawing.Point(220, 235);
            this.txtEndMileage.Name = "txtEndMileage";
            this.txtEndMileage.Size = new System.Drawing.Size(160, 27);
            this.txtEndMileage.TabIndex = 9;
            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSpeed.Location = new System.Drawing.Point(30, 280);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(127, 20);
            this.lblSpeed.TabIndex = 10;
            this.lblSpeed.Text = "Avg Speed (km/h)";
            // 
            // txtSpeed
            // 
            this.txtSpeed.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSpeed.Location = new System.Drawing.Point(30, 305);
            this.txtSpeed.Name = "txtSpeed";
            this.txtSpeed.Size = new System.Drawing.Size(350, 27);
            this.txtSpeed.TabIndex = 11;
            // 
            // btnCapture
            // 
            this.btnCapture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnCapture.FlatAppearance.BorderSize = 0;
            this.btnCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapture.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCapture.ForeColor = System.Drawing.Color.White;
            this.btnCapture.Location = new System.Drawing.Point(30, 360);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(150, 45);
            this.btnCapture.TabIndex = 12;
            this.btnCapture.Text = "Capture Data";
            this.btnCapture.UseVisualStyleBackColor = false;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.White;
            this.pnlContainer.Controls.Add(this.lblTitle);
            this.pnlContainer.Controls.Add(this.btnCapture);
            this.pnlContainer.Controls.Add(this.lblVehicle);
            this.pnlContainer.Controls.Add(this.txtSpeed);
            this.pnlContainer.Controls.Add(this.cmbVehicle);
            this.pnlContainer.Controls.Add(this.lblSpeed);
            this.pnlContainer.Controls.Add(this.lblFuelUsed);
            this.pnlContainer.Controls.Add(this.txtEndMileage);
            this.pnlContainer.Controls.Add(this.txtFuelUsed);
            this.pnlContainer.Controls.Add(this.lblEndMileage);
            this.pnlContainer.Controls.Add(this.lblFuelCost);
            this.pnlContainer.Controls.Add(this.txtStartMileage);
            this.pnlContainer.Controls.Add(this.txtFuelCost);
            this.pnlContainer.Controls.Add(this.lblStartMileage);
            this.pnlContainer.Location = new System.Drawing.Point(20, 20);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(450, 440);
            this.pnlContainer.TabIndex = 13;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(25, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(199, 25);
            this.lblTitle.TabIndex = 13;
            this.lblTitle.Text = "Capture Usage Data";
            // 
            // CaptureUsageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.pnlContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "CaptureUsageForm";
            this.Text = "Fuel Management";
            this.Load += new System.EventHandler(this.CaptureUsageForm_Load);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.Label lblFuelUsed;
        private System.Windows.Forms.TextBox txtFuelUsed;
        private System.Windows.Forms.Label lblFuelCost;
        private System.Windows.Forms.TextBox txtFuelCost;
        private System.Windows.Forms.Label lblStartMileage;
        private System.Windows.Forms.TextBox txtStartMileage;
        private System.Windows.Forms.Label lblEndMileage;
        private System.Windows.Forms.TextBox txtEndMileage;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.TextBox txtSpeed;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.Label lblTitle;
    }
}
