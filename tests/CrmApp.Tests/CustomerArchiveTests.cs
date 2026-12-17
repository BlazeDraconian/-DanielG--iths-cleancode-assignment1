using CrmApp;

namespace CrmApp.Tests;

public class CustomerLspTests
{
    [Fact]
    public void Archive_on_a_premium_customer_used_as_a_customer_does_not_throw()
    {
        Customer customer = new PremiumCustomer();

        customer.Archive();

        Assert.Equal("Arkiverad", customer.Status);
    }

    [Fact]
    public void Standard_customer_can_be_archived()
    {
        Assert.True(new Customer().CanBeArchived);
    }

    [Fact]
    public void Premium_customer_says_it_cannot_be_archived()
    {
        Assert.False(new PremiumCustomer().CanBeArchived);
    }
}

[Collection("Store")]
public class CustomerArchiveServiceTests
{
    private readonly ICustomerService _svc;

    public CustomerArchiveServiceTests()
    {
        var repo = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" },
            new PremiumCustomer { Id = 2, Name = "Bo", Email = "bo@example.test", Type = "Premium" },
            new Customer { Id = 3, Name = "Cecilia", Email = "cecilia@example.test", Type = "VIP" },
        });
        _svc = new CrmService(repo, new NoteService(new InMemoryNoteRepository())());
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void Archiving_a_standard_customer_sets_status_to_Arkiverad()
    {
        var result = _svc.Archive(1);

        Assert.Equal(ArchiveResult.Archived, result);
        Assert.Equal("Arkiverad", _svc.GetById(1)!.Status);
    }

    [Fact]
    public void Archiving_a_vip_customer_works()
    {
        _svc.Archive(3);

        Assert.Equal("Arkiverad", _svc.GetById(3)!.Status);
    }

    [Fact]
    public void Archiving_a_premium_customer_is_refused_and_keeps_the_status()
    {
        var result = _svc.Archive(2);

        Assert.Equal(ArchiveResult.NotAllowed, result);
        Assert.Equal("Lead", _svc.GetById(2)!.Status);
    }

    [Fact]
    public void Archiving_an_unknown_customer_reports_that_it_was_not_found()
    {
        var result = _svc.Archive(99);

        Assert.Equal(ArchiveResult.NotFound, result);
    }
}
