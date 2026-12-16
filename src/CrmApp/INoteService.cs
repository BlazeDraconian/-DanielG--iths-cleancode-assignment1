namespace CrmApp;

public interface INoteService
{
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
    void DeleteNotesForCustomer(int customerId);

}
