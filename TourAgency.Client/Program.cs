using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TourAgency.Client;
using TourAgency.Client.Generated;
using TourAgency.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<AuthState>();
builder.Services.AddTransient<AuthHeaderHandler>();

builder.Services.AddHttpClient<TourAgencyApiClient>(client =>
    {
        client.BaseAddress = new Uri("http://localhost:5115/");
    })
    .AddHttpMessageHandler<AuthHeaderHandler>();

await builder.Build().RunAsync();
