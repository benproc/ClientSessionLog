using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientSessionLog.Web.Pages.Sessions;

public sealed class NewModel : PageModel
{
    public string DefaultSessionDate { get; private set; } = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");

    public void OnGet()
    {
    }
}
