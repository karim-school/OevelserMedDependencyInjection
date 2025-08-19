using Microsoft.Extensions.DependencyInjection;

namespace OevelserMedDependencyInjection;

class Program
{
    static void Main(string[] args)
    {
        // Without library
        List<UserService> userServices = [
            new UserService(new ConsoleLogger()),
            new UserService(new FileLogger())
        ];
        foreach (var userService in userServices)
        {
            userService.Logger.Log("Hello World");
        }
        
        // With library: Microsoft.Extensions.DependencyInjection
        var services = new ServiceCollection();
        services.AddTransient<ILogger>(_ => new ConsoleLogger());
        services.AddTransient<UserService>();
        var provider = services.BuildServiceProvider();
        
        var providedUserService = provider.GetService<UserService>();
        providedUserService!.Logger.Log("Hello World from UserService provided by Microsoft.Extensions.DependencyInjection");
    }
}
