using ClientSessionLog.Web.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ClientSessionLog.Web.Integrations.GraphWorkbook;

public sealed class GraphWorkbookClient(HttpClient httpClient, IOptions<WorkbookOptions> options, ITokenAcquisition tokenAcquisition) : IGraphWorkbookClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly WorkbookOptions _options = options.Value;
    private readonly ITokenAcquisition _tokenAcquisition = tokenAcquisition;
    private static readonly string[] GraphScopes = ["Files.ReadWrite"];

    public async Task<IReadOnlyList<WorkbookTableColumn>> GetTableColumnsAsync(string tableName, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(HttpMethod.Get, $"/tables('{Uri.EscapeDataString(tableName)}')/columns", cancellationToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var payload = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var values = payload.RootElement.GetProperty("value");
        return values.EnumerateArray().Select(element => new WorkbookTableColumn
        {
            Name = element.GetProperty("name").GetString() ?? string.Empty,
            Index = element.TryGetProperty("index", out var index) ? index.GetInt32() : 0
        }).ToArray();
    }

    public async Task<IReadOnlyList<WorkbookTableRow>> GetTableRowsAsync(string tableName, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(HttpMethod.Get, $"/tables('{Uri.EscapeDataString(tableName)}')/rows", cancellationToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var payload = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var values = payload.RootElement.GetProperty("value");
        return values.EnumerateArray().Select(element =>
        {
            var rowValues = element.GetProperty("values")[0].EnumerateArray().Select(static value => value.ToString()).ToArray();
            return new WorkbookTableRow
            {
                Index = element.GetProperty("index").GetInt32(),
                Values = rowValues
            };
        }).ToArray();
    }

    public async Task<WorkbookAppendResult> AppendTableRowAsync(string tableName, IReadOnlyList<string> values, CancellationToken cancellationToken)
    {
        using var request = await CreateRequestAsync(HttpMethod.Post, $"/tables('{Uri.EscapeDataString(tableName)}')/rows/add", cancellationToken);
        request.Content = JsonContent.Create(new { index = (int?)null, values = new[] { values } });

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var payload = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        return new WorkbookAppendResult
        {
            RowIndex = payload.RootElement.TryGetProperty("index", out var index) ? index.GetInt32() : -1,
            Values = payload.RootElement.TryGetProperty("values", out var resultValues)
                ? resultValues[0].EnumerateArray().Select(static value => value.ToString()).ToArray()
                : values.ToArray()
        };
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string relativePath, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        var token = await _tokenAcquisition.GetAccessTokenForUserAsync(GraphScopes);
        var baseUri = $"https://graph.microsoft.com/v1.0/me/drive/items/{_options.DriveItemId}/workbook";
        var request = new HttpRequestMessage(method, $"{baseUri}{relativePath}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
