namespace ClientSessionLog.Web.Models.Sync;

public sealed class SyncSessionResult
{
    public required string LocalId { get; init; }

    public required string Status { get; init; }

    public string? WorkbookRowReference { get; init; }

    public string? Error { get; init; }
}
