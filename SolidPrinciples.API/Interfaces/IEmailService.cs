
namespace SolidPrinciples.API.Interfaces;

public interface IEmailService
{
    void SendWelcomeEmail(string email, string employeeName);
}
