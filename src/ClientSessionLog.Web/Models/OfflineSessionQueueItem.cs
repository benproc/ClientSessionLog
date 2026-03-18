namespace ClientSessionLog.Web.Models;

public sealed class OfflineSessionQueueItem
{
    public required string LocalId { get; init; }

    public required string ClientCode { get; init; }

    public DateOnly SessionDate { get; init; }

    public decimal Hours { get; init; }

    public required string VisitType { get; init; }

    public decimal Fee { get; init; }

    public required string Location { get; init; }

    public DateTimeOffset CreatedAtUtc { get; init; }

    public QueueSyncStatus SyncStatus { get; init; } = QueueSyncStatus.Pending;

    public int SyncAttemptCount { get; init; }

    public DateTimeOffset? LastSyncAttemptAtUtc { get; init; }

    public string? LastSyncError { get; init; }

    public string? BackendRowReference { get; init; }
}
