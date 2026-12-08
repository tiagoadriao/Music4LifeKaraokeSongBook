using M4LKaraokeSongbook.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Music4LifeKaraokeSongbookApp.Client.Models;
using Music4LifeKaraokeSongbookApp.Client.Services;
using Music4LifeKaraokeSongbookApp.Components;
using Music4LifeKaraokeSongbookApp.Data;
using Music4LifeKaraokeSongbookApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (builder.Environment.IsDevelopment())
{
    var connectionStringBuilder = new SqlConnectionStringBuilder(connectionString)
    {
        TrustServerCertificate = true
    };
    connectionString = connectionStringBuilder.ConnectionString;
}

builder.Services.AddDbContext<SongbookDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<DbHandler>();
builder.Services.AddSingleton(TimeProvider.System);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddTransient<IMusic4LifeSongbookService, Music4LifeSongbookService>();
builder.Services.AddTransient<IAskDJHandler, Music4LifeKaraokeSongbookApp.Services.AskDJHandler>();
builder.Services.AddHttpClient();
builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Music4LifeKaraokeSongbookApp.Client._Imports).Assembly);

app.MapGet("/api/songbook", async (IMusic4LifeSongbookService service, Language language = Language.Portuguese, string? search = null, int page = 0, int pageSize = 50, CancellationToken cancellationToken = default) =>
{
    if (!Enum.IsDefined(language) || page < 0 || page > int.MaxValue / 200 || pageSize is not (50 or 100 or 200))
        return Results.BadRequest(new { message = "Invalid songbook query." });

    return Results.Ok(await service.GetSongbookPageAsync(language, search, page, pageSize, cancellationToken));
});

app.MapPost("/api/requestsong", async (IAskDJHandler handler, SongRequestInput request, TimeProvider timeProvider) =>
{
    bool result = await handler.RequestASongAsync(new AskDJRequest
    {
        Name = request.Name,
        Message = SongRequestMessageBuilder.WithServerTimestamp(request.Message, timeProvider.GetLocalNow())
    });
    var message = result ? "Request sent successfully." : "Failed to send request.";
    var statusCode = result ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError;

    return Results.Json(new { message }, statusCode: statusCode);
});

app.Run();
