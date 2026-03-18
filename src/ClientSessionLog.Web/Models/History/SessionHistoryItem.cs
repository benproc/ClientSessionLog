namespace ClientSessionLog.Web.Models.History;

public sealed class SessionHistoryItem
{
    public required string Id { get; init; }

    public required string ClientCode { get; init; }

    public DateOnly SessionDate { get; init; }

    public decimal Hours { get; init; }

    public decimal? Fee { get; init; }

    public required string Location { get; init; }

    public required string StatusLabel { get; init; }

    public string? StatusDetail { get; init; }

    public required string Source { get; init; }

    public DateTimeOffset SortStampUtc { get; init; }
}
