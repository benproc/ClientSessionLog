using ClientSessionLog.Web.Models;
using ClientSessionLog.Web.Integrations.GraphWorkbook;
using Microsoft.Extensions.Options;
using ClientSessionLog.Web.Configuration;

namespace ClientSessionLog.Web.Services.Sessions;

public sealed class ClientDefaultsService(IGraphWorkbookClient workbookClient, IOptions<WorkbookOptions> options)
{
    private readonly IGraphWorkbookClient _workbookClient = workbookClient;
    private readonly WorkbookOptions _options = options.Value;

    public SessionDraft ApplyDefaults(ClientMasterEntry client)
    {
        return new SessionDraft
        {
            ClientCode = client.ClientCode,
            SessionDate = DateOnly.FromDateTime(DateTime.Today),
            Hours = 1m,
            VisitType = "p",
            Fee = client.DefaultFee,
            Location = client.DefaultLocation
        };
    }

    public async Task<IReadOnlyList<ClientMasterEntry>> GetActiveClientsAsync(CancellationToken cancellationToken)
    {
        var columns = await _workbookClient.GetTableColumnsAsync(_options.ClientMasterTableName, cancellationToken);
        var rows = await _workbookClient.GetTableRowsAsync(_options.ClientMasterTableName, cancellationToken);

        var indexByName = columns.ToDictionary(static column => column.Name, static column => column.Index, StringComparer.OrdinalIgnoreCase);
        return rows
            .Select(row => MapRow(row, indexByName))
            .Where(static client => client.IsCurrent)
            .OrderBy(static client => client.ClientCode, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static ClientMasterEntry MapRow(WorkbookTableRow row, IReadOnlyDictionary<string, int> indexByName)
    {
        string Value(string name)
        {
            var index = indexByName[name];
            return index < row.Values.Count ? row.Values[index] : string.Empty;
        }

        return new ClientMasterEntry
        {
            ClientCode = Value("Client").Trim(),
            IsCurrent = ParseCurrent(Value("Current")),
            DefaultFee = decimal.TryParse(Value("DefaultFee"), out var fee) ? fee : 0m,
            DefaultLocation = Value("DefaultLocation").Trim(),
            LastSyncedAtUtc = DateTimeOffset.UtcNow
        };
    }

    private static bool ParseCurrent(string value)
    {
        var normalized = value.Trim();
        return normalized is "1" or "1.0" or "1.00" || bool.TryParse(normalized, out var parsed) && parsed;
    }
}
