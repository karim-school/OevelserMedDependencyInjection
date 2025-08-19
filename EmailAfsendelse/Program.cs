using OevelserMedDependencyInjection;

namespace EmailAfsendelse;

class Program
{
    static void Main(string[] args)
    {
        List<NotificationService> notificationServices = [
            new NotificationService(new ConsoleEmailSender(), new ConsoleLogger()),
            new NotificationService(new SmtpEmailSender(), new FileLogger())
        ];
        foreach (var service in notificationServices)
        {
            service.EmailSender.SendEmail("receiver", "subject", "body");
        }
    }
}
