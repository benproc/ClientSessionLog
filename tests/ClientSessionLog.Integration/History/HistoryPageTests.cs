using ClientSessionLog.Web.Models.History;
using ClientSessionLog.Web.Pages.History;
using ClientSessionLog.Web.Services.History;
using Xunit;

namespace ClientSessionLog.Integration.History;

public sealed class HistoryPageTests
{
    [Fact]
    public async Task OnGetAsync_LoadsSynchronizedHistoryForThePage()
    {
        var items = new[]
        {
            new SessionHistoryItem
            {
                Id = "sync-2",
                ClientCode = "A003",
                SessionDate = new DateOnly(2026, 3, 18),
                Hours = 1m,
                Fee = 65m,
                Location = "Ab Natural Health",
                StatusLabel = "Synchronized",
                Source = "synchronized",
                SortStampUtc = new DateTimeOffset(2026, 3, 18, 12, 0, 0, TimeSpan.Zero)
            }
        };

        var model = new IndexModel(new StubHistoryService(items));
        await model.OnGetAsync(CancellationToken.None);

        Assert.Single(model.Items);
        Assert.Equal("A003", model.Items[0].ClientCode);
        Assert.Equal("Synchronized", model.Items[0].StatusLabel);
    }

    private sealed class StubHistoryService(IReadOnlyList<SessionHistoryItem> items) : ISessionHistoryService
    {
        public Task<IReadOnlyList<SessionHistoryItem>> GetSynchronizedHistoryAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(items);
        }
    }
}
