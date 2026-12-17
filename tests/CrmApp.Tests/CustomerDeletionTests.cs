using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class CustomerDeletionTests
{
    private readonly ICustomerService _customers;
    private readonly INoteService _notes;

    public CustomerDeletionTests()
    {
        var repo = new InMemoryCustomerRepository(new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" },
            new Customer { Id = 2, Name = "Bo", Email = "bo@example.test" },
        });
        var noteRepo = new InMemoryNoteRepository(new List<Note>
        {
            new Note { Id = 1, CustomerId = 1, Text = "Anna 1" },
            new Note { Id = 2, CustomerId = 2, Text = "Bo 1" },
            new Note { Id = 3, CustomerId = 1, Text = "Anna 2" },
        });
        _notes = new NoteService(noteRepo);
        _customers = new CrmService(repo, _notes);
    }

    [Fact]
    public void Deleting_a_customer_also_deletes_the_customers_notes()
    {
        _customers.Delete(1);

        Assert.Equal("Bo 1", Assert.Single(_notes.GetNotes()).Text);
    }

    [Fact]
    public void Deleting_a_customer_keeps_the_notes_of_other_customers()
    {
        _customers.Delete(2);

        Assert.Equal(2, _notes.GetNotes().Count);
    }

    [Fact]
    public void Deleting_an_unknown_customer_keeps_all_notes()
    {
        _customers.Delete(99);

        Assert.Equal(3, _notes.GetNotes().Count);
    }
}
