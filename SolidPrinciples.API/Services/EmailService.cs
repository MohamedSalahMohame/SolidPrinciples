
using SolidPrinciples.API.Interfaces;

namespace SolidPrinciples.API.Services;

public class EmailService : IEmailService
{
    public void SendWelcomeEmail(string email, string employeeName)
    {
        Console.WriteLine(
            $"Welcome email sent to {employeeName} at {email}"
        );
    }
}
