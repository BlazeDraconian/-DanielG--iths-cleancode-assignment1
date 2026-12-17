namespace CrmApp;

public class NoteService : INoteService
{
    private readonly INoteRepository _notes;

    public NoteService(INoteRepository notes)
    {
        _notes = notes;
    }

    public List<Note> GetNotes() => _notes.GetAll().ToList();

    public void AddNote(Note note) => _notes.Add(note);

    public void DeleteNote(int id) => _notes.Remove(id);

    public void DeleteNotesForCustomer(int customerId) => _notes.RemoveForCustomer(customerId);
}
