namespace ClientSessionLog.Web.Models;

public sealed class SessionRecord
{
    public int RowIndex { get; init; }

    public required string ClientCode { get; init; }

    public DateOnly SessionDate { get; init; }

    public decimal Hours { get; init; }

    public required string VisitType { get; init; }

    public decimal? Fee { get; init; }

    public required string Location { get; init; }

    public string? SyncId { get; init; }

    public required string FeeSource { get; init; }
}
