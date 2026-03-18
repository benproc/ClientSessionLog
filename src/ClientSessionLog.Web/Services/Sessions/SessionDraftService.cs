using System.ComponentModel.DataAnnotations;
using ClientSessionLog.Web.Models;

namespace ClientSessionLog.Web.Services.Sessions;

public sealed class SessionDraftService
{
    public IReadOnlyList<string> Validate(SessionDraft draft)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(draft);
        Validator.TryValidateObject(draft, context, results, validateAllProperties: true);
        return results.Select(static result => result.ErrorMessage ?? "Validation error.").ToArray();
    }

    public OfflineSessionQueueItem CreateQueueItem(SessionDraft draft, DateTimeOffset nowUtc)
    {
        return new OfflineSessionQueueItem
        {
            LocalId = Guid.NewGuid().ToString("D"),
            ClientCode = draft.ClientCode,
            SessionDate = draft.SessionDate,
            Hours = draft.Hours,
            VisitType = draft.VisitType,
            Fee = draft.Fee,
            Location = draft.Location,
            CreatedAtUtc = nowUtc,
            SyncStatus = QueueSyncStatus.Pending
        };
    }
}
