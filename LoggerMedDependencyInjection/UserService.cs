namespace OevelserMedDependencyInjection;

public class UserService(ILogger logger)
{
    public ILogger Logger = logger;
}
