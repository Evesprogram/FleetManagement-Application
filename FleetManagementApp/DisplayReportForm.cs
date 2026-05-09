using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Text;

namespace FleetManagementApp
{
    public partial class DisplayReportForm : Form
    {
        private DataTable reportData;
        private PrintDocument printDoc;

        public DisplayReportForm()
        {
            InitializeComponent();
            printDoc = new PrintDocument();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void DisplayReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
        }

        private void LoadReportData()
        {
            try
            {
                // 1. Load Main Usage Data
                reportData = DataAccess.GetVehicleReport();
                dataGridViewUsage.DataSource = reportData;
                
                // Format Currency Columns to Rand (R)
                if (dataGridViewUsage.Columns.Contains("Cost"))
                {
                    dataGridViewUsage.Columns["Cost"].DefaultCellStyle.Format = "C2";
                    dataGridViewUsage.Columns["Cost"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("en-ZA");
                }

                // 2. Create Summary Data (Mocking summary logic based on usage)
                DataTable dtSummary = new DataTable();
                dtSummary.Columns.Add("Vehicle ID");
                dtSummary.Columns.Add("Model");
                dtSummary.Columns.Add("Total Distance (km)");
                dtSummary.Columns.Add("Total Fuel Cost");
                dtSummary.Columns.Add("Avg Fuel Cost / km");

                // Populate with some sample calculated data based on the screenshot
                foreach (DataRow row in reportData.Rows)
                {
                    decimal distance = Convert.ToDecimal(row["Distance (km)"]);
                    decimal cost = Convert.ToDecimal(row["Cost"]);
                    decimal avg = distance > 0 ? cost / distance : 0;

                    dtSummary.Rows.Add(
                        row["ID"],
                        row["Model"],
                        distance.ToString("N2"),
                        cost.ToString("C2", new System.Globalization.CultureInfo("en-ZA")),
                        avg.ToString("C2", new System.Globalization.CultureInfo("en-ZA"))
                    );
                }
                
                dataGridViewSummary.DataSource = dtSummary;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReportData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDoc;
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    printDoc.Print();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error printing: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                // Print header
                string header = "Fleet Management System - Performance Report";
                e.Graphics.DrawString(header, new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Black, new PointF(50, 50));
                e.Graphics.DrawString("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), new Font("Segoe UI", 10), Brushes.Gray, new PointF(50, 80));

                // Print table data
                float yPosition = 120;
                float xPosition = 50;
                float rowHeight = 20;

                // Print column headers
                if (dataGridViewUsage.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn col in dataGridViewUsage.Columns)
                    {
                        e.Graphics.DrawString(col.HeaderText, new Font("Segoe UI", 9, FontStyle.Bold), Brushes.Black, new PointF(xPosition, yPosition));
                        xPosition += 100;
                    }

                    yPosition += rowHeight;

                    // Print data rows
                    foreach (DataGridViewRow row in dataGridViewUsage.Rows)
                    {
                        xPosition = 50;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            e.Graphics.DrawString(cell.Value?.ToString() ?? "", new Font("Segoe UI", 9), Brushes.Black, new PointF(xPosition, yPosition));
                            xPosition += 100;
                        }
                        yPosition += rowHeight;
                    }
                }

                e.Graphics.DrawString("© Eva Tsatsi, 2026", new Font("Segoe UI", 8), Brushes.Gray, new PointF(50, e.PageBounds.Height - 30));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during print: " + ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = "FleetReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Write headers
                    foreach (DataGridViewColumn col in dataGridViewUsage.Columns)
                    {
                        sb.Append(col.HeaderText + ",");
                    }
                    sb.AppendLine();

                    // Write data
                    foreach (DataGridViewRow row in dataGridViewUsage.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            sb.Append("\"" + (cell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\",");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(saveDialog.FileName, sb.ToString());
                    MessageBox.Show("Report exported successfully to CSV!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting to CSV: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv",
                DefaultExt = "xlsx",
                FileName = "FleetReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Create a tab-separated file which Excel recognizes
                    StringBuilder sb = new StringBuilder();

                    // Write headers
                    foreach (DataGridViewColumn col in dataGridViewUsage.Columns)
                    {
                        sb.Append(col.HeaderText + "\t");
                    }
                    sb.AppendLine();

                    // Write data
                    foreach (DataGridViewRow row in dataGridViewUsage.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            sb.Append((cell.Value?.ToString() ?? "") + "\t");
                        }
                        sb.AppendLine();
                    }

                    // Save with appropriate extension
                    string fileName = saveDialog.FileName;
                    if (!fileName.EndsWith(".csv") && !fileName.EndsWith(".xlsx"))
                    {
                        fileName += ".csv";
                    }
                    
                    File.WriteAllText(fileName, sb.ToString());
                    MessageBox.Show("Report exported successfully! File saved to:\n" + fileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting to Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
