namespace CrmApp;

public interface ICustomerService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    double GetTotalValue();
    ArchiveResult Archive(int id);
}
