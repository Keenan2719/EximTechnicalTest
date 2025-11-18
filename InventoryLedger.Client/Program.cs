using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using InventoryLedger.Client;
using InventoryLedger.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient to point to the API (localhost:5108 for development)
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5108") });

// Register the API service
builder.Services.AddScoped<InventoryApiService>();

await builder.Build().RunAsync();
