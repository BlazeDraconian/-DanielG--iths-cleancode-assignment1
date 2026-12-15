using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class ReportServiceTests
{
    private readonly ReportService _reports = new();

    public ReportServiceTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test", Status = "Active", DealValue = 100 },
            new Customer { Id = 2, Name = "Bo", Email = "bo@example.test", Status = "Active", DealValue = 200 },
            new Customer { Id = 3, Name = "Cecilia", Email = "cecilia@example.test", Status = "Lead", DealValue = 50 },
            new Customer { Id = 4, Name = "David", Email = "david@example.test", Status = "Lost", DealValue = 10 },
            new Customer { Id = 5, Name = "Erik", Email = "erik@example.test", Status = "Arkiverad", DealValue = 999 },
        };
    }

    [Fact]
    public void Stats_groups_by_status_and_shows_count_and_average()
    {
        Assert.Equal("Active: 2 st, snitt 150\nLead: 1 st, snitt 50\nLost: 1 st, snitt 10\n", _reports.Stats());
    }

    [Fact]
    public void Stats_ignores_customers_with_other_statuses()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Erik", Email = "erik@example.test", Status = "Arkiverad", DealValue = 999 },
        };

        Assert.Equal("", _reports.Stats());
    }

    [Fact]
    public void Stats_does_not_write_to_the_console()
    {
        var original = Console.Out;
        var captured = new StringWriter();
        Console.SetOut(captured);
        try { _reports.Stats(); }
        finally { Console.SetOut(original); }

        Assert.Equal("", captured.ToString());
    }

    [Fact]
    public void ExportCsv_has_a_header_and_one_line_per_customer()
    {
        Assert.Equal(
            "id;namn;epost\n1;Anna;anna@example.test\n2;Bo;bo@example.test\n3;Cecilia;cecilia@example.test\n4;David;david@example.test\n5;Erik;erik@example.test\n",
            _reports.ExportCsv());
    }

    [Fact]
    public void ExportCsv_with_no_customers_gives_only_the_header()
    {
        Store.Customers = new List<Customer>();

        Assert.Equal("id;namn;epost\n", _reports.ExportCsv());
    }
}
