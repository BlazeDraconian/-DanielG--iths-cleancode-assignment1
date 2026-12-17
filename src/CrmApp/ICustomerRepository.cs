namespace CrmApp;

public interface ICustomerRepository
{
    IReadOnlyList<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer customer);   
    void Remove(int id);
}
