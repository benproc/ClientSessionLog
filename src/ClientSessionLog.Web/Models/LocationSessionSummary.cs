namespace ClientSessionLog.Web.Models;

public sealed class LocationSessionSummary
{
    public required string Location { get; init; }

    public int SessionCount { get; init; }
}
