namespace ClientSessionLog.Web.Models.Sync;

public sealed class SyncSessionRequest
{
    public required string LocalId { get; init; }

    public required string ClientCode { get; init; }

    public DateOnly SessionDate { get; init; }

    public decimal Hours { get; init; }

    public required string VisitType { get; init; }

    public decimal Fee { get; init; }

    public required string Location { get; init; }
}
