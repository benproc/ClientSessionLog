using ClientSessionLog.Web.Models;

namespace ClientSessionLog.Web.Models.Sync;

public sealed class BootstrapResponse
{
    public required string UserName { get; init; }

    public required string QueuePolicyVersion { get; init; }

    public required string CacheVersion { get; init; }

    public IReadOnlyList<ClientMasterEntry> Clients { get; init; } = Array.Empty<ClientMasterEntry>();
}
