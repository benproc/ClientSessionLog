using ClientSessionLog.Web.Models.History;
using ClientSessionLog.Web.Services.History;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientSessionLog.Web.Pages.History;

public sealed class IndexModel(ISessionHistoryService sessionHistoryService) : PageModel
{
    private readonly ISessionHistoryService _sessionHistoryService = sessionHistoryService;

    public IReadOnlyList<SessionHistoryItem> Items { get; private set; } = Array.Empty<SessionHistoryItem>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Items = await _sessionHistoryService.GetSynchronizedHistoryAsync(cancellationToken);
    }
}
