using CrmApp;
using Xunit;

public class InMemoryRepositoryTests
{
    private static Customer NewCustomer(string name) =>
        new Customer {  Name = name , Email = name.ToLower() + "@example.test"};


    [Fact]
    public void Add_gives_the_first_customer_id_1()
    {
        var repo = new InMemoryCustomerRepository();
        var c = NewCustomer("Anna");

        repo.Add(c);

        Assert.Equal(1, c.Id);
    }


    [Fact]
    public void Add_after_remove_does_not_reuse_an_existing_id()
    {
        var repo = new InMemoryCustomerRepository();
        var a = NewCustomer("Anna");
        var b = NewCustomer("Bo");
        var c = NewCustomer("Cia");
        repo.Add(a); repo.Add(b); repo.Add(c);  

        repo.Remove(2);
        var d = NewCustomer("Dag");
        repo.Add(d);

        Assert.Equal(4, d.Id);
    }

    [Fact]
    public void GetById_returns_null_for_unknown_id()
    {
        var repo = new InMemoryCustomerRepository();

        Assert.Null(repo.GetById(99));
    }

    [Fact]
    public void Remove_deletes_only_that_customer()
    {
        var repo = new InMemoryCustomerRepository();
        repo.Add(NewCustomer("Anna"));
        repo.Add(NewCustomer("Bo"));

        repo.Remove(1);

        Assert.Single(repo.GetAll());
        Assert.Equal("Bo", repo.GetAll()[0].Name);
    }

    [Fact]
    public void GetAll_returns_a_copy_so_callers_cannot_change_the_storage()
    {
        var repo = new InMemoryCustomerRepository();
        repo.Add(NewCustomer("Anna"));

        var list = repo.GetAll().ToList();
        list.Clear();

        Assert.Single(repo.GetAll());
    }
}
