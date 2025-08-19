using OevelserMedDependencyInjection;

namespace EmailAfsendelse;

public class NotificationService(IEmailSender emailSender, ILogger logger)
{
    public IEmailSender EmailSender = emailSender;
    public ILogger Logger = logger;
}
