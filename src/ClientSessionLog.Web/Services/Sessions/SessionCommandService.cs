using ClientSessionLog.Web.Models;
using ClientSessionLog.Web.Models.Sync;
using System.Globalization;

namespace ClientSessionLog.Web.Services.Sessions;

public sealed class SessionCommandService(SessionDraftService draftService)
{
    private readonly SessionDraftService _draftService = draftService;

    public (OfflineSessionQueueItem? QueueItem, IReadOnlyList<string> Errors) QueueOffline(SessionDraft draft, DateTimeOffset nowUtc)
    {
        var errors = _draftService.Validate(draft);
        if (errors.Count > 0)
        {
            return (null, errors);
        }

        return (_draftService.CreateQueueItem(draft, nowUtc), Array.Empty<string>());
    }

    public IReadOnlyList<string> Validate(SyncSessionRequest request)
    {
        var draft = new SessionDraft
        {
            ClientCode = request.ClientCode,
            SessionDate = request.SessionDate,
            Hours = request.Hours,
            VisitType = request.VisitType,
            Fee = request.Fee,
            Location = request.Location
        };

        return _draftService.Validate(draft);
    }

    public SyncSessionRequest CreateSyncRequest(SessionDraft draft, string? localId = null)
    {
        return new SyncSessionRequest
        {
            LocalId = localId ?? Guid.NewGuid().ToString("D"),
            ClientCode = draft.ClientCode,
            SessionDate = draft.SessionDate,
            Hours = draft.Hours,
            VisitType = draft.VisitType,
            Fee = draft.Fee,
            Location = draft.Location
        };
    }

    public IReadOnlyList<string> BuildWorkbookRowValues(SyncSessionRequest request, string syncIdColumnName)
    {
        _ = syncIdColumnName;
        return
        [
            request.ClientCode,
            request.SessionDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            request.Hours.ToString(CultureInfo.InvariantCulture),
            request.VisitType,
            request.Fee.ToString(CultureInfo.InvariantCulture),
            request.Location,
            request.LocalId
        ];
    }
}

