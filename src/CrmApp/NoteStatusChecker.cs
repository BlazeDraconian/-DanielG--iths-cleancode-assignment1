namespace CrmApp;

public class NoteStatusChecker
{
    private readonly IClock _clock;

    public NoteStatusChecker(IClock clock)
    {
        _clock = clock;
    }

    public bool IsOverdue(Note note) => note.Due < _clock.Now && !note.Done;
}
