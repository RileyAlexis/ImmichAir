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


    public async Task OnGetAsync()
    {
        var client = _factory.CreateClient("Api");
        Albums = await client.GetFromJsonAsync<List<AlbumResponse>>("albums") ?? [];

    }
}
