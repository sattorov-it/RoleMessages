namespace Application.Interfaces.Services;

public interface IEmailService
{
    Task SendAsync(string email, string subject, string body, CancellationToken ct);
}
