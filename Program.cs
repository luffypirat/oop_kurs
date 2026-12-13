using oop_kurs.Components;
using oop_kurs.Models;
using oop_kurs.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Хранилище состояния и бизнес-сервис фракции.
var dataFilePath = Path.Combine(builder.Environment.ContentRootPath, "Data", "faction.json");
builder.Services.AddSingleton<IRepository<GameFaction>>(
    _ => new JsonRepository<GameFaction>(dataFilePath));
builder.Services.AddSingleton<FactionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Создаём стартовую фракцию сразу при запуске (сохраняет Data/faction.json).
app.Services.GetRequiredService<FactionService>();

app.Run();