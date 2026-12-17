namespace CrmApp;

public interface INoteRepository
{
    IReadOnlyList<Note> GetAll();
    void Add(Note note);
    void Remove(int id);
    void RemoveForCustomer(int customerId);
}
