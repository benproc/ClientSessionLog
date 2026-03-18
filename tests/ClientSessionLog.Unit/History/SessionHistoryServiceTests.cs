using ClientSessionLog.Web.Models;
using ClientSessionLog.Web.Services.History;
using Xunit;

namespace ClientSessionLog.Unit.History;

public sealed class SessionHistoryServiceTests
{
    [Fact]
    public void MergeHistory_OrdersItemsReverseChronologically()
    {
        var service = new SessionHistoryService(null, null);
        var synchronized = new[]
        {
            new SessionRecord
            {
                RowIndex = 8,
                ClientCode = "A003",
                SessionDate = new DateOnly(2026, 3, 16),
                Hours = 1m,
                VisitType = "p",
                Fee = 65m,
                Location = "Ab Natural Health",
                SyncId = "sync-1",
                FeeSource = "explicit"
            },
            new SessionRecord
            {
                RowIndex = 11,
                ClientCode = "A001",
                SessionDate = new DateOnly(2026, 3, 18),
                Hours = 1m,
                VisitType = "p",
                Fee = 80m,
                Location = "Clinic",
                SyncId = "sync-2",
                FeeSource = "explicit"
            }
        };

        var pending = new[]
        {
            new OfflineSessionQueueItem
            {
                LocalId = "local-1",
                ClientCode = "A002",
                SessionDate = new DateOnly(2026, 3, 17),
                Hours = 1m,
                VisitType = "p",
                Fee = 70m,
                Location = "Mobile",
                CreatedAtUtc = new DateTimeOffset(2026, 3, 17, 10, 0, 0, TimeSpan.Zero),
                SyncStatus = QueueSyncStatus.Pending
            }
        };

        var merged = service.MergeHistory(synchronized, pending);

        Assert.Collection(
            merged,
            first => Assert.Equal("A001", first.ClientCode),
            second => Assert.Equal("A002", second.ClientCode),
            third => Assert.Equal("A003", third.ClientCode));
    }

    [Fact]
    public void MergeHistory_MapsPendingAndFailedStatuses()
    {
        var service = new SessionHistoryService(null, null);
        var queueItems = new[]
        {
            new OfflineSessionQueueItem
            {
                LocalId = "pending-1",
                ClientCode = "A003",
                SessionDate = new DateOnly(2026, 3, 18),
                Hours = 1m,
                VisitType = "p",
                Fee = 65m,
                Location = "Ab Natural Health",
                CreatedAtUtc = new DateTimeOffset(2026, 3, 18, 8, 0, 0, TimeSpan.Zero),
                SyncStatus = QueueSyncStatus.Pending
            },
            new OfflineSessionQueueItem
            {
                LocalId = "failed-1",
                ClientCode = "A004",
                SessionDate = new DateOnly(2026, 3, 18),
                Hours = 1m,
                VisitType = "p",
                Fee = 55m,
                Location = "Clinic",
                CreatedAtUtc = new DateTimeOffset(2026, 3, 18, 7, 0, 0, TimeSpan.Zero),
                SyncStatus = QueueSyncStatus.Failed,
                LastSyncError = "Workbook unavailable"
            }
        };

        var merged = service.MergeHistory(Array.Empty<SessionRecord>(), queueItems);

        Assert.Equal("Pending Sync", merged[0].StatusLabel);
        Assert.Equal("Failed Sync", merged[1].StatusLabel);
        Assert.Equal("Workbook unavailable", merged[1].StatusDetail);
    }
}
