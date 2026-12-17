using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class NoteServiceTests
{
    private readonly NoteService _notes = new(new InMemoryNoteRepository());

    public NoteServiceTests()
    {
        Store.Notes = new List<Note>();
    }


    [Fact]
    public void AddNote_after_a_delete_gives_a_unique_id()
    {
        _notes.AddNote(new Note { CustomerId = 1, Text = "Ett" });
        _notes.AddNote(new Note { CustomerId = 1, Text = "Två" });
        _notes.DeleteNote(1);

        var third = new Note { CustomerId = 1, Text = "Tre" };
        _notes.AddNote(third);

        var ids = _notes.GetNotes().Select(n => n.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
        Assert.Equal(3, third.Id);
    }

    [Fact]
    public void GetNotes_returns_the_added_notes()
    {
        var note = new Note { CustomerId = 1, Text = "Ring" };
        _notes.AddNote(note);

        Assert.Same(note, Assert.Single(_notes.GetNotes()));
    }

    [Fact]
    public void DeleteNote_removes_the_note_with_that_id()
    {
        _notes.AddNote(new Note { CustomerId = 1, Text = "Ett" });
        _notes.AddNote(new Note { CustomerId = 1, Text = "Två" });

        _notes.DeleteNote(1);

        Assert.Equal("Två", Assert.Single(_notes.GetNotes()).Text);
    }

    [Fact]
    public void DeleteNote_with_unknown_id_does_nothing()
    {
        _notes.AddNote(new Note { CustomerId = 1, Text = "Ett" });

        _notes.DeleteNote(99);

        Assert.Single(_notes.GetNotes());
    }

    [Fact]
    public void DeleteNotesForCustomer_removes_only_that_customers_notes()
    {
        _notes.AddNote(new Note { CustomerId = 1, Text = "Anna 1" });
        _notes.AddNote(new Note { CustomerId = 2, Text = "Bo 1" });
        _notes.AddNote(new Note { CustomerId = 1, Text = "Anna 2" });

        _notes.DeleteNotesForCustomer(1);

        Assert.Equal("Bo 1", Assert.Single(_notes.GetNotes()).Text);
    }
}
