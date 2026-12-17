namespace CrmApp;

public class ReportService : IReportService
{
    private readonly ICustomerRepository _customers;

    public ReportService(ICustomerRepository customers)
    {
        _customers = customers;
    }


    private static readonly string[] ReportedStatuses = { "Active", "Lead", "Lost" };

    public string Stats()
    {
        var report = "";
        foreach (var status in ReportedStatuses)
        {
            var customers = _customers.GetAll().Where(c => c.Status == status).ToList();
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
        foreach (var customer in _customers.GetAll())
            csv += customer.Id + ";" + customer.Name + ";" + customer.Email + "\n";
        return csv;

    }
}
