using ClientSessionLog.Web.Models;
using ClientSessionLog.Web.Services.Sessions;
using Xunit;

namespace ClientSessionLog.Unit.Sessions;

public sealed class SessionDraftServiceTests
{
    [Fact]
    public void Validate_ReturnsErrors_WhenRequiredFieldsMissing()
    {
        var service = new SessionDraftService();
        var draft = new SessionDraft();

        var errors = service.Validate(draft);

        Assert.NotEmpty(errors);
    }

    [Fact]
    public void CreateQueueItem_SetsPendingStatusAndCopiesBusinessFields()
    {
        var service = new SessionDraftService();
        var now = DateTimeOffset.UtcNow;
        var draft = new SessionDraft
        {
            ClientCode = "A003",
            SessionDate = new DateOnly(2026, 3, 18),
            Hours = 1m,
            VisitType = "p",
            Fee = 65m,
            Location = "Ab Natural Health"
        };

        var queueItem = service.CreateQueueItem(draft, now);

        Assert.Equal(QueueSyncStatus.Pending, queueItem.SyncStatus);
        Assert.Equal("A003", queueItem.ClientCode);
        Assert.Equal(65m, queueItem.Fee);
    }
}
