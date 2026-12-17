namespace CrmApp;

public class InMemoryNoteRepository : INoteRepository
{
    private readonly List<Note> _notes;

    public InMemoryNoteRepository(IEnumerable<Note>? initial = null)
    {
        _notes = initial?.ToList() ?? new List<Note>();
    }

    public IReadOnlyList<Note> GetAll() => _notes.ToList();

    public void Add(Note note)
    {
        note.Id = _notes.Select(n => n.Id).DefaultIfEmpty(0).Max() + 1;
        _notes.Add(note);
    }

    public void Remove(int id) => _notes.RemoveAll(n => n.Id == id);

    public void RemoveForCustomer(int customerId) => _notes.RemoveAll(n => n.CustomerId == customerId);
}
