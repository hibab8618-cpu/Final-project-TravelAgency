using TravelAgency.Models;

namespace TravelAgency.Helpers
{
    // Draws a bar chart with GDI+ (Week 11: Graphics, FillRectangle, DrawString).
    // It is called from the Paint event of a Panel.
    public static class ChartHelper
    {
        public static void DrawBarChart(Graphics g, int width, int height, string title, List<ReportItem> items)
        {
            using var titleFont = new Font("Segoe UI", 11, FontStyle.Bold);
            using var smallFont = new Font("Segoe UI", 8);
            using var barBrush = new SolidBrush(Color.FromArgb(52, 73, 94));
            using var titleBrush = new SolidBrush(Color.FromArgb(44, 62, 80));

            g.DrawString(title, titleFont, titleBrush, 14, 14);   // same place as the other box titles

            if (items == null || items.Count == 0)
            {
                g.DrawString("No data", smallFont, Brushes.Gray, 10, 40);
                return;
            }

            // 1) The biggest value: the highest bar uses the full height.
            double max = 0;
            foreach (ReportItem item in items)
            {
                if (item.Value > max)
                    max = item.Value;
            }
            if (max == 0)
                max = 1;

            // 2) Space for each bar.
            int bottom = height - 40;              // room for the names under the bars
            int maxBarHeight = height - 100;       // room for the title and the numbers
            int slot = (width - 40) / items.Count; // width given to each bar
            int barWidth = slot - 20;
            if (barWidth > 60)
                barWidth = 60;

            g.DrawLine(Pens.Gray, 20, bottom, width - 20, bottom);   // base line

            // 3) One bar for each item.
            for (int i = 0; i < items.Count; i++)
            {
                int barHeight = (int)(items[i].Value / max * maxBarHeight);
                int x = 20 + i * slot + (slot - barWidth) / 2;
                int y = bottom - barHeight;      // y grows downwards, so the bar starts at the bottom

                g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                g.DrawString(items[i].Value.ToString("N0"), smallFont, Brushes.Black, x, y - 16);   // number above
                string name = items[i].Name;
                if (name.Length > 10)
                    name = name.Substring(0, 10);    // long names are cut so they do not overlap
                g.DrawString(name, smallFont, Brushes.DimGray, x - 5, bottom + 5);                   // name below
            }
        }
    }
}
