using DependencyInjectionLab16;

Console.WriteLine("===== Dependency Injection =====");

// The dependency is created outside and injected into UserService.
UserService emailUserService = new UserService(new EmailMessageService());
emailUserService.RegisterUser("Ali");

Console.WriteLine();

// The same UserService class now works with SMS,
// without changing a single line inside UserService.
// This loose coupling is the main benefit of DI.
UserService smsUserService = new UserService(new SmsMessageService());
smsUserService.RegisterUser("Ahmed");
