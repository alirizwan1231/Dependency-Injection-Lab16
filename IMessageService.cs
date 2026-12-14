namespace DependencyInjectionLab16;

// Abstraction: UserService depends on this interface,
// not on any concrete class.
public interface IMessageService
{
    void SendMessage(string userName, string message);
}
