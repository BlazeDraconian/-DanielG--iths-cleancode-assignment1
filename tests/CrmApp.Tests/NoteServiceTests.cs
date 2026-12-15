using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class NoteServiceTests
{
    private readonly NoteService _notes = new();

    public NoteServiceTests()
    {
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void AddNote_gives_id_equal_to_note_count_plus_one()
    {
        var first = new Note { CustomerId = 1, Text = "Ett" };
        var second = new Note { CustomerId = 1, Text = "Två" };

        _notes.AddNote(first);
        _notes.AddNote(second);

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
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
}
