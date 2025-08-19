namespace EmailAfsendelse;

public class SmtpEmailSender : IEmailSender
{
    public void SendEmail(string to, string subject, string body)
    {
        Console.WriteLine($"{GetType().Name} -> {to}: {subject}");
        Console.WriteLine(body);
    }
}
