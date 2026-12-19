using TravelAgency.Data;
using TravelAgency.Helpers;
using TravelAgency.Models;

namespace TravelAgency.Forms
{
    public partial class ReportsForm : Form
    {
        private ReportRepository repository = new ReportRepository();
        private List<ReportItem> items;   // the data shown in the grid and in the chart

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            pnlHeader.BackgroundImage = Pictures.Load("header.png");   // design: picture in the top band

            cboReport.SelectedIndex = 0;   // → calls cboReport_SelectedIndexChanged
        }

        private void cboReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboReport.SelectedIndex == 0)
                    items = repository.RevenueByMonth();
                else if (cboReport.SelectedIndex == 1)
                    items = repository.SalesByPackage();
                else
                    items = repository.BookingsByStatus();

                gridReport.DataSource = items;
                gridReport.Columns["Value"].DefaultCellStyle.Format = "N0";   // 19500 → 19,500

                double total = 0;
                foreach (ReportItem item in items)
                {
                    total = total + item.Value;
                }
                lblTotal.Text = "Total: " + total.ToString("N0");

                panelChart.Invalidate();   // redraw the chart
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Reports");
            }
        }

        private void panelChart_Paint(object sender, PaintEventArgs e)
        {
            ChartHelper.DrawBarChart(e.Graphics, panelChart.Width, panelChart.Height, cboReport.Text, items);
        }

        private void panelChart_Resize(object sender, EventArgs e)
        {
            panelChart.Invalidate();
        }
    }
}
