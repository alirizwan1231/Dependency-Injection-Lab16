# Lab 16 — Dependency Injection in C#

Software Modeling Technologies (LAB) — Ali Rizwan (25-ST-020)

Constructor Injection example:

- `IMessageService` is the abstraction.
- `EmailMessageService` and `SmsMessageService` are two implementations.
- `UserService` does not create its own message service. The service is
  injected through its constructor, so the implementation can be changed
  without modifying `UserService` (loose coupling).

## How to run
```
dotnet run
```
