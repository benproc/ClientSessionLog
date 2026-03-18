using ClientSessionLog.Web.Configuration;
using ClientSessionLog.Web.Integrations.GraphWorkbook;
using Microsoft.Extensions.Options;

namespace ClientSessionLog.Web.Services.Workbook;

public sealed class WorkbookSchemaValidator(IGraphWorkbookClient workbookClient, IOptions<WorkbookOptions> options)
{
    private readonly IGraphWorkbookClient _workbookClient = workbookClient;
    private readonly WorkbookOptions _options = options.Value;

    public async Task ValidateAsync(CancellationToken cancellationToken)
    {
        var clientMasterColumns = await _workbookClient.GetTableColumnsAsync(_options.ClientMasterTableName, cancellationToken);
        var clientHoursColumns = await _workbookClient.GetTableColumnsAsync(_options.ClientHoursTableName, cancellationToken);

        EnsureRequiredColumns(clientMasterColumns, ["Client", "Current", "DefaultFee", "DefaultLocation"]);
        EnsureRequiredColumns(clientHoursColumns, ["Client", "Date", "Hours", "Private?", "Fee", "Locations", _options.SyncIdColumnName]);
    }

    private static void EnsureRequiredColumns(IReadOnlyList<WorkbookTableColumn> columns, IReadOnlyList<string> requiredColumns)
    {
        var available = columns.Select(static column => column.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missing = requiredColumns.Where(required => !available.Contains(required)).ToArray();

        if (missing.Length > 0)
        {
            throw new InvalidOperationException($"Workbook schema is missing required columns: {string.Join(", ", missing)}");
        }
    }
}
