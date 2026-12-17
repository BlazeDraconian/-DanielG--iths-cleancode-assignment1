namespace CrmApp;

public class CrmService : ICustomerService
{
    private readonly ICustomerRepository _customers;
    private readonly INoteService _notes;

    public CrmService(ICustomerRepository customers, INoteService notes)
    {
        _customers = customers;
        _notes = notes;
    }


    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer c)
    {
        if (_customers.GetAll().Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");
        _customers.Add(c);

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

    public void Delete(int id)
    {
        _customers.Remove(id);
        _notes.DeleteNotesForCustomer(id);
    }

    public ArchiveResult Archive (int id)
    {
        var customer = GetById(id);
        if (customer == null) return ArchiveResult.NotFound;
        if (!customer.CanBeArchived) return ArchiveResult.NotAllowed;
        customer.Archive();
        return ArchiveResult.Archived;
    }

    public List<Customer> Search(string q)
    {
        return _customers.GetAll()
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


    public double GetTotalValue() => _customers.GetAll().Sum(c => c.DealValue);
}
