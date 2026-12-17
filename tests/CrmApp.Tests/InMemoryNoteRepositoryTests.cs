using CrmApp;

namespace CrmApp.Tests;

public class InMemoryNoteRepositoryTests
{
    private static Note NewNote(int customerId, string text) =>
        new Note { CustomerId = customerId, Text = text };

    [Fact]
    public void Add_gives_the_first_note_id_1()
    {
        var repo = new InMemoryNoteRepository();
        var note = NewNote(1, "Ring");

        repo.Add(note);

        Assert.Equal(1, note.Id);
    }

    [Fact]
    public void Add_after_remove_does_not_reuse_an_existing_id()
    {
        var repo = new InMemoryNoteRepository();
        repo.Add(NewNote(1, "Ett"));
        repo.Add(NewNote(1, "Två"));
        repo.Add(NewNote(1, "Tre"));

        repo.Remove(2);
        var fourth = NewNote(1, "Fyra");
        repo.Add(fourth);

        Assert.Equal(4, fourth.Id);
    }

    [Fact]
    public void Remove_deletes_only_the_note_with_that_id()
    {
        var repo = new InMemoryNoteRepository();
        repo.Add(NewNote(1, "Ett"));
        repo.Add(NewNote(1, "Två"));

        repo.Remove(1);

        Assert.Equal("Två", Assert.Single(repo.GetAll()).Text);
    }

    [Fact]
    public void RemoveForCustomer_deletes_only_that_customers_notes()
    {
        var repo = new InMemoryNoteRepository();
        repo.Add(NewNote(1, "Anna 1"));
        repo.Add(NewNote(2, "Bo 1"));
        repo.Add(NewNote(1, "Anna 2"));

        repo.RemoveForCustomer(1);

        Assert.Equal("Bo 1", Assert.Single(repo.GetAll()).Text);
    }

    [Fact]
    public void GetAll_returns_a_copy_so_callers_cannot_change_the_storage()
    {
        var repo = new InMemoryNoteRepository();
        repo.Add(NewNote(1, "Ring"));

        var list = repo.GetAll().ToList();
        list.Clear();

        Assert.Single(repo.GetAll());
    }
}
