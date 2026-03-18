using ClientSessionLog.Web.Models.History;

namespace ClientSessionLog.Web.Services.History;

public interface ISessionHistoryService
{
    Task<IReadOnlyList<SessionHistoryItem>> GetSynchronizedHistoryAsync(CancellationToken cancellationToken);
}
