using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace immichAir.Pages;

public class IndexModel : PageModel
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        };
    private readonly IHttpClientFactory _factory;
    public IndexModel(IHttpClientFactory factory) => _factory = factory;

    public List<AlbumResponse> Albums { get; private set; } = new();
    public int ImageDelay { get; set; } = 5;



    public async Task OnGetAsync()
    {
        var client = _factory.CreateClient("Api");
        Albums = await client.GetFromJsonAsync<List<AlbumResponse>>("albums") ?? [];

    }

    public async Task<IActionResult> OnGetThumbnailAsync(string assetId)
    {
        var client = _factory.CreateClient("Api");
        var response = await client.GetAsync($"assets/{assetId}/thumbnail?size=thumbnail");
        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync();
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        return File(bytes, contentType);
    }
}
