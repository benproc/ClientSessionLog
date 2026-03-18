namespace ClientSessionLog.Web.Models;

public sealed class CurrentMonthSummary
{
    public DateOnly MonthStart { get; init; }

    public DateOnly MonthEnd { get; init; }

    public decimal TotalFees { get; init; }

    public int TotalSessions { get; init; }

    public IReadOnlyList<LocationSessionSummary> Locations { get; init; } = Array.Empty<LocationSessionSummary>();

    public int PendingOfflineCount { get; init; }
}
