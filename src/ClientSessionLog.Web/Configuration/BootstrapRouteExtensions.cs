using ClientSessionLog.Web.Models.Sync;
using ClientSessionLog.Web.Services.Sessions;

namespace ClientSessionLog.Web.Configuration;

public static class BootstrapRouteExtensions
{
    public static IEndpointRouteBuilder MapBootstrapRoutes(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/bootstrap", async (HttpContext context, ClientDefaultsService clientDefaultsService, CancellationToken cancellationToken) =>
        {
            try
            {
                var clients = await clientDefaultsService.GetActiveClientsAsync(cancellationToken);
                return Results.Ok(new BootstrapResponse
                {
                    UserName = context.User.Identity?.Name ?? "unknown",
                    QueuePolicyVersion = "v1",
                    CacheVersion = "clientmaster-v1",
                    Clients = clients
                });
            }
            catch (Exception exception)
            {
                return Results.Problem(title: "Failed to load bootstrap data.", detail: exception.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        }).RequireAuthorization();

        return endpoints;
    }
}
