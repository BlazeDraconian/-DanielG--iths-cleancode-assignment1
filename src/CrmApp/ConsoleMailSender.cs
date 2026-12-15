namespace CrmApp;

public class ConsoleMailSender
{
    private readonly Textwriter _output;

    public ConsoleMailSender(TextWriter output)
    {
        _output = output;
    }

    public void SendWelcomeMail(Customer customer)
    {
        _output.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }
}
