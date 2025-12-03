using ClientApi.Endpoints;

namespace ClientApi;

public static class Routes
{
    public static WebApplication UseEndpoints( this WebApplication app)
    {
        var builder = app.MapGroup("");
        return app;
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(IEndpointRouteBuilder builder) where TEndpoint : IEndpoint
    {
        TEndpoint.Map(builder);
        return builder;
    }
}
