namespace TravelAgency.Models
{
    // One line of a report: a name (month, package, status) and a number.
    // The Reports grid and the chart both use a List<ReportItem>.
    public class ReportItem
    {
        public string Name { get; set; }
        public double Value { get; set; }
    }
}
