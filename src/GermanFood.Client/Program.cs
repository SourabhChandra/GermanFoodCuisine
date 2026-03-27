using GermanFood.Client;
using GermanFood.Client.Services;
using GermanFood.Client.Services.ApiClients;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ─── API Base URL ─────────────────────────────────────────────────────────────
// Reads from wwwroot/appsettings.json in production or env vars in dev.
// Defaults to https://localhost:7001 if not configured.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7001";

// ─── Typed HTTP Clients ───────────────────────────────────────────────────────
builder.Services.AddHttpClient<DealApiClient>(client =>
    client.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddHttpClient<DishApiClient>(client =>
    client.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddHttpClient<StoreApiClient>(client =>
    client.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddHttpClient<FeedbackApiClient>(client =>
    client.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddHttpClient<CouponApiClient>(client =>
    client.BaseAddress = new Uri(apiBaseUrl));

// ─── Client Services ──────────────────────────────────────────────────────────
// CartService is Scoped — one cart instance per browser session.
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<GeolocationService>();

await builder.Build().RunAsync();

