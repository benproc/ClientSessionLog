using System.Globalization;
using ClientSessionLog.Web.Configuration;
using ClientSessionLog.Web.Integrations.GraphWorkbook;
using ClientSessionLog.Web.Models;
using ClientSessionLog.Web.Models.History;
using Microsoft.Extensions.Options;

namespace ClientSessionLog.Web.Services.History;

public sealed class SessionHistoryService(IGraphWorkbookClient? workbookClient, IOptions<WorkbookOptions>? options) : ISessionHistoryService
{
    private readonly IGraphWorkbookClient? _workbookClient = workbookClient;
    private readonly WorkbookOptions? _options = options?.Value;

    public async Task<IReadOnlyList<SessionHistoryItem>> GetSynchronizedHistoryAsync(CancellationToken cancellationToken)
    {
        if (_workbookClient is null || _options is null)
        {
            throw new InvalidOperationException("Session history service is not fully configured.");
        }

        var columns = await _workbookClient.GetTableColumnsAsync(_options.ClientHoursTableName, cancellationToken);
        var rows = await _workbookClient.GetTableRowsAsync(_options.ClientHoursTableName, cancellationToken);
        var indexByName = columns.ToDictionary(static column => column.Name, static column => column.Index, StringComparer.OrdinalIgnoreCase);

        var records = rows
            .Select(row => MapRecord(row, indexByName))
            .Where(static record => !string.IsNullOrWhiteSpace(record.ClientCode))
            .ToArray();

        return MergeHistory(records, Array.Empty<OfflineSessionQueueItem>())
            .Where(static item => item.Source == "synchronized")
            .ToArray();
    }

    public IReadOnlyList<SessionHistoryItem> MergeHistory(IReadOnlyList<SessionRecord> synchronizedRecords, IReadOnlyList<OfflineSessionQueueItem> queueItems)
    {
        return synchronizedRecords
            .Select(MapSynchronizedItem)
            .Concat(queueItems.Select(MapLocalItem))
            .OrderByDescending(static item => item.SessionDate)
            .ThenByDescending(static item => item.SortStampUtc)
            .ToArray();
    }

    private static SessionHistoryItem MapSynchronizedItem(SessionRecord record)
    {
        return new SessionHistoryItem
        {
            Id = record.SyncId ?? $"row-{record.RowIndex}",
            ClientCode = record.ClientCode,
            SessionDate = record.SessionDate,
            Hours = record.Hours,
            Fee = record.Fee,
            Location = record.Location,
            StatusLabel = "Synchronized",
            StatusDetail = null,
            Source = "synchronized",
            SortStampUtc = new DateTimeOffset(record.SessionDate.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero).AddSeconds(record.RowIndex)
        };
    }

    private static SessionHistoryItem MapLocalItem(OfflineSessionQueueItem queueItem)
    {
        return new SessionHistoryItem
        {
            Id = queueItem.LocalId,
            ClientCode = queueItem.ClientCode,
            SessionDate = queueItem.SessionDate,
            Hours = queueItem.Hours,
            Fee = queueItem.Fee,
            Location = queueItem.Location,
            StatusLabel = queueItem.SyncStatus switch
            {
                QueueSyncStatus.Failed => "Failed Sync",
                QueueSyncStatus.Syncing => "Syncing",
                _ => "Pending Sync"
            },
            StatusDetail = queueItem.LastSyncError,
            Source = "local",
            SortStampUtc = queueItem.CreatedAtUtc
        };
    }

    private static SessionRecord MapRecord(WorkbookTableRow row, IReadOnlyDictionary<string, int> indexByName)
    {
        string Value(string name)
        {
            var index = indexByName[name];
            return index < row.Values.Count ? row.Values[index] : string.Empty;
        }

        var feeText = Value("Fee").Trim();
        return new SessionRecord
        {
            RowIndex = row.Index,
            ClientCode = Value("Client").Trim(),
            SessionDate = ParseDate(Value("Date")),
            Hours = ParseDecimal(Value("Hours")),
            VisitType = Value("Private?").Trim(),
            Fee = string.IsNullOrWhiteSpace(feeText) ? null : ParseNullableDecimal(feeText),
            Location = Value("Locations").Trim(),
            SyncId = NullIfWhiteSpace(Value("SyncId")),
            FeeSource = string.IsNullOrWhiteSpace(feeText) ? "client-default-fallback" : "explicit"
        };
    }

    private static string? NullIfWhiteSpace(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static DateOnly ParseDate(string value)
    {
        var trimmed = value.Trim();
        if (DateOnly.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
        {
            return parsedDate;
        }

        if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out var oaDate))
        {
            return DateOnly.FromDateTime(DateTime.FromOADate(oaDate));
        }

        return DateOnly.FromDateTime(DateTime.Today);
    }

    private static decimal ParseDecimal(string value)
    {
        return decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : 0m;
    }

    private static decimal? ParseNullableDecimal(string value)
    {
        return decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : null;
    }
}
