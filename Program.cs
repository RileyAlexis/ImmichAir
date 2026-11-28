var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var key = builder.Configuration["IMMICH_KEY"] ?? throw new InvalidOperationException("IMMICH_KEY is not configured");

builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("https://immich.rileyalexis.com/api/");
    client.DefaultRequestHeaders.Add("x-api-key", builder.Configuration["IMMICH_KEY"]);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}



app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
