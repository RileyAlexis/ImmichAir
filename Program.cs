var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var key = Environment.GetEnvironmentVariable("IMMICH_KEY");
if (string.IsNullOrEmpty(key))
{
    Console.WriteLine("Immich API key is missing");
}

builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("https://immich.rileyalexis.com/api/");
    var key = builder.Configuration["IMMICH_KEY"];

    if (!string.IsNullOrEmpty(key))
    {
        client.DefaultRequestHeaders.Add("x-api-key", key);
    }
    else
    {
        Console.WriteLine("Warning: IMMICH_KEY is not<image|>configured in any source.");
    }
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}



app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
