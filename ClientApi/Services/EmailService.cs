using ClientApi.Http;
using ClientApi.Model;

namespace ClientApi.Services;

internal sealed class EmailService(EmailClient client, ILogger<EmailService> logger) : IEmailService
{
    public async Task<bool> SendEmailAsync(EmailRequest request)
    {
        logger.LogInformation("Send email to {To}", request.To);
        return await client.SendAsync(request);
    }
}
