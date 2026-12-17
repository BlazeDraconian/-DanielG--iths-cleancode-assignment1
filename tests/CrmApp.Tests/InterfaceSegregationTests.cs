using CrmApp;

namespace CrmApp.Tests;

public class InterfaceSegregationTests
{
    private class FakeNoteService : INoteService
    {
        public List<Note> GetNotes() => new() { new Note { Id = 1, Text = "Ring" } };
        public void AddNote(Note n) { }
        public void DeleteNote(int id) { }
        public void DeleteNotesForCustomer(int customerId) { }
    }

    private static int CountNotes(INoteService notes) => notes.GetNotes().Count;

    [Fact]
    public void A_client_that_only_needs_notes_can_use_a_three_method_fake()
    {
        Assert.Equal(1, CountNotes(new FakeNoteService()));
    }

    [Fact]
    public void Each_service_implements_its_own_narrow_interface()
    {
        Assert.IsAssignableFrom<ICustomerService>(new CrmService(new InMemoryCustomerRepository(), new NoteService(new InMemoryNoteRepository())()));
        Assert.IsAssignableFrom<INoteService>(new NoteService(new InMemoryNoteRepository())());
        Assert.IsAssignableFrom<IReportService>(new ReportService(new InMemoryCustomerRepository()));
        Assert.IsAssignableFrom<IMailSender>(new ConsoleMailSender(new StringWriter()));
    }

    [Fact]
    public void Customer_service_no_longer_exposes_notes_reports_or_mail()
    {
        var methods = typeof(ICustomerService).GetMethods().Select(m => m.Name).ToList();

        Assert.False(methods.Contains("AddNote"));
        Assert.False(methods.Contains("GetNotes"));
        Assert.False(methods.Contains("Stats"));
        Assert.False(methods.Contains("ExportCsv"));
        Assert.False(methods.Contains("SendWelcomeMail"));
    }

    [Fact]
    public void CrmService_itself_has_no_notes_reports_or_mail_methods()
    {
        var methods = typeof(CrmService).GetMethods().Select(m => m.Name).ToList();

        Assert.False(methods.Contains("AddNote"));
        Assert.False(methods.Contains("Stats"));
        Assert.False(methods.Contains("SendWelcomeMail"));
    }
}
