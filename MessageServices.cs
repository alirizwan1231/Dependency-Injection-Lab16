namespace DependencyInjectionLab16;

// Two different implementations of the same interface.

public class EmailMessageService : IMessageService
{
    public void SendMessage(string userName, string message)
    {
        Console.WriteLine($"Email sent to {userName}: {message}");
    }
}

public class SmsMessageService : IMessageService
{
    public void SendMessage(string userName, string message)
    {
        Console.WriteLine($"SMS sent to {userName}: {message}");
    }
}
