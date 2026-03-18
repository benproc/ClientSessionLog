namespace ClientSessionLog.Web.Models;

public sealed class ClientMasterEntry
{
    public required string ClientCode { get; init; }

    public bool IsCurrent { get; init; }

    public decimal DefaultFee { get; init; }

    public required string DefaultLocation { get; init; }

    public DateTimeOffset LastSyncedAtUtc { get; init; }
}
