using CrmApp;

namespace CrmApp.Tests;

public class EmailValidationCharacterizationTests
{
    [Fact]
    public void Empty_string_is_not_a_valid_email()
    {
        Assert.False(Helpers.IsValidEmail(""));
    }

    [Fact]
    public void Text_without_at_sign_is_not_a_valid_email()
    {
        Assert.False(Helpers.IsValidEmail("anna.example.test"));
    }

    [Fact]
    public void Null_email_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail(null!));
    }

  
}

[Collection("Store")]
public class CrmServiceCharacterizationTests
{
    private readonly CrmService _svc;

    public CrmServiceCharacterizationTests()
    {
        var repo = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        });
        _svc = new CrmService(repo, new NoteService(new InMemoryNoteRepository())());
        Store.Notes = new List<Note>();
    }


    [Fact]
    public void Search_finds_customer_by_name_with_exact_case()
    {
        var result = _svc.Search("Anna");

        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Fact]
    public void Search_finds_customer_by_part_of_name()
    {
        var result = _svc.Search("Testsson");

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void Search_finds_customer_by_company_in_upper_case()
    {
        var result = _svc.Search("TESTBOLAGET");

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void Search_does_not_look_in_email()
    {
        var result = _svc.Search("example.test");

        Assert.Empty(result);
    }

    [Fact]
    public void Search_with_empty_string_returns_all_customers()
    {
        var result = _svc.Search("");

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void Search_without_match_returns_empty_list()
    {
        var result = _svc.Search("zzz");

        Assert.Empty(result);
    }


    [Fact]
    public void Update_with_email_without_at_sign_throws()
    {
        var changes = new Customer { Id = 1, Name = "Anna", Email = "anna.example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Update(changes));
    }

    [Fact]
    public void Update_with_unknown_id_does_nothing_and_does_not_throw()
    {
        var changes = new Customer { Id = 99, Name = "", Email = "inte-en-epost" };

        var exception = Record.Exception(() => _svc.Update(changes));

        Assert.Null(exception);
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void Update_changes_name_email_company_and_dealvalue_but_not_type_or_status()
    {
        var changes = new Customer
        {
            Id = 1,
            Name = "Annika Ny",
            Email = "annika@example.test",
            Company = "Nytt AB",
            DealValue = 10,
            Type = "VIP",
            Status = "Active",
        };

        _svc.Update(changes);

        var updated = _svc.GetById(1)!;
        Assert.Equal("Annika Ny", updated.Name);
        Assert.Equal("annika@example.test", updated.Email);
        Assert.Equal("Nytt AB", updated.Company);
        Assert.Equal(10, updated.DealValue);
        Assert.Equal("Standard", updated.Type);
        Assert.Equal("Lead", updated.Status);
    }

    [Fact]
    public void Add_with_duplicate_email_throws_and_does_not_add()
    {
        var duplicate = new Customer { Name = "Annan Anna", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Add(duplicate));
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void Add_gives_id_equal_to_customer_count_plus_one()
    {
        var customer = new Customer { Name = "Cecilia", Email = "cecilia@example.test" };

        _svc.Add(customer);

        Assert.Equal(3, customer.Id);
    }

    [Fact]
    public void Add_to_empty_list_gives_id_1()
    {
        var emptySvc = new CrmService(new InMemoryCustomerRepository(), new NoteService(new InMemoryNoteRepository())());
        var customer = new Customer { Name = "Cecilia", Email = "cecilia@example.test" };

        emptySvc.Add(customer);

        Assert.Equal(1, customer.Id);
    }

    [Fact]
    public void Add_overwrites_an_id_supplied_by_the_caller()
    {
        var customer = new Customer { Id = 99, Name = "Cecilia", Email = "cecilia@example.test" };

        _svc.Add(customer);

        Assert.Equal(3, customer.Id);
    }

    [Fact]
    public void Add_puts_the_customer_in_the_list()
    {
        var customer = new Customer { Name = "Cecilia", Email = "cecilia@example.test" };

        _svc.Add(customer);

        Assert.Same(customer, _svc.GetById(customer.Id));
    }

    [Fact]
    public void Update_with_email_that_is_only_an_at_sign_throws()
    {
        var changes = new Customer { Id = 1, Name = "Anna", Email = "@" };

        Assert.Throws<InvalidOperationException>(() => _svc.Update(changes));
    }

    [Fact]
    public void Add_with_empty_name_throws_and_does_not_add()
    {
        Assert.Throws<InvalidOperationException>(() => _svc.Add(new Customer { Name = "", Email = "cecilia@example.test" }));
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void Add_with_invalid_email_throws_and_does_not_add()
    {
        Assert.Throws<InvalidOperationException>(() => _svc.Add(new Customer { Name = "Cecilia", Email = "inte-en-epost" }));
        Assert.Equal(2, _svc.GetAll().Count);
    }

    [Fact]
    public void Add_with_duplicate_email_in_other_case_throws()
    {
        Assert.Throws<InvalidOperationException>(() => _svc.Add(new Customer { Name = "Annan Anna", Email = "ANNA@EXAMPLE.TEST" }));
        Assert.Equal(2, _svc.GetAll().Count);
    }
}
