namespace DependencyInjectionLab16;

// Dependency Injection: this class does NOT create its own
// message service with "new". Instead, the service is given
// (injected) from outside through the constructor.
// This is called Constructor Injection.
public class UserService
{
    private readonly IMessageService _messageService;

    public UserService(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public void RegisterUser(string userName)
    {
        Console.WriteLine($"User '{userName}' registered successfully.");
        _messageService.SendMessage(userName, "Welcome! Your account has been created.");
    }
}
