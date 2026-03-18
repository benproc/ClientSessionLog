using ClientSessionLog.Web.Configuration;
using ClientSessionLog.Web.Integrations.GraphWorkbook;
using ClientSessionLog.Web.Models.Sync;
using ClientSessionLog.Web.Services.Sessions;
using Microsoft.Extensions.Options;

namespace ClientSessionLog.Web.Configuration;

public static class SessionSyncRouteExtensions
{
    public static IEndpointRouteBuilder MapSessionSyncRoutes(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/sessions/sync", async (SyncSessionRequest[] requests, SessionCommandService commandService, IGraphWorkbookClient workbookClient, IOptions<WorkbookOptions> options, CancellationToken cancellationToken) =>
        {
            if (requests.Length == 0)
            {
                return Results.BadRequest(new { error = "At least one session is required." });
            }

            var results = new List<SyncSessionResult>();
            foreach (var request in requests)
            {
                var errors = commandService.Validate(request);
                if (errors.Count > 0)
                {
                    return Results.ValidationProblem(errors.ToDictionary(error => error, error => new[] { error }));
                }

                try
                {
                    var rowValues = commandService.BuildWorkbookRowValues(request, options.Value.SyncIdColumnName);
                    var appendResult = await workbookClient.AppendTableRowAsync(options.Value.ClientHoursTableName, rowValues, cancellationToken);
                    results.Add(new SyncSessionResult
                    {
                        LocalId = request.LocalId,
                        Status = "synced",
                        WorkbookRowReference = appendResult.RowIndex.ToString()
                    });
                }
                catch (Exception exception)
                {
                    results.Add(new SyncSessionResult
                    {
                        LocalId = request.LocalId,
                        Status = "failed",
                        Error = exception.Message
                    });
                }
            }

            if (results.Any(result => result.Status == "failed"))
            {
                return Results.Json(results, statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            return Results.Ok(results);
        }).RequireAuthorization();

        return endpoints;
    }
}
