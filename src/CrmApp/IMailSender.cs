namespace CrmApp;

public interface IMailSender
{
    void SendWelcomeMail(Customer c);
}
