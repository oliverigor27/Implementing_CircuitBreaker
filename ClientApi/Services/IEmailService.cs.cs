using ClientApi.Model;

namespace ClientApi.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(EmailRequest request);
}
