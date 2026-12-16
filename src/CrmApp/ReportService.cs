namespace CrmApp;

public class ReportService : IReportService
{
    private static readonly string[] ReportedStatuses = { "Active", "Lead", "Lost" };

    public string Stats()
    {
        var report = "";
        foreach (var status in ReportedStatuses)
        {
            var customers = Store.Customers.Where(c  => c.Status == status).ToList();
            if (customers.Count > 0)
            {
                var average = customers.Sum(c => c.DealValue) / customers.Count;
                report += status + ": " + customers.Count + " st, snitt " + average + "\n";
            }
        }

        return report;
    }

    public string ExportCsv()
    {
        var csv = "id;namn;epost\n";
        foreach(var customer in Store.Customers)
            csv += customer.Id + ";" + customer.Name + ";" + customer.Email + "\n";
        return csv;

    }
}
