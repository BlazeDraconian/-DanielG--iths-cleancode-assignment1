namespace CrmApp;

public class NoteService : INoteService
{
    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(Note note)
    {
        note.Id = Store.Notes.Select(n => n.Id).DefaultIfEmpty(0).Max() + 1;
        Store.Notes.Add(note);
    }

    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n =>  n.Id == id);
    }

    public void DeleteNotesForCustomer(int customerId)
    {
        Store.Notes.RemoveAll(n => n.CustomerId == customerId);
    }
}
