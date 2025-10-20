using Microsoft.EntityFrameworkCore;
using PurchaseApi.Data;
using PurchaseApi.Services;
using FluentValidation.AspNetCore;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Configuration: connection string via env or appsettings
var conn = builder.Configuration.GetConnectionString("Sqlite") 
           ?? Environment.GetEnvironmentVariable("CONN_SQLITE") 
           ?? Path.Combine(AppContext.BaseDirectory, "data", "purchases.db");

// Ensure data directory exists for local runs
var dbFile = conn.EndsWith(".db") ? conn : Path.Combine(AppContext.BaseDirectory, conn);
Directory.CreateDirectory(Path.GetDirectoryName(dbFile)!);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbFile}"));

// Services
builder.Services.AddHttpClient<ITreasuryClient, TreasuryClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(12);
});
builder.Services.AddScoped<IPurchaseService, PurchaseService>();

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});
builder.WebHost.UseUrls(Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://0.0.0.0:5000");

var app = builder.Build();

// Ensure DB created (for demo; in prod use migrations)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Use only HTTP if ASPNETCORE_URLS set; default to http://*:5000
app.Urls.Add(Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://0.0.0.0:5000");

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
