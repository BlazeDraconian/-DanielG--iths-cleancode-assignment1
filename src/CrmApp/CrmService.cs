namespace CrmApp;

public class CrmService : ICustomerService
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer c)
    {
        if (Store.Customers.Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");
        c.Id = Store.Customers.Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
        Store.Customers.Add(c);
    }

    public void Update(Customer c)
    {
        var old = GetById(c.Id);
        if (old == null) return;
        if (c.Email.Contains("@") == false)
            throw new InvalidOperationException("Ogiltig e-post");
        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");
        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }

    private readonly INoteService _notes;

    public CrmService(INoteService notes)
    {
        _notes = notes;
    }

    public void Delete(int id)
    {
        Store.Customers.RemoveAll(c => c.Id == id);
        _notes.DeleteNotesForCustomer(id);
    }

    public void ArchiveResult Archive (int id)
    {
        var customer = GetById(id);
        if (customer == null) return ArchiveResult.NotFound;
        if (!customer.CanBeArchived) return ArchiveResult.NotAllowed;
        customer.Archive();
        return ArchiveResult.Archived;
    }

    public List<Customer> Search(string q)
    {
        return Store.Customers
            .Where(c => c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
         || c.Company.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static void Validate(Customer c)
    {
        if (!Helpers.IsValidEmail(c.Email))
            throw new InvalidOperationException("Ogiltig e-post");
        if (string.IsNullOrWhiteSpace(c.Name))
            throw new InvalidOperationException("Namn saknas");
    }


    public double GetTotalValue() => Store.Customers.Sum(c => c.DealValue);
}
