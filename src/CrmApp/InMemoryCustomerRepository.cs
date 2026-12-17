namespace CrmApp;

public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers;

    public InMemoryCustomerRepository(IEnumerable<Customer>? initial = null)
    {
        _customers = initial?.ToList() ?? new List<Customer>();
    }

    public IReadOnlyList<Customer> GetAll() => _customers.ToList();

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer customer)
    {
        customer.Id = _customers.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1;
        _customers.Add(customer);
    }

    public void Remove(int id) => _customers.RemoveAll(c => c.Id == id);
}
