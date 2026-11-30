using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace immichAir.Pages;

public class AlbumPage : PageModel
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        };

    private readonly IHttpClientFactory _factory;

    public AlbumPage(IHttpClientFactory factory) => _factory = factory;

    [BindProperty(SupportsGet = true)]
    public int ImageDelay { get; set; } = 5;

    public string Id { get; private set; } = "";
    public byte[]? ImageData { get; private set; }
    public string? ImageContentType { get; private set; }
    public MetadataSearchResponse? Result { get; private set; }

    public async Task OnGetAsync(string id)
    {
        Id = id;

        var response = await CreateClient().PostAsJsonAsync(
            "search/metadata",
            new { albumIds = new[] { id } },
            JsonOptions);

        response.EnsureSuccessStatusCode();

        Result = await response.Content.ReadFromJsonAsync<MetadataSearchResponse>(JsonOptions);
    }

    public async Task<IActionResult> OnGetImageAsync(string assetId)
    {
        var response = await CreateClient().GetAsync($"assets/{assetId}/thumbnail?size=preview");
        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync();
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        return File(bytes, contentType);
    }

    private HttpClient CreateClient() => _factory.CreateClient("Api");
}