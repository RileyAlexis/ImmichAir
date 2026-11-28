using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace immichAir.Pages;

public class AlbumPage : PageModel
{
    public string Id { get; private set; } = "";
    public byte[]? ImageData { get; private set; }
    public string? ImageContentType { get; private set; }

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        };

    private readonly IHttpClientFactory _factory;
    public AlbumPage(IHttpClientFactory factory) => _factory = factory;
    public MetadataSearchResponse Result { get; private set; }

    public async Task OnGetAsync(string id)
    {
        Id = id;
        var client = _factory.CreateClient("Api");

        var response = await client.PostAsJsonAsync(
            "search/metadata",
            new { albumIds = new[] { id } },
            JsonOptions);

        response.EnsureSuccessStatusCode();

        Result = await response.Content.ReadFromJsonAsync<MetadataSearchResponse>(JsonOptions);

        var asset = await client.GetAsync($"assets/{Result.Assets.Items[0].Id}/thumbnail?size=preview");
        asset.EnsureSuccessStatusCode();
    }

    public async Task<IActionResult> OnGetImageAsync(string assetId)
    {
        var client = _factory.CreateClient("Api");
        var asset = await client.GetAsync($"assets/{assetId}/thumbnail?size=preview");
        asset.EnsureSuccessStatusCode();

        var bytes = await asset.Content.ReadAsByteArrayAsync();
        var contentType = asset.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        return File(bytes, contentType);
    }



}