namespace ClientApi.Endpoints;

public interface IEndpoint
{
    public static abstract void Map(IEndpointRouteBuilder builder);
}
