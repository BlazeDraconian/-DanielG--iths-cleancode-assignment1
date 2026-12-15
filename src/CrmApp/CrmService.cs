namespace CrmApp;

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    double GetTotalValue();
    void SendWelcomeMail(Customer c);
    string Stats();
    string ExportCsv();
}

public class CrmService : ICrmService
{
    public List<Customer> GetAll() => Store.Customers;

    public Customer? GetById(int id) => Store.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer c)
    {
        if (Store.Customers.Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");
        c.Id = Store.Customers.Count + 1;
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

    public void Delete(int id)
    {
        Store.Customers.RemoveAll(c => c.Id == id);
    }

    public void Archive(int id)
    {
        var customer = GetById(id);
        if (customer == null) return;
        if (!customer.CanBeArchived)
            throw new NotSupportedException("Premiumkunder kan inte arkiveras");
        customer.Archive();
    }

    public List<Customer> Search(string q)
    {
        return Store.Customers
            .Where(c => c.Name.Contains(q) || c.Company.ToLower().Contains(q.ToLower()))
            .ToList();
    }

    private readonly NoteService _notes = new();

    public List<Note> GetNotes() => _notes.GetNotes();
    public void AddNote(Note n) => _notes.AddNote(n);
    public void DeleteNote(int id) => _notes.DeleteNote(id);

    public double GetTotalValue() => Store.Customers.Sum(c => c.DealValue);

    private readonly ConsoleMailSender _mail = new(Console.Out);

    public void SendWelcomeMail(Customer c) => _mail.SendWelcomeMail(c);

    private readonly ReportService _reports = new();

    public string Stats() => _reports.Stats();
    public string ExportCsv() => _reports.ExportCsv();
}
