using ClientSessionLog.Web.Configuration;
using ClientSessionLog.Web.Integrations.GraphWorkbook;
using ClientSessionLog.Web.Services.Diagnostics;
using ClientSessionLog.Web.Services.History;
using ClientSessionLog.Web.Services.Sessions;
using ClientSessionLog.Web.Services.Workbook;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<WorkbookOptions>(builder.Configuration.GetSection(WorkbookOptions.SectionName));
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));

builder.Services
    .AddAuthentication()
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection(AuthOptions.SectionName));

builder.Services.AddAuthorization();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Error");
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<IGraphWorkbookClient, GraphWorkbookClient>();

builder.Services.AddSingleton<RequestLoggingService>();
builder.Services.AddSingleton<WorkbookSchemaValidator>();
builder.Services.AddScoped<ISessionHistoryService, SessionHistoryService>();
builder.Services.AddScoped<ClientDefaultsService>();
builder.Services.AddScoped<SessionDraftService>();
builder.Services.AddScoped<SessionCommandService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/Sessions/New"));
app.MapBootstrapRoutes();
app.MapSessionSyncRoutes();
app.MapRazorPages();

app.Run();

public partial class Program
{
}
