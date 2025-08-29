using Microsoft.EntityFrameworkCore;
using MyFirstBlazorApp.Components;   // for <App />
using MyFirstBlazorApp.Data;         // AppDbContext
using MyFirstBlazorApp.Services;     // CarsService, AddCarService

var builder = WebApplication.CreateBuilder(args);

// 1) Blazor (Server) interactivity
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2) Read connection string (fail fast if missing)
var connectionString = builder.Configuration.GetConnectionString("Postgres");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Missing ConnectionStrings:Postgres in appsettings(.Development).json");
}

// 3) EF Core (Npgsql) DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 4) Your app services (register the concrete types you’re using)
builder.Services.AddScoped<CarsService>();
builder.Services.AddScoped<AddCarService>();

// (Optional) During development, show detailed Blazor errors:
#if DEBUG
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o => o.DetailedErrors = true);
#endif

var app = builder.Build();

// 5) Typical middleware for a Blazor Server app
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
