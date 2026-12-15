using CrmApp;

namespace CrmApp.Tests;

public class ConsoleMailSenderTests
{
    [Fact]
    public void SendWelcomeMail_writes_one_line_to_the_given_writer()
    {
        var output = new StringWriter();
        var sender = new ConsoleMailSender(output);

        sender.SendWelcomeMail(new Customer { Name = "Bo", Email = "bo@example.test" });

        Assert.Equal("Skickar mejl till bo@example.test: Välkommen Bo" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void SendWelcomeMail_writes_one_line_per_call()
    {
        var output = new StringWriter();
        var sender = new ConsoleMailSender(output);

        sender.SendWelcomeMail(new Customer { Name = "Anna", Email = "anna@example.test" });
        sender.SendWelcomeMail(new Customer { Name = "Bo", Email = "bo@example.test" });

        var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
    }
}
