using ClientSessionLog.Web.Models;
using ClientSessionLog.Web.Models.Sync;
using Xunit;

namespace ClientSessionLog.Contract.Sessions;

public sealed class BootstrapAndSyncContractTests
{
    [Fact]
    public void BootstrapResponse_ContainsClientDefaultsCollection()
    {
        var response = new BootstrapResponse
        {
            UserName = "therapist@example.com",
            QueuePolicyVersion = "v1",
            CacheVersion = "clientmaster-v1",
            Clients = new[]
            {
                new ClientMasterEntry
                {
                    ClientCode = "A003",
                    IsCurrent = true,
                    DefaultFee = 65m,
                    DefaultLocation = "Ab Natural Health",
                    LastSyncedAtUtc = DateTimeOffset.UtcNow
                }
            }
        };

        Assert.Single(response.Clients);
    }

    [Fact]
    public void SyncSessionRequest_RequiresLocalIdForCorrelation()
    {
        var request = new SyncSessionRequest
        {
            LocalId = Guid.NewGuid().ToString("D"),
            ClientCode = "A003",
            SessionDate = new DateOnly(2026, 3, 18),
            Hours = 1m,
            VisitType = "p",
            Fee = 65m,
            Location = "Ab Natural Health"
        };

        Assert.False(string.IsNullOrWhiteSpace(request.LocalId));
    }
}
