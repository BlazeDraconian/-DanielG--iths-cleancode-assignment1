using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class CrmServiceWithRepositoryTests
{
    private static Customer NewCustomer(string name) =>
        new Customer { Name = name, Email = name.ToLower() + "@example.test" };

    [Fact]
    public void Add_stores_the_customer_in_the_repository()
    {
        var repo = new InMemoryCustomerRepository();
        var svc = new CrmService(repo, new NoteService(new InMemoryNoteRepository())());
        var anna = NewCustomer("Anna");

        svc.Add(anna);

        Assert.Same(anna, Assert.Single(repo.GetAll()));
        Assert.Equal(1, anna.Id);
    }

    [Fact]
    public void GetAll_reads_from_the_repository()
    {
        var repo = new InMemoryCustomerRepository();
        repo.Add(NewCustomer("Anna"));
        var svc = new CrmService(repo, new NoteService(new InMemoryNoteRepository())());

        Assert.Single(svc.GetAll());
    }

    [Fact]
    public void Delete_removes_the_customer_from_the_repository()
    {
        var repo = new InMemoryCustomerRepository();
        repo.Add(NewCustomer("Anna"));
        var svc = new CrmService(repo, new NoteService(new InMemoryNoteRepository())());

        svc.Delete(1);

        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void Two_services_with_separate_repositories_do_not_share_customers()
    {
        var svc1 = new CrmService(new InMemoryCustomerRepository(), new NoteService(new InMemoryNoteRepository())());
        var svc2 = new CrmService(new InMemoryCustomerRepository(), new NoteService(new InMemoryNoteRepository())());

        svc1.Add(NewCustomer("Anna"));

        Assert.Empty(svc2.GetAll());
    }
}
