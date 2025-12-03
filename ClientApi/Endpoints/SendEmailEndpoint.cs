using ClientApi.Model;
using ClientApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientApi.Endpoints;

public class SendEmailEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapPost("send", HandlerAsync)
            .WithSummary("Endpoint responsável por enviar um email");
    }

    private static async Task HandlerAsync([FromServices] IEmailService service, [FromBody] EmailRequest request)
    {
        var response = await service.SendEmailAsync(request);
    }
}
